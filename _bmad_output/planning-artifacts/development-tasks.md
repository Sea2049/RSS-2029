---
project: Shopify AI 运营助手
created: '2026-02-08'
totalTasks: 46
totalEstimate: '8.5天'
---

# Development Tasks - Shopify AI 运营助手

## Task Overview

| Epic | Tasks | Estimate | Priority |
|------|-------|----------|----------|
| Epic 1: 项目基础架构 | 6 | 1天 | P0 |
| Epic 2: Shopify集成 | 5 | 1天 | P0 |
| Epic 3: AI选品定价 | 10 | 2天 | P0 |
| Epic 4: AI内容生成 | 6 | 1.5天 | P0 |
| Epic 5: 商品发布 | 7 | 1天 | P0 |
| Epic 6: Dashboard UI | 9 | 1.5天 | P0 |
| Epic 7: 可观测性 | 3 | 0.5天 | P1 |

---

## Epic 1: 项目基础架构与初始化 (1天)

### Story 1.1: 初始化项目代码结构

#### Task 1.1.1: 初始化 Monorepo 结构
- **Type**: Setup
- **Estimate**: 2h
- **Assignee**: Tech Lead
- **Description**: 创建项目根目录结构，配置 npm workspaces
- **Subtasks**:
  - [ ] 创建 `/frontend`, `/backend`, `/shared`, `/docs`, `/tests` 目录
  - [ ] 初始化根目录 `package.json` 配置 workspaces
  - [ ] 配置 `.gitignore` (Node.js, IDE, OS标准)
  - [ ] 创建 `README.md` 开发指南
- **Acceptance Criteria**:
  - `npm install` 能同时安装所有 workspace 依赖
  - 目录结构符合规范
- **Dependencies**: None

#### Task 1.1.2: 配置 Frontend 项目 (React + Vite + TS)
- **Type**: Setup
- **Estimate**: 2h
- **Assignee**: Frontend Dev
- **Description**: 使用 Vite 初始化 React TypeScript 项目
- **Subtasks**:
  - [ ] `npm create vite@latest frontend -- --template react-ts`
  - [ ] 配置 ESLint + Prettier
  - [ ] 配置路径别名 (`@/components`, `@/utils`)
  - [ ] 安装基础依赖 (react-router-dom, axios, zustand)
  - [ ] 创建基础目录结构 (`/src/components`, `/src/pages`, `/src/hooks`, `/src/services`)
- **Acceptance Criteria**:
  - `cd frontend && npm run dev` 启动成功
  - 热更新正常工作
- **Dependencies**: Task 1.1.1

#### Task 1.1.3: 配置 Backend 项目 (Node.js + Express + TS)
- **Type**: Setup
- **Estimate**: 2h
- **Assignee**: Backend Dev
- **Description**: 初始化 Node.js Express TypeScript 项目
- **Subtasks**:
  - [ ] 初始化 `backend/package.json`
  - [ ] 安装依赖 (express, cors, dotenv, helmet, morgan)
  - [ ] 安装 devDependencies (typescript, ts-node, nodemon, @types/*)
  - [ ] 配置 `tsconfig.json`
  - [ ] 创建基础目录结构 (`/src/routes`, `/src/services`, `/src/middleware`, `/src/models`)
  - [ ] 创建入口文件 `src/index.ts` (基础 Express 服务器)
- **Acceptance Criteria**:
  - `cd backend && npm run dev` 启动成功，监听 3001 端口
  - 访问 `http://localhost:3001/health` 返回 200
- **Dependencies**: Task 1.1.1

---

### Story 1.2: 配置管理实现

#### Task 1.2.1: 实现 Backend 配置管理
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现环境变量配置读取和验证
- **Subtasks**:
  - [ ] 创建 `src/config/index.ts` 配置模块
  - [ ] 定义配置接口 (shopify, openai, server, database)
  - [ ] 实现配置验证函数 (使用 zod 或 joi)
  - [ ] 配置加载失败时抛出明确错误并退出
  - [ ] 创建 `.env.example` 模板文件
- **Acceptance Criteria**:
  - 缺少必填配置时应用不启动
  - 配置通过验证后可全局访问
- **Dependencies**: Task 1.1.3

#### Task 1.2.2: 实现 Frontend 配置管理
- **Type**: Feature
- **Estimate**: 1h
- **Assignee**: Frontend Dev
- **Description**: 配置前端环境变量
- **Subtasks**:
  - [ ] 创建 `.env.development` 和 `.env.production`
  - [ ] 配置 API 基础 URL (`VITE_API_BASE_URL`)
  - [ ] 创建 `src/config/index.ts` 读取配置
- **Acceptance Criteria**:
  - 不同环境加载不同配置
- **Dependencies**: Task 1.1.2

---

### Story 1.3: 日志与监控基础

#### Task 1.3.1: 实现结构化日志 (Backend)
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现 JSON 格式结构化日志
- **Subtasks**:
  - [ ] 安装 winston 或 pino
  - [ ] 创建 `src/utils/logger.ts`
  - [ ] 配置日志格式 (timestamp, level, message, trace_id, metadata)
  - [ ] 实现请求上下文 trace_id 注入
  - [ ] 替换所有 console.log 为 logger
- **Acceptance Criteria**:
  - 日志输出为 JSON 格式
  - 包含 trace_id 用于链路追踪
- **Dependencies**: Task 1.1.3

---

## Epic 2: Shopify集成与认证 (1天)

### Story 2.1: Shopify API认证模块

#### Task 2.1.1: 实现 Token 加密存储
- **Type**: Feature
- **Estimate**: 2h
- **Assignee**: Backend Dev
- **Description**: 实现 AES-256 Token 加密存储
- **Subtasks**:
  - [ ] 安装 crypto 库 (Node.js 内置)
  - [ ] 创建 `src/utils/encryption.ts`
  - [ ] 实现 encrypt/decrypt 函数 (AES-256-GCM)
  - [ ] 从环境变量读取 ENCRYPTION_KEY
  - [ ] 编写单元测试
- **Acceptance Criteria**:
  - Token 加密后存储，解密后与原值一致
  - 密钥长度符合 AES-256 要求
- **Dependencies**: Task 1.2.1

#### Task 2.1.2: 创建 Shopify API Client
- **Type**: Feature
- **Estimate**: 2h
- **Assignee**: Backend Dev
- **Description**: 封装 Shopify Admin API 调用
- **Subtasks**:
  - [ ] 安装 `@shopify/shopify-api`
  - [ ] 创建 `src/services/shopify/client.ts`
  - [ ] 实现 GraphQL client 初始化
  - [ ] 实现自动 Token 解密注入
  - [ ] 实现请求日志记录 (Token 脱敏)
- **Acceptance Criteria**:
  - 能成功调用 Shopify API
  - 日志中 Token 被脱敏为 `shpat_****xxxx`
- **Dependencies**: Task 2.1.1

---

### Story 2.2: 商品信息读取API

#### Task 2.2.1: 实现 GET /api/shopify/products
- **Type**: API
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现获取 Shopify 商品列表 API
- **Subtasks**:
  - [ ] 创建 `src/routes/shopify.ts` 路由文件
  - [ ] 实现 GraphQL query 获取商品列表
  - [ ] 实现数据转换 (Shopify 格式 → 内部格式)
  - [ ] 添加错误处理中间件
  - [ ] 响应时间 < 2秒
- **Acceptance Criteria**:
  - API 返回商品列表包含 id, title, price, inventory
  - 认证失败返回 401
- **Dependencies**: Task 2.1.2

---

### Story 2.3: 商品创建API

#### Task 2.3.1: 实现 POST /api/shopify/products
- **Type**: API
- **Estimate**: 2h
- **Assignee**: Backend Dev
- **Description**: 实现创建 Shopify 商品 API
- **Subtasks**:
  - [ ] 定义请求 Body 验证 schema (zod)
  - [ ] 实现 GraphQL mutation 创建商品
  - [ ] 实现数据转换 (内部格式 → Shopify 格式)
  - [ ] 返回创建的 Shopify ID
  - [ ] 添加发布状态追踪
- **Acceptance Criteria**:
  - 成功创建商品到 Shopify 店铺
  - 返回格式: `{ success: true, shopifyId: "gid://..." }`
- **Dependencies**: Task 2.2.1

---

## Epic 3: AI选品与定价引擎 (2天)

### Story 3.1: 市场数据获取服务

#### Task 3.1.1: 实现 CSV/Excel 数据上传
- **Type**: Feature
- **Estimate**: 2h
- **Assignee**: Backend Dev
- **Description**: 实现市场数据文件上传解析
- **Subtasks**:
  - [ ] 安装 multer 和 xlsx
  - [ ] 创建 `POST /api/market-data/upload` 接口
  - [ ] 实现 CSV/Excel 解析
  - [ ] 数据验证 (必需字段: name, price_range, sales_estimate)
  - [ ] 临时存储到内存或本地
- **Acceptance Criteria**:
  - 支持 .csv 和 .xlsx 文件上传
  - 解析后返回标准化数据结构
- **Dependencies**: Task 1.1.3

#### Task 3.1.2: 设计市场数据存储 Schema
- **Type**: Design
- **Estimate**: 1h
- **Assignee**: Backend Dev
- **Description**: 设计市场数据的数据结构
- **Subtasks**:
  - [ ] 定义 MarketData 接口
  - [ ] 定义 ProductInsight 接口
  - [ ] 设计数据校验规则
- **Acceptance Criteria**:
  - TypeScript 类型定义完整
- **Dependencies**: None

---

### Story 3.2: AI选品推荐引擎

#### Task 3.2.1: 集成 OpenAI API
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 配置 OpenAI 客户端
- **Subtasks**:
  - [ ] 安装 openai 库
  - [ ] 创建 `src/services/ai/openai.ts`
  - [ ] 实现 client 初始化 (从配置读取 API Key)
  - [ ] 实现基础 chat completion 封装
  - [ ] 实现 JSON mode 响应解析
- **Acceptance Criteria**:
  - 能成功调用 OpenAI API
  - 响应解析为 JSON
- **Dependencies**: Task 1.2.1

#### Task 3.2.2: 实现选品推荐 Service
- **Type**: Feature
- **Estimate**: 2.5h
- **Assignee**: Backend Dev
- **Description**: 实现 AI 选品推荐逻辑
- **Subtasks**:
  - [ ] 创建 `src/services/ai/productSelection.ts`
  - [ ] 实现 Prompt 模板 (含 budget, category, market_data)
  - [ ] 实现 OpenAI 调用逻辑
  - [ ] 实现响应解析和验证
  - [ ] 添加错误处理和重试机制
  - [ ] 实现缓存机制 (可选，内存缓存)
- **Acceptance Criteria**:
  - 输入预算和品类返回 Top 10 推荐
  - 响应时间 < 10秒
  - 返回格式符合定义的 JSON Schema
- **Dependencies**: Task 3.1.1, Task 3.2.1

#### Task 3.2.3: 实现 POST /api/ai/recommendations
- **Type**: API
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现选品推荐 API
- **Subtasks**:
  - [ ] 创建路由和 controller
  - [ ] 实现请求参数验证 (budget: number, category: string)
  - [ ] 调用选品推荐 Service
  - [ ] 返回标准化响应格式
  - [ ] 添加加载状态处理
- **Acceptance Criteria**:
  - API 响应包含 recommendations 数组
  - 每个推荐包含 name, demand, competition, profit_margin, reasoning
- **Dependencies**: Task 3.2.2

---

### Story 3.3: AI智能定价引擎

#### Task 3.3.1: 实现智能定价 Service
- **Type**: Feature
- **Estimate**: 2h
- **Assignee**: Backend Dev
- **Description**: 实现 AI 定价建议逻辑
- **Subtasks**:
  - [ ] 创建 `src/services/ai/pricing.ts`
  - [ ] 实现 Prompt 模板 (cost, market_avg, category)
  - [ ] 实现定价分析逻辑
  - [ ] 返回建议售价、市场均价、毛利率、策略
- **Acceptance Criteria**:
  - 输入成本返回完整定价建议
  - 响应时间 < 5秒
- **Dependencies**: Task 3.2.1

#### Task 3.3.2: 实现 POST /api/ai/pricing
- **Type**: API
- **Estimate**: 1h
- **Assignee**: Backend Dev
- **Description**: 实现定价建议 API
- **Subtasks**:
  - [ ] 创建路由和 controller
  - [ ] 实现请求参数验证 (cost, market_avg, category)
  - [ ] 调用定价 Service
- **Acceptance Criteria**:
  - API 返回 suggested_price, market_average, profit_margin, strategy
- **Dependencies**: Task 3.3.1

---

### Story 3.4: 定价参数实时调整

#### Task 3.4.1: 实现定价计算器 (Frontend)
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Frontend Dev
- **Description**: 实现前端实时定价计算
- **Subtasks**:
  - [ ] 创建 `hooks/usePricingCalculator.ts`
  - [ ] 实现利润计算 (售价 - 成本)
  - [ ] 实现毛利率计算 (利润/售价)
  - [ ] 实现竞争力评估 (相对市场均价)
  - [ ] 实现"恢复AI建议"功能
- **Acceptance Criteria**:
  - 修改售价时实时更新利润和毛利率
  - 竞争力评级实时变化
- **Dependencies**: Task 1.1.2

---

## Epic 4: AI内容生成服务 (1.5天)

### Story 4.1: AI商品标题生成

#### Task 4.1.1: 实现标题生成 Service
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现 AI 标题生成
- **Subtasks**:
  - [ ] 创建 `src/services/ai/titleGeneration.ts`
  - [ ] 实现 Prompt 模板
  - [ ] 生成 3 个可选标题
  - [ ] 确保长度符合规范 (<200字符)
- **Acceptance Criteria**:
  - 返回 3 个标题选项
  - 响应时间 < 3秒
- **Dependencies**: Task 3.2.1

#### Task 4.1.2: 实现 POST /api/ai/generate-title
- **Type**: API
- **Estimate**: 1h
- **Assignee**: Backend Dev
- **Description**: 实现标题生成 API
- **Subtasks**:
  - [ ] 创建路由和 controller
  - [ ] 参数验证 (product_name, category, target_audience)
- **Acceptance Criteria**:
  - API 返回标题数组
- **Dependencies**: Task 4.1.1

---

### Story 4.2: AI商品描述生成

#### Task 4.2.1: 实现描述生成 Service
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现 AI 商品描述生成
- **Subtasks**:
  - [ ] 创建 `src/services/ai/descriptionGeneration.ts`
  - [ ] 实现 Prompt 模板 (含结构要求)
  - [ ] 控制字数 200-400字
- **Acceptance Criteria**:
  - 返回完整描述包含所有结构要素
- **Dependencies**: Task 3.2.1

#### Task 4.2.2: 实现 POST /api/ai/generate-description
- **Type**: API
- **Estimate**: 1h
- **Assignee**: Backend Dev
- **Description**: 实现描述生成 API
- **Subtasks**:
  - [ ] 创建路由和 controller
- **Acceptance Criteria**:
  - API 返回描述文本
- **Dependencies**: Task 4.2.1

---

### Story 4.3: AI关键词标签生成

#### Task 4.3.1: 实现标签生成 Service & API
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 实现 AI 关键词标签生成
- **Subtasks**:
  - [ ] 创建 `src/services/ai/tagGeneration.ts`
  - [ ] 实现 Prompt 生成 5-10 个标签
  - [ ] 实现 POST /api/ai/generate-tags
  - [ ] 标签去重和格式化
- **Acceptance Criteria**:
  - 返回 5-10 个标签
  - 符合 Shopify 标签规范
- **Dependencies**: Task 3.2.1

---

## Epic 5: 商品发布与上架 (1天)

### Story 5.1: 商品信息编辑界面

#### Task 5.1.1: 实现商品编辑表单组件
- **Type**: Component
- **Estimate**: 2h
- **Assignee**: Frontend Dev
- **Description**: 创建商品信息编辑表单
- **Subtasks**:
  - [ ] 创建 `components/ProductEditForm/`
  - [ ] 实现标题输入 (带字符计数)
  - [ ] 实现描述编辑器 (textarea 或简易富文本)
  - [ ] 实现标签管理 (添加/删除)
  - [ ] 实现价格输入
  - [ ] 实现自动保存草稿 (localStorage)
- **Acceptance Criteria**:
  - 所有字段可编辑
  - 自动保存功能正常
- **Dependencies**: Task 1.1.2

---

### Story 5.2: 商品发布流程

#### Task 5.2.1: 实现发布前验证逻辑
- **Type**: Feature
- **Estimate**: 1h
- **Assignee**: Frontend Dev
- **Description**: 实现商品信息验证
- **Subtasks**:
  - [ ] 创建 `utils/validation.ts`
  - [ ] 实现必填字段验证
  - [ ] 实现格式验证 (价格、标题长度等)
- **Acceptance Criteria**:
  - 验证失败显示明确错误提示
- **Dependencies**: Task 5.1.1

#### Task 5.2.2: 实现发布流程 UI
- **Type**: Feature
- **Estimate**: 2h
- **Assignee**: Frontend Dev
- **Description**: 实现发布按钮和进度展示
- **Subtasks**:
  - [ ] 创建发布按钮组件
  - [ ] 实现加载状态 (旋转动画)
  - [ ] 实现进度指示
  - [ ] 实现成功/失败状态展示
  - [ ] 成功时显示 Shopify 商品链接
- **Acceptance Criteria**:
  - 发布过程显示进度
  - 成功后可跳转到 Shopify 查看
- **Dependencies**: Task 5.2.1, Task 2.3.1

---

### Story 5.3: 发布历史与状态追踪

#### Task 5.3.1: 实现发布历史存储 (Backend)
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 存储发布历史记录
- **Subtasks**:
  - [ ] 创建 PublishHistory 内存存储 (或 SQLite)
  - [ ] 在发布成功时记录历史
  - [ ] 实现 GET /api/publish-history 接口
  - [ ] 支持分页和搜索
- **Acceptance Criteria**:
  - 发布历史持久化存储
  - 可按时间/状态筛选
- **Dependencies**: Task 2.3.1

#### Task 5.3.2: 实现发布历史页面 (Frontend)
- **Type**: Page
- **Estimate**: 1.5h
- **Assignee**: Frontend Dev
- **Description**: 创建发布历史列表页面
- **Subtasks**:
  - [ ] 创建 `pages/PublishHistory.tsx`
  - [ ] 实现列表展示 (名称、时间、状态、链接)
  - [ ] 实现分页组件
  - [ ] 实现搜索功能
- **Acceptance Criteria**:
  - 显示历史发布记录
  - 失败记录显示原因
- **Dependencies**: Task 5.3.1

---

## Epic 6: Dashboard UI (1.5天)

### Story 6.1: 推荐列表页面

#### Task 6.1.1: 实现商品推荐卡片组件
- **Type**: Component
- **Estimate**: 2h
- **Assignee**: Frontend Dev
- **Description**: 创建推荐商品卡片
- **Subtasks**:
  - [ ] 创建 `components/ProductCard/`
  - [ ] 展示商品名称、利润率
  - [ ] 实现需求/竞争度可视化 (标签或进度条)
  - [ ] 实现"查看详情"和"快速上架"按钮
- **Acceptance Criteria**:
  - 卡片信息完整，视觉清晰
- **Dependencies**: Task 1.1.2

#### Task 6.1.2: 实现推荐列表页面
- **Type**: Page
- **Estimate**: 1.5h
- **Assignee**: Frontend Dev
- **Description**: 创建推荐列表页面
- **Subtasks**:
  - [ ] 创建 `pages/Recommendations.tsx`
  - [ ] 调用 GET /api/ai/recommendations
  - [ ] 实现卡片列表布局
  - [ ] 实现排序功能 (利润率/需求度)
  - [ ] 实现加载状态
- **Acceptance Criteria**:
  - 显示 AI 推荐商品列表
  - 可排序筛选
- **Dependencies**: Task 3.2.3, Task 6.1.1

---

### Story 6.2: 商品详情页面

#### Task 6.2.1: 实现商品详情页面
- **Type**: Page
- **Estimate**: 1.5h
- **Assignee**: Frontend Dev
- **Description**: 创建商品详情展示页面
- **Subtasks**:
  - [ ] 创建 `pages/ProductDetail.tsx`
  - [ ] 展示完整市场数据分析
  - [ ] 展示 AI 推荐理由
  - [ ] 展示竞品价格对比
  - [ ] 实现"开始上架"按钮
- **Acceptance Criteria**:
  - 详情信息完整
  - 可跳转到上架流程
- **Dependencies**: Task 6.1.2

---

### Story 6.3: 上架工作流界面

#### Task 6.3.1: 实现步骤进度条组件
- **Type**: Component
- **Estimate**: 1.5h
- **Assignee**: Frontend Dev
- **Description**: 创建工作流步骤进度条
- **Subtasks**:
  - [ ] 创建 `components/Stepper/`
  - [ ] 实现 6 步骤显示 (选品→定价→内容→编辑→预览→发布)
  - [ ] 实现当前步骤高亮
  - [ ] 实现步骤间导航
- **Acceptance Criteria**:
  - 步骤显示正确
  - 可点击跳转
- **Dependencies**: Task 1.1.2

#### Task 6.3.2: 实现上架工作流页面
- **Type**: Page
- **Estimate**: 2h
- **Assignee**: Frontend Dev
- **Description**: 集成所有步骤的上架工作流
- **Subtasks**:
  - [ ] 创建 `pages/ListingWorkflow.tsx`
  - [ ] 集成选品确认步骤
  - [ ] 集成定价步骤 (含实时调整)
  - [ ] 集成内容生成步骤
  - [ ] 集成编辑步骤
  - [ ] 集成预览步骤
  - [ ] 集成发布步骤
  - [ ] 实现步骤间状态保存
- **Acceptance Criteria**:
  - 可完成从选品到发布的完整流程
  - 步骤间数据不丢失
- **Dependencies**: Task 6.3.1, Task 3.4.1, Task 4.1.2, Task 4.2.2, Task 4.3.1, Task 5.1.1, Task 5.2.2

---

### Story 6.4: 基础Dashboard首页

#### Task 6.4.1: 实现统计卡片组件
- **Type**: Component
- **Estimate**: 1h
- **Assignee**: Frontend Dev
- **Description**: 创建统计展示卡片
- **Subtasks**:
  - [ ] 创建 `components/StatCard/`
  - [ ] 支持标题、数值、趋势显示
- **Acceptance Criteria**:
  - 视觉美观，数据清晰
- **Dependencies**: Task 1.1.2

#### Task 6.4.2: 实现 Dashboard 首页
- **Type**: Page
- **Estimate**: 1.5h
- **Assignee**: Frontend Dev
- **Description**: 创建 Dashboard 首页
- **Subtasks**:
  - [ ] 创建 `pages/Dashboard.tsx`
  - [ ] 实现统计卡片 (今日/本周上架数、AI采纳率、平均上架时间)
  - [ ] 实现快捷操作入口
  - [ ] 调用统计 API 获取数据
- **Acceptance Criteria**:
  - 首页展示关键统计数据
  - 快捷入口可跳转
- **Dependencies**: Task 6.4.1, Task 5.3.1

---

## Epic 7: 可观测性与监控 (0.5天)

### Story 7.1: 应用性能监控

#### Task 7.1.1: 实现 API 性能指标收集
- **Type**: Feature
- **Estimate**: 1.5h
- **Assignee**: Backend Dev
- **Description**: 收集 API 性能指标
- **Subtasks**:
  - [ ] 创建性能监控中间件
  - [ ] 记录响应时间 (P50, P95, P99)
  - [ ] 记录请求成功/失败率
  - [ ] 实现 GET /api/metrics 接口
- **Acceptance Criteria**:
  - 可获取关键性能指标
- **Dependencies**: Task 1.3.1

---

### Story 7.2: 错误告警机制

#### Task 7.2.1: 集成 Sentry 错误监控
- **Type**: Feature
- **Estimate**: 1h
- **Assignee**: Backend Dev
- **Description**: 集成 Sentry 进行错误监控
- **Subtasks**:
  - [ ] 安装 `@sentry/node`
  - [ ] 配置 Sentry DSN
  - [ ] 实现错误自动上报
  - [ ] 实现告警规则 (错误率 > 5%)
- **Acceptance Criteria**:
  - 错误自动上报到 Sentry
  - 可收到告警通知
- **Dependencies**: Task 1.3.1

#### Task 7.2.2: 实现 AI 服务降级逻辑
- **Type**: Feature
- **Estimate**: 1h
- **Assignee**: Backend Dev
- **Description**: 实现 AI 服务失败时的降级方案
- **Subtasks**:
  - [ ] 实现重试机制 (最多3次)
  - [ ] 实现失败时返回友好提示
  - [ ] 记录 AI 服务失败日志
- **Acceptance Criteria**:
  - AI 服务失败时用户收到友好提示
  - 系统不崩溃
- **Dependencies**: Task 3.2.2

---

## Dependency Graph

```
Week 1:
Day 1-2:
  1.1.1 → 1.1.2, 1.1.3 → 1.2.1, 1.2.2, 1.3.1
  1.2.1 → 2.1.1 → 2.1.2 → 2.2.1 → 2.3.1
  
Day 3-4:
  1.2.1 → 3.1.1, 3.2.1 → 3.2.2 → 3.2.3
  3.2.1 → 3.3.1 → 3.3.3
  3.1.2 → 3.2.2
  
Day 5:
  3.2.1 → 4.1.1 → 4.1.2
  3.2.1 → 4.2.1 → 4.2.2
  3.2.1 → 4.3.1

Week 2:
Day 6-7:
  1.1.2 → 5.1.1 → 5.2.1 → 5.2.2
  2.3.1 → 5.2.2, 5.3.1
  5.3.1 → 5.3.2
  
Day 8-9:
  1.1.2 → 6.1.1 → 6.1.2 → 6.2.1
  3.2.3 → 6.1.2
  1.1.2 → 6.3.1 → 6.3.2
  3.4.1, 4.1.2, 4.2.2, 4.3.1, 5.1.1, 5.2.2 → 6.3.2
  1.1.2 → 6.4.1 → 6.4.2
  5.3.1 → 6.4.2
  
Day 10:
  1.3.1 → 7.1.1, 7.2.1
  3.2.2 → 7.2.2
```

---

## Sprint Planning

### Sprint 1 (Week 1)

| Day | Tasks | Focus |
|-----|-------|-------|
| Day 1 | 1.1.1, 1.1.2, 1.1.3, 1.2.2 | 项目初始化 |
| Day 2 | 1.2.1, 1.3.1, 2.1.1, 2.1.2, 2.2.1 | 配置 + Shopify认证 |
| Day 3 | 2.3.1, 3.1.1, 3.1.2, 3.2.1 | Shopify API + 数据准备 |
| Day 4 | 3.2.2, 3.2.3, 3.3.1, 3.3.2 | AI选品定价 |
| Day 5 | 3.4.1, 4.1.1, 4.1.2, 4.2.1, 4.2.2, 4.3.1 | AI内容生成 |

### Sprint 2 (Week 2)

| Day | Tasks | Focus |
|-----|-------|-------|
| Day 6 | 5.1.1, 5.2.1, 5.2.2 | 发布流程 |
| Day 7 | 5.3.1, 5.3.2, 6.1.1, 6.1.2 | 历史 + 推荐列表 |
| Day 8 | 6.2.1, 6.3.1, 6.3.2 | 详情 + 工作流 |
| Day 9 | 6.4.1, 6.4.2, 7.1.1 | Dashboard + 监控 |
| Day 10 | 7.2.1, 7.2.2, 集成测试 | 告警 + 测试 |

---

*Generated from Epics: Shopify AI 运营助手*
