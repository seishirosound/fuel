@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] dotnet.exe not found in PATH. Install .NET 8 SDK.
    exit /b 1
)

dotnet build "FuelCardTerminal.sln" -c Release --nologo
if errorlevel 1 (
    echo [ERROR] Build failed.
    exit /b 1
)

echo.
echo Build OK: src\bin\Release\net8.0-windows\FuelCardTerminal.exe
endlocal
