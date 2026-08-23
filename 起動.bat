@echo off
cd /d "%~dp0"

set "EXE=%~dp0bin\Debug\net10.0-windows\PadPilot.exe"
if exist "%EXE%" goto :run

for /d %%D in ("%~dp0bin\Debug\net*-windows") do (
  if exist "%%D\PadPilot.exe" (
    set "EXE=%%D\PadPilot.exe"
    goto :run
  )
)
for /d %%D in ("%~dp0bin\Release\net*-windows") do (
  if exist "%%D\PadPilot.exe" (
    set "EXE=%%D\PadPilot.exe"
    goto :run
  )
)

echo PadPilot.exe が見つかりません。先にビルドしてください。
echo PadPilot.exe was not found. Please build the project first.
pause
exit /b 1

:run
start "" "%EXE%"
exit /b 0
