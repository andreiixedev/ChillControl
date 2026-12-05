@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0ChillControlDriver.ps1" -Action Uninstall
set "RC=%ERRORLEVEL%"
echo.
if not "%RC%"=="0" echo Driver removal finished with code %RC%.
if "%~1"=="" pause
exit /b %RC%
