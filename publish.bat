@echo off
chcp 65001 >nul
title KITOREDUX Builder
echo =====================================
echo        KITOREDUX - сборка EXE
echo =====================================
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Не найден .NET 8 SDK.
  echo Установите .NET 8 SDK на компьютере, где собираете программу:
  echo https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
dotnet publish KITOREDUX.csproj -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true -o "publish"
if errorlevel 1 (
  echo Ошибка сборки.
  pause
  exit /b 1
)
echo.
echo Готово: publish\KITOREDUX.exe
pause
