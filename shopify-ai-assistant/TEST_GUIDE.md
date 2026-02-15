# Shopify AI 运营助手 - 测试指南

## 🚀 启动项目

### 步骤 1: 启动后端服务器

```bash
cd shopify-ai-assistant/backend
npm run dev
```

验证启动成功：
- 打开浏览器访问 http://localhost:3001/health
- 应该返回: `{"status":"ok",...}`

### 步骤 2: 启动前端 (新终端)

```bash
cd shopify-ai-assistant/frontend
npm run dev
```

验证启动成功：
- 打开浏览器访问 http://localhost:5173
- 应该看到 Dashboard 页面

---

## 🧪 测试场景

### 场景 1: API 健康检查

```bash
# 测试后端健康
curl http://localhost:3001/health

# 期望响应
{
  "status": "ok",
  "timestamp": "2026-02-11T...",
  "version": "1.0.0",
  "environment": "development"
}
```

---

### 场景 2: AI 选品推荐 (无需配置)

```bash
# 测试选品推荐 API
curl -X POST http://localhost:3001/api/ai/recommendations \
  -H "Content-Type: application/json" \
  -d '{
    "budget": 5000,
    "category": "家居",
    "count": 5
  }'

# 期望响应
{
  "success": true,
  "data": {
    "recommendations": [
      {
        "name": "智能LED台灯",
        "demand": "high",
        "competition": "medium",
        "profitMargin": 40,
        "reasoning": "智能家居趋势..."
      }
    ],
    "metadata": {...}
  },
  "meta": {
    "responseTime": "2500ms"
  }
}
```

---

### 场景 3: 智能定价 (无需配置)

```bash
# 测试定价 API
curl -X POST http://localhost:3001/api/ai/pricing \
  -H "Content-Type: application/json" \
  -d '{
    "cost": 35,
    "category": "家居"
  }'

# 期望响应
{
  "success": true,
  "data": {
    "suggestedPrice": 89,
    "marketAverage": 95,
    "profitMargin": 60,
    "strategy": "略低于均价快速抢占市场"
  }
}
```

---

### 场景 4: AI 内容生成 (无需配置)

```bash
# 测试标题生成
curl -X POST http://localhost:3001/api/ai/generate-title \
  -H "Content-Type: application/json" \
  -d '{
    "productName": "智能台灯",
    "category": "家居",
    "targetAudience": "学生",
    "count": 3
  }'

# 期望响应
{
  "success": true,
  "data": {
    "titles": [
      {
        "title": "智能LED台灯 护眼学习专用",
        "keywords": ["智能", "LED", "护眼"]
      }
    ]
  }
}
```

---

### 场景 5: 市场数据上传

创建测试 CSV 文件 `test-market-data.csv`:

```csv
name,category,priceMin,priceMax,salesEstimate,trend
智能台灯,家居,50,150,5000,up
收纳盒,家居,15,45,8000,stable
香薰蜡烛,家居,25,80,3000,up
```

```bash
# 上传 CSV (使用 curl -F 上传文件)
curl -X POST http://localhost:3001/api/market-data/upload \
  -F "file=@test-market-data.csv"

# 期望响应
{
  "success": true,
  "data": {
    "uploaded": 3,
    "sample": [...]
  }
}
```

---

### 场景 6: 完整 UI 流程测试

#### 6.1 Dashboard 页面
1. 打开 http://localhost:5173
2. 验证看到:
   - 今日上架: 0
   - 本周上架: 0
   - 总上架数: 0
   - 成功率: -
   - 快速操作按钮

#### 6.2 选品推荐流程
1. 点击 "开始选品" 或访问 http://localhost:5173/recommendations
2. 输入预算: 5000
3. 选择品类: 家居
4. 点击 "获取推荐"
5. 等待 3-10 秒
6. 验证看到推荐商品卡片列表
7. 每个卡片显示:
   - 商品名称
   - 需求度/竞争度标签
   - 利润率
   - 推荐理由
   - "查看详情" 和 "快速上架" 按钮

#### 6.3 上架工作流流程
1. 在推荐列表页点击 "快速上架"
2. 进入上架工作流页面 (6 步骤)

**Step 1 - 选品确认:**
- 验证商品名称已填充
- 选择品类 (如果未自动填充)
- 点击 "下一步"

**Step 2 - 定价确认:**
- 输入成本: 35
- 点击 "获取AI定价建议"
- 验证显示:
  - AI建议售价
  - 市场均价
  - 预期利润率
  - 定价策略
- 使用定价计算器调整售价
- 验证实时计算利润和毛利率
- 点击 "下一步"

**Step 3 - AI内容生成:**
- 点击 "生成标题/描述/标签"
- 等待 5-10 秒
- 验证显示:
  - 3个可选标题 (radio选择)
  - 生成的描述预览
  - 生成的标签
- 选择一个标题
- 点击 "下一步"

**Step 4 - 内容编辑:**
- 编辑商品标题
- 编辑商品描述
- 调整标签
- 确认售价
- 点击 "下一步"

**Step 5 - 预览确认:**
- 验证预览卡片显示:
  - 最终标题
  - 售价
  - 描述
  - 标签
- 点击 "下一步"

**Step 6 - 发布:**
- 查看发布摘要
- 点击 "确认发布"
- (如果没有配置 Shopify, 会显示错误)

#### 6.4 发布历史
1. 点击 "查看历史" 或访问 http://localhost:5173/history
2. 验证:
   - 筛选标签 (全部/成功/失败)
   - 搜索框
   - 历史记录列表 (如果之前有发布)

---

## ⚙️ 配置真实 Shopify (可选)

### 步骤 1: 创建 Shopify 开发者账号
1. 访问 https://partners.shopify.com
2. 注册/登录账号
3. 创建 Development Store

### 步骤 2: 创建 Private App
1. 进入 Shopify Admin
2. Settings → Apps and sales channels
3. Develop apps → Create an app
4. Configure Admin API scopes:
   - `read_products`
   - `write_products`
5. Install app
6. 复制 Admin API access token

### 步骤 3: 配置环境变量

编辑 `backend/.env`:

```env
SHOPIFY_SHOP_DOMAIN=your-store.myshopify.com
SHOPIFY_ACCESS_TOKEN=shpat_xxxxxxxxxxxxx
```

### 步骤 4: 测试 Shopify API

```bash
# 获取商品列表
curl http://localhost:3001/api/shopify/products

# 创建商品 (会真正发布到你的店铺!)
curl -X POST http://localhost:3001/api/shopify/products \
  -H "Content-Type: application/json" \
  -d '{
    "title": "测试商品 - 智能台灯",
    "description": "这是一款智能台灯...",
    "price": 89.00,
    "tags": ["智能", "台灯", "家居"]
  }'
```

---

## 🔍 故障排查

### 后端启动失败

**问题:** 端口 3001 被占用
**解决:**
```bash
# Windows
netstat -ano | findstr :3001
taskkill /PID <PID> /F

# 或修改端口
# 编辑 backend/.env
PORT=3002
```

### 前端无法连接后端

**问题:** 跨域错误或连接失败
**解决:**
1. 确保后端已启动
2. 检查 frontend/.env.development:
   ```
   VITE_API_BASE_URL=http://localhost:3001
   ```
3. 检查 vite.config.ts 代理配置

### AI API 失败

**问题:** OpenAI API 返回错误
**现象:** 选品/定价 API 返回 500
**原因:** API Key 未配置或无效
**解决:**
1. 获取 OpenAI API Key: https://platform.openai.com
2. 更新 backend/.env:
   ```
   OPENAI_API_KEY=sk-xxxxxxxxxx
   ```
3. 重启后端

### 内存存储数据丢失

**问题:** 重启后端后数据消失
**原因:** MVP 使用内存存储
**解决:** 这是正常行为，数据仅供测试

---

## 📊 性能基准

在本地测试环境 (Node.js 18, 8GB RAM):

| 操作 | 预期时间 | 说明 |
|------|----------|------|
| 后端启动 | 2-5s | ts-node 编译 |
| 前端启动 | 1-2s | Vite 冷启动 |
| AI 选品 | 3-10s | 依赖 OpenAI |
| AI 定价 | 2-5s | 依赖 OpenAI |
| 标题生成 | 2-5s | 依赖 OpenAI |
| 描述生成 | 3-7s | 依赖 OpenAI |
| Shopify 发布 | 1-3s | 网络请求 |

---

## ✅ 测试清单

完成以下测试后打勾:

- [ ] 后端启动成功 (http://localhost:3001/health)
- [ ] 前端启动成功 (http://localhost:5173)
- [ ] AI 选品 API 返回结果
- [ ] AI 定价 API 返回结果
- [ ] 标题生成 API 返回结果
- [ ] Dashboard 页面加载
- [ ] 选品推荐页面加载
- [ ] 获取推荐按钮工作
- [ ] 推荐卡片显示正常
- [ ] 上架工作流页面加载
- [ ] 6 个步骤可以切换
- [ ] 定价计算器计算正确
- [ ] AI 内容生成工作
- [ ] 发布历史页面加载
- [ ] (可选) Shopify 商品发布成功

---

## 🎉 测试通过标准

1. 所有 API 返回成功响应
2. Dashboard 显示正常
3. 选品推荐流程跑通
4. 上架工作流可以走完 6 步
5. 没有 JavaScript 错误

**MVP 验证成功！** 🚀
