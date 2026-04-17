@echo off
REM Fast build script for Windows-only development
REM Builds only main MAUI app project, not entire solution

cd /d "%~dp0.."

echo === Building MAUI Application for Windows Only ===
echo Configuration: Debug
echo Target: MauiMudBlazor.App.csproj (Windows only)
echo.

dotnet build MauiMudBlazor/MauiMudBlazor.App.csproj --configuration Debug --verbosity minimal -f net10.0-windows10.0.19041.0

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ✅ Build completed successfully!
    echo Output location: MauiMudBlazor\bin\Debug\net10.0-windows10.0.19041.0\
) else (
    echo.
    echo ❌ Build failed!
    exit /b %ERRORLEVEL%
)

pause
