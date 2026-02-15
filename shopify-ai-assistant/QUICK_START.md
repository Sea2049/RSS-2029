# 🚀 快速开始 - 5分钟测试完整流程

## 第一步: 启动服务 (2分钟)

### 终端 1: 启动后端
```bash
cd shopify-ai-assistant/backend
npm run dev
```

等待看到:
```
🚀 Server running on http://localhost:3001
📊 Health check: http://localhost:3001/health
```

### 终端 2: 启动前端
```bash
cd shopify-ai-assistant/frontend
npm run dev
```

等待看到:
```
VITE v7.x.x  ready in xxx ms
➜  Local:   http://localhost:5173/
```

---

## 第二步: 运行自动测试 (1分钟)

### Windows
```powershell
cd shopify-ai-assistant
.\quick-test.ps1
```

### Mac/Linux
```bash
cd shopify-ai-assistant
chmod +x quick-test.sh
./quick-test.sh
```

**预期输出:**
```
🚀 Shopify AI 助手 - API 快速测试
====================================
1️⃣  测试健康检查...
✅ 后端服务运行正常

2️⃣  测试 AI 选品推荐...
✅ 选品推荐 API 正常
   推荐商品数: 3

3️⃣  测试智能定价...
✅ 定价 API 正常
   建议售价: ¥89

4️⃣  测试标题生成...
✅ 标题生成 API 正常

5️⃣  测试定价计算器...
✅ 定价计算器 API 正常
====================================
🎉 API 测试完成!
```

---

## 第三步: 体验完整 UI 流程 (2分钟)

### 1. 打开 Dashboard
访问: http://localhost:5173

**看到:**
- 统计卡片 (今日/本周/总计)
- 快速操作按钮

### 2. 体验 AI 选品
点击 **"开始选品"** → 进入选品页面

**操作:**
1. 预算输入: `5000`
2. 品类选择: `家居`
3. 点击: **获取推荐**
4. 等待 3-10 秒

**预期:** 看到 3-5 个推荐商品卡片，每个显示:
- 商品名称 (如"智能LED台灯")
- 需求度标签 (高/中/低)
- 竞争度标签 (激烈/中等/蓝海)
- 利润率 (如 40%)
- 推荐理由

### 3. 体验上架工作流
点击任意卡片的 **"快速上架"** → 进入工作流

**6步流程:**

| 步骤 | 操作 | 预期结果 |
|------|------|----------|
| 1. 选品确认 | 确认商品名称和品类 | 数据已预填 |
| 2. 定价确认 | 输入成本 `35` → 点击"获取AI定价建议" | 显示建议售价和利润率 |
| 3. 内容生成 | 点击"生成标题/描述/标签" | AI生成内容 |
| 4. 内容编辑 | 可修改标题/描述/价格 | 编辑功能正常 |
| 5. 预览确认 | 查看最终效果 | 预览卡片显示 |
| 6. 发布 | (无配置会显示错误，这是正常的) | 显示错误提示 |

### 4. 查看发布历史
点击顶部导航 **"发布历史"** → 查看历史页面

---

## 🎉 测试成功标志

- [x] Dashboard 页面正常显示
- [x] 点击"获取推荐"后出现商品卡片
- [x] 工作流可以完成 6 个步骤
- [x] 没有红色错误提示

**MVP 验证成功!** 🚀

---

## 🔧 常见问题

### 问题 1: 后端启动报错
```
Error: listen EADDRINUSE: address already in use :::3001
```
**解决:**
```bash
# Windows
netstat -ano | findstr :3001
taskkill /PID <进程ID> /F

# 或修改端口
# 编辑 backend/.env
PORT=3002
```

### 问题 2: AI 功能返回默认数据
**现象:** 推荐商品总是 "创意马克杯"、"手机壳"

**原因:** OpenAI API Key 未配置，使用了 Fallback 数据

**解决:** (可选) 配置真实 OpenAI Key:
1. 获取 Key: https://platform.openai.com/api-keys
2. 编辑 `backend/.env`
3. 修改 `OPENAI_API_KEY=sk-xxxx`
4. 重启后端

### 问题 3: 前端报错 "无法连接到服务器"
**检查:**
1. 后端是否已启动?
2. 访问 http://localhost:3001/health 是否正常?
3. 检查 frontend/.env.development 中的 API 地址

---

## 📊 性能参考

| 操作 | 无 OpenAI Key | 有 OpenAI Key |
|------|---------------|---------------|
| 选品推荐 | 立即 (Fallback) | 3-10s |
| 智能定价 | 立即 (Fallback) | 2-5s |
| 内容生成 | 立即 (Fallback) | 3-7s |

**Fallback 数据:** 当 OpenAI API 不可用时，系统会返回预设的推荐数据，用于演示和测试。

---

## 🎯 下一步

### 选项 A: 配置真实 Shopify (发布真实商品)
1. 创建 Shopify Partner 账号
2. 创建 Development Store
3. 创建 Private App 获取 Access Token
4. 更新 backend/.env
5. 测试真实发布

### 选项 B: 添加生产数据库
当前使用内存存储，重启后数据丢失。
可以添加 PostgreSQL 或 MongoDB 实现数据持久化。

### 选项 C: 部署到云端
- 前端: Vercel/Netlify
- 后端: Railway/Render/AWS

---

**有问题?** 查看详细文档: `TEST_GUIDE.md`
