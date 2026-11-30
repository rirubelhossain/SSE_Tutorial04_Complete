@echo off
cd /d "%~dp0"
echo Connect to the university network or VPN first.
dotnet run --project Task2.1\Task2.1-Template.csproj
if errorlevel 1 goto end
dotnet run --project Task2.2\Task2.2-Template.csproj
:end
pause
