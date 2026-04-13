@echo off
REM Starts the BMI backend and frontend in two separate terminal windows.

echo Starting BMI backend on http://localhost:5000 ...
start "BMI Backend" cmd /k "cd /d %~dp0BmiApi && dotnet run --urls http://localhost:5000"

echo Starting BMI frontend on http://localhost:8000 ...
start "BMI Frontend" cmd /k "cd /d %~dp0frontend && python -m http.server 8000"

echo.
echo Both servers are starting in separate windows.
echo Open http://localhost:8000 in your browser.
echo Close the two terminal windows to stop the servers.
