@echo off
cd /d "%~dp0"
echo Running Task 2.1 with local SOAP service...
dotnet run --project Task2.1\Task2.1-Template.csproj -- --local
if errorlevel 1 goto failed
echo Running Task 2.2 with local SOAP service...
dotnet run --project Task2.2\Task2.2-Template.csproj -- --local
if errorlevel 1 goto failed
echo Starting Task 3...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0RUN_TASK3.ps1"
if errorlevel 1 goto failed
pause
exit /b 0
:failed
echo A step failed. Read the error above. Install the .NET 8 SDK if dotnet is missing.
pause
exit /b 1
