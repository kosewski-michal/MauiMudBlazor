# Building and installing the Android app

This guide covers requirements, APK publishing, and device installation.
Other developer workflows are described in [DEVELOPMENT.md](DEVELOPMENT.md).

## Requirements

- Windows and the .NET 10 SDK.
- Android workload installed for .NET MAUI, plus the required Android SDK and JDK.
- For USB install: `adb` from the Android SDK and USB debugging enabled on the phone.

If the workload or platform dependencies are missing, run from the repository root:

```powershell
dotnet workload restore MauiMudBlazor\MauiMudBlazor.App.csproj
```

## Building the APK

### Option 1: Build and copy to `artifacts/apk`

From the repository root:

```powershell
.\scripts\android-dev-script.ps1
```

The script builds a `Release` APK and saves a copy under `artifacts\apk\<timestamp>\`
(gitignored). To also copy to a Drive (or other) folder:

```powershell
.\scripts\android-dev-script.ps1 -CopyToGoogleDrive -GoogleDriveFolder 'D:\path\to\folder'
# or set once:
# $env:MAUIMUDBLAZOR_GDRIVE_APK_FOLDER = 'D:\path\to\folder'
```

### Option 2: Standard build without export copy

```powershell
.\scripts\build-android.ps1
```

The script publishes the `Release` configuration. Optionally choose another
configuration, e.g. `.\scripts\build-android.ps1 -Configuration Debug`.

The APK is typically under:

```text
MauiMudBlazor\bin\Release\net10.0-android\publish\com.kosewskim.misjaogarnijzycie-Signed.apk
```

The script prints the output directory when publishing finishes.

## USB installation

1. On the phone, enable **Developer options** and **USB debugging**.
2. Connect the phone, accept the debugging authorization prompt, and verify the connection:

   ```powershell
   adb devices
   ```

3. Install the APK from the repository root (adjust path if your publish folder differs):

   ```powershell
   adb install -r .\MauiMudBlazor\bin\Release\net10.0-android\publish\com.kosewskim.misjaogarnijzycie-Signed.apk
   ```

If `adb` is not on `PATH`, run it from the Android SDK `platform-tools`
directory. You can also copy the APK to the phone and open it from a file manager.

## App information

- Minimum Android version: API 24 (Android 7.0).
- Package identifier: `com.kosewskim.misjaogarnijzycie`.
