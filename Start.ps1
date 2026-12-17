function Find-Psql {
    $psqlCommand = Get-Command psql -ErrorAction SilentlyContinue
    if ($psqlCommand) {
        return $psqlCommand.Source
    }

    $found = Get-ChildItem -Path 'C:\Program Files\PostgreSQL\*\bin\psql.exe' -ErrorAction SilentlyContinue |
        Sort-Object FullName -Descending |
        Select-Object -First 1

    if ($found) {
        return $found.FullName
    }

    throw 'Не найден psql.exe. Убедитесь, что PostgreSQL установлен.'
}

$projectDir = Join-Path $PSScriptRoot 'CinemaSystem'
$sqlFile = Join-Path $projectDir 'database.sql'
$appSettingsFile = Join-Path $projectDir 'appsettings.json'
$appUrl = 'http://127.0.0.1:5000'

$psql = Find-Psql

$appSettings = Get-Content -Path $appSettingsFile -Raw -Encoding UTF8 | ConvertFrom-Json
$currentConn = $appSettings.ConnectionStrings.PostgreSqlConnection
$password = 'postgres'
if ($currentConn -match 'Password=([^;]+)') {
    $password = $Matches[1]
}

$env:PGPASSWORD = $password
$ErrorActionPreference = 'Continue'
$dbExists = & $psql -h localhost -p 5432 -U postgres -tAc "SELECT 1 FROM pg_database WHERE datname = 'cinema_db'" 2>$null
$exitCode = $LASTEXITCODE
$ErrorActionPreference = 'Stop'

if ($exitCode -ne 0) {
    $securePass = Read-Host 'Введите пароль пользователя postgres для PostgreSQL' -AsSecureString
    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePass)
    $password = [Runtime.InteropServices.Marshal]::PtrToStringAuto($bstr)
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)

    $env:PGPASSWORD = $password
    $ErrorActionPreference = 'Continue'
    $dbExists = & $psql -h localhost -p 5432 -U postgres -tAc "SELECT 1 FROM pg_database WHERE datname = 'cinema_db'" 2>$null
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'

    if ($exitCode -ne 0) {
        throw 'Не удалось подключиться к PostgreSQL с указанным паролем.'
    }

    $appSettings.ConnectionStrings.PostgreSqlConnection = "Host=localhost;Port=5432;Database=cinema_db;Username=postgres;Password=$password"
    $appSettings | ConvertTo-Json -Depth 5 | Set-Content -Path $appSettingsFile -Encoding UTF8
}

if ($dbExists -ne '1') {
    Write-Host 'Создание базы данных cinema_db...' -ForegroundColor White
    & $psql -h localhost -p 5432 -U postgres -c 'CREATE DATABASE cinema_db;' | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Ошибка создания базы данных cinema_db.' }
}

Write-Host 'Подготовка таблиц базы данных...' -ForegroundColor White
$ErrorActionPreference = 'Continue'
& $psql -h localhost -p 5432 -U postgres -d cinema_db -v ON_ERROR_STOP=1 -f $sqlFile 2>&1 | Out-Null
$ErrorActionPreference = 'Stop'
if ($LASTEXITCODE -ne 0) { throw 'Ошибка выполнения database.sql.' }

Write-Host 'Запуск сервера...' -ForegroundColor White
$process = Start-Process -FilePath 'dotnet' -ArgumentList "run --project `"$projectDir\CinemaSystem.csproj`" --urls $appUrl" -WorkingDirectory $projectDir -NoNewWindow -PassThru

try {
    $ready = $false
    for ($i = 0; $i -lt 60; $i++) {
        if ($process.HasExited) { throw 'Сервер завершился с ошибкой.' }
        try {
            $response = Invoke-WebRequest -Uri $appUrl -UseBasicParsing -TimeoutSec 2
            if ($response.StatusCode -eq 200) {
                $ready = $true
                break
            }
        } catch {
            Start-Sleep -Milliseconds 500
        }
    }

    if (-not $ready) { throw 'Превышено время ожидания запуска сервера.' }

    Start-Process $appUrl
    Write-Host ''
    Write-Host "Система запущена: $appUrl" -ForegroundColor White
    Write-Host 'Нажмите Enter, чтобы остановить сервер.' -ForegroundColor Gray
    Read-Host | Out-Null
} finally {
    if ($process -and -not $process.HasExited) {
        Stop-Process -Id $process.Id -Force
    }
}
