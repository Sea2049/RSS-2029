# Shopify AI 运营助手 - 部署指南

## 🚀 快速开始

### 方式一: Docker Compose (推荐本地/自有服务器)

```bash
# 1. 克隆项目
git clone <your-repo-url>
cd shopify-ai-assistant

# 2. 配置环境变量
cp .env.example .env
# 编辑 .env 填入你的配置

# 3. 一键部署
./deploy.sh
# 选择选项 1 (Docker Compose)

# 4. 访问
# Frontend: http://localhost
# Backend:  http://localhost:3001
```

---

### 方式二: Render (推荐云平台 - 免费)

#### 步骤 1: 准备代码
1. Fork 本仓库到你的 GitHub
2. 确保 render.yaml 在仓库根目录

#### 步骤 2: 创建 Render 账号
1. 访问 https://render.com
2. 使用 GitHub 登录

#### 步骤 3: 部署
1. 点击 "New +" → "Blueprint"
2. 选择你 fork 的仓库
3. 配置环境变量:
   ```
   SHOPIFY_SHOP_DOMAIN=your-shop.myshopify.com
   SHOPIFY_ACCESS_TOKEN=shpat_xxxxx
   OPENAI_API_KEY=sk-xxxxx
   ENCRYPTION_KEY=your-32-char-key
   ```
4. 点击 "Apply"
5. 等待部署完成 (约 5-10 分钟)

#### 步骤 4: 访问
- Frontend: `https://shopify-ai-frontend-xxx.onrender.com`
- Backend: `https://shopify-ai-backend-xxx.onrender.com`

---

### 方式三: Railway (备选云平台)

```bash
# 1. 安装 Railway CLI
npm install -g @railway/cli

# 2. 登录
railway login

# 3. 初始化
railway init

# 4. 部署
railway up

# 5. 设置环境变量
railway variables set SHOPIFY_SHOP_DOMAIN=your-shop.myshopify.com
railway variables set SHOPIFY_ACCESS_TOKEN=shpat_xxxxx
railway variables set OPENAI_API_KEY=sk-xxxxx
railway variables set ENCRYPTION_KEY=your-32-char-key
```

---

## 📋 生产检查清单

部署前运行:
```bash
./scripts/check-production-ready.sh
```

确认以下配置:

| 配置项 | 状态 | 说明 |
|--------|------|------|
| SHOPIFY_SHOP_DOMAIN | ⚠️ 必须 | 你的 Shopify 店铺域名 |
| SHOPIFY_ACCESS_TOKEN | ⚠️ 必须 | Admin API access token |
| OPENAI_API_KEY | ⚠️ 必须 | OpenAI API Key |
| ENCRYPTION_KEY | ⚠️ 必须 | 32位随机字符串 |
| DATABASE_URL | ✅ 可选 | 默认 SQLite |
| SENTRY_DSN | ✅ 可选 | 错误监控 |

---

## 🔧 环境变量获取指南

### Shopify 配置
1. 登录 [Shopify Partners](https://partners.shopify.com)
2. 创建 Development Store
3. Settings → Apps and sales channels → Develop apps
4. Create app → Configure Admin API scopes
5. 勾选 `read_products`, `write_products`
6. Install app → 复制 Admin API access token

### OpenAI API Key
1. 登录 [OpenAI Platform](https://platform.openai.com)
2. Settings → API Keys
3. Create new secret key

### 加密密钥生成
```bash
# Node.js
node -e "console.log(require('crypto').randomBytes(32).toString('hex'))"

# Python
python -c "import secrets; print(secrets.token_hex(32))"

# Linux
openssl rand -hex 32
```

---

## 📊 部署后验证

### 1. 健康检查
```bash
curl https://your-backend-url/health
```

### 2. API 测试
```bash
# 测试选品推荐
curl -X POST https://your-backend-url/api/ai/recommendations \
  -H "Content-Type: application/json" \
  -d '{"budget": 5000, "category": "家居"}'
```

### 3. 前端访问
打开浏览器访问 Frontend URL，测试完整流程。

---

## 🔒 安全建议

1. **启用 HTTPS** (Render/Railway 自动提供)
2. **设置强密码** (ENCRYPTION_KEY 至少32位)
3. **定期轮换 Token** (Shopify/OpenAI)
4. **配置 CORS** (只允许特定域名访问)
5. **启用 Rate Limiting** (防止 API 滥用)

---

## 🐛 故障排查

### 后端启动失败
```bash
# 检查日志
docker-compose logs backend

# 检查配置
cat .env | grep -E "(SHOPIFY|OPENAI)"
```

### 数据库错误
```bash
# 重置数据库
docker-compose down -v
docker-compose up -d
docker-compose exec backend npx prisma migrate deploy
```

### API 连接失败
检查 Frontend 的 API_BASE_URL 是否正确指向 Backend。

---

## 📞 获取帮助

- **文档**: 查看 `QUICK_START.md`
- **问题**: 提交 GitHub Issue
- **配置**: 查看 `.env.example`

---

**🎉 开始部署吧!**
