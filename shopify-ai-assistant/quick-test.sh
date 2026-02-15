#!/bin/bash

# Shopify AI 运营助手 - 快速测试脚本
# 使用方法: ./quick-test.sh

echo "🚀 Shopify AI 助手 - API 快速测试"
echo "===================================="
echo ""

BASE_URL="http://localhost:3001"

# 颜色定义
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo "1️⃣  测试健康检查..."
response=$(curl -s -w "%{http_code}" ${BASE_URL}/health)
http_code=${response: -3}
if [ "$http_code" = "200" ]; then
    echo -e "${GREEN}✅ 后端服务运行正常${NC}"
else
    echo -e "${RED}❌ 后端服务未启动${NC}"
    echo "请先运行: cd backend && npm run dev"
    exit 1
fi
echo ""

echo "2️⃣  测试 AI 选品推荐..."
result=$(curl -s -X POST ${BASE_URL}/api/ai/recommendations \
  -H "Content-Type: application/json" \
  -d '{"budget": 5000, "category": "家居", "count": 3}')

if echo "$result" | grep -q '"success":true'; then
    echo -e "${GREEN}✅ 选品推荐 API 正常${NC}"
    echo "推荐商品数量: $(echo "$result" | grep -o '"name"' | wc -l)"
else
    echo -e "${RED}❌ 选品推荐 API 失败${NC}"
    echo "响应: $result"
fi
echo ""

echo "3️⃣  测试智能定价..."
result=$(curl -s -X POST ${BASE_URL}/api/ai/pricing \
  -H "Content-Type: application/json" \
  -d '{"cost": 35, "category": "家居"}')

if echo "$result" | grep -q '"success":true'; then
    echo -e "${GREEN}✅ 定价 API 正常${NC}"
    suggested_price=$(echo "$result" | grep -o '"suggestedPrice":[0-9]*' | cut -d':' -f2)
    echo "建议售价: ¥$suggested_price"
else
    echo -e "${RED}❌ 定价 API 失败${NC}"
fi
echo ""

echo "4️⃣  测试标题生成..."
result=$(curl -s -X POST ${BASE_URL}/api/ai/generate-title \
  -H "Content-Type: application/json" \
  -d '{"productName": "智能台灯", "category": "家居", "targetAudience": "学生", "count": 3}')

if echo "$result" | grep -q '"success":true'; then
    echo -e "${GREEN}✅ 标题生成 API 正常${NC}"
else
    echo -e "${RED}❌ 标题生成 API 失败${NC}"
fi
echo ""

echo "5️⃣  测试市场数据上传..."
if [ -f "test-market-data.csv" ]; then
    result=$(curl -s -X POST ${BASE_URL}/api/market-data/upload \
      -F "file=@test-market-data.csv")
    
    if echo "$result" | grep -q '"success":true'; then
        echo -e "${GREEN}✅ 市场数据上传 API 正常${NC}"
        uploaded=$(echo "$result" | grep -o '"uploaded":[0-9]*' | cut -d':' -f2)
        echo "上传记录数: $uploaded"
    else
        echo -e "${RED}❌ 市场数据上传 API 失败${NC}"
    fi
else
    echo -e "${YELLOW}⚠️  测试文件 test-market-data.csv 不存在${NC}"
fi
echo ""

echo "===================================="
echo -e "${GREEN}🎉 API 测试完成!${NC}"
echo ""
echo "📱 现在可以访问:"
echo "   Frontend: http://localhost:5173"
echo "   Backend:  http://localhost:3001"
