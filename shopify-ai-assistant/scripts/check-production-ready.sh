#!/bin/bash

# 生产环境准备检查脚本

echo "🔍 检查生产环境准备情况..."
echo "===================================="
echo ""

CHECKS_PASSED=0
CHECKS_FAILED=0

# Function to check
check() {
    if [ $1 -eq 0 ]; then
        echo -e "✅ $2"
        CHECKS_PASSED=$((CHECKS_PASSED + 1))
    else
        echo -e "❌ $2"
        CHECKS_FAILED=$((CHECKS_FAILED + 1))
    fi
}

# Check 1: Environment variables
echo "检查环境变量..."
if [ -f ".env" ]; then
    check 0 ".env 文件存在"
    
    # Check critical variables
    if grep -q "SHOPIFY_ACCESS_TOKEN=shpat_" .env && ! grep -q "SHOPIFY_ACCESS_TOKEN=shpat_xxxx" .env; then
        check 0 "Shopify Access Token 已配置"
    else
        check 1 "Shopify Access Token 使用默认值"
    fi
    
    if grep -q "OPENAI_API_KEY=sk-" .env && ! grep -q "OPENAI_API_KEY=sk-xxxx" .env; then
        check 0 "OpenAI API Key 已配置"
    else
        check 1 "OpenAI API Key 使用默认值"
    fi
    
    if grep -q "ENCRYPTION_KEY=" .env && ! grep -q "ENCRYPTION_KEY=dev-" .env; then
        check 0 "加密密钥已配置"
    else
        check 1 "加密密钥使用默认值"
    fi
else
    check 1 ".env 文件不存在"
fi
echo ""

# Check 2: Node.js version
echo "检查 Node.js..."
NODE_VERSION=$(node -v 2>/dev/null | cut -d'v' -f2 | cut -d'.' -f1)
if [ "$NODE_VERSION" -ge 18 ]; then
    check 0 "Node.js 版本 >= 18 (当前: $(node -v))"
else
    check 1 "Node.js 版本 < 18 (当前: $(node -v))"
fi
echo ""

# Check 3: Dependencies
echo "检查依赖..."
if [ -d "backend/node_modules" ] && [ -d "frontend/node_modules" ]; then
    check 0 "依赖已安装"
else
    check 1 "依赖未安装 (运行: npm install)"
fi
echo ""

# Check 4: Database
echo "检查数据库..."
if [ -f "backend/prisma/schema.prisma" ]; then
    check 0 "Prisma schema 存在"
else
    check 1 "Prisma schema 不存在"
fi

if [ -d "backend/data" ]; then
    check 0 "数据目录存在"
else
    check 1 "数据目录不存在"
fi
echo ""

# Check 5: Docker
echo "检查 Docker..."
if command -v docker &> /dev/null; then
    check 0 "Docker 已安装"
    
    if [ -f "docker-compose.yml" ]; then
        check 0 "docker-compose.yml 存在"
    else
        check 1 "docker-compose.yml 不存在"
    fi
else
    check 1 "Docker 未安装"
fi
echo ""

# Check 6: Build
echo "检查构建..."
cd backend
if npm run build &> /dev/null; then
    check 0 "Backend 构建成功"
else
    check 1 "Backend 构建失败"
fi
cd ..

cd frontend
if npm run build &> /dev/null; then
    check 0 "Frontend 构建成功"
else
    check 1 "Frontend 构建失败"
fi
cd ..
echo ""

# Summary
echo "===================================="
echo "检查完成!"
echo ""
echo "✅ 通过: $CHECKS_PASSED"
echo "❌ 失败: $CHECKS_FAILED"
echo ""

if [ $CHECKS_FAILED -eq 0 ]; then
    echo "🎉 所有检查通过! 项目已准备好部署到生产环境。"
    exit 0
else
    echo "⚠️  有 $CHECKS_FAILED 项检查失败。请修复后再部署。"
    exit 1
fi
