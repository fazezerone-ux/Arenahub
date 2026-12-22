@echo off
chcp 65001 >nul
echo ============================================
echo  Drift Legends 2.5D (Lite) — сборка
echo ============================================
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
  echo [ОШИБКА] .NET 8 SDK не найден.
  echo Скачай: https://dotnet.microsoft.com/download
  pause
  exit /b 1
)

echo Собираю Release...
dotnet build -c Release
if errorlevel 1 (
  echo.
  echo [ОШИБКА] Сборка не удалась. Смотри лог выше.
  pause
  exit /b 1
)

echo.
echo Сборка успешна. Запускаю игру...
start "" "bin\Release\net8.0-windows\DriftLegends.exe"
