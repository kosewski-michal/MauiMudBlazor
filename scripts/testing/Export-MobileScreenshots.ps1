[CmdletBinding()]
param(
    [string]$ExportDir = '',

    [switch]$NoBuild,

    [ValidateRange(5, 180)]
    [int]$StartupTimeoutSeconds = 60
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$webProject = Join-Path $repositoryRoot 'MauiMudBlazor.Web\MauiMudBlazor.Web.csproj'
$testProject = Join-Path $repositoryRoot 'MauiMudBlazor.PlaywrightTests\MauiMudBlazor.PlaywrightTests.csproj'
$webAssembly = Join-Path $repositoryRoot 'MauiMudBlazor.Web\bin\Debug\net10.0\MauiMudBlazor.Web.dll'
$defaultExport = Join-Path $repositoryRoot 'docs\screenshots'
$exportDirectory = if ([string]::IsNullOrWhiteSpace($ExportDir)) { $defaultExport } else { $ExportDir }
$runId = Get-Date -Format 'yyyyMMdd_HHmmss'
$tempRoot = (Get-Item -LiteralPath $env:TEMP).FullName
$databaseDirectory = Join-Path $tempRoot "mauimudblazor-playwright-mobile-shots\$runId"
$hostOutputPath = Join-Path $tempRoot "mauimudblazor-mobile-shots-$runId-out.log"
$hostErrorPath = Join-Path $tempRoot "mauimudblazor-mobile-shots-$runId-err.log"

New-Item -ItemType Directory -Force -Path $exportDirectory | Out-Null

$dataSeederProject = Join-Path $repositoryRoot 'DataSeeder\DataSeeder.csproj'

if (-not $NoBuild) {
    Write-Output 'Building the web host...'
    & dotnet build $webProject -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    Write-Output 'Building Playwright test project...'
    & dotnet build $testProject -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    Write-Output 'Building DataSeeder...'
    & dotnet build $dataSeederProject -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
elseif (-not (Test-Path -LiteralPath $webAssembly)) {
    throw "Web host assembly not found: $webAssembly"
}

$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, 0)
$listener.Start()
$port = ([System.Net.IPEndPoint]$listener.LocalEndpoint).Port
$listener.Stop()
$baseUrl = "http://localhost:$port/"
New-Item -ItemType Directory -Force -Path $databaseDirectory | Out-Null
$seedDatabasePath = Join-Path $databaseDirectory 'app.db'

$environmentNames = @(
    'ASPNETCORE_ENVIRONMENT',
    'ASPNETCORE_URLS',
    'AppDataDirectory',
    'PLAYWRIGHT_TARGET',
    'PLAYWRIGHT_HEADLESS',
    'PLAYWRIGHT_WEB_BASE_URL',
    'PLAYWRIGHT_SLOW_MO',
    'PLAYWRIGHT_SCREENSHOT_EXPORT_DIR',
    'PLAYWRIGHT_SUPPRESS_SNACKBARS'
)
$originalEnvironment = @{}
foreach ($name in $environmentNames) {
    $originalEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
}

$serverProcess = $null
$testExitCode = 1

try {
    Write-Output "Seeding sample data into $seedDatabasePath"
    $seedArgs = @('--project', $dataSeederProject, '-c', 'Debug')
    if ($NoBuild) { $seedArgs += '--no-build' }
    $seedArgs += @('--', '--Mode=sample', '--ClearExisting=true', "--DatabasePath=$seedDatabasePath")
    & dotnet run @seedArgs
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_URLS = $baseUrl
    $env:AppDataDirectory = $databaseDirectory
    $env:PLAYWRIGHT_SUPPRESS_SNACKBARS = '1'
    $env:PLAYWRIGHT_TARGET = 'web'
    $env:PLAYWRIGHT_HEADLESS = '1'
    $env:PLAYWRIGHT_WEB_BASE_URL = $baseUrl
    $env:PLAYWRIGHT_SLOW_MO = '0'
    $env:PLAYWRIGHT_SCREENSHOT_EXPORT_DIR = $exportDirectory

    Write-Output "Starting isolated web host at $baseUrl (Polish default UI, sample-seeded DB)"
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
            $hostLog = if (Test-Path -LiteralPath $hostOutputPath) { Get-Content -LiteralPath $hostOutputPath -Raw } else { '' }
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

    if (-not $hostReady) {
        throw "Web host did not become ready at $baseUrl. Last error: $lastStartupError"
    }

    Write-Output "Export directory: $exportDirectory"
    Write-Output 'Running mobile screenshot suite...'
    & dotnet test $testProject -c Debug --no-build `
        --filter 'FullyQualifiedName~MainPagesMobileScreenshotTests'
    $testExitCode = $LASTEXITCODE
}
finally {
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

Write-Output "Mobile screenshots exported to: $exportDirectory"
exit $testExitCode
