# 启动后端服务
$port = 3001

# 检查端口是否被占用
$connection = netstat -ano | findstr ":$port"
if ($connection) {
    Write-Host "端口 $port 被占用，正在清理..." -ForegroundColor Yellow
    $parts = $connection -split '\s+'
    $pid = $parts[$parts.Length - 1]
    taskkill /F /PID $pid 2>$null
    Start-Sleep -Seconds 2
}

Write-Host "🚀 启动后端服务..." -ForegroundColor Cyan
Write-Host "访问: http://localhost:$port/health" -ForegroundColor Blue
Write-Host ""

cd backend
npm run dev
