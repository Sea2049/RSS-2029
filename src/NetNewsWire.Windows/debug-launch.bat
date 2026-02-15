@echo off
chcp 65001 >nul
echo ============================================
echo NetNewsWire Windows 调试启动器
echo ============================================
echo.

set EXE_PATH=E:\trae\TRAE\src\NetNewsWire.Windows\bin\Release\net8.0-windows10.0.19041.0\win-x64\NetNewsWire.Windows.exe
set LOG_DIR=%LOCALAPPDATA%\NetNewsWire.Debug

REM 创建日志目录
if not exist "%LOG_DIR%" mkdir "%LOG_DIR%"

echo [%date% %time%] 启动应用程序... > "%LOG_DIR%\debug.log"
echo 可执行文件: %EXE_PATH% >> "%LOG_DIR%\debug.log"
echo.

echo 正在启动应用程序...
echo 日志目录: %LOG_DIR%
echo.

REM 启用 Windows 错误报告
reg add "HKCU\Software\Microsoft\Windows\Windows Error Reporting" /v DontShowUI /t REG_DWORD /d 0 /f >nul 2>&1

REM 启动应用程序并等待
start /wait "" "%EXE_PATH%"

echo.
echo 应用程序已退出
echo 退出代码: %ERRORLEVEL%
echo 退出代码: %ERRORLEVEL% >> "%LOG_DIR%\debug.log"

echo.
echo ============================================
echo 检查崩溃转储...
echo ============================================

dir /b /o-d "%LOCALAPPDATA%\CrashDumps\NetNewsWire*.dmp" 2>nul | findstr /n "^" | findstr "^1:"

echo.
echo 按任意键退出...
pause >nul
