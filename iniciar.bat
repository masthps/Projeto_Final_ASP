@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion
cd /d "%~dp0"

title Sistema para Locacao de Midias - ASP.NET Core

echo ==================================================
echo   Sistema para Locacao de Midias
echo ==================================================
echo.

REM 1. Verificar .NET 8 SDK
set "DOTNET_CMD="

where dotnet >nul 2>nul
if not errorlevel 1 (
    dotnet --list-sdks 2>nul | findstr /B /C:"8.0." >nul
    if not errorlevel 1 set "DOTNET_CMD=dotnet"
)

if not defined DOTNET_CMD (
    if exist "%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" (
        "%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" --list-sdks 2>nul | findstr /B /C:"8.0." >nul
        if not errorlevel 1 set "DOTNET_CMD=%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe"
    )
)

if not defined DOTNET_CMD (
    echo [ERRO] .NET 8 SDK nao encontrado.
    echo Instale o .NET 8 SDK para Windows x64 em:
    echo https://dotnet.microsoft.com/pt-br/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

echo [OK] .NET 8 SDK encontrado.

REM 2. Verificar ou iniciar MariaDB / MySQL na porta 3306
call :check_port 3306
if not errorlevel 1 (
    echo [OK] MariaDB/MySQL ja esta rodando na porta 3306.
    goto :db_ready
)

echo [..] Iniciando MariaDB/MySQL...

if exist "C:\xampp\mysql\bin\mysqld.exe" (
    if exist "C:\xampp\mysql\bin\my.ini" (
        start "MariaDB XAMPP" /min "C:\xampp\mysql\bin\mysqld.exe" --defaults-file="C:\xampp\mysql\bin\my.ini"
    ) else (
        start "MariaDB XAMPP" /min "C:\xampp\mysql\bin\mysqld.exe"
    )
    goto :wait_db
)

net start MariaDB >nul 2>nul
if not errorlevel 1 goto :wait_db
net start MySQL >nul 2>nul
if not errorlevel 1 goto :wait_db
net start MySQL80 >nul 2>nul

:wait_db
set /a TENTATIVAS=0
:wait_db_loop
call :check_port 3306
if not errorlevel 1 (
    echo [OK] MariaDB/MySQL iniciado na porta 3306.
    goto :db_ready
)
set /a TENTATIVAS+=1
if !TENTATIVAS! GEQ 20 (
    echo.
    echo [ERRO] Nao foi possivel iniciar o MariaDB/MySQL automaticamente.
    echo Abra o XAMPP Control Panel e clique em Start no MySQL, ou inicie o servico MariaDB no Windows.
    echo.
    pause
    exit /b 1
)
timeout /t 1 /nobreak >nul
goto :wait_db_loop

:db_ready
echo.
echo [..] Iniciando aplicacao ASP.NET Core em http://localhost:5000 ...
echo      Para encerrar, pressione Ctrl + C nesta janela.
echo.

REM Abre o navegador assim que a porta 5000 estiver respondendo
start "" /b powershell -NoProfile -WindowStyle Hidden -Command "for ($i=0; $i -lt 60; $i++) { try { $c = New-Object System.Net.Sockets.TcpClient('127.0.0.1', 5000); $c.Close(); Start-Process 'http://localhost:5000'; break } catch { Start-Sleep -Milliseconds 500 } }"

"%DOTNET_CMD%" run --project "%~dp0LocacaoMidias.csproj"
if errorlevel 1 (
    echo.
    echo [ERRO] A aplicacao foi encerrada com erro. Veja os detalhes acima.
    pause
    exit /b 1
)

exit /b 0

:check_port
powershell -NoProfile -Command "try { $c = New-Object System.Net.Sockets.TcpClient('127.0.0.1', %1); $c.Close(); exit 0 } catch { exit 1 }" >nul 2>nul
exit /b %errorlevel%
