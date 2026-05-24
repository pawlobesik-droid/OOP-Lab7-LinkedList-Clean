@echo off
chcp 65001 > nul
cd /d "%~dp0"
dotnet run --project "Lab7.Demo\Lab7.Demo.csproj"
