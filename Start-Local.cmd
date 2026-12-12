@echo off
setlocal
cd /d "%~dp0EpinelPS\bin\Release\net10.0\win-x64" || goto missing
if not exist EpinelPS.exe goto missing
if not exist gamecommon.json (
  echo Missing gamecommon.json in %CD%
  pause
  exit /b 1
)
EpinelPS.exe --headless --local-control
exit /b %errorlevel%
:missing
echo Build EpinelPS with .NET 10 in Release mode first.
pause
exit /b 1
