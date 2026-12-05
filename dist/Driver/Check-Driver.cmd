@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0ChillControlDriver.ps1" -Action Check
set "RC=%ERRORLEVEL%"
echo.
if "%~1"=="" pause
exit /b %RC%
