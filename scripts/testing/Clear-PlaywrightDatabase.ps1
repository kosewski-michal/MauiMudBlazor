[CmdletBinding()]
param(
    [string]$DatabasePath,

    [ValidateRange(1, 65535)]
    [int]$WebPort = 5262,

    [switch]$Force
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path

if ([string]::IsNullOrWhiteSpace($DatabasePath)) {
    if (-not [string]::IsNullOrWhiteSpace($env:AppDataDirectory)) {
        $dataDirectory = $env:AppDataDirectory
        if (-not [System.IO.Path]::IsPathRooted($dataDirectory)) {
            $dataDirectory = Join-Path $repositoryRoot $dataDirectory
        }
        $DatabasePath = Join-Path $dataDirectory 'app.db'
    }
    else {
        $DatabasePath = Join-Path $repositoryRoot 'MauiMudBlazor.Web\App_Data\app.db'
    }
}
else {
    if (-not [System.IO.Path]::IsPathRooted($DatabasePath)) {
        $DatabasePath = Join-Path $repositoryRoot $DatabasePath
    }
}

$DatabasePath = [System.IO.Path]::GetFullPath($DatabasePath)
if ([System.IO.Path]::GetFileName($DatabasePath) -ne 'app.db') {
    throw "Refusing to clear a file that is not named 'app.db': $DatabasePath"
}

$listeners = @(Get-NetTCPConnection -LocalPort $WebPort -State Listen -ErrorAction SilentlyContinue)
if ($listeners.Count -gt 0) {
    throw "The web host is listening on port $WebPort. Stop it before clearing the database."
}

$databaseFiles = @(
    $DatabasePath,
    "$DatabasePath-wal",
    "$DatabasePath-shm"
) | Where-Object { Test-Path -LiteralPath $_ }

if ($databaseFiles.Count -eq 0) {
    Write-Output "No database files found at '$DatabasePath'."
    return
}

foreach ($path in $databaseFiles) {
    $stream = [System.IO.File]::Open(
        $path,
        [System.IO.FileMode]::Open,
        [System.IO.FileAccess]::ReadWrite,
        [System.IO.FileShare]::None)
    $stream.Dispose()
}

if (-not $Force) {
    Write-Output "This removes the SQLite database and its WAL sidecars:"
    $databaseFiles | ForEach-Object { Write-Output "  $_" }
    $confirmation = Read-Host "Type CLEAR to continue"
    if ($confirmation -cne 'CLEAR') {
        Write-Output 'Cancelled; no files were changed.'
        return
    }
}

foreach ($path in $databaseFiles) {
    Remove-Item -LiteralPath $path -ErrorAction Stop
    Write-Output "Removed '$path'."
}

Write-Output 'The web host will recreate the database and built-in tags on its next start. app_settings.json was not changed.'
