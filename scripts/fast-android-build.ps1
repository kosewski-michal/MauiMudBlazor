#Requires -Version 5.1
<#
.SYNOPSIS
    Fast Release Android publish; copies the APK to artifacts/apk/<timestamp>.
#>
$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path $PSScriptRoot -Parent
$ExportRoot = Join-Path $RepoRoot 'artifacts\apk'
$Stamp = Get-Date -Format 'yyyy-MM-dd_HHmmss'
$Dest = Join-Path $ExportRoot $Stamp
$Csproj = Join-Path $RepoRoot 'MauiMudBlazor\MauiMudBlazor.App.csproj'
$ApkFileName = 'com.kosewskim.misjaogarnijzycie-Signed.apk'

New-Item -ItemType Directory -Path $Dest -Force | Out-Null

Push-Location $RepoRoot
try {
    Write-Host ">>> Fast Release publish... <<<" -ForegroundColor Cyan

    dotnet publish $Csproj `
        -f net10.0-android `
        -c Release `
        -r android-arm64 `
        --no-restore `
        -p:PublishTrimmed=false `
        -p:RunAOTCompilation=false `
        -p:AndroidZipAlign=false `
        -p:AndroidCreatePackagePerAbi=false
} finally {
    Pop-Location
}

Write-Host "Searching for APK..." -ForegroundColor Gray
$SearchPath = Join-Path $RepoRoot "MauiMudBlazor\bin\Release\net10.0-android"
$FoundApk = Get-ChildItem -Path $SearchPath -Filter $ApkFileName -Recurse -ErrorAction SilentlyContinue |
    Select-Object -First 1

if ($FoundApk) {
    Copy-Item -LiteralPath $FoundApk.FullName -Destination $Dest -Force
    $exported = Join-Path $Dest $ApkFileName
    Write-Host ">>> Success. Source: $($FoundApk.FullName)" -ForegroundColor Green
    Write-Host ">>> Copied to: $exported" -ForegroundColor Green
    Invoke-Item $Dest
} else {
    Write-Host "ERROR: Could not find $ApkFileName under $SearchPath" -ForegroundColor Red
    Write-Host "APK files under bin:"
    Get-ChildItem -Path $SearchPath -Recurse -Filter "*.apk" -ErrorAction SilentlyContinue | Select-Object FullName
    exit 1
}
