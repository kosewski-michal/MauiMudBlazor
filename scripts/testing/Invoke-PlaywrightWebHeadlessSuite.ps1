[CmdletBinding()]
param(
    [switch]$NoBuild,

    [string]$Filter = '',

    [ValidateRange(5, 180)]
    [int]$StartupTimeoutSeconds = 60
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$webProject = Join-Path $repositoryRoot 'MauiMudBlazor.Web\MauiMudBlazor.Web.csproj'
$testProject = Join-Path $repositoryRoot 'MauiMudBlazor.PlaywrightTests\MauiMudBlazor.PlaywrightTests.csproj'
$webAssembly = Join-Path $repositoryRoot 'MauiMudBlazor.Web\bin\Debug\net10.0\MauiMudBlazor.Web.dll'
$runId = Get-Date -Format 'yyyyMMdd_HHmmss'
$runDirectory = Join-Path $repositoryRoot (
    Join-Path 'MauiMudBlazor.PlaywrightTests\artifacts\diagnostics' "web-headless-$runId")
$resultsDirectory = Join-Path $runDirectory 'trx'
$tempRoot = (Get-Item -LiteralPath $env:TEMP).FullName
$databaseDirectory = Join-Path $tempRoot "mauimudblazor-playwright-web-headless\$runId"
$operationLogPath = Join-Path $runDirectory 'operations.jsonl'
$hostOutputPath = Join-Path $runDirectory 'web-host.log'
$hostErrorPath = Join-Path $runDirectory 'web-host-error.log'
$diagnosticsDirectory = Join-Path $runDirectory 'failures'
$screenshotPath = Join-Path $diagnosticsDirectory 'page.png'
$htmlPath = Join-Path $diagnosticsDirectory 'page.html'
$contextPath = Join-Path $diagnosticsDirectory 'page.context.json'
$trxPath = Join-Path $resultsDirectory 'PlaywrightWebHeadlessSuite.trx'

New-Item -ItemType Directory -Force -Path $resultsDirectory | Out-Null

$buildWatch = [System.Diagnostics.Stopwatch]::StartNew()
if (-not $NoBuild) {
    Write-Output 'Building the web host...'
    & dotnet build $webProject -c Debug
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    Write-Output 'Building the Playwright test project...'
    & dotnet build $testProject -c Debug
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}
elseif (-not (Test-Path -LiteralPath $webAssembly)) {
    throw "Web host assembly not found: $webAssembly"
}
$buildWatch.Stop()

$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, 0)
$listener.Start()
$port = ([System.Net.IPEndPoint]$listener.LocalEndpoint).Port
$listener.Stop()
$baseUrl = "http://localhost:$port/"
New-Item -ItemType Directory -Force -Path $databaseDirectory | Out-Null

$environmentNames = @(
    'ASPNETCORE_ENVIRONMENT',
    'ASPNETCORE_URLS',
    'AppDataDirectory',
    'PLAYWRIGHT_SUPPRESS_SNACKBARS',
    'PLAYWRIGHT_TARGET',
    'PLAYWRIGHT_HEADLESS',
    'PLAYWRIGHT_FULLSCREEN',
    'PLAYWRIGHT_WEB_BASE_URL',
    'PLAYWRIGHT_SLOW_MO',
    'PLAYWRIGHT_OPERATION_LOG_PATH',
    'PLAYWRIGHT_RECORD_VIDEO',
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

$serverProcess = $null
$testExitCode = 1
$hostWatch = [System.Diagnostics.Stopwatch]::StartNew()
$testWatch = [System.Diagnostics.Stopwatch]::new()

try {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_URLS = $baseUrl
    $env:AppDataDirectory = $databaseDirectory
    $env:PLAYWRIGHT_SUPPRESS_SNACKBARS = '1'
    $env:PLAYWRIGHT_TARGET = 'web'
    $env:PLAYWRIGHT_HEADLESS = '1'
    $env:PLAYWRIGHT_FULLSCREEN = '0'
    $env:PLAYWRIGHT_WEB_BASE_URL = $baseUrl
    $env:PLAYWRIGHT_SLOW_MO = '100'
    $env:PLAYWRIGHT_OPERATION_LOG_PATH = $operationLogPath
    $env:PLAYWRIGHT_RECORD_VIDEO = '0'
    $env:PLAYWRIGHT_DIAGNOSTICS_TRACE_PATH = ''
    if ([string]::IsNullOrWhiteSpace($Filter)) {
        $env:PLAYWRIGHT_DIAGNOSTICS_SCREENSHOT_PATH = ''
        $env:PLAYWRIGHT_DIAGNOSTICS_HTML_PATH = ''
        $env:PLAYWRIGHT_DIAGNOSTICS_CONTEXT_PATH = ''
        $env:PLAYWRIGHT_DIAGNOSTICS_TEST_NAME = ''
    }
    else {
        New-Item -ItemType Directory -Force -Path $diagnosticsDirectory | Out-Null
        $env:PLAYWRIGHT_DIAGNOSTICS_SCREENSHOT_PATH = $screenshotPath
        $env:PLAYWRIGHT_DIAGNOSTICS_HTML_PATH = $htmlPath
        $env:PLAYWRIGHT_DIAGNOSTICS_CONTEXT_PATH = $contextPath
        $env:PLAYWRIGHT_DIAGNOSTICS_TEST_NAME = $Filter
    }

    Write-Output "Starting isolated web host at $baseUrl"
    $serverProcess = Start-Process -FilePath 'dotnet' `
        -ArgumentList ('"' + $webAssembly + '"') `
        -WorkingDirectory $repositoryRoot `
        -RedirectStandardOutput $hostOutputPath `
        -RedirectStandardError $hostErrorPath `
        -WindowStyle Hidden `
        -PassThru

    $deadline = [DateTime]::UtcNow.AddSeconds($StartupTimeoutSeconds)
    $hostReady = $false
    $lastStartupError = 'No response received.'

    while ([DateTime]::UtcNow -lt $deadline) {
        if ($serverProcess.HasExited) {
            $hostLog = if (Test-Path -LiteralPath $hostOutputPath) {
                Get-Content -LiteralPath $hostOutputPath -Raw
            }
            else {
                ''
            }
            throw "Web host exited before becoming ready. Output: $hostLog"
        }

        try {
            $response = Invoke-WebRequest -Uri $baseUrl -UseBasicParsing -TimeoutSec 2
            if ($response.StatusCode -ge 200 -and $response.StatusCode -lt 400) {
                $hostReady = $true
                break
            }

            $lastStartupError = "Host returned HTTP $([int]$response.StatusCode)."
        }
        catch {
            $lastStartupError = $_.Exception.Message
        }

        Start-Sleep -Milliseconds 100
    }
    $hostWatch.Stop()

    if (-not $hostReady) {
        $hostLog = if (Test-Path -LiteralPath $hostOutputPath) {
            Get-Content -LiteralPath $hostOutputPath -Raw
        }
        else {
            ''
        }
        throw "Web host did not become ready at $baseUrl. Last error: $lastStartupError. Output: $hostLog"
    }

    $runDescription = if ([string]::IsNullOrWhiteSpace($Filter)) {
        'all tests'
    }
    else {
        "tests matching '$Filter'"
    }
    Write-Output "Web host ready. Running $runDescription with headless Chromium and reliable UI settling..."
    Write-Output "Run artifacts: $runDirectory"
    $testWatch.Start()
    $testArguments = @(
        'test',
        $testProject,
        '-c',
        'Debug',
        '--no-build',
        '--results-directory',
        $resultsDirectory,
        '--logger',
        'trx;LogFileName=PlaywrightWebHeadlessSuite.trx'
    )
    if (-not [string]::IsNullOrWhiteSpace($Filter)) {
        $testArguments += @('--filter', $Filter)
    }
    & dotnet @testArguments
    $testExitCode = $LASTEXITCODE
    $testWatch.Stop()
}
finally {
    if ($hostWatch.IsRunning) {
        $hostWatch.Stop()
    }

    if ($testWatch.IsRunning) {
        $testWatch.Stop()
    }

    if ($null -ne $serverProcess -and -not $serverProcess.HasExited) {
        Stop-Process -Id $serverProcess.Id -Force
        $serverProcess.WaitForExit()
    }

    foreach ($name in $environmentNames) {
        [Environment]::SetEnvironmentVariable($name, $originalEnvironment[$name], 'Process')
    }

    if (Test-Path -LiteralPath $databaseDirectory) {
        Remove-Item -LiteralPath $databaseDirectory -Recurse -Force
    }
}

Write-Output ("Build time: {0:n1}s" -f $buildWatch.Elapsed.TotalSeconds)
Write-Output ("Web host startup: {0:n1}s" -f $hostWatch.Elapsed.TotalSeconds)
Write-Output ("Test execution: {0:n1}s" -f $testWatch.Elapsed.TotalSeconds)
Write-Output "TRX: $trxPath"
Write-Output "Operation timings: $operationLogPath"

if (Test-Path -LiteralPath $trxPath) {
    [xml]$trx = Get-Content -LiteralPath $trxPath -Raw
    $counters = $trx.SelectSingleNode("//*[local-name()='ResultSummary']/*[local-name()='Counters']")
    if ($null -ne $counters) {
        Write-Output ("Results: {0} passed, {1} failed, {2} total" -f
            $counters.GetAttribute('passed'),
            $counters.GetAttribute('failed'),
            $counters.GetAttribute('total'))
    }
}
else {
    Write-Error "TRX report was not created: $trxPath"
    exit 1
}

exit $testExitCode
