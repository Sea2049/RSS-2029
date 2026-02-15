# Shopify AI 运营助手 - 快速测试脚本 (Windows PowerShell)
# 使用方法: .\quick-test.ps1

Write-Host "🚀 Shopify AI 助手 - API 快速测试" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

$BASE_URL = "http://localhost:3001"

Write-Host "1️⃣  测试健康检查..." -ForegroundColor Yellow

try {
    $response = Invoke-RestMethod -Uri "$BASE_URL/health" -Method GET -TimeoutSec 5
    Write-Host "✅ 后端服务运行正常" -ForegroundColor Green
    Write-Host "   状态: $($response.status)" -ForegroundColor Gray
} catch {
    Write-Host "❌ 后端服务未启动" -ForegroundColor Red
    Write-Host "请先运行: cd backend; npm run dev" -ForegroundColor Yellow
    exit 1
}
Write-Host ""

Write-Host "2️⃣  测试 AI 选品推荐..." -ForegroundColor Yellow
$body = @{
    budget = 5000
    category = "家居"
    count = 3
} | ConvertTo-Json

try {
    $result = Invoke-RestMethod -Uri "$BASE_URL/api/ai/recommendations" -Method POST -Body $body -ContentType "application/json"
    Write-Host "✅ 选品推荐 API 正常" -ForegroundColor Green
    Write-Host "   推荐商品数: $($result.data.recommendations.Count)" -ForegroundColor Gray
    if ($result.data.recommendations.Count -gt 0) {
        Write-Host "   第一个推荐: $($result.data.recommendations[0].name)" -ForegroundColor Gray
    }
} catch {
    Write-Host "❌ 选品推荐 API 失败" -ForegroundColor Red
    Write-Host "错误: $_" -ForegroundColor Gray
}
Write-Host ""

Write-Host "3️⃣  测试智能定价..." -ForegroundColor Yellow
$body = @{
    cost = 35
    category = "家居"
} | ConvertTo-Json

try {
    $result = Invoke-RestMethod -Uri "$BASE_URL/api/ai/pricing" -Method POST -Body $body -ContentType "application/json"
    Write-Host "✅ 定价 API 正常" -ForegroundColor Green
    Write-Host "   建议售价: ¥$($result.data.suggestedPrice)" -ForegroundColor Gray
    Write-Host "   预期利润: $($result.data.profitMargin)%" -ForegroundColor Gray
} catch {
    Write-Host "❌ 定价 API 失败" -ForegroundColor Red
}
Write-Host ""

Write-Host "4️⃣  测试标题生成..." -ForegroundColor Yellow
$body = @{
    productName = "智能台灯"
    category = "家居"
    targetAudience = "学生"
    count = 3
} | ConvertTo-Json

try {
    $result = Invoke-RestMethod -Uri "$BASE_URL/api/ai/generate-title" -Method POST -Body $body -ContentType "application/json"
    Write-Host "✅ 标题生成 API 正常" -ForegroundColor Green
    Write-Host "   生成标题数: $($result.data.titles.Count)" -ForegroundColor Gray
    if ($result.data.titles.Count -gt 0) {
        Write-Host "   第一个标题: $($result.data.titles[0].title)" -ForegroundColor Gray
    }
} catch {
    Write-Host "❌ 标题生成 API 失败" -ForegroundColor Red
}
Write-Host ""

Write-Host "5️⃣  测试定价计算器..." -ForegroundColor Yellow
$body = @{
    sellingPrice = 99
    cost = 35
    marketAverage = 95
} | ConvertTo-Json

try {
    $result = Invoke-RestMethod -Uri "$BASE_URL/api/ai/calculate-pricing" -Method POST -Body $body -ContentType "application/json"
    Write-Host "✅ 定价计算器 API 正常" -ForegroundColor Green
    Write-Host "   毛利润: ¥$($result.data.profit)" -ForegroundColor Gray
    Write-Host "   毛利率: $($result.data.profitMargin)%" -ForegroundColor Gray
    Write-Host "   竞争力: $($result.data.competitiveness)" -ForegroundColor Gray
} catch {
    Write-Host "❌ 定价计算器 API 失败" -ForegroundColor Red
}
Write-Host ""

Write-Host "====================================" -ForegroundColor Cyan
Write-Host "🎉 API 测试完成!" -ForegroundColor Green
Write-Host ""
Write-Host "📱 现在可以访问:" -ForegroundColor White
Write-Host "   Frontend: http://localhost:5173" -ForegroundColor Blue
Write-Host "   Backend:  http://localhost:3001" -ForegroundColor Blue
Write-Host ""
Write-Host "💡 提示: 如果 OpenAI API 未配置，部分 AI 功能会返回 Fallback 数据" -ForegroundColor Yellow
