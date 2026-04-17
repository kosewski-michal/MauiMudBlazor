[CmdletBinding()]
param(
    [ValidateRange(0, 10000)]
    [int]$SlowMo = 150
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$appProject = Join-Path $repositoryRoot 'MauiMudBlazor\MauiMudBlazor.App.csproj'
$testProject = Join-Path $repositoryRoot 'MauiMudBlazor.PlaywrightTests\MauiMudBlazor.PlaywrightTests.csproj'
$runDirectory = Join-Path $repositoryRoot (
    Join-Path 'MauiMudBlazor.PlaywrightTests\artifacts\diagnostics' (Get-Date -Format 'yyyyMMdd_HHmmss'))
$resultsDirectory = Join-Path $runDirectory 'trx'

New-Item -ItemType Directory -Force -Path $resultsDirectory | Out-Null

Write-Output 'Building the Windows MAUI app...'
& dotnet build $appProject -f net10.0-windows10.0.19041.0 -c Debug
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Output 'Building the Playwright test project...'
& dotnet build $testProject -c Debug
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$environmentNames = @(
    'PLAYWRIGHT_TARGET',
    'PLAYWRIGHT_HEADLESS',
    'PLAYWRIGHT_FULLSCREEN',
    'PLAYWRIGHT_SLOW_MO'
)
$originalEnvironment = @{}
foreach ($name in $environmentNames) {
    $originalEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
}

$testExitCode = 1
try {
    $env:PLAYWRIGHT_TARGET = 'maui'
    $env:PLAYWRIGHT_HEADLESS = '0'
    $env:PLAYWRIGHT_FULLSCREEN = '1'
    $env:PLAYWRIGHT_SLOW_MO = $SlowMo.ToString()

    Write-Output 'Running the complete test suite in one test process and one MAUI window...'
    Write-Output "Diagnostics directory: $runDirectory"

    & dotnet test $testProject -c Debug --no-build `
        --results-directory $resultsDirectory `
        --logger 'trx;LogFileName=PlaywrightMauiFullSuite.trx'
    $testExitCode = $LASTEXITCODE
}
finally {
    foreach ($name in $environmentNames) {
        [Environment]::SetEnvironmentVariable($name, $originalEnvironment[$name], 'Process')
    }
}

Write-Output "TRX: $(Join-Path $resultsDirectory 'PlaywrightMauiFullSuite.trx')"
exit $testExitCode
