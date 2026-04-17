#Requires -Version 5.1
<#
.SYNOPSIS
    Copies an APK to a configured Drive (or other) folder.
.PARAMETER ApkPath
    Path to the APK. If omitted, uses the newest file under artifacts/apk.
.PARAMETER GoogleDriveFolder
    Destination folder. Defaults to env MAUIMUDBLAZOR_GDRIVE_APK_FOLDER.
#>
param(
    [string]$ApkPath,
    [string]$GoogleDriveFolder
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path $PSScriptRoot -Parent
$ApkFileName = 'com.kosewskim.misjaogarnijzycie-Signed.apk'
$ExportRoot = Join-Path $RepoRoot 'artifacts\apk'

$driveFolder = $GoogleDriveFolder
if ([string]::IsNullOrWhiteSpace($driveFolder)) {
    $driveFolder = $env:MAUIMUDBLAZOR_GDRIVE_APK_FOLDER
}
if ([string]::IsNullOrWhiteSpace($driveFolder) -or -not (Test-Path -LiteralPath $driveFolder)) {
    Write-Host "Destination folder missing. Pass -GoogleDriveFolder or set MAUIMUDBLAZOR_GDRIVE_APK_FOLDER." -ForegroundColor Yellow
    exit 0
}

if (-not $ApkPath) {
    $latest = Get-ChildItem -Path $ExportRoot -Recurse -Filter $ApkFileName -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
    if (-not $latest) {
        Write-Error "No APK found. Pass -ApkPath or build with scripts\android-dev-script.ps1."
    }
    $ApkPath = $latest.FullName
}

if (-not (Test-Path -LiteralPath $ApkPath)) {
    Write-Error "File not found: $ApkPath"
}

$dest = Join-Path $driveFolder ([System.IO.Path]::GetFileName($ApkPath))
Copy-Item -LiteralPath $ApkPath -Destination $dest -Force
Write-Host "Copied: $dest" -ForegroundColor Green
