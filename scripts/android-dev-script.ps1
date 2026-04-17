#Requires -Version 5.1
<#
.SYNOPSIS
    Builds a Release Android APK and copies it to artifacts/apk/<timestamp>.
.PARAMETER CopyToGoogleDrive
    When set, also copies the APK to the folder from -GoogleDriveFolder or
    env MAUIMUDBLAZOR_GDRIVE_APK_FOLDER (if that path exists).
.PARAMETER GoogleDriveFolder
    Optional absolute path to a Drive (or other) folder for the APK copy.
#>
param(
    [switch]$CopyToGoogleDrive,
    [string]$GoogleDriveFolder
)

$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path $PSScriptRoot -Parent
$ExportRoot = Join-Path $RepoRoot 'artifacts\apk'
$Stamp = Get-Date -Format 'yyyy-MM-dd_HHmmss'
$Dest = Join-Path $ExportRoot $Stamp
$Csproj = Join-Path $RepoRoot 'MauiMudBlazor\MauiMudBlazor.App.csproj'
$AndroidSdkDirectory = if ($env:ANDROID_SDK_ROOT) { $env:ANDROID_SDK_ROOT } elseif ($env:ANDROID_HOME) { $env:ANDROID_HOME } elseif (Test-Path 'C:\Android\android-sdk') { 'C:\Android\android-sdk' } else { $null }

$ApkFileName = 'com.kosewskim.misjaogarnijzycie-Signed.apk'
$ApkPublished = Join-Path $RepoRoot "MauiMudBlazor\bin\Release\net10.0-android\android-arm64\publish\$ApkFileName"
$ApkPublishedFallback = Join-Path $RepoRoot "MauiMudBlazor\bin\Release\net10.0-android\android-arm64\$ApkFileName"
$ApkPublishedFallback2 = Join-Path $RepoRoot "MauiMudBlazor\bin\Release\net10.0-android\publish\$ApkFileName"

function Resolve-GoogleDriveFolder {
    param([string]$ExplicitFolder)
    if (-not [string]::IsNullOrWhiteSpace($ExplicitFolder) -and (Test-Path -LiteralPath $ExplicitFolder)) {
        return $ExplicitFolder
    }
    $fromEnv = $env:MAUIMUDBLAZOR_GDRIVE_APK_FOLDER
    if (-not [string]::IsNullOrWhiteSpace($fromEnv) -and (Test-Path -LiteralPath $fromEnv)) {
        return $fromEnv
    }
    return $null
}

New-Item -ItemType Directory -Path $Dest -Force | Out-Null
Write-Host "Export directory: $Dest"

Push-Location $RepoRoot
try {
    $ObjPath = Join-Path $RepoRoot 'MauiMudBlazor\obj'
    if (Test-Path $ObjPath) {
        Write-Host "Cleaning obj folder..."
        Remove-Item -Path $ObjPath -Recurse -Force -ErrorAction SilentlyContinue
    }

    if ($AndroidSdkDirectory -and (Test-Path -LiteralPath $AndroidSdkDirectory)) {
        $env:ANDROID_HOME = $AndroidSdkDirectory
        $env:ANDROID_SDK_ROOT = $AndroidSdkDirectory
        Write-Host "Android SDK: $AndroidSdkDirectory"
    }

    Write-Host "Restoring..."
    dotnet restore $Csproj
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    Write-Host "Building APK..."
    $publishArgs = @(
        'publish', $Csproj,
        '-f', 'net10.0-android',
        '-c', 'Release',
        '-r', 'android-arm64',
        '-p:RunAOTCompilation=false'
    )
    if ($AndroidSdkDirectory -and (Test-Path -LiteralPath $AndroidSdkDirectory)) {
        $publishArgs += "-p:AndroidSdkDirectory=$AndroidSdkDirectory"
    }
    & dotnet @publishArgs
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
    Pop-Location
}

$ApkSource = $null
if (Test-Path $ApkPublished) {
    $ApkSource = $ApkPublished
} elseif (Test-Path $ApkPublishedFallback) {
    $ApkSource = $ApkPublishedFallback
} elseif (Test-Path $ApkPublishedFallback2) {
    $ApkSource = $ApkPublishedFallback2
}

if (-not $ApkSource) {
    Write-Error "APK not found. Looked in: $ApkPublished, $ApkPublishedFallback, $ApkPublishedFallback2"
}

Write-Host "Found APK: $ApkSource"

Copy-Item -LiteralPath $ApkSource -Destination $Dest -Force
$exported = Join-Path $Dest $ApkFileName
$item = Get-Item -LiteralPath $exported

Write-Host "Copied: $($item.FullName)"
Write-Host ("Size: {0:N0} bytes" -f $item.Length)

if ($CopyToGoogleDrive) {
    $driveFolder = Resolve-GoogleDriveFolder -ExplicitFolder $GoogleDriveFolder
    if (-not $driveFolder) {
        Write-Host "Drive folder not set. Pass -GoogleDriveFolder or set MAUIMUDBLAZOR_GDRIVE_APK_FOLDER. Skipping Drive copy." -ForegroundColor Yellow
    } else {
        $driveApk = Join-Path $driveFolder $ApkFileName
        Copy-Item -LiteralPath $exported -Destination $driveApk -Force
        Write-Host "Copied to Drive folder: $driveApk" -ForegroundColor Green
    }
}

Write-Host "Opening export folder..."
Invoke-Item $Dest
