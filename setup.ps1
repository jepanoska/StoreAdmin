# ============================================================
#  StoreAdmin — автоустановка зависимостей и запуск (Windows)
# ------------------------------------------------------------
#  Как запустить:
#    1) Открой PowerShell от имени администратора
#    2) Перейди в папку проекта:  cd <путь>\StoreAdmin
#    3) Выполни:  powershell -ExecutionPolicy Bypass -File setup.ps1
#
#  Скрипт сам: установит .NET 8 SDK и PostgreSQL 16 (если их нет),
#  соберёт проект и запустит API. Дальше открой в браузере
#  http://localhost:5080/swagger
# ============================================================

$ErrorActionPreference = 'Stop'

Write-Host ""
Write-Host "=== StoreAdmin: установка и запуск ===" -ForegroundColor Cyan

# Проверка прав администратора (нужны для установки ПО)
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ВНИМАНИЕ: запущено БЕЗ прав администратора." -ForegroundColor Yellow
    Write-Host "Установка .NET SDK и PostgreSQL может не сработать. Лучше перезапустить PowerShell от имени администратора." -ForegroundColor Yellow
}

# ------------------------------------------------------------
# 1. .NET 8 SDK
# ------------------------------------------------------------
Write-Host ""
Write-Host "[1/4] Проверяю .NET SDK..." -ForegroundColor Cyan

$hasSdk = $false
$dotnetCmd = Get-Command dotnet -ErrorAction SilentlyContinue
if ($dotnetCmd) {
    $sdks = & dotnet --list-sdks 2>$null
    if ($sdks -match '(^|\s)8\.') { $hasSdk = $true }
}

if ($hasSdk) {
    Write-Host "    .NET SDK 8 уже установлен." -ForegroundColor Green
} else {
    Write-Host "    .NET SDK 8 не найден, устанавливаю (скачается ~200 МБ)..." -ForegroundColor Yellow
    winget install Microsoft.DotNet.SDK.8 --source winget --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0) {
        Write-Host "    winget не смог. Пробую скачать установщик напрямую..." -ForegroundColor Yellow
        $meta = Invoke-RestMethod -Uri "https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/8.0/releases.json" -TimeoutSec 60
        $ver = $meta.'latest-sdk'
        $exe = "$env:TEMP\dotnet-sdk-$ver-win-x64.exe"
        Invoke-WebRequest -Uri "https://dotnetcli.blob.core.windows.net/dotnet/Sdk/$ver/dotnet-sdk-$ver-win-x64.exe" -OutFile $exe -UseBasicParsing
        Start-Process -FilePath $exe -ArgumentList '/install','/quiet','/norestart' -Wait
        Remove-Item $exe -Force -ErrorAction SilentlyContinue
    }
    # обновить PATH в текущей сессии
    $env:Path = [Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [Environment]::GetEnvironmentVariable("Path","User")
    Write-Host "    Установлено: .NET $(& dotnet --version)" -ForegroundColor Green
}

# ------------------------------------------------------------
# 2. PostgreSQL 16
# ------------------------------------------------------------
Write-Host ""
Write-Host "[2/4] Проверяю PostgreSQL..." -ForegroundColor Cyan

$pgSvc = Get-Service -Name "*postgres*" -ErrorAction SilentlyContinue

if (-not $pgSvc) {
    Write-Host "    PostgreSQL не найден, устанавливаю (пароль суперпользователя будет: postgres)..." -ForegroundColor Yellow
    winget install PostgreSQL.PostgreSQL.16 --source winget --accept-package-agreements --accept-source-agreements --override "--mode unattended --unattendedmodeui none --superpassword postgres --serverport 5432"
    if ($LASTEXITCODE -ne 0) {
        Write-Host "    Не удалось поставить PostgreSQL автоматически." -ForegroundColor Red
        Write-Host "    Поставь вручную: https://www.enterprisedb.com/downloads/postgres-postgresql-downloads" -ForegroundColor Yellow
        Write-Host "    ВАЖНО: пароль суперпользователя задай 'postgres', порт 5432." -ForegroundColor Yellow
    }
    Start-Sleep -Seconds 5
    $pgSvc = Get-Service -Name "*postgres*" -ErrorAction SilentlyContinue
}

if ($pgSvc) {
    if ($pgSvc.Status -ne 'Running') {
        try { Start-Service -Name $pgSvc.Name -ErrorAction SilentlyContinue } catch {}
    }
    Write-Host "    PostgreSQL работает (служба: $($pgSvc.Name))." -ForegroundColor Green
} else {
    Write-Host "    ПРЕДУПРЕЖДЕНИЕ: PostgreSQL не обнаружен. API не сможет стартовать." -ForegroundColor Red
}

# ------------------------------------------------------------
# 3. Сборка
# ------------------------------------------------------------
Write-Host ""
Write-Host "[3/4] Собираю проект (первый раз качает NuGet-пакеты)..." -ForegroundColor Cyan
& dotnet build StoreAdmin.sln -nologo
if ($LASTEXITCODE -ne 0) {
    Write-Host "Ошибка сборки. Проверь вывод выше." -ForegroundColor Red
    exit 1
}
Write-Host "    Сборка успешна." -ForegroundColor Green

# ------------------------------------------------------------
# 4. Запуск
# ------------------------------------------------------------
Write-Host ""
Write-Host "[4/4] Запускаю API..." -ForegroundColor Cyan
Write-Host ""
Write-Host "    Витрина:  http://localhost:5080/" -ForegroundColor Green
Write-Host "    Админка:  http://localhost:5080/swagger (кнопка 'Вход в админку' на витрине)" -ForegroundColor Green
Write-Host "    Логин: admin / admin123   (менеджер: manager / manager123)" -ForegroundColor Green
Write-Host "    Остановить сервер: нажми Ctrl+C" -ForegroundColor DarkGray
Write-Host ""

$env:ASPNETCORE_ENVIRONMENT = 'Development'
& dotnet run --project src\StoreAdmin.WebApi
