@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

set "EXE=%~dp0src\bin\Release\net8.0-windows\FuelCardTerminal.exe"
if not exist "%EXE%" (
    echo [ERROR] %EXE% not found. Run build.cmd first.
    exit /b 1
)

start "" "%EXE%" %*
endlocal
