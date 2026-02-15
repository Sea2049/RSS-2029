# Shopify AI 助手 - 开发环境启动脚本
# 自动同时启动前后端服务

Write-Host "🚀 启动 Shopify AI 助手开发环境..." -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# 获取本机 IP 地址
$ip = (Get-NetIPAddress | Where-Object { $_.AddressFamily -eq 'IPv4' -and $_.IPAddress -notlike '127.*' -and $_.IPAddress -notlike '169.254.*' } | Select-Object -First 1).IPAddress
if (-not $ip) { $ip = "localhost" }

Write-Host "📱 访问地址:" -ForegroundColor Yellow
Write-Host "   本机访问: http://localhost:5173" -ForegroundColor Blue
Write-Host "   网络访问: http://${ip}:5173" -ForegroundColor Blue
Write-Host ""
Write-Host "💡 提示: 第一次启动可能需要 10-20 秒" -ForegroundColor Gray
Write-Host ""

# 启动后端 (在后台 Job 中)
$backendJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD\backend
    npm run dev 2>&1 | ForEach-Object { "[BACKEND] $_" }
}

# 等待后端启动
Write-Host "⏳ 正在启动后端服务 (端口 3001)..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# 启动前端 (在后台 Job 中)
$frontendJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD\frontend
    npm run dev 2>&1 | ForEach-Object { "[FRONTEND] $_" }
}

# 等待前端启动
Write-Host "⏳ 正在启动前端服务 (端口 5173)..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

Write-Host ""
Write-Host "✅ 服务已启动!" -ForegroundColor Green
Write-Host ""
Write-Host "📋 按 Ctrl+C 停止所有服务" -ForegroundColor Yellow
Write-Host ""

# 实时显示日志
try {
    while ($true) {
        Receive-Job -Job $backendJob | ForEach-Object { Write-Host $_ -ForegroundColor Gray }
        Receive-Job -Job $frontendJob | ForEach-Object { Write-Host $_ -ForegroundColor White }
        Start-Sleep -Milliseconds 500
    }
} finally {
    # 清理 Job
    Write-Host ""
    Write-Host "🛑 正在停止服务..." -ForegroundColor Yellow
    Stop-Job -Job $backendJob, $frontendJob -ErrorAction SilentlyContinue
    Remove-Job -Job $backendJob, $frontendJob -ErrorAction SilentlyContinue
    Write-Host "✅ 服务已停止" -ForegroundColor Green
}
