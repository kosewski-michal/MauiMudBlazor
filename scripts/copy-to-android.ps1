#Requires -Version 5.1
<#
.SYNOPSIS
    Copies an APK to a connected phone Download folder via Windows Shell (MTP).
.PARAMETER ApkPath
    Path to the APK. If omitted, uses the newest APK under artifacts/apk.
.PARAMETER DeviceNamePattern
    Wildcard matched against This PC device names (default: *).
#>
param(
    [string]$ApkPath,
    [string]$DeviceNamePattern = '*'
)

$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path $PSScriptRoot -Parent
$ApkFileName = 'com.kosewskim.misjaogarnijzycie-Signed.apk'
$ExportRoot = Join-Path $RepoRoot 'artifacts\apk'

if ([string]::IsNullOrWhiteSpace($ApkPath)) {
    $latest = Get-ChildItem -Path $ExportRoot -Recurse -Filter $ApkFileName -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
    if (-not $latest) {
        Write-Error "No APK found under artifacts\apk. Pass -ApkPath or build first."
    }
    $ApkPath = $latest.FullName
}

if (-not (Test-Path -LiteralPath $ApkPath)) {
    Write-Error "File not found: $ApkPath"
}

$apkDirectory = [System.IO.Path]::GetDirectoryName($ApkPath)
$apkName = [System.IO.Path]::GetFileName($ApkPath)

$shell = New-Object -ComObject Shell.Application
$source = $shell.Namespace($apkDirectory).ParseName($apkName)
if ($null -eq $source) {
    Write-Error "Shell could not open APK: $ApkPath"
}

$thisPC = $shell.Namespace(0x11)
Write-Host "Items in This PC:"
foreach ($item in $thisPC.Items()) {
    Write-Host "  $($item.Name) - $($item.Path)"

    if ($item.Name -notlike $DeviceNamePattern) { continue }
    # Skip non-device volumes when pattern is default wildcard
    if ($DeviceNamePattern -eq '*' -and $item.Path -match '^[A-Z]:\\') { continue }

    Write-Host "Trying device: $($item.Name)"
    $deviceNamespace = $shell.Namespace($item.Path)
    if ($null -eq $deviceNamespace) { continue }

    foreach ($subItem in $deviceNamespace.Items()) {
        if ($subItem.Name -notlike '*storage*' -and $subItem.Name -notlike '*pamie*' -and $subItem.Name -notlike '*Internal*') {
            continue
        }

        $downloadPath = "$($subItem.Path)\Download"
        Write-Host "  Trying Download: $downloadPath"
        $downloadNamespace = $shell.Namespace($downloadPath)
        if ($null -ne $downloadNamespace) {
            Write-Host "Copying APK to device..."
            $downloadNamespace.CopyHere($source, 0)
            Write-Host "Copy completed."
            exit 0
        }
    }
}

Write-Host "Download folder not found on a matching device."
exit 1
