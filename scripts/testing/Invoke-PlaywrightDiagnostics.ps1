[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$Filter,

    [ValidateSet('web', 'maui')]
    [string]$Target = 'web',

    [switch]$Headed,

    [switch]$Fullscreen,

    [string]$BaseUrl = 'http://localhost:5262/',

    [ValidateRange(0, 10000)]
    [int]$SlowMo = 0
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$projectPath = Join-Path $repositoryRoot 'MauiMudBlazor.PlaywrightTests\MauiMudBlazor.PlaywrightTests.csproj'
$reportsRoot = Join-Path $repositoryRoot 'MauiMudBlazor.PlaywrightTests\artifacts\diagnostics'
$runId = Get-Date -Format 'yyyyMMdd_HHmmss'
$runDirectory = Join-Path $reportsRoot $runId
$resultsDirectory = Join-Path $runDirectory 'trx'
$diagnosticsDirectory = Join-Path $runDirectory 'failures'
$operationLogPath = Join-Path $runDirectory 'operations.jsonl'

New-Item -ItemType Directory -Force -Path $resultsDirectory, $diagnosticsDirectory | Out-Null

$discoveryOutput = @(& dotnet test $projectPath -c Debug --list-tests 2>&1)
if ($LASTEXITCODE -ne 0) {
    $discoveryOutput | Write-Output
    throw 'Playwright test discovery failed.'
}

$allTests = @(
    foreach ($line in $discoveryOutput) {
        $text = $line.ToString()
        if ($text -match '^\s+(MauiMudBlazor\.PlaywrightTests\.Tests\..+)$') {
            $matches[1]
        }
    }
)
$selectedTests = @(
    $allTests | Where-Object {
        $_.IndexOf($Filter, [StringComparison]::OrdinalIgnoreCase) -ge 0
    }
)

if ($selectedTests.Count -eq 0) {
    throw "No Playwright tests matched filter '$Filter'."
}

if ($Fullscreen -and $Target -ne 'maui') {
    throw '-Fullscreen is supported only with -Target maui.'
}

$environmentNames = @(
    'PLAYWRIGHT_TARGET',
    'PLAYWRIGHT_HEADLESS',
    'PLAYWRIGHT_FULLSCREEN',
    'PLAYWRIGHT_WEB_BASE_URL',
    'PLAYWRIGHT_SLOW_MO',
    'PLAYWRIGHT_OPERATION_LOG_PATH',
    'PLAYWRIGHT_DIAGNOSTICS_TRACE_PATH',
    'PLAYWRIGHT_DIAGNOSTICS_SCREENSHOT_PATH',
    'PLAYWRIGHT_DIAGNOSTICS_HTML_PATH',
    'PLAYWRIGHT_DIAGNOSTICS_CONTEXT_PATH',
    'PLAYWRIGHT_DIAGNOSTICS_TEST_NAME'
)
$originalEnvironment = @{}
foreach ($name in $environmentNames) {
    $originalEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
}

$results = New-Object System.Collections.Generic.List[object]

try {
    $env:PLAYWRIGHT_TARGET = $Target
    $env:PLAYWRIGHT_HEADLESS = if ($Target -eq 'web' -and -not $Headed) { '1' } else { '0' }
    $env:PLAYWRIGHT_FULLSCREEN = if ($Fullscreen) { '1' } else { '0' }
    $env:PLAYWRIGHT_WEB_BASE_URL = $BaseUrl
    $env:PLAYWRIGHT_SLOW_MO = $SlowMo.ToString()
    $env:PLAYWRIGHT_OPERATION_LOG_PATH = $operationLogPath

    Write-Output "Discovered $($allTests.Count) tests; selected $($selectedTests.Count) matching '$Filter'."
    Write-Output "Target: $Target$(if ($Target -eq 'maui') { '; native WebView2 window' })"
    Write-Output "Diagnostics directory: $runDirectory"

    foreach ($testName in $selectedTests) {
        $safeName = [regex]::Replace($testName, '[^A-Za-z0-9._-]', '_')
        $trxPath = Join-Path $resultsDirectory "$safeName.trx"
        $tracePath = Join-Path $diagnosticsDirectory "$safeName.trace.zip"
        $screenshotPath = Join-Path $diagnosticsDirectory "$safeName.png"
        $htmlPath = Join-Path $diagnosticsDirectory "$safeName.html"
        $contextPath = Join-Path $diagnosticsDirectory "$safeName.context.json"
        $consolePath = Join-Path $diagnosticsDirectory "$safeName.console.log"

        $env:PLAYWRIGHT_DIAGNOSTICS_TRACE_PATH = if ($Target -eq 'web') { $tracePath } else { '' }
        $env:PLAYWRIGHT_DIAGNOSTICS_SCREENSHOT_PATH = $screenshotPath
        $env:PLAYWRIGHT_DIAGNOSTICS_HTML_PATH = $htmlPath
        $env:PLAYWRIGHT_DIAGNOSTICS_CONTEXT_PATH = $contextPath
        $env:PLAYWRIGHT_DIAGNOSTICS_TEST_NAME = $testName

        $testOutput = @(
            & dotnet test $projectPath -c Debug --no-build `
                --filter "FullyQualifiedName=$testName" `
                --results-directory $resultsDirectory `
                --logger "trx;LogFileName=$([IO.Path]::GetFileName($trxPath))" 2>&1
        )
        $exitCode = $LASTEXITCODE
        $outcome = 'NoResult'
        $duration = ''
        $errorMessage = ''
        $failureLocation = ''

        if (Test-Path -LiteralPath $trxPath) {
            [xml]$trx = Get-Content -LiteralPath $trxPath -Raw
            $resultNode = $trx.SelectSingleNode("//*[local-name()='UnitTestResult']")
            if ($null -ne $resultNode) {
                $outcome = $resultNode.GetAttribute('outcome')
                $duration = $resultNode.GetAttribute('duration')
                $messageNode = $resultNode.SelectSingleNode(
                    "./*[local-name()='Output']/*[local-name()='ErrorInfo']/*[local-name()='Message']")
                $stackTraceNode = $resultNode.SelectSingleNode(
                    "./*[local-name()='Output']/*[local-name()='ErrorInfo']/*[local-name()='StackTrace']")

                if ($null -ne $messageNode) {
                    $errorMessage = $messageNode.InnerText
                }

                if ($null -ne $stackTraceNode) {
                    $locationMatches = [regex]::Matches(
                        $stackTraceNode.InnerText,
                        '(?m)^\s*at .*? in (?<file>.*?\.cs):line (?<line>\d+)')
                    $locationMatch = $locationMatches |
                        Where-Object { $_.Groups['file'].Value -like '*MauiMudBlazor.PlaywrightTests*' } |
                        Select-Object -First 1

                    if ($null -eq $locationMatch -and $locationMatches.Count -gt 0) {
                        $locationMatch = $locationMatches[0]
                    }

                    if ($null -ne $locationMatch -and $locationMatch.Success) {
                        $failureLocation = '{0}:line {1}' -f $locationMatch.Groups['file'].Value, $locationMatch.Groups['line'].Value
                    }
                }
            }
        }

        $passed = $exitCode -eq 0 -and $outcome -eq 'Passed'
        if ($passed) {
            foreach ($path in @($tracePath, $screenshotPath, $htmlPath, $contextPath)) {
                if (Test-Path -LiteralPath $path) {
                    Remove-Item -LiteralPath $path
                }
            }
        }
        else {
            $testOutput | Out-File -LiteralPath $consolePath -Encoding utf8
        }

        $results.Add([pscustomobject]@{
            Test = $testName
            Outcome = $outcome
            Duration = $duration
            ExitCode = $exitCode
            FailureLocation = $failureLocation
            Error = $errorMessage
            Screenshot = if (Test-Path -LiteralPath $screenshotPath) { $screenshotPath } else { '' }
            PageHtml = if (Test-Path -LiteralPath $htmlPath) { $htmlPath } else { '' }
            Context = if (Test-Path -LiteralPath $contextPath) { $contextPath } else { '' }
            Trace = if (Test-Path -LiteralPath $tracePath) { $tracePath } else { '' }
            TestResult = $trxPath
        })

        $status = if ($passed) { 'PASS' } else { 'FAIL' }
        Write-Output ("{0} | {1} | {2}" -f $status, $testName, $failureLocation)
    }
}
finally {
    foreach ($name in $environmentNames) {
        [Environment]::SetEnvironmentVariable($name, $originalEnvironment[$name], 'Process')
    }
}

$summaryPath = Join-Path $runDirectory 'summary.csv'
$results | Export-Csv -LiteralPath $summaryPath -NoTypeInformation -Encoding utf8
$failedCount = @($results | Where-Object { $_.Outcome -ne 'Passed' }).Count
Write-Output "Summary: $summaryPath"
Write-Output ("Results: {0} passed, {1} failed" -f ($results.Count - $failedCount), $failedCount)

if ($failedCount -gt 0) {
    exit 1
}
