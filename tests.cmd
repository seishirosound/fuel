@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] dotnet.exe not found in PATH. Install .NET 8 SDK.
    exit /b 1
)

dotnet run --project "tests\FuelCardTerminal.Tests\FuelCardTerminal.Tests.csproj" -c Release --nologo
set "CODE=%ERRORLEVEL%"
endlocal & exit /b %CODE%
