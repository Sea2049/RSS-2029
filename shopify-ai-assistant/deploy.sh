#!/bin/bash

# Shopify AI 助手 - 部署脚本
# 支持: Docker Compose / Render / Railway

set -e

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}🚀 Shopify AI 助手 - 部署脚本${NC}"
echo "===================================="
echo ""

# Check environment
if [ ! -f "docker-compose.yml" ]; then
    echo -e "${RED}错误: 请在项目根目录运行此脚本${NC}"
    exit 1
fi

# Function: Deploy with Docker Compose
deploy_docker() {
    echo -e "${YELLOW}📦 使用 Docker Compose 部署...${NC}"
    
    # Check if .env exists
    if [ ! -f ".env" ]; then
        echo -e "${YELLOW}创建 .env 文件...${NC}"
        cat > .env << EOF
# Production Environment
NODE_ENV=production
PORT=3001

# Database
DATABASE_URL=file:./data/app.db

# Shopify (填写你的真实配置)
SHOPIFY_SHOP_DOMAIN=your-shop.myshopify.com
SHOPIFY_ACCESS_TOKEN=your-access-token

# OpenAI (填写你的真实 API Key)
OPENAI_API_KEY=sk-your-openai-api-key

# Security (生成一个32位随机字符串)
ENCRYPTION_KEY=your-32-character-encryption-key
EOF
        echo -e "${YELLOW}请编辑 .env 文件填入真实配置${NC}"
    fi
    
    # Build and start
    docker-compose down
    docker-compose build --no-cache
    docker-compose up -d
    
    # Initialize database
    echo -e "${YELLOW}🔄 初始化数据库...${NC}"
    sleep 5
    docker-compose exec -T backend npx prisma migrate deploy
    
    echo ""
    echo -e "${GREEN}✅ 部署完成!${NC}"
    echo ""
    echo "访问地址:"
    echo "  Frontend: http://localhost"
    echo "  Backend:  http://localhost:3001"
    echo ""
    echo "查看日志:"
    echo "  docker-compose logs -f"
}

# Function: Deploy to Render
deploy_render() {
    echo -e "${YELLOW}☁️  部署到 Render...${NC}"
    echo ""
    echo "请按照以下步骤操作:"
    echo ""
    echo "1. 创建 Render 账号: https://render.com"
    echo "2. 创建 Blueprint:"
    echo "   - 连接你的 GitHub 仓库"
    echo "   - 选择分支: main"
    echo "   - Render 会自动读取 render.yaml 配置"
    echo "3. 设置环境变量:"
    echo "   - SHOPIFY_SHOP_DOMAIN"
    echo "   - SHOPIFY_ACCESS_TOKEN"
    echo "   - OPENAI_API_KEY"
    echo "   - ENCRYPTION_KEY"
    echo ""
}

# Function: Deploy to Railway
deploy_railway() {
    echo -e "${YELLOW}🚂 部署到 Railway...${NC}"
    echo ""
    
    if ! command -v railway &> /dev/null; then
        echo -e "${YELLOW}安装 Railway CLI...${NC}"
        npm install -g @railway/cli
    fi
    
    echo "登录 Railway..."
    railway login
    
    echo "初始化项目..."
    railway init
    
    echo "部署..."
    railway up
    
    echo "设置环境变量..."
    railway variables set NODE_ENV=production
    railway variables set DATABASE_URL=\$\{{Postgres.DATABASE_URL\}\}
    # 用户需要手动设置其他变量
    
    echo ""
    echo -e "${GREEN}✅ 部署完成!${NC}"
    railway status
}

# Menu
echo "选择部署方式:"
echo ""
echo "1) Docker Compose (本地/服务器)"
echo "2) Render (云平台)"
echo "3) Railway (云平台)"
echo "4) 退出"
echo ""

read -p "请输入选项 (1-4): " choice

case $choice in
    1)
        deploy_docker
        ;;
    2)
        deploy_render
        ;;
    3)
        deploy_railway
        ;;
    4)
        echo "退出"
        exit 0
        ;;
    *)
        echo -e "${RED}无效选项${NC}"
        exit 1
        ;;
esac
