@echo off
setlocal
cd /d "%~dp0"
if not exist Release mkdir Release
dotnet publish src\Sam.csproj -c Release -o Release
if errorlevel 1 exit /b 1
"Release\Sam Altman.exe" --test
if errorlevel 1 exit /b 1
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $p='Release\Sam Altman.exe'; $h=[Security.Cryptography.SHA256]::Create().ComputeHash([IO.File]::ReadAllBytes($p)); [IO.File]::WriteAllText($p+'.sha256',[BitConverter]::ToString($h).Replace('-','').ToLower()+'  Sam Altman.exe')"
exit /b %errorlevel%
