@echo off
chcp 65001 >nul
echo 🚀 启动 Shopify AI 助手...
echo ====================================
echo.

:: Start backend in new window
start "Backend Server" cmd /k "cd /d %~dp0backend && npm run dev"

:: Wait for backend to start
timeout /t 5 /nobreak >nul

:: Start frontend in new window
start "Frontend Server" cmd /k "cd /d %~dp0frontend && npm run dev"

echo ✅ 服务启动中...
echo.
echo 📱 访问地址:
echo    Frontend: http://localhost:5173
echo    Backend:  http://localhost:3001
echo.
echo 💡 提示: 关闭窗口即可停止服务
pause
