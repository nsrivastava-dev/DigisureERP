@echo off
title DigisureERP - Development Server
echo ============================================
echo   DigisureERP - Starting Development
echo ============================================
echo.
echo   API:  https://localhost:7014
echo   UI:   https://localhost:7061
echo.
echo   Press Ctrl+C to stop both servers.
echo ============================================
echo.

start "API" /D "%~dp0DigisureERP.API" dotnet run --launch-profile "DigisureERP.API"
start "UI"  /D "%~dp0DigisureERP.UI"  dotnet run --launch-profile "DigisureERP.UI"
