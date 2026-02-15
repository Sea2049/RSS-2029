---
stepsCompleted: ['step-01-requirements-extracted', 'step-02-design-epics', 'step-03-create-stories', 'step-04-final-validation', 'workflow-complete']
inputDocuments:
  - prd.md
workflowType: 'epics'
project_name: 'Shopify AI 运营助手'
---

# Shopify AI 运营助手 - Epic Breakdown

## Overview

This document provides the complete epic and story breakdown for Shopify AI 运营助手, decomposing the requirements from the PRD into implementable stories for MVP (2-week) development.

**MVP Goal**: Prove "1 person can do the work of 3" through AI-powered product selection, pricing, and listing automation.

---

## Requirements Inventory

### Functional Requirements (MVP - P0/P1)

**AI选品与决策 (Product Selection)**
- FR1: 运营人员输入预算和品类偏好，获取AI选品推荐 (<10秒)
- FR2: 查看每个推荐商品的市场数据（趋势、竞争度、利润）
- FR3: 查看AI生成的选品理由说明
- FR5: 输入商品成本，获取AI智能定价建议 (<5秒)
- FR6: 查看定价建议的详细分析（均价、利润、竞争力）

**商品信息管理 (Content Generation)**
- FR8: 为选中商品自动生成商品标题 (<3秒)
- FR9: 为选中商品自动生成商品描述
- FR10: 为选中商品自动生成关键词标签
- FR11: 编辑AI生成的商品信息内容

**上架与发布 (Publishing)**
- FR13: 将准备好的商品一键发布到Shopify (<5分钟)
- FR14: 查看发布状态和结果反馈
- FR16: 系统自动将商品数据转换为Shopify API格式

**用户界面 (UI)**
- FR17: 查看AI选品推荐列表
- FR18: 查看商品详情和数据分析
- FR20: 通过Web界面完成全流程操作
- FR21: AI处理时显示加载状态和进度

**数据管理 (Data)**
- FR22: 安全存储和管理Shopify API凭证
- FR25: 从外部数据源获取市场趋势数据

### Non-Functional Requirements (MVP Critical)

**性能 (Performance)**
- NFR-P01: 页面加载时间 < 2秒 (P95)
- NFR-P02: AI选品响应时间 < 10秒
- NFR-P03: AI内容生成 < 5秒

**安全 (Security)**
- NFR-S01: API Token AES-256加密存储
- NFR-S02: 全站HTTPS传输
- NFR-S06: 前端不暴露敏感错误详情

**可靠性 (Reliability)**
- NFR-R01: 系统可用性 99%
- NFR-R04: AI服务失败时有降级方案

**可观测性 (Observability)**
- NFR-O01: 结构化日志（JSON格式）
- NFR-O02: 错误监控集成（Sentry）

---

## Epic List

| Epic | 名称 | 优先级 | 估算工时 |
|------|------|--------|---------|
| Epic 1 | 项目基础架构与初始化 | P0 | 1天 |
| Epic 2 | Shopify集成与认证 | P0 | 1天 |
| Epic 3 | AI选品与定价引擎 | P0 | 2天 |
| Epic 4 | AI内容生成服务 | P0 | 1.5天 |
| Epic 5 | 商品发布与上架 | P0 | 1天 |
| Epic 6 | 用户界面与Dashboard | P0 | 1.5天 |
| Epic 7 | 可观测性与监控 | P1 | 0.5天 |

**总估算**: 8.5天 ≈ 2周（含缓冲）

---

## Epic 1: 项目基础架构与初始化

**Goal**: 建立项目基础架构，配置开发环境，实现配置管理。

### Story 1.1: 初始化项目代码结构

**As a** 开发者,  
**I want** 创建清晰的项目代码结构,  
**So that** 团队成员可以高效协作开发。

**Acceptance Criteria:**

**Given** 新项目需要初始化  
**When** 执行项目初始化脚本  
**Then** 生成以下目录结构:
```
/frontend          # React Web应用
/backend           # Node.js API服务
/shared            # 共享类型定义和工具
/docs              # 文档
/tests             # 测试文件
```
**And** 包含基础的README和开发文档

**Technical Notes:**
- Frontend: React + TypeScript + Vite
- Backend: Node.js + Express + TypeScript
- 使用npm workspaces管理monorepo

---

### Story 1.2: 配置管理实现

**As a** 开发者,  
**I want** 将配置外部化管理,  
**So that** 不同环境（开发/生产）使用不同配置而不修改代码。

**Acceptance Criteria:**

**Given** 应用需要连接外部服务  
**When** 应用启动时  
**Then** 从环境变量读取以下配置:
- Shopify API Token
- OpenAI API Key
- 数据库连接字符串
- 服务端口号
**And** 配置验证失败时应用不启动并给出明确错误

**NFR Mapping:**
- NFR-M05: 配置外部化

---

### Story 1.3: 日志与监控基础

**As a** 开发者,  
**I want** 实现结构化日志系统,  
**So that** 可以追踪系统运行状态和排查问题。

**Acceptance Criteria:**

**Given** 应用运行中  
**When** 记录日志时  
**Then** 输出JSON格式日志包含:
- timestamp (ISO 8601)
- level (INFO/WARN/ERROR)
- message
- trace_id (用于链路追踪)
- metadata

**And** 错误日志自动上报到Sentry

**NFR Mapping:**
- NFR-O01: 结构化日志
- NFR-O02: 错误监控

---

## Epic 2: Shopify集成与认证

**Goal**: 实现Shopify API集成，安全存储凭证，支持商品CRUD操作。

### Story 2.1: Shopify API认证模块

**As a** 系统,  
**I want** 安全存储和使用Shopify API凭证,  
**So that** 可以代表用户操作Shopify店铺。

**Acceptance Criteria:**

**Given** 用户提供了Shopify API Token  
**When** 系统需要调用Shopify API时  
**Then** 从加密存储中读取Token  
**And** 使用HTTPS发送请求到Shopify Admin API
**And** Token在日志中被脱敏处理

**Technical Notes:**
- Token加密存储：使用AES-256加密
- 环境变量：SHOPIFY_ACCESS_TOKEN
- API版本：2024-01或更新

**NFR Mapping:**
- NFR-S01: Token加密
- NFR-S02: HTTPS传输

---

### Story 2.2: 商品信息读取API

**As a** 用户,  
**I want** 从Shopify读取现有商品信息,  
**So that** 了解当前店铺状态。

**Acceptance Criteria:**

**Given** 已配置有效的Shopify Token  
**When** 调用获取商品列表API  
**Then** 返回店铺现有商品列表包含:
- 商品ID
- 标题
- 价格
- 库存状态
**And** 响应时间 < 2秒

**API Endpoint:**
```
GET /api/shopify/products
```

---

### Story 2.3: 商品创建API

**As a** 用户,  
**I want** 将商品信息发布到Shopify店铺,  
**So that** 商品可以在店铺中销售。

**Acceptance Criteria:**

**Given** 用户准备好了商品数据（标题、描述、价格、标签）  
**When** 调用创建商品API  
**Then** 商品成功创建到Shopify店铺  
**And** 返回创建的商品Shopify ID  
**And** 在Dashboard显示成功状态

**API Endpoint:**
```
POST /api/shopify/products
Body: { title, description, price, tags, images? }
```

**NFR Mapping:**
- NFR-P04: 发布操作 < 5分钟

---

## Epic 3: AI选品与定价引擎

**Goal**: 实现AI驱动的商品选品和智能定价功能，支持实时定价调整。

**覆盖FR**: FR1, FR2, FR3, FR5, FR6, FR7

### Story 3.1: 市场数据获取服务

**As a** 系统,  
**I want** 获取市场趋势和竞品数据,  
**So that** AI可以基于真实数据做出推荐。

**Acceptance Criteria:**

**Given** 用户指定了品类（如"家居用品"）  
**When** 系统需要选品数据时  
**Then** 从以下数据源获取信息:
- 公开电商平台趋势数据（通过API或爬虫）
- 社交媒体热度数据（可选）
- 或从用户上传的CSV/Excel读取

**And** 数据包含：商品名称、价格区间、销量估算、趋势方向

**Technical Notes:**
- MVP阶段先支持手动数据上传
- 预留第三方API集成接口

---

### Story 3.2: AI选品推荐引擎

**As a** 运营人员（小王）,  
**I want** 输入预算和品类后获取AI选品推荐,  
**So that** 知道应该卖什么商品。

**Acceptance Criteria:**

**Given** 用户输入了预算（如5000元）和品类（如"家居"）  
**When** 点击"获取推荐"按钮  
**Then** 10秒内显示Top 10推荐商品列表，每条包含:
- 商品名称
- 预估市场需求（高/中/低）
- 竞争程度（激烈/中等/蓝海）
- 预估利润率
- AI推荐理由（2-3句话）

**And** 推荐按综合得分排序

**Prompt Template (OpenAI):**
```
基于以下市场数据，为{品类}品类推荐{数量}个有潜力的商品：
预算：{预算}元
市场数据：{market_data}

请返回JSON格式：
{
  "recommendations": [
    {
      "name": "商品名称",
      "demand": "high|medium|low",
      "competition": "high|medium|low", 
      "profit_margin": "estimated_percentage",
      "reasoning": "推荐理由"
    }
  ]
}
```

**NFR Mapping:**
- NFR-P02: AI响应 < 10秒
- FR1, FR2, FR3

---

### Story 3.3: AI智能定价引擎

**As a** 运营人员,  
**I want** 输入成本后获取AI定价建议,  
**So that** 知道应该卖多少钱。

**Acceptance Criteria:**

**Given** 用户输入了商品成本（如35元）  
**When** 点击"智能定价"按钮  
**Then** 5秒内显示定价分析:
- 建议售价（如89元）
- 市场均价参考（如95元）
- 预计毛利率（如60%）
- 定价策略说明（如"略低于均价快速抢占市场"）

**And** 用户可调整售价实时查看利润变化

**Prompt Template:**
```
商品成本：{cost}元
市场均价：{market_avg}元
品类：{category}

请提供定价建议，返回JSON：
{
  "suggested_price": number,
  "market_average": number,
  "profit_margin": percentage,
  "strategy": "定价策略说明"
}
```

**NFR Mapping:**
- NFR-P03: AI响应 < 5秒
- FR5, FR6

---

### Story 3.4: 定价参数实时调整 (FR7)

**As a** 运营人员,  
**I want** 调整AI建议的售价并实时查看利润变化,  
**So that** 可以灵活控制定价策略。

**Acceptance Criteria:**

**Given** AI已生成定价建议（建议售价89元，成本35元）  
**When** 用户在输入框修改售价  
**Then** 实时计算并显示:
- 新售价
- 毛利润（售价 - 成本）
- 毛利率（利润/售价）
- 相对市场均价的竞争力变化

**And** 提供"恢复AI建议"按钮

**Example:**
```
成本: ¥35
建议售价: ¥89 (毛利率60%)

用户调整为: ¥99
→ 毛利润: ¥64 (毛利率65%)
→ 比市场均价高4%，竞争力: 中等
```

**NFR Mapping:**
- FR7: 调整定价参数，实时查看利润变化
- NFR-P03: 响应 < 5秒

---

## Epic 4: AI内容生成服务

**Goal**: 实现AI自动生成商品标题、描述和SEO标签。

### Story 4.1: AI商品标题生成

**As a** 运营人员,  
**I want** AI自动生成吸引人的商品标题,  
**So that** 不需要自己苦思冥想。

**Acceptance Criteria:**

**Given** 用户选中了某个商品  
**When** 点击"生成标题"按钮  
**Then** 3秒内生成3个可选标题，每个包含:
- 核心关键词
- 卖点描述
- 符合Shopify标题规范（<200字符）

**And** 用户可以选择使用或重新生成

**Prompt Template:**
```
商品名称：{product_name}
品类：{category}
目标受众：{target_audience}

请生成3个电商商品标题，要求：
1. 包含核心关键词（利于SEO）
2. 突出卖点和差异化
3. 长度适中（50-100字符）
4. 符合中文电商表达习惯

返回JSON数组
```

**NFR Mapping:**
- FR8

---

### Story 4.2: AI商品描述生成

**As a** 运营人员,  
**I want** AI自动生成商品详情描述,  
**So that** 商品页面内容专业且吸引人。

**Acceptance Criteria:**

**Given** 用户选中了商品并确认标题  
**When** 点击"生成描述"按钮  
**Then** 生成完整的商品描述包含:
- 开篇吸引句
- 产品特点和优势（3-5点）
- 使用场景说明
- 规格参数
- 结尾购买引导

**And** 描述长度200-400字
**And** 语气专业且吸引人

**Prompt Template:**
```
商品名称：{product_name}
标题：{title}
品类：{category}
目标用户：{audience}
卖点：{selling_points}

请生成商品描述，结构：
1. 开篇吸引（1-2句）
2. 产品特点（3-5点）
3. 使用场景
4. 规格参数
5. 购买引导

总字数200-400字
```

**NFR Mapping:**
- FR9

---

### Story 4.3: AI关键词标签生成

**As a** 运营人员,  
**I want** AI自动生成SEO关键词标签,  
**So that** 商品更容易被搜索到。

**Acceptance Criteria:**

**Given** 商品标题和描述已生成  
**When** 点击"生成标签"按钮  
**Then** 生成5-10个关键词标签，包含:
- 核心关键词（高搜索量）
- 长尾关键词（精准匹配）
- 品类关键词
- 场景关键词

**And** 标签符合Shopify标签规范

**NFR Mapping:**
- FR10

---

## Epic 5: 商品发布与上架

**Goal**: 实现完整的商品发布流程，包括编辑、预览和上架。

### Story 5.1: 商品信息编辑界面

**As a** 运营人员,  
**I want** 编辑AI生成的商品信息,  
**So that** 可以按需要调整内容。

**Acceptance Criteria:**

**Given** AI已生成商品信息（标题/描述/标签）  
**When** 在编辑界面  
**Then** 可以:
- 编辑标题（实时字符计数）
- 编辑描述（支持富文本或Markdown）
- 编辑/添加/删除标签
- 调整售价

**And** 编辑时有自动保存草稿功能

**NFR Mapping:**
- FR11

---

### Story 5.2: 商品发布流程

**As a** 运营人员,  
**I want** 一键将商品发布到Shopify,  
**So that** 商品可以在店铺中销售。

**Acceptance Criteria:**

**Given** 商品信息已编辑完成并通过验证  
**When** 点击"发布到Shopify"按钮  
**Then** 系统:
1. 验证所有必填字段
2. 调用Shopify API创建商品
3. 显示发布进度（加载状态）
4. 成功后显示商品Shopify链接
5. 失败时显示具体错误信息

**And** 发布过程 < 5分钟完成

**NFR Mapping:**
- FR13, FR14
- NFR-P04: 发布 < 5分钟

---

### Story 5.3: 发布历史与状态追踪

**As a** 运营人员,  
**I want** 查看商品发布历史记录,  
**So that** 了解哪些商品已上架。

**Acceptance Criteria:**

**Given** 用户已发布过商品  
**When** 查看Dashboard的"发布历史"  
**Then** 显示列表包含:
- 商品名称
- 发布时间
- 发布状态（成功/失败）
- Shopify商品链接
- 失败原因（如失败）

**And** 支持分页和搜索

---

## Epic 6: 用户界面与Dashboard

**Goal**: 构建用户友好的Web界面，支持完整操作流程。

### Story 6.1: 推荐列表页面

**As a** 运营人员（小王）,  
**I want** 查看AI推荐的商品列表,  
**So that** 选择合适的商品上架。

**Acceptance Criteria:**

**Given** AI已完成选品推荐  
**When** 进入Dashboard首页  
**Then** 显示推荐商品卡片列表，每张卡片包含:
- 商品名称
- 需求/竞争度可视化（图表或标签）
- 预估利润率
- "查看详情"按钮
- "快速上架"按钮

**And** 支持按利润率/需求度排序

**NFR Mapping:**
- FR17, FR18

---

### Story 6.2: 商品详情页面

**As a** 运营人员,  
**I want** 查看单个商品的详细分析,  
**So that** 了解为什么推荐这个商品。

**Acceptance Criteria:**

**Given** 用户在推荐列表页  
**When** 点击"查看详情"  
**Then** 显示详情页包含:
- 完整市场数据分析
- AI推荐理由详细说明
- 竞品价格对比
- "开始上架"按钮

**NFR Mapping:**
- FR18

---

### Story 6.3: 上架工作流界面

**As a** 运营人员,  
**I want** 在统一的界面完成从选品到上架的全流程,  
**So that** 不需要在不同页面切换。

**Acceptance Criteria:**

**Given** 用户决定上架某个商品  
**When** 进入上架工作流  
**Then** 显示步骤进度条:
1. 选品确认 ✓
2. 定价确认 → 显示AI建议，允许修改
3. 内容生成 → 生成标题/描述/标签
4. 内容编辑 → 编辑调整
5. 预览确认 → 预览最终效果
6. 发布上架 → 一键发布

**And** 可以在步骤间前进/后退
**And** 每步有自动保存

**NFR Mapping:**
- FR20: 全流程Web操作
- FR21: 加载状态显示

---

### Story 6.4: 基础Dashboard首页

**As a** 运营人员或主管,  
**I want** 在Dashboard查看今日操作统计,  
**So that** 了解团队工作效率。

**Acceptance Criteria:**

**Given** 用户登录系统  
**When** 进入Dashboard首页  
**Then** 显示统计卡片:
- 今日上架商品数
- 本周上架商品数
- AI推荐采纳率
- 平均上架时间

**And** 显示快捷操作入口:
- "开始选品"按钮
- "查看历史"按钮
- "上传数据"按钮

**NFR Mapping:**
- FR19

---

## Epic 7: 可观测性与监控 (P1)

**Goal**: 实现基础监控和告警，确保系统稳定运行。

### Story 7.1: 应用性能监控

**As a** 开发者,  
**I want** 监控关键API的响应时间,  
**So that** 及时发现性能问题。

**Acceptance Criteria:**

**Given** 应用运行中  
**When** API被调用时  
**Then** 记录以下指标:
- 响应时间（P50, P95, P99）
- 请求成功率
- 错误率

**And** 在Dashboard显示性能图表（简化版）

**NFR Mapping:**
- NFR-O03: 性能监控

---

### Story 7.2: 错误告警机制

**As a** 开发者,  
**I want** 系统异常时收到告警,  
**So that** 可以及时修复问题。

**Acceptance Criteria:**

**Given** 系统运行中  
**When** 发生以下情况时:
- API错误率 > 5%
- AI服务连续失败 > 3次
- Shopify API认证失败

**Then** 发送告警通知（邮件/Slack）
**And** 记录详细错误日志

**NFR Mapping:**
- NFR-O02: 错误监控
- NFR-R04: 服务降级

---

## Requirements Coverage Summary

| 类别 | 总数 | 已覆盖 | 覆盖率 |
|------|------|--------|--------|
| P0 FR | 18 | 18 | 100% |
| P1 FR | 7 | 5 | 71% |
| P0 NFR | 14 | 12 | 86% |
| P1 NFR | 13 | 5 | 38% |

**说明**: P1需求部分延后到Phase 2，MVP聚焦核心闭环。

---

## Development Sequence Recommendation

**Week 1: 基础能力搭建**
- Day 1-2: Epic 1 (架构) + Epic 2 (Shopify认证)
- Day 3-4: Epic 3 (AI选品定价)
- Day 5: Epic 4 (AI内容生成)

**Week 2: 用户体验完善**
- Day 6-7: Epic 5 (发布上架)
- Day 8-9: Epic 6 (Dashboard界面)
- Day 10: Epic 7 (监控) + 集成测试

**Key Milestones:**
- Day 5: AI能力可用（选品+定价+内容）
- Day 7: 完整上架流程跑通
- Day 10: MVP发布

---

*Generated from PRD: Shopify AI 运营助手 - 完整产品需求文档*
