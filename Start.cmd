@echo off
setlocal
set "EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.0.64f1\Editor\Unity.exe"
if not exist "%EDITOR%" (
 echo Open Unity Hub and add this folder:
 echo "%~dp0."
 pause
 exit /b 1
)
start "" "%EDITOR%" -projectPath "%~dp0."
