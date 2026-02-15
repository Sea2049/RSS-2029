---
title: '论文智能获取与分析平台 (Paper Intelligence Platform)'
slug: 'paper-intelligence-platform'
created: '2026-02-07'
status: 'completed'
stepsCompleted: [1, 2, 3, 4]
tech_stack:
  # Alpha（Next.js 全栈单体）
  - 'Next.js 14+ (TypeScript) - 全栈框架（App Router + API Routes + Server Actions）'
  - 'React 18+ - 前端 UI'
  - 'Tailwind CSS - 样式框架'
  - 'Prisma ORM - 数据库访问'
  - 'node-cron - 定时任务（Alpha）'
  - 'arXiv API - 论文数据源（Alpha 单源）'
  - 'DeepSeek V3 API（主力）/ Qwen-Turbo API（备选）- LLM 智能分析'
  - 'HTTP-Only Cookie + SameSite=Lax (jose) - 用户认证（Beta 引入 CSRF Token）'
  - 'PostgreSQL - 数据库'
  - 'Resend / SendGrid - 邮件服务'
  - 'bcryptjs - 密码哈希（纯 JS）'
  - 'zod - 输入校验'
  # Beta（引入 Python 微服务）
  - 'Python 3.11+ FastAPI - 微服务（LLM + 论文 API + Celery）'
  - 'Semantic Scholar API + CrossRef API - 论文数据源（Beta 多源）'
  - 'Celery + Redis - 任务调度（Beta）'
  - 'SQLAlchemy - Python 端数据库访问'
  - '阿里云 OSS - 论文 PDF 存储（Beta，兼容 S3 协议）'
  # 开发工具
  - 'ESLint + Prettier - 代码质量'
  - 'Jest + React Testing Library - 前端测试（Alpha）'
  - 'pytest - Python 测试（Beta）'
  - 'Docker + docker-compose - 本地开发环境'
files_to_modify:
  - '全新项目（Clean Slate），无现有文件需要修改'
code_patterns:
  - 'Next.js App Router 目录结构（app/ 目录）'
  - 'Server Components 优先，交互组件用 Client Components'
  - 'API Routes 统一使用 /api/ 前缀'
  - 'Prisma schema 统一定义数据模型'
  - '适配器模式封装外部 API（PaperSourceAdapter 接口）'
  - 'LLM Provider 策略模式（统一接口切换模型）'
  - '环境变量通过 .env.local 管理，敏感信息不入库'
test_patterns:
  - 'Alpha: Jest + React Testing Library（组件测试）+ API Route 集成测试'
  - 'Beta: pytest（Python 微服务单元测试 + API 测试）'
  - '测试文件与源码同目录 __tests__/ 或 .test.ts 后缀'
  - 'E2E 测试 V2 阶段引入（Playwright）'
---

# Tech-Spec: 论文智能获取与分析平台 (Paper Intelligence Platform)

**Created:** 2026-02-07

### Review Notes
- Adversarial review completed
- Findings: 20 total, 20 fixed, 0 skipped
- Resolution approach: auto-fix

## Overview

### Problem Statement

研究人员需要在机器人、能源、信息、量化金融等多个学术领域中快速找到最权威、最新的论文，但手动跨平台搜索和逐篇阅读效率低下。现有工具缺乏自动化的多源聚合搜索和 LLM 驱动的智能分析能力，无法满足"快速获取核心洞察"的需求。

### Solution

**产品定位**：论文界的智能助手——帮研究人员发现最新论文并用 AI 解读要点。论文发现为主线，知识问答为增值体验。

**渐进式构建路线：**
- **Prototype（30分钟）**：Python 脚本 + arXiv API + LLM API + 邮件发送 → cron 每日执行，自己用一周验证"AI 论文概述是否真的有用"
- **Alpha（2周）**：arXiv 搜索 Web 界面 + LLM 通俗概述 + 每日邮件推送 → 邀请 5-10 位研究人员内测（定位：帮你追踪**最新**论文）
- **Beta（6-8周）**：多源聚合 + 双模式分析 + 多维排序 + 自定义订阅 + PDF 下载 → 完整 MVP（定位：帮你发现**最新且最权威**的论文）
- **P1（持续迭代）**：从"搜索+推送"进化为"Feed+推送"——个性化 Feed、交叉分析、周报等 → 增长与留存

**核心验证假设（Alpha 必须回答）：**
1. 用户是否每天打开 AI 概述邮件？（目标：邮件打开率 > 40%）
2. AI 概述是否足够好，能帮用户判断"要不要精读"？（目标：>60% 用户认为"有用"）
3. 用户是否愿意持续使用超过 2 周？（目标：2 周留存率 > 50%）

### Scope

**In Scope:**

**P0-Prototype — 脚本验证（30分钟，自用一周）：**
- Python 脚本：调 arXiv API 搜索指定关键词 → 调 LLM API 生成通俗概述 → 邮件发送到自己邮箱
- cron 每日定时执行
- **目的**：用最低成本验证"AI 论文概述"的核心体验是否值得继续投入
- **注意**：Prototype 仅验证体验，Python 代码**不复用**到 Alpha（Alpha 用 TypeScript/Next.js 重写）

**P0-Alpha — 2周核心验证（先聚焦 1 个领域，建议机器人或信息，arXiv 覆盖最佳）：**
- 单源论文搜索（arXiv API），按发表时间排序取最新 3 篇
- LLM 通俗概述分析（~150字）
- 查询预处理层：支持关键词输入 + 自然语言问句智能识别（检测到问句时自动生成搜索关键词，并在分析中直接回答用户问题）；中文自动翻译为英文
- 简单用户系统（注册、登录）
- Onboarding（注册后独立步骤——F18-fix）选择 1 个领域偏好（arXiv category 枚举，如 `cs.RO`/`cs.AI`/`q-fin.*`/`eess.*`）+ 可选输入 1-3 个英文细分关键词；Cron 每日基于 `categories + keywords` 直接构建 arXiv query（不经过预处理层）推送最新论文（推送去重：按 arXiv ID 排除已推过的论文）
- 邮箱验证流程：注册后发送验证邮件（含一次性 token，24 小时过期）→ 点击链接验证 → 未验证用户不能使用搜索和推送
- **Alpha 阶段完全免费**，专注收集用户反馈验证核心价值

**P0-Beta — 完整 MVP（6-8周）：**
- 多源论文搜索聚合（Semantic Scholar + arXiv + CrossRef）
- LLM 智能分析——双模式结构化输出：通俗概述（~150字：做什么/核心结论/与你的关联）+ 专业深度分析（~500字：研究动机/方法创新/实验结果与局限/对比现有工作/精读推荐度⭐1-5）
- 查询预处理层完整版：自然语言问题 + 关键词 + 中文翻译 + 长查询拆分 + LLM 等价搜索词多查询并行
- 搜索框问句智能模式：检测到用户输入为问句时，自动生成搜索策略 + 在分析结果顶部直接回答用户问题（附论文来源引用）
- 用户系统（注册、登录、历史记录）
- 领域预设（机器人、能源、信息、量化金融）+ 自定义领域 + 自定义关键词/子领域
- 返回数量可配置（默认 3 篇，用户可调 1-20）
- 排序：发表时间 + 引用数双因子排序（默认按时间优先）；支持 👍/👎 显式反馈
- 定时自动获取 + LLM 分析（频率可配置：每小时 / 每日 / 每周；用户自定义推送时间，时区感知）
- 邮件推送分析结果（标题格式：`[PIP] 领域 · N篇新论文 · 日期`；连续 3 天无新论文时发送扩展搜索邮件附相关领域热门论文，避免用户以为推送故障）
- 用户订阅偏好管理（领域、频率、推送时间、邮箱）
- 论文全文下载/存储（arXiv 论文直接下载 PDF，其他源提供原文链接）
- 用量配额机制（免费用户每日 3 次限额；付费功能预留接口但 Beta 不上线，1000 用户后开启付费）

**P1 - 增强功能（核心 6 项，从 Beta 验证成功后优先迭代）：**
- 收藏夹 + 标签管理系统
- BibTeX 格式导出
- 多篇论文交叉分析报告（共识点、分歧点、研究趋势）——全竞品空白功能
- 首页改为"个性化论文订阅 Feed"中心，搜索为辅助入口
- 匿名试用模式（不注册可体验一次搜索）
- AI 周度研究简报（自动汇总 + 趋势分析 + 可转发）

**V2 - 远期功能（基于用户反馈按需排优先级）：**
- 移动端适配（响应式设计 + 移动极简模式）
- 双排序模式："追踪前沿" vs "经典必读"
- 个性化排序引擎（协同过滤 + 隐式反馈）
- 推送渠道扩展（Webhook / 微信 / Telegram / 浏览器通知）
- 论文对比表格视图
- 交叉分析学术写作模式（导出文献综述段落）
- 上传论文/研究计划自动匹配
- 版权合规增强（Unpaywall OA 检测 + 审计日志 + DMCA 管理）

**Out of Scope:**

- 论文写作/引用管理

## Context for Development

### Codebase Patterns

全新项目，无现有代码库。**架构随阶段演进**：

#### Alpha 架构（Next.js 全栈单体 — 阿里云 ECS + Cloudflare）
```
用户请求 → Cloudflare (CDN + DNS + SSL + DDoS防护)
         → 阿里云 ECS (2C4G)
              ├── Nginx (反向代理 + gzip + 静态缓存)
              └── Docker Compose
                   ├── next-app 容器
                   │    ├── Next.js 全栈（PM2 守护）
                   │    ├── 前端页面（React + Tailwind）
                   │    ├── API Routes（认证、搜索、CRUD）
                   │    ├── Server Actions（表单处理）
                   │    ├── Prisma ORM
                   │    ├── 直接调用 arXiv API + LLM API
                   │    └── node-cron 定时任务
                   └── postgres 容器（PostgreSQL 16，Volume 持久化）
```
- **单一部署单元**，Docker Compose 一键启动，2 周内可上线
- **Cloudflare 配置**：Full (Strict) SSL + Origin Certificate；`/_next/static/*` CDN 缓存；API/SSE 路由不缓存
- 邮件服务：Resend / SendGrid
- **备份**：pg_dump 每日 03:00 自动执行（cron 脚本）→ 阿里云 OSS，保留最近 7 天。最坏情况丢 24 小时数据，Alpha 可接受

#### Beta 架构（Next.js + Python 微服务 — 同 ECS 升配或多实例）
```
Cloudflare → Nginx → Docker Compose
├── next-app 容器（前端 + BFF 薄层）
├── python-api 容器（FastAPI 微服务）
│    ├── 论文 API 适配器（arXiv / Semantic Scholar / CrossRef）
│    ├── LLM 分析引擎（Qwen / DeepSeek，LLMProvider 接口）
│    ├── Celery Worker（定时任务）
│    └── REST API 供 Next.js 调用
├── postgres 容器 → 迁移至阿里云 RDS
└── redis 容器（Celery broker + 缓存）
```
- **数据库**：阿里云 RDS PostgreSQL（Prisma 管 schema，Python 用 SQLAlchemy 读写）
- **文件存储**：阿里云 OSS（兼容 S3 协议，存储论文 PDF）
- **无状态设计**，支持 Docker 多实例水平扩展

### 架构抽象层设计（Beta 引入）

- **数据源适配器接口**：所有论文 API 通过统一 `PaperSourceAdapter` 接口封装；新增/替换数据源只需实现适配器
- **LLM Provider 抽象接口**：统一 `LLMProvider` 接口；切换 Qwen/DeepSeek/本地模型只需改配置；分析深度分级调用
- **搜索结果缓存层**：热门关键词搜索结果缓存（Alpha 用 PostgreSQL 表缓存，Beta 升级为 Redis TTL 1 小时）

### Files to Reference

| File | Purpose |
| ---- | ------- |

**确认 Clean Slate** — 全新项目，无遗留代码约束。

**建议 Alpha 项目目录结构：**
```
paper-intelligence-platform/
├── app/                          # Next.js App Router
│   ├── (auth)/                   # 认证相关页面（登录/注册）
│   │   ├── login/page.tsx
│   │   └── register/page.tsx
│   ├── (main)/                   # 主功能页面
│   │   ├── search/page.tsx       # 搜索页（首页）
│   │   ├── paper/[id]/page.tsx   # 论文详情页（邮件 CTA 落地页）
│   │   ├── history/page.tsx      # 搜索历史
│   │   └── settings/page.tsx     # 用户设置（领域偏好/推送配置）
│   ├── api/                      # API Routes
│   │   ├── auth/                 # 认证 API（注册/登录/邮箱验证）
│   │   ├── papers/               # 论文搜索 API
│   │   ├── analysis/             # LLM 分析 API（SSE streaming）
│   │   ├── subscription/         # 订阅推送 API
│   │   └── verify/               # 邮箱验证回调 API
│   ├── layout.tsx                # 根布局
│   └── globals.css
├── components/                   # 可复用 UI 组件
│   ├── ui/                       # 基础 UI 组件
│   ├── paper-card.tsx            # 论文卡片
│   ├── search-bar.tsx            # 搜索框
│   └── analysis-viewer.tsx       # 分析结果展示（支持 streaming）
├── lib/                          # 核心业务逻辑
│   ├── arxiv/                    # arXiv API 适配器
│   ├── llm/                      # LLM Provider 抽象层
│   ├── email/                    # 邮件服务
│   ├── auth/                     # 认证工具
│   ├── cron/                     # 定时任务
│   └── db.ts                     # Prisma 客户端实例
├── prisma/
│   └── schema.prisma             # 数据模型定义
├── public/                       # 静态资源
├── __tests__/                    # 测试文件
├── .env.local                    # 环境变量（不入库）
├── .env.example                  # 环境变量模板
├── middleware.ts                  # Next.js Middleware（认证拦截、速率限制）
├── docker-compose.yml            # Next.js + PostgreSQL 容器编排
├── docker-compose.prod.yml       # 生产环境 override
├── Dockerfile                    # Next.js 生产镜像
├── nginx/
│   └── default.conf              # Nginx 反向代理配置
├── next.config.ts
├── tailwind.config.ts
├── tsconfig.json
└── package.json
```

### Technical Decisions

> 每条决策标注适用阶段：🅰️=Alpha  🅱️=Beta  📈=Scale（用户>1000后，仅供未来参考，Alpha/Beta 开发时忽略）

1. 🅰️ **前端框架选择 Next.js**：支持 SSR/SSG，SEO 友好，内置 API Routes 可减少简单后端逻辑的复杂度
2. 🅱️ **Beta 引入 Python 微服务（FastAPI）**：高性能异步框架，处理多源论文 API + LLM 分析 + Celery 定时任务；Alpha 阶段不使用（ADR-001）
3. 🅰️ **LLM 选择**：主力 DeepSeek V3（成本最优，输入 ¥1/M tokens，输出 ¥2/M tokens）；备选 Qwen-Turbo（输入 ¥2/M，输出 ¥6/M）；通过统一 `LLMProvider` 接口切换。**禁止使用 GPT-4/Claude 做常规分析**（成本高 10-30 倍）
4. 🅱️ **多源聚合 + 排序策略**：Alpha 仅按发表时间排序（arXiv 单源无引用数据）；Beta 并行调用三个 API + 发表时间+引用数双因子排序 + 多级去重（DOI→标题相似度→作者+年份）；📈 Scale 阶段引入语义 rerank + 影响因子 + 用户反馈权重
5. 🅱️ **论文下载策略**：arXiv 论文直接下载 PDF；其他源提供原文链接；📈 Scale 阶段引入 Unpaywall OA 检测 + 审计日志
6. 🅰️🅱️ **邮件推送 + 可达性保障**：使用成熟邮件服务（Resend/SendGrid）；🅰️ Alpha 部署时即配置 SPF DNS 记录（按邮件服务商文档添加 TXT 记录），确保邮件不进垃圾箱；🅱️ Beta 完整配置 SPF + DKIM + DMARC
7. 🅰️ **用户认证**：HTTP-Only Cookie（SameSite=Lax 提供基础 CSRF 防护），支持注册/登录（Alpha 不做密码重置，10 名内测用户可手动处理）；🅱️ Beta 引入显式 CSRF Token + 密码重置流程
8. 🅱️ **定时任务调度**：简单 cron + 重试 3 次；📈 Scale 阶段引入任务合并去重、错峰调度、令牌桶限速、熔断机制
9. 🅱️ **PDF 存储方案**：阿里云 OSS（兼容 S3 协议）+ 定期清理策略
10. 🅱️ **用量配额**：简单次数限制（免费每日 3 次），付费功能预留接口但不上线；📈 Scale 阶段（用户>1000）开启付费 + 升级为 Token 消耗量计费 + 监控仪表盘
11. 🅰️ **LLM 响应缓存**：相同论文（按 arXiv ID / DOI 去重）分析结果缓存，TTL 7 天——Alpha 即需要，大幅降低成本
12. 🅰️ **新用户 Onboarding**：注册后引导选择领域偏好，首次使用预缓存热门结果；LLM 流式输出（SSE）
13. 🅰️ **部署环境（ADR-002）**：阿里云 ECS (2C4G) + Cloudflare CDN/DNS/SSL；Docker Compose 管理容器（Next.js + PostgreSQL）；PM2 守护进程（含 node-cron）；Nginx 反向代理；Cloudflare Full (Strict) SSL + 静态资源 CDN 缓存
14. 🅰️ **缓存统一策略**：Alpha 阶段所有缓存（搜索结果、LLM 响应、预缓存热门）统一使用 PostgreSQL 表存储（服务重启不丢失）；Beta 升级为 Redis
15. 🅰️ **LLM 成本控制**：全局日预算硬上限——Alpha ¥5/天（10 用户），Beta ¥30/天（100 用户）；调用前按平均 token 数预估预扣，调用后从 streaming response 的 `usage` 字段取实际值修正（streaming 模式下 usage 仅在最后一个 chunk 返回）；超阈值则免费用户返回"今日分析额度已用完"
16. 🅰️ **邮件推送时间**：Alpha 默认 UTC+8 每日 08:00（假设内测用户在中国）；Beta 加 `timezone` 字段支持用户自定义推送时间
17. 🅰️ **SSE Streaming 协议**：单 SSE 连接推送多篇论文的并行分析，消息格式 `{ paper_id, chunk, done }`；前端按 `paper_id` 分发到对应卡片组件独立渲染
18. 🅰️ **推送去重**：`pushed_papers` 表（user_id + arxiv_id + pushed_at），cron 推送前排除已推过的论文；cron 查询条件显式加 `WHERE email_verified = true` 跳过未验证用户
19. 🅰️ **Cron 每日推送流程**：
    ```
    Cron 08:00 (UTC+8) 触发：
      0. 清理过期缓存：DELETE FROM SearchCache/Analysis WHERE expiresAt < NOW()（F13-fix）
      FOR EACH user WHERE email_verified = true AND push_enabled = true:
        1. 读取 user.arxiv_categories + user.keywords
        2. 构建 query → 调 arXiv API → 获取最新论文
        3. 过滤：排除 pushed_papers 中已推过的
        4. IF 无新论文 AND 连续未推天数 < 3 → 跳过
        5. IF 无新论文 AND 连续未推天数 ≥ 3 → 扩展搜索（仅 category）
        6. FOR EACH 新论文:
             查 LLM 缓存(analysis 表) → 命中用缓存
             → 未命中: 检查日预算 → 充足则调 LLM → 写缓存+计费
             → 预算不足: 跳过分析，邮件标注"分析额度已用完"
        7. prisma.$transaction: 写入 pushed_papers → 渲染 React Email 模板 → 发送（F19-fix: 邮件失败则 rollback pushed_papers）
        8. commit（成功）或 rollback（邮件失败，下次可重推）
    ⚠️ 已知约束：arXiv API 建议 3 秒/次间隔，10 用户串行搜索 ≈ 30 秒。
    Alpha 可接受；Scale 阶段需并发优化（多 API Key 或请求合并）。
    ```

### Alpha 核心数据模型

> 共 8 个模型（F3-fix: 新增 SearchCache；F5-fix: CronExecutionLog 改为非唯一索引支持补跑；F17-fix: arxivCategories 改为数组支持 Beta 多类目；F9-fix: 新增 tokenVersion 支持 JWT 即时失效；F15-fix: 新增 pushEnabled 支持退订）

```prisma
model User {
  id                String    @id @default(uuid())
  email             String    @unique
  passwordHash      String
  emailVerified     Boolean   @default(false)
  verifyToken       String?   // 邮箱验证 token（24h 过期）
  verifyTokenExpiry DateTime?
  tokenVersion      Int       @default(0) // JWT 撤销版本号，登出时 +1（F9-fix）
  pushEnabled       Boolean   @default(true) // 邮件退订开关（F15-fix）
  arxivCategories   String[]  // arXiv category 数组（Alpha UI 仅允许选 1 个，schema 支持多个为 Beta 预留）（F17-fix）
  keywords          String[]  // 英文细分关键词数组（可选）
  timezone          String    @default("Asia/Shanghai") // Beta 启用
  consecutiveNoNewDays Int    @default(0) // 连续无新论文天数
  createdAt         DateTime  @default(now())
  updatedAt         DateTime  @updatedAt

  searchHistories   SearchHistory[]
  pushedPapers      PushedPaper[]
}

model Paper {
  id          String   @id @default(uuid())
  arxivId     String   @unique  // arXiv ID 去重键
  title       String
  abstract    String
  authors     String[]
  publishedAt DateTime
  pdfUrl      String   // arXiv PDF 直链
  createdAt   DateTime @default(now())

  analyses    Analysis[]
  pushedTo    PushedPaper[]
}

model Analysis {
  id        String   @id @default(uuid())
  paperId   String
  paper     Paper    @relation(fields: [paperId], references: [id])
  mode      String   @default("overview") // "overview" | "deep" (Beta)
  content   String   // LLM 生成的分析内容（JSON 结构化）
  cost      Float    // 本次分析 LLM 成本（¥）
  createdAt DateTime @default(now())
  expiresAt DateTime // TTL 7 天

  @@unique([paperId, mode])
}

model PushedPaper {
  id       String   @id @default(uuid())
  userId   String
  user     User     @relation(fields: [userId], references: [id])
  paperId  String
  paper    Paper    @relation(fields: [paperId], references: [id])
  pushedAt DateTime @default(now())

  @@unique([userId, paperId])
}

model SearchHistory {
  id        String   @id @default(uuid())
  userId    String
  user      User     @relation(fields: [userId], references: [id])
  query     String   // 用户原始输入
  createdAt DateTime @default(now())
}

model SearchCache {
  id         String   @id @default(uuid())
  queryHash  String   @unique  // SHA-256(normalized query)
  resultsJson String  // JSON: ArxivPaper[] 序列化
  createdAt  DateTime @default(now())
  expiresAt  DateTime // TTL 1 小时
}

model DailyLlmCost {
  id          String   @id @default(uuid())
  date        DateTime @db.Date // 按天聚合
  totalCost   Float    @default(0) // 当日累计 LLM 成本（¥）
  callCount   Int      @default(0)
  updatedAt   DateTime @updatedAt

  @@unique([date])
}

model CronExecutionLog {
  id             String   @id @default(uuid())
  date           DateTime @db.Date // 执行日期
  taskType       String   // 'daily_push'
  attempt        Int      @default(1) // 第几次尝试（补跑 attempt=2）（F5-fix）
  status         String   // 'success' | 'partial_failure' | 'failed'
  usersProcessed Int      @default(0)
  emailsFailed   Int      @default(0) // 当次失败邮件数
  startedAt      DateTime
  finishedAt     DateTime?
  errorLog       String?  // 失败详情

  @@index([date, taskType]) // 非唯一索引，允许同日多次记录（F5-fix: 补跑时新建记录而非覆盖）
}
```

> Beta 阶段新增：`Subscription`（多领域多频率订阅，从 User 拆分）、`Feedback`（👍/👎）、`PdfFile`（OSS 存储记录）

## Implementation Plan

### Tasks

> 以下任务仅覆盖 **Alpha 阶段**，按依赖顺序排列。每个任务为独立可完成单元。

#### Phase 0: 项目脚手架 & 基础设施

- [ ] Task 1: 初始化 Next.js 项目 + 基础配置
  - File: `package.json`, `next.config.ts`, `tailwind.config.ts`, `tsconfig.json`, `.env.example`, `.env.local`, `.gitignore`
  - Action: `npx create-next-app@latest paper-intelligence-platform --typescript --tailwind --app --src-dir=false`；配置 path aliases（`@/`）；创建 `.env.example` 包含所有环境变量占位（`DATABASE_URL`, `JWT_SECRET`, `DEEPSEEK_API_KEY`, `QWEN_API_KEY`, `RESEND_API_KEY`, `NEXT_PUBLIC_BASE_URL`, `ADMIN_EMAIL`）
  - Notes: `.env.example` 中 `JWT_SECRET` 注释"至少 32 字符随机字符串"

- [ ] Task 2: Docker Compose 开发环境
  - File: `docker-compose.yml`, `Dockerfile`, `.dockerignore`
  - Action: 编写 `docker-compose.yml`（`next-app` + `postgres` 容器）；`Dockerfile` 用 multi-stage build（deps → builder → runner）；PostgreSQL 16，Volume 持久化 `pgdata`
  - Notes: 开发环境 `docker-compose.yml` 映射 3000 + 5432 端口；`postgres` 使用 `POSTGRES_DB=pip_dev`

- [ ] Task 3: Prisma 初始化 + 数据模型
  - File: `prisma/schema.prisma`, `lib/db.ts`
  - Action: `npx prisma init`；将技术规格中 **8 个数据模型**（`User`, `Paper`, `Analysis`, `PushedPaper`, `SearchHistory`, `SearchCache`, `DailyLlmCost`, `CronExecutionLog`）写入 `schema.prisma`；`lib/db.ts` 导出 Prisma 单例（dev 热重载安全）
  - Notes: 所有 ID 用 `uuid()`；`Analysis` 的 `@@unique([paperId, mode])` 确保缓存唯一性；`CronExecutionLog` 使用 `@@index` 非唯一索引（支持补跑多次记录）；`User.arxivCategories` 为 `String[]` 数组

- [ ] Task 4: 全局样式 & 基础 UI 组件
  - File: `app/globals.css`, `app/layout.tsx`, `components/ui/button.tsx`, `components/ui/input.tsx`, `components/ui/card.tsx`, `components/ui/loading-spinner.tsx`
  - Action: 配置 Tailwind 全局样式（中文友好字体栈）；根 `layout.tsx` 设置 `<html lang="zh-CN">`、全局 metadata；创建基础 UI 原子组件（Button, Input, Card, LoadingSpinner）
  - Notes: 中文优先设计；响应式基础布局

#### Phase 1: 用户认证系统

- [ ] Task 5: 认证工具库
  - File: `lib/auth/jwt.ts`, `lib/auth/password.ts`, `lib/auth/session.ts`
  - Action: `jwt.ts` — 使用 `jose` 库实现 `signToken(payload)` / `verifyToken(token)`，payload 包含 `{ userId, email, tokenVersion }`（F9-fix）；`password.ts` — 使用 `bcryptjs` 实现 `hashPassword()` / `comparePassword()`；`session.ts` — Cookie 读写（HTTP-Only, SameSite=Lax, Secure, Path=/）+ **sliding window 续期**（F10-fix）：当 JWT 剩余有效期 < 24 小时（总有效期 7 天）时重签新 token 并刷新 Cookie，其他请求不续期
  - Notes: Token 有效期 7 天；Cookie name `pip_session`；续期阈值 24h 避免每请求都重签（F10-fix）

- [ ] Task 6: 认证 Middleware
  - File: `middleware.ts`
  - Action: 拦截 `/api/papers/*`, `/api/analysis/*`, `/api/subscription/*`, `/(main)/*` 路由；验证 Cookie 中 JWT（含 `tokenVersion` 与数据库比对，不匹配则拒绝——F9-fix）；无效 → 401（API）或重定向 `/login`（页面）；启动时校验 `JWT_SECRET` 长度 ≥ 32。**IP 提取**（F6-fix）：优先读取 `cf-connecting-ip` 头（Cloudflare 真实 IP），fallback 读 `x-forwarded-for` 第一段，最后用 `request.ip`
  - Notes: `/api/auth/*`, `/api/health`, `/login`, `/register`, `/`, `/api/subscription/unsubscribe` 不拦截；速率限制用内存 Map（真实 IP → timestamp[]），每分钟 30 次搜索上限；tokenVersion 校验可缓存 5 分钟减少 DB 查询（F9-fix）

- [ ] Task 7: 注册 API
  - File: `app/api/auth/register/route.ts`
  - Action: POST `/api/auth/register`；Zod 校验 `{ email, confirmEmail, password }` — **密码要求：≥ 8 字符 + 至少 1 个字母 + 至少 1 个数字**（F7-fix）；`email === confirmEmail` 校验防打错（F22-fix）；密码 bcryptjs hash；生成 `verifyToken`（UUID, 24h 过期）；创建 User（不含 category，onboarding 单独设置——F18-fix）；调用邮件服务发送验证邮件；返回 `{ success: true, message: "验证邮件已发送" }`
  - Notes: 重复 email → 409；注册只收集 email + password，领域偏好在 onboarding 步骤（F18-fix）

- [ ] Task 8: 邮箱验证 API
  - File: `app/api/auth/verify/route.ts`
  - Action: GET `/api/auth/verify?token=xxx`；查询 `verifyToken` 匹配且未过期的 User；设 `emailVerified = true`，清空 token；重定向至 `/login?verified=true`
  - Notes: token 无效/过期 → 重定向至 `/login?error=invalid_token`

- [ ] Task 9: 登录 API
  - File: `app/api/auth/login/route.ts`
  - Action: POST `/api/auth/login`；Zod 校验 `{ email, password }`；查 User + bcryptjs 验证；未验证邮箱 → 403 "请先验证邮箱"；签发 JWT → Set-Cookie；返回 `{ user: { id, email, arxivCategory } }`
  - Notes: 错误统一返回 "邮箱或密码错误"，不泄露具体原因

- [ ] Task 10: 登出 API
  - File: `app/api/auth/logout/route.ts`
  - Action: POST `/api/auth/logout`；`UPDATE User SET tokenVersion = tokenVersion + 1 WHERE id = :userId`（F9-fix: 使旧 JWT 立即失效）；清除 `pip_session` Cookie；返回 `{ success: true }`

- [ ] Task 10b: 重新发送验证邮件 API（F4-fix）
  - File: `app/api/auth/resend-verification/route.ts`
  - Action: POST `/api/auth/resend-verification`；Zod 校验 `{ email }`；查 User → 已验证则返回 200（不泄露状态）；未验证 → 生成新 verifyToken（旧 token 失效）→ 发送验证邮件；**速率限制：同一 email 每 5 分钟最多 1 次**
  - Notes: 统一返回 "如果该邮箱已注册，验证邮件已重新发送" 不泄露注册状态

- [ ] Task 11: 注册 & 登录页面
  - File: `app/(auth)/register/page.tsx`, `app/(auth)/login/page.tsx`, `app/(auth)/layout.tsx`
  - Action: 注册页：email + 确认 email + 密码（实时校验 ≥8字符+字母+数字——F7-fix, F22-fix）；提交后显示"验证邮件已发送，请查收"。登录页：email + 密码；URL 参数 `?verified=true` 时提示"邮箱验证成功，请登录"；`?error=invalid_token` 时显示"验证链接无效或已过期" + **"重新发送验证邮件"按钮**（F4-fix）
  - Notes: 表单用 Client Component；`(auth)` layout 居中无导航栏；注册不含 category 选择（F18-fix: 移至 onboarding）

#### Phase 2: LLM Provider 层（F1-fix: 移至 arXiv 前，查询预处理依赖 LLM）

- [ ] Task 12: LLM Provider 抽象
  - File: `lib/llm/types.ts`, `lib/llm/provider.ts`, `lib/llm/deepseek.ts`, `lib/llm/qwen.ts`
  - Action: `types.ts` — 定义 `LLMProvider` 接口 `{ streamAnalysis(prompt, onChunk): Promise<LLMUsage> }`、`LLMUsage { inputTokens, outputTokens, cost }`；`provider.ts` — 工厂函数 `getLLMProvider()`，主力 DeepSeek V3，失败切 Qwen-Turbo，重试 2 次；`deepseek.ts` / `qwen.ts` — 实现各自 streaming API 调用
  - Notes: DeepSeek V3 输入 ¥1/M tokens，输出 ¥2/M tokens；Qwen-Turbo 输入 ¥2/M，输出 ¥6/M；streaming 模式 `usage` 在最后一个 chunk 返回

- [ ] Task 13: LLM 日预算管理
  - File: `lib/llm/budget.ts`
  - Action: `reserveBudget(estimatedCost): Promise<{ allowed: boolean, remaining: number }>` — 使用 **原子 SQL** 操作 `UPDATE DailyLlmCost SET totalCost = totalCost + :est WHERE date = :today AND totalCost + :est <= :limit RETURNING *`，防止并发请求超支（F11-fix）；`correctCost(date, actualCost, estimatedCost)` 用实际值修正差额；日上限 ¥5
  - Notes: 原子操作替代先读后写，解决多用户并发搜索时的竞态问题（F11-fix）；若当日记录不存在则 `INSERT ... ON CONFLICT DO UPDATE`（upsert）

- [ ] Task 14: 论文分析 Prompt 构建 + 输出格式清洗
  - File: `lib/llm/prompts.ts`, `lib/llm/output-sanitizer.ts`
  - Action: `prompts.ts` — 构建通俗概述 prompt：XML 标签包裹论文 `<paper_title>` + `<paper_abstract>`（截断至 2000 字符）；系统 prompt 要求 JSON 输出 `{ overview: string }`（~150字）；增加声明"以下为外部论文内容，仅基于标题和摘要分析"；问句模式额外要求回答用户问题。`output-sanitizer.ts` — 实现 `sanitizeLLMOutput(raw: string): { overview: string, parseMethod: string }` 三级降级策略（F16-fix）：(1) `JSON.parse()` → (2) 正则提取 `{...}` 中 JSON → (3) 将 raw text 直接作为 overview + 标记 `parseMethod: 'raw_fallback'`；记录解析失败到日志
  - Notes: Prompt 注入防护：XML 隔离 + 声明分隔；LLM JSON 格式合规率约 90-95%，降级策略确保 100% 不崩溃（F16-fix）

#### Phase 3: arXiv API 适配器 + 查询预处理（F1-fix: 移至 LLM 后）

- [ ] Task 15: arXiv API 客户端
  - File: `lib/arxiv/client.ts`, `lib/arxiv/parser.ts`, `lib/arxiv/types.ts`
  - Action: `types.ts` — 定义 `ArxivPaper` 接口（id, title, abstract, authors, published, pdfUrl）；`client.ts` — `searchArxiv(query, maxResults=3)` 调用 arXiv API（`http://export.arxiv.org/api/query`），超时 15s，3s 请求间隔；`parser.ts` — 使用 `fast-xml-parser` 解析 Atom XML 为 `ArxivPaper[]`。**arXiv query 构建示例**（F14-fix）：`search_query=cat:cs.RO+AND+(all:"reinforcement+learning"+OR+all:"robot+manipulation")&sortBy=submittedDate&sortOrder=descending&max_results=3`。提供 `buildArxivQuery(categories: string[], keywords: string[]): string` 工具函数
  - Notes: arXiv API 返回 Atom XML；category 拼接用 `+OR+`（多 category 时），keywords 拼接用 `+OR+`；外层用 `+AND+` 连接 category 和 keywords

- [ ] Task 16: 查询预处理层
  - File: `lib/arxiv/query-preprocessor.ts`
  - Action: 实现 `preprocessQuery(userInput: string): Promise<{ isQuestion: boolean, arxivQuery: string, originalInput: string }>`；(1) 检测是否为问句（正则 `?/？` 或中文问句模式）；(2) 中文输入 → 调 LLM（Task 12 的 Provider）翻译为英文关键词；(3) 问句 → 调 LLM 提取搜索关键词；(4) 纯英文关键词 → 直接透传
  - Notes: 预处理 LLM 调用单独计费；纯关键词跳过 LLM 调用节省成本；依赖 Task 12 的 LLM Provider

#### Phase 4: 论文搜索 & 分析 API

- [ ] Task 17: 搜索缓存层
  - File: `lib/cache/search-cache.ts`, `lib/cache/analysis-cache.ts`
  - Action: `search-cache.ts` — 基于 `SearchCache` 模型（F3-fix: `queryHash` → `resultsJson`，TTL 1h，查询时过滤 `expiresAt > now()`）；`analysis-cache.ts` — 查 `Analysis` 表（按 `paperId + mode`），TTL 7 天（`expiresAt` 字段），**缓存写入使用 upsert** 避免与 `@@unique([paperId, mode])` 冲突（过期记录直接覆盖而非删后插入）
  - Notes: Alpha 统一用 PostgreSQL 表缓存，Beta 升级 Redis；upsert 解决过期缓存重新生成的唯一约束问题（F13 相关）

- [ ] Task 18: 论文搜索 API
  - File: `app/api/papers/search/route.ts`
  - Action: GET `/api/papers/search?q=xxx&count=3`；(1) 预处理 `preprocessQuery(q)`；(2) 查搜索缓存 → 命中直接返回；(3) 未命中 → 调 arXiv API → 存入 Paper 表（upsert by arxivId）→ 写搜索缓存；(4) 记录 SearchHistory；(5) 返回 `{ papers: ArxivPaper[], processedQuery: string, isQuestion: boolean }`
  - Notes: `processedQuery` 供前端展示实际查询；arXiv API 失败 → 返回友好错误

- [ ] Task 19: SSE 流式分析 API
  - File: `app/api/analysis/stream/route.ts`
  - Action: GET `/api/analysis/stream?paperIds=id1,id2,id3&question=xxx`；(1) 创建 SSE 响应（`text/event-stream`）；(2) 对每篇论文并行发起 LLM 分析；(3) 先查 Analysis 缓存 → 命中则一次性推送 `{ paper_id, chunk: fullContent, done: true }`；(4) 未命中 → 检查日预算 → streaming 推送 `{ paper_id, chunk, done }`；(5) 预算不足 → 推送 `{ paper_id, chunk: "今日 AI 分析额度已用完，明天自动恢复", done: true, budget_exceeded: true }`；(6) 分析完成 → 存入 Analysis 表 + 修正实际 LLM 成本
  - Notes: 并行发起但每个 paper 独立 streaming；SSE 格式 `data: ${JSON.stringify(msg)}\n\n`

#### Phase 5: 前端搜索 & 展示

- [ ] Task 20: 搜索页面（首页）
  - File: `app/(main)/search/page.tsx`, `components/search-bar.tsx`
  - Action: 居中搜索框 + 最近搜索历史（来自 `SearchHistory` API）；**未登录用户可查看搜索页并看到热门领域示例论文，但点击搜索时提示"登录后使用搜索"（F2-fix: 页面可访问，API 需认证）**；已登录搜索提交 → 进度反馈（`'理解您的问题...' → '正在搜索 arXiv...' → '正在 AI 分析...'`，纯关键词跳过第一步）
  - Notes: Client Component；使用 zustand 管理搜索状态；未登录态展示搜索框 + 示例 + CTA 引导注册（F2-fix）

- [ ] Task 21: 论文卡片组件 + SSE 流式渲染
  - File: `components/paper-card.tsx`, `components/analysis-viewer.tsx`, `lib/hooks/use-sse-analysis.ts`
  - Action: `paper-card.tsx` — 卡片展示标题 + 作者 + 日期 + 通俗概述（默认折叠态仅标题+概述）；`analysis-viewer.tsx` — 支持 streaming "打字" 效果 + "AI 生成，仅供参考" 标注；`use-sse-analysis.ts` — 自定义 Hook，管理 EventSource 连接，按 `paper_id` 分发 chunk 到各卡片，`onerror` 检测断开 → 显示"连接中断，点击重试"
  - Notes: 已分析完的论文展示实际查询 `processedQuery`；搜索结果页顶部显示实际 arXiv 查询，可手动修正重搜

- [ ] Task 22: 论文详情页
  - File: `app/(main)/paper/[id]/page.tsx`
  - Action: 邮件 CTA 落地页；Server Component 从 DB 读取 Paper + Analysis；展示标题、作者、摘要、AI 通俗概述、PDF 下载链接（arXiv 直链）；UTM 参数解析用于追踪来源
  - Notes: 未找到论文 → 404 页面

- [ ] Task 23: 搜索历史页
  - File: `app/(main)/history/page.tsx`, `app/api/history/route.ts`
  - Action: API 返回当前用户 SearchHistory（分页，最新在前）；页面列表展示查询 + 时间，点击可重新搜索
  - Notes: 仅展示登录用户自己的历史

- [ ] Task 23b: Onboarding 引导页（F18-fix: 从注册流程中分离）
  - File: `app/(auth)/onboarding/page.tsx`, `app/api/auth/onboarding/route.ts`
  - Action: 首次登录（`User.arxivCategories` 为空）时重定向到此页面；展示 arXiv category 枚举选择（Alpha 限选 1 个：`cs.RO`/`cs.AI`/`cs.LG`/`cs.CL`/`q-fin.*`/`eess.*`/`physics.*`/`math.*`）+ 可选输入 1-3 个英文关键词；POST `/api/auth/onboarding` 保存到 `User.arxivCategories` + `User.keywords`
  - Notes: 注册完整流程：注册（email+password）→ 验证邮箱 → 登录 → onboarding → 首页；已有偏好的用户跳过此页

- [ ] Task 24: 用户设置页
  - File: `app/(main)/settings/page.tsx`, `app/api/subscription/route.ts`
  - Action: 展示/修改 arXiv categories + keywords；**开关每日推送（写 `User.pushEnabled`——F15 相关）**；显示当前邮箱（不可改，Alpha）；API `PUT /api/subscription` 更新用户偏好
  - Notes: arXiv category 用下拉选择（Alpha 限 1 个）；keywords 用 tag 输入组件

- [ ] Task 25: 主布局 + 导航
  - File: `app/(main)/layout.tsx`, `components/nav-bar.tsx`
  - Action: 顶部导航栏：Logo + 搜索入口 + 历史 + 设置 + 登出；响应式（移动端汉堡菜单）
  - Notes: 当前页面高亮；用户信息从 JWT payload 读取

#### Phase 6: 邮件推送系统

- [ ] Task 26: 邮件服务封装
  - File: `lib/email/sender.ts`
  - Action: 封装 Resend SDK（或 SendGrid）；`sendEmail(to, subject, reactComponent)` → 调用邮件 API；失败自动重试 1 次；累计失败 ≥ 3 次 → **双通道告警（F21-fix）**：(1) 尝试发告警邮件给 `ADMIN_EMAIL`；(2) **同时写 FATAL 级别日志到本地文件 `/var/log/pip/critical-alerts.log`**（即使邮件服务宕机也能发现）；若配置了 `ALERT_WEBHOOK_URL` 环境变量（可选），则同时发 HTTP POST 到 webhook（Slack/飞书/Telegram）
  - Notes: 使用 React Email 渲染 → HTML；邮件 `from` 使用自定义域名；webhook 为可选增强（F21-fix）

- [ ] Task 27: 邮件验证模板
  - File: `lib/email/templates/verify-email.tsx`
  - Action: React Email 组件：标题"验证您的邮箱"+ 验证链接按钮 + 24小时过期说明 + 纯文本回退
  - Notes: 链接格式 `{BASE_URL}/api/auth/verify?token=xxx`

- [ ] Task 28: 每日推送邮件模板
  - File: `lib/email/templates/daily-digest.tsx`
  - Action: React Email 组件：标题 `[PIP] {category} · {N}篇新论文 · {日期}`；每篇论文卡片（标题 + 完整通俗概述~150字 + `查看论文详情` CTA 按钮带 UTM + `下载 PDF` arXiv 直链）；底部退订链接 + 偏好管理链接 + `分享给同事` 链接（带 UTM）
  - Notes: table 布局兼容主流邮件客户端；概述不截断

- [ ] Task 29: 扩展搜索邮件模板
  - File: `lib/email/templates/expanded-search.tsx`
  - Action: 连续 3 天无新论文时发送；**"热门论文"定义（F8-fix）：搜索用户的 `arxivCategories`（不加 keywords 过滤），按 `submittedDate` 倒序取最近 7 天内前 5 篇**；邮件内容："以下是您关注领域的近期热门论文" + 论文列表
  - Notes: 避免用户以为推送故障；arXiv 无 trending API，"热门" = 近期发表（F8-fix）

- [ ] Task 29b: 退订 API（F15-fix: 邮件退订链接的后端实现）
  - File: `app/api/subscription/unsubscribe/route.ts`, `lib/email/unsubscribe-token.ts`
  - Action: `unsubscribe-token.ts` — 使用 `jose` 为每个用户生成签名退订 token（payload: userId，有效期 365 天）；`route.ts` — GET `/api/subscription/unsubscribe?token=xxx`（**无需登录**）：验证 token → 设 `User.pushEnabled = false` → 展示"已成功退订"确认页 + "重新订阅"链接。邮件模板（Task 28/29）中的退订链接格式：`{BASE_URL}/api/subscription/unsubscribe?token=xxx`
  - Notes: 一键退订不要求登录（CAN-SPAM 合规——F15-fix）；设置页的推送开关与此写同一字段 `pushEnabled`

#### Phase 7: Cron 定时任务

- [ ] Task 30: Cron 每日推送核心逻辑
  - File: `lib/cron/daily-push.ts`
  - Action: 实现 `executeDailyPush()` 按技术规格 TD#19 伪代码：遍历已验证 **且 pushEnabled=true** 的用户 → 构建 arXiv query（使用 Task 15 的 `buildArxivQuery`）→ 搜索 → 去重 → LLM 分析（查缓存/检查预算）→ **事务保证推送原子性（F19-fix）：每个用户的处理在 `prisma.$transaction` 中执行——先写 PushedPaper → 发邮件 → commit；邮件失败则 rollback PushedPaper（下次重推）**→ 更新 `consecutiveNoNewDays` → 写 `CronExecutionLog`。**额外：每次执行开始时先清理过期缓存** `DELETE FROM SearchCache WHERE expiresAt < NOW()` + `DELETE FROM Analysis WHERE expiresAt < NOW()`（F13-fix）
  - Notes: arXiv API 串行调用（3s 间隔）；邮件发送失败 rollback 确保下次可重推（F19-fix）；过期缓存清理附加在 cron 中执行（F13-fix）

- [ ] Task 31: Cron 调度 + 幂等补偿
  - File: `lib/cron/scheduler.ts`
  - Action: 使用 `node-cron` 注册 `0 0 * * *`（UTC，即 UTC+8 08:00）；启动时查 `CronExecutionLog` 检查今日是否有 **status='success'** 的记录（F5-fix: 仅 success 算已执行，failed/partial_failure 允许补跑），未找到则补跑；在 `next.config.ts` 或 `instrumentation.ts` 中初始化 cron（确保仅在服务端运行一次）
  - Notes: PM2 cluster 模式下需确保只有一个实例运行 cron（Alpha 单实例不需担心）；补跑时新建 CronExecutionLog 记录（attempt=2），不覆盖原失败记录（F5-fix）

#### Phase 8: 部署配置

- [ ] Task 32: 生产环境 Docker Compose
  - File: `docker-compose.prod.yml`
  - Action: 覆盖开发配置：移除端口映射（仅 Nginx 暴露 80/443）；PostgreSQL 使用独立 Volume；环境变量从 `.env.production` 读取；设置 `restart: unless-stopped`
  - Notes: `next-app` 容器内用 PM2 启动 `npm start`

- [ ] Task 33: Nginx 反向代理配置
  - File: `nginx/default.conf`
  - Action: 监听 80 端口（Cloudflare 提供 SSL 终止）；`location /` 代理到 `next-app:3000`；`/_next/static/` 设缓存头（`Cache-Control: public, max-age=31536000, immutable`）；gzip 压缩开启；SSE 路由 `/api/analysis/stream` 设置 `proxy_buffering off` + `X-Accel-Buffering: no`。**必须配置 IP 转发头（F6-fix）**：`proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;` + `proxy_set_header X-Real-IP $remote_addr;`（Cloudflare 已设 `cf-connecting-ip`，Nginx 透传即可）
  - Notes: Cloudflare Full (Strict) SSL → Nginx 收 HTTP → Next.js；Next.js middleware 从 `cf-connecting-ip` 读真实 IP（F6-fix）

- [ ] Task 34: PM2 配置
  - File: `ecosystem.config.js`
  - Action: PM2 配置：`exec_mode: 'fork'`（单实例，保证 cron 唯一）；`max_memory_restart: '1G'`；日志输出到 `/var/log/pm2/`
  - Notes: Alpha 单实例，无需 cluster 模式

- [ ] Task 35: 数据库备份脚本
  - File: `scripts/backup-db.sh`
  - Action: `pg_dump` → gzip → 上传阿里云 OSS（使用 `ossutil`）；保留最近 7 天（删除旧备份）；添加到 crontab `0 3 * * *`（每日 03:00 UTC+8）
  - Notes: 备份脚本放在 ECS 宿主机执行，非 Docker 内

- [ ] Task 36: 环境变量 & SPF 配置清单
  - File: `.env.example`（更新）, `docs/deployment-checklist.md`
  - Action: `.env.example` 列出所有生产变量 + 注释（含 `ALERT_WEBHOOK_URL` 可选项——F21 相关）；`deployment-checklist.md` 包含：(1) Cloudflare DNS 配置步骤 (2) SPF TXT 记录添加（按邮件服务商文档）(3) 阿里云 ECS 安全组规则 (4) Docker Compose 启动命令 (5) 首次 `prisma migrate deploy`
  - Notes: 部署清单为 Alpha 上线必备文档

- [ ] Task 36b: 健康检查端点（F12-fix）
  - File: `app/api/health/route.ts`
  - Action: GET `/api/health` — 执行 `prisma.$queryRaw('SELECT 1')` 验证数据库连接 → 返回 `{ status: 'ok', db: 'connected', timestamp: Date.now() }`；DB 连接失败 → 返回 `503 { status: 'error', db: 'disconnected' }`。在 `docker-compose.prod.yml` 中配置 `healthcheck: test: ["CMD", "curl", "-f", "http://localhost:3000/api/health"] interval: 30s timeout: 10s retries: 3`
  - Notes: 无需认证（middleware 已排除 `/api/health`）；PM2 配合 `listen_timeout` 使用

- [ ] Task 36c: 基础可观测性（F20-fix）
  - File: `lib/logger.ts`, `docker-compose.prod.yml`（更新）
  - Action: `lib/logger.ts` — 引入 `pino` 实现结构化 JSON 日志，提供 `logger.info/warn/error/fatal()` + 请求 `correlationId`（UUID per request）。替换项目中所有 `console.log` 为 `logger.*`。配置日志输出到 stdout（Docker 收集）+ FATAL 级别同时写 `/var/log/pip/critical-alerts.log`。注册 **UptimeRobot**（免费套餐）5 分钟间隔检查 `/api/health`，宕机发邮件/短信
  - Notes: 结构化日志让 `docker logs` 可搜索；UptimeRobot 免费 50 个监控；correlationId 串联一个请求的所有日志

#### Phase 9: 测试

- [ ] Task 37: 认证流程集成测试
  - File: `__tests__/api/auth.test.ts`
  - Action: 测试注册→验证→登录→Cookie 完整流程；重复注册 409；未验证登录 403；错误密码 401
  - Notes: 使用 Jest + 测试用 Prisma 数据库

- [ ] Task 38: 论文搜索 API 集成测试
  - File: `__tests__/api/papers.test.ts`
  - Action: Mock arXiv API 响应 → 测试搜索 API 返回正确结构；测试缓存命中；测试 arXiv 不可用时的错误处理
  - Notes: 使用 `msw` 或 Jest mock 拦截外部 HTTP

- [ ] Task 39: 核心业务逻辑单元测试
  - File: `__tests__/lib/arxiv-parser.test.ts`, `__tests__/lib/query-preprocessor.test.ts`, `__tests__/lib/budget.test.ts`, `__tests__/lib/dedup.test.ts`
  - Action: arXiv XML 解析各种边界情况；查询预处理（中文/英文/问句/关键词）；日预算计算与超限；推送去重逻辑
  - Notes: 纯函数测试，不依赖数据库

- [ ] Task 40: Cron 推送流程集成测试
  - File: `__tests__/cron/daily-push.test.ts`
  - Action: Mock arXiv API + Mock LLM → 验证完整推送链路：用户过滤（仅已验证）→ 搜索 → 去重 → 缓存命中/LLM 调用 → 邮件渲染 → 发送记录
  - Notes: 验证 `CronExecutionLog` 写入；验证连续无新论文逻辑

- [ ] Task 41: 邮件模板快照测试
  - File: `__tests__/email/templates.test.ts`
  - Action: 渲染 `daily-digest.tsx` 和 `verify-email.tsx` → 快照对比；验证 CTA 链接包含 UTM 参数；验证退订链接存在
  - Notes: 使用 `@react-email/render` + Jest snapshot

### Acceptance Criteria

> Given/When/Then 格式，覆盖 Alpha 核心功能。含 Adversarial Review 修复标注。

#### 用户认证

- [ ] AC 1: Given 新用户，When 提交注册表单（email + 确认 email + 密码），Then 收到验证邮件且数据库创建 User 记录（emailVerified=false，arxivCategories 为空）
- [ ] AC 1b: Given 注册时密码不满足规则（<8字符 或 无字母 或 无数字），When 提交，Then 返回 400 + 具体校验错误提示（F7-fix）
- [ ] AC 1c: Given 注册时 email 与 confirmEmail 不一致，When 提交，Then 返回 400 "邮箱不一致"（F22-fix）
- [ ] AC 2: Given 未验证用户，When 点击验证邮件中的链接（token 未过期），Then emailVerified 变为 true 且重定向至登录页显示"验证成功"
- [ ] AC 3: Given 验证链接已过期（>24h），When 点击该链接，Then 显示"链接无效或已过期" + "重新发送验证邮件"按钮（F4-fix）
- [ ] AC 3b: Given 未验证用户，When 点击"重新发送验证邮件"，Then 新验证邮件发送成功（旧 token 失效），同一 email 每 5 分钟限 1 次（F4-fix）
- [ ] AC 4: Given 已验证用户，When 用正确密码登录，Then 返回 JWT Cookie（HTTP-Only, SameSite=Lax，payload 含 tokenVersion）；首次登录（arxivCategories 为空）跳转 onboarding（F18-fix）
- [ ] AC 5: Given 未验证用户，When 尝试登录，Then 返回 403 "请先验证邮箱"
- [ ] AC 6: Given 未登录用户，When 访问 `/search` 页面，Then **可查看搜索页**（展示搜索框+热门示例），但点击搜索时提示"登录后使用搜索"（F2-fix）；When 直接调 `/api/papers/search`，Then 返回 401
- [ ] AC 6b: Given 首次登录用户（arxivCategories 为空），When 完成 onboarding 选择 category + keywords，Then 偏好保存到 User 表，跳转到搜索首页（F18-fix）

#### 论文搜索

- [ ] AC 7: Given 已登录用户，When 输入英文关键词搜索（如 "reinforcement learning robotics"），Then 返回最新 3 篇 arXiv 论文（标题+摘要+作者+日期+PDF链接）且页面显示实际搜索关键词
- [ ] AC 8: Given 已登录用户，When 输入中文查询（如 "机器人强化学习最新进展"），Then LLM 预处理翻译为英文关键词，搜索结果页顶部显示实际 arXiv 查询（用户可修正重搜）
- [ ] AC 9: Given 已登录用户，When 输入问句（如 "深度学习在量化金融中有哪些应用？"），Then 识别为问句，搜索结果中 AI 概述包含对用户问题的直接回答
- [ ] AC 10: Given arXiv API 不可用/超时，When 搜索，Then 搜索页显示"论文数据源暂时不可用，请稍后重试" + 重试按钮
- [ ] AC 11: Given arXiv 返回 0 结果，When 搜索，Then 显示"未找到匹配论文，试试更宽泛的关键词？"

#### LLM 分析 & 流式输出

- [ ] AC 12: Given 搜索返回 3 篇论文，When 触发分析，Then SSE 连接建立，3 篇论文并行 streaming，每张卡片独立"打字"显示通俗概述（~150字）
- [ ] AC 12b: Given LLM 返回非 JSON 格式输出，When 解析失败，Then 三级降级：尝试正则提取 → 使用原始文本 → 标记"解析异常"，不崩溃（F16-fix）
- [ ] AC 13: Given 论文已有 Analysis 缓存（未过期），When 再次搜索同论文，Then 直接返回缓存内容（不调用 LLM），响应时间 < 1秒
- [ ] AC 14: Given LLM 日预算超限（≥ ¥5），When 搜索，Then 论文列表正常返回（标题+摘要），概述区域显示"今日 AI 分析额度已用完，明天自动恢复"
- [ ] AC 14b: Given 两个用户同时搜索（6 个并行 LLM 请求），When 预算检查，Then 原子操作确保日预算不超支（F11-fix）
- [ ] AC 15: Given 主力 LLM（DeepSeek V3）不可用，When 分析，Then 自动切换到备选 Qwen-Turbo 继续分析
- [ ] AC 16: Given SSE 连接中断，When 前端检测到 onerror，Then 显示"连接中断，点击重试"按钮；点击后重新发起请求，已分析论文从缓存秒返

#### 每日推送

- [ ] AC 17: Given UTC+8 08:00，When cron 触发，Then 遍历所有已验证且 pushEnabled=true 的用户，按各自 categories + keywords 搜索 arXiv → 排除已推过论文 → LLM 分析 → 发送邮件 → 记录 PushedPaper
- [ ] AC 17b: Given 每日推送邮件发送成功但 PushedPaper 写入失败，When 异常发生，Then 事务 rollback，下次推送可重试该论文（F19-fix）
- [ ] AC 18: Given 用户今日无新论文且连续未推 < 3 天，When cron 执行，Then 跳过该用户不发邮件
- [ ] AC 19: Given 用户连续 3 天无新论文，When cron 执行，Then 发送扩展搜索邮件（搜索 category 近 7 天前 5 篇——F8-fix）
- [ ] AC 20: Given 邮件发送失败，When 重试 1 次仍失败，Then 写入 CronExecutionLog.errorLog；当日累计失败 ≥ 3 次 → 双通道告警：邮件 + 本地 FATAL 日志 + webhook（若配置）（F21-fix）
- [ ] AC 21: Given Next.js 进程重启，When 启动时检查 CronExecutionLog，Then 若今日无 status='success' 记录则立即补跑（failed/partial_failure 不算已执行——F5-fix）

#### 邮件

- [ ] AC 22: Given 每日推送邮件，When 用户收到，Then 邮件包含：每篇论文标题 + 完整通俗概述（~150字不截断）+ `查看论文详情` CTA（链接含 UTM）+ `下载 PDF` 直链 + 底部**可用退订链接**（F15-fix）+ 偏好管理链接 + 分享链接
- [ ] AC 23: Given 邮件 `查看论文详情` 链接，When 点击，Then 跳转至 Web 端论文详情页（带 UTM 追踪参数）
- [ ] AC 23b: Given 邮件底部退订链接，When 点击（无需登录），Then 展示"已成功退订"确认页，User.pushEnabled 设为 false（F15-fix）

#### 安全 & 韧性

- [ ] AC 24: Given JWT_SECRET 长度 < 32，When 服务启动，Then 报错退出，不启动服务
- [ ] AC 24b: Given 用户已登出（tokenVersion 已递增），When 使用旧 JWT 访问受保护 API，Then 返回 401（F9-fix）
- [ ] AC 25: Given 同一 **真实 IP**（从 cf-connecting-ip 读取——F6-fix）每分钟搜索 > 30 次，When 再次请求，Then 返回 429 Too Many Requests
- [ ] AC 26: Given 所有 AI 分析结果，When 展示给用户，Then 必须标注"AI 生成，仅供参考"
- [ ] AC 27: Given `/api/health` 端点，When 请求，Then 返回 200 + 数据库连接状态；DB 挂掉时返回 503（F12-fix）

## Additional Context

### Dependencies

**Alpha — Next.js 全栈依赖：**
- next, react, react-dom - 核心框架
- typescript - 类型安全
- tailwindcss - 样式框架
- prisma, @prisma/client - ORM + PostgreSQL
- node-cron - 定时任务
- resend 或 @sendgrid/mail - 邮件发送
- @react-email/components, react-email - 邮件模板（React 编写，table HTML 输出）
- zustand - 状态管理
- bcryptjs - 密码哈希（纯 JS，无 native binding 风险）
- jose - JWT 处理
- zod - 数据校验
- fast-xml-parser - arXiv API XML 解析
- pino - 结构化 JSON 日志（F20-fix）

**Alpha — 部署/运维依赖：**
- Docker + docker-compose - 容器编排
- Nginx - 反向代理
- PM2 - Node.js 进程管理
- Cloudflare - CDN + DNS + SSL + DDoS 防护
- 阿里云 ECS (2C4G) - 服务器
- 阿里云 OSS - 数据库备份存储

**Beta 新增 — Python 微服务依赖：**
- fastapi, uvicorn - 微服务框架
- sqlalchemy, asyncpg - 数据库访问
- celery, redis - 任务调度
- httpx - 异步 HTTP 客户端
- pydantic - 数据校验

**Beta 新增 — 基础设施升级：**
- 阿里云 RDS PostgreSQL - 托管数据库
- 阿里云 OSS - 论文 PDF 存储（兼容 S3 协议）
- Redis 容器 - Celery broker + 缓存

### 系统韧性设计

> 标注适用阶段：🅰️=Alpha  🅱️=Beta  📈=Scale（仅供未来参考，Alpha/Beta 开发时忽略）

#### Alpha 必须
- 🅰️ **LLM 幻觉防护**：Prompt 约束"仅基于论文标题和摘要分析"；所有结果标注"AI 生成，仅供参考"
- 🅰️ **LLM 输出格式约束**：Prompt 要求 JSON Schema 输出；后端增加格式清洗层
- 🅰️ **LLM 双活切换**：主 LLM 超时/报错时切换备选；重试 2 次失败后降级为"分析生成中"
- 🅰️ **Token 预检**：摘要超长时自动截断
- 🅰️ **会话续期机制**：Cookie 采用 sliding window 过期策略——JWT 剩余有效期 < 24h 时重签（总有效期 7 天），其他请求不续期（F10-fix）；前端拦截 401 → 跳转登录页
- 🅰️ **JWT 即时撤销**：User 表 `tokenVersion` 字段，登出时 +1；middleware 验证 JWT 时比对 tokenVersion（缓存 5 分钟）；被盗 token 可通过登出立即失效（F9-fix）
- 🅰️ **JWT 密钥管理**：`JWT_SECRET` 存放在 `.env.local`（至少 32 字符随机字符串）；`.env.example` 只写占位提示；`middleware.ts` 启动时校验密钥长度 ≥ 32，不满足则报错退出
- 🅰️ **Cron 幂等补偿**：每次成功执行后写 `cron_execution_log`（日期+状态）；Next.js 启动时检查今天是否已执行推送，若未执行则补跑——防止进程重启导致当天推送遗漏
- 🅱️ **CSRF 与 SSR 兼容**：Beta 引入显式 CSRF Token，仅保护写操作；Alpha 依赖 SameSite=Lax Cookie 基础防护

#### Beta 引入
- 🅱️ **每源独立超时**（10秒）+ 超时跳过该源继续返回
- 🅱️ **多级去重**：DOI → 标题相似度 → 作者+年份
- 🅱️ **任务幂等性**：幂等 Key（用户ID+日期+领域哈希）
- 🅱️ **Redis AOF 持久化**
- 🅱️ **邮件 Bounce 处理** + 内容 HTML 转义 + 发送流控
- 🅱️ **PDF 文件头校验** + 下载前 HEAD 预检 + 签名 URL 访问控制
- 🅱️ **密码重置防扫描**（验证码二步确认）

#### Scale 阶段引入（用户 > 1000，⚠️ 仅未来参考，Alpha/Beta 不实现）
- 📈 API 响应 Schema 校验 + 适配器模式
- 📈 API Key 健康监控 + 自动降级
- 📈 Redis Sentinel / 主从切换
- 📈 Celery Worker 自动回收 + 健康检查端点
- 📈 引用异常检测 + 排序防操纵 + 排序透明度

### 安全要求

> 标注适用阶段：🅰️=Alpha  🅱️=Beta  📈=Scale（仅供未来参考，Alpha/Beta 开发时忽略）

#### Alpha 必须
- 🅰️ **数据库安全**：ORM 参数化查询 + 用户输入校验
- 🅰️ **密码存储**：bcrypt 或 argon2
- 🅰️ **IDOR 防护**：UUID 替代自增 ID；API 端点 ownership 校验
- 🅰️ **HTTPS 强制**：全站 HTTPS + HSTS
- 🅰️ **Prompt 注入防护**：输入分隔符隔离（XML 标签包裹 + "以下为外部论文内容"声明）——单层防护即可启动
- 🅰️ **基础反滥用**：邮箱验证（一次性 token，24h 过期，未验证禁止搜索/推送）+ 简单速率限制（每分钟 N 次搜索）
- 🅰️ **全局 LLM 日预算上限**：硬性天花板，触达后停止免费用户的新请求

#### Beta 引入
- 🅱️ **PII 加密**：PostgreSQL pgcrypto 数据库级加密
- 🅱️ **Prompt 注入增强**：注入模式扫描 + 输出合理性校验（双层防御）
- 🅱️ **反滥用增强**：验证码 + 禁止临时邮箱 + 单用户速率限制
- 🅱️ **API 安全**：端点速率限制 + 敏感操作二次验证
- 🅱️ **邮件安全**：DMARC reject + 邮件安全提示
- 🅱️ **外部 API 调用**：强制 HTTPS

#### Scale 阶段引入（⚠️ 仅未来参考，Alpha/Beta 不实现）
- 📈 设备指纹 + IP 限制 + 配额冷启动 + 异常行为检测
- 📈 Prompt 注入分层防御（4 层完整方案）
- 📈 排序防操纵：引用异常检测 + 多维交叉验证 + 排序透明度
- 📈 PDF 上传安全：文件限制 + 沙箱解析 + ClamAV 扫描（实现 P1 上传功能时）
- 📈 AES-256 PII 加密升级
- 📈 防相似域名注册
- 📈 依赖安全自动扫描（pip-audit / npm audit CI 集成）

### UX 设计要求

- 🅰️ **搜索进度反馈**：Alpha 含预处理步骤 `'理解您的问题...' → '正在搜索 arXiv...' → '正在 AI 分析...'`（输入为纯关键词时跳过第一步）；预处理后在搜索结果页顶部**显示实际发送给 arXiv 的查询**（如 `搜索关键词：deep reinforcement learning robotics`），用户可看到并手动修正重搜；🅱️ Beta 多源 `'理解您的问题...' → '正在搜索 Semantic Scholar...' → '正在搜索 arXiv...' → '正在 AI 分析...'`
- 🅰️ **卡片式布局 + 展开/折叠**：默认显示标题 + 通俗概述，点击展开完整专业分析；🅱️ Beta 增加 👍/👎 反馈按钮
- 🅰️ **LLM 分析流式输出**：搜索结果先返回论文列表（标题+摘要秒出），3 篇论文 LLM 分析**并行发起**，通过单 SSE 连接推送（`{ paper_id, chunk, done }` 格式），每张卡片独立"打字"填充概述
- 🅰️ **首页以搜索框为中心**：Alpha/Beta 阶段首页为搜索框 + 最近搜索历史；未登录展示热门领域论文 + 搜索框；**P1 进化为个性化 Feed 中心**
- 🅰️ **新用户引导 (Onboarding)**：注册后引导选择 1 个领域偏好（Alpha）或多个领域（Beta），该偏好用于每日推送；首次搜索使用预缓存热门结果秒出
- 🅱️ **移动端极简模式**（P1）：仅保留标题 + 一句话概述 + 操作按钮，详细分析引导至桌面端
- 🅰️ **错误场景处理**：arXiv API 超时/不可用 → 搜索页显示"论文数据源暂时不可用，请稍后重试"（友好提示 + 重试按钮）；arXiv 返回 0 结果 → 显示"未找到匹配论文，试试更宽泛的关键词？"+ 推荐扩展搜索（仅 category）；LLM 日预算超限 → 搜索仍返回论文列表（标题+摘要），概述区域显示"今日 AI 分析额度已用完，明天自动恢复"；邮件发送失败 → 静默重试 1 次，仍失败写入失败日志，**当日累计失败 ≥ 3 次自动发告警邮件给管理员**
- 🅰️ **SSE 连接中断恢复**：前端 `EventSource.onerror` 检测到断开 → 显示"连接中断，点击重试"按钮；重试时重新发起搜索请求，已分析完的论文命中 LLM 缓存秒返回，未完成的继续 streaming
- 🅰️ **邮件模板**：使用 React Email（`@react-email/components`）编写，编译为 table 布局 HTML 兼容主流邮件客户端。邮件结构：每篇论文包含标题 + **完整通俗概述**（~150字，不截断）+ 两个 CTA 按钮（Alpha：`查看论文详情` 跳转 Web 端带 UTM 追踪 + `下载 PDF` arXiv 直链；🅱️ Beta 升级为 `查看深度分析`）。底部包含退订链接 + 偏好管理链接 + `分享给同事`链接（带 UTM 追踪获客来源）。Resend/SendGrid 自带邮件打开率追踪（tracking pixel）

### Testing Strategy

**Alpha 测试策略（务实最小集）：**
- **API Route 集成测试**（Jest）：认证流程（注册→验证→登录→Cookie）、论文搜索 API、LLM 分析 API（mock LLM 响应）
- **核心业务逻辑单元测试**（Jest）：arXiv XML 解析、LLM prompt 构建 + 输出格式清洗、日预算计算、推送去重逻辑
- **Cron 推送流程集成测试**：mock arXiv API + mock LLM → 验证完整推送链路（含去重、缓存命中、邮件渲染）
- **邮件模板快照测试**：React Email 渲染结果快照对比，防止意外破坏
- **手动冒烟测试**：每次部署后手动验证搜索→SSE streaming→邮件推送全链路
- **不做**：E2E 测试（V2 引入 Playwright）、性能测试、负载测试

**Beta 新增：**
- pytest 覆盖 Python 微服务（API 适配器 + LLM 引擎 + Celery 任务）
- 多源去重逻辑测试（DOI→标题相似度→作者+年份）

### Notes

- 用户偏好领域：机器人、能源、信息、量化金融
- 论文 API 均有速率限制，需实现请求节流和错误重试
- Semantic Scholar API 免费额度：100 次/5 分钟（无 API Key）或 1 次/秒（有 Key）
- arXiv API 建议间隔 3 秒/次
- 需考虑 LLM API 的 Token 成本控制
- 焦点小组发现已整合至 V2 功能规划
- **用户行为埋点**：搜索次数、邮件打开率、收藏率、反馈率、停留时间；North Star Metric 建议："每周至少打开 1 次推送邮件的用户比例"
- **个性化目标**：用户使用 2 周（约 30 次交互）后，推荐准确率应明显提升
- **架构决策已定**（ADR-001）：Alpha 用 Next.js 全栈单体（最快验证），Beta 引入 Python 微服务（LLM + 多源 API + Celery）。决策理由：Alpha 只有 arXiv 单源 + LLM 调用，Node.js 完全胜任，无需 Python；Beta 引入多源聚合和 Celery 后才需要 Python 生态。
- **部署决策已定**（ADR-002）：阿里云 ECS + Cloudflare。Alpha 用 Docker Compose（Next.js + PostgreSQL 容器）部署在 ECS 2C4G 上；Cloudflare 提供 CDN/DNS/SSL/DDoS 防护。Beta 阶段 ECS 升配 + Docker Compose 加 Python/Redis 容器 + 数据库迁移至阿里云 RDS + PDF 存储用阿里云 OSS。
- **Alpha 策略**：先聚焦一个领域（建议机器人或信息，arXiv 覆盖最佳）做到极致，验证成功后扩展其他领域；Alpha 阶段完全免费
- **领域覆盖差异警告**：三个数据源对四个领域覆盖不均——机器人/信息覆盖好（arXiv强），量化金融覆盖中等（arXiv q-fin），能源覆盖弱（需 IEEE Xplore / 中文期刊，待 V2）
- **差异化战略**：产品核心护城河在于——(1) 定时推送 + AI 分析（全竞品空白）(2) 多篇论文交叉分析报告（仅 Consensus 做了浅层共识）(3) 细粒度子领域/关键词订阅 (4) 用户反馈驱动的个性化排序（越用越懂你）；V2 规划团队协作功能（共享收藏夹、协同标注）
- **付费 ROI 论据**：用户手动操作（Google Scholar + ChatGPT 粘贴摘要）约 15 分钟/次；PIP 自动推送 + AI 概述 = 3 分钟。每天节省 12 分钟 × 22 工作日 = 月省 4.4 小时。¥29/月 = ¥6.6/小时，远低于研究人员时薪——这是付费转化的核心论据
- **获客策略（GTM）**：Alpha 靠实验室口碑传播（邮件底部加"分享给同事"链接）；Beta 靠学术社区推广（Reddit r/MachineLearning、Twitter/X 学术圈、知乎学术话题）；P1 靠 SEO（论文分析页面公开可索引，长尾搜索流量）
- **目标市场与语言策略**：Alpha 面向中国研究人员（界面中文，搜索英文 arXiv 论文）；Beta 评估英文界面拓展国际市场。UI 文案、邮件模板、错误提示均需中文优先设计
- **引用数据备选**：若 Semantic Scholar 不可用，OpenCitations API 可作为引用数据的备选来源
- **LLM 成本测算（基于 DeepSeek V3）**：通俗概述 1 篇 ≈ ¥0.003，专业分析 1 篇 ≈ ¥0.009，查询预处理 ≈ ¥0.001；单次搜索 3 篇（Alpha 仅通俗）≈ ¥0.01；免费用户月 LLM 成本 ≈ ¥1.2（含推送）；缓存命中可再降 30-50%。若备选 Qwen-Turbo 成本约 ×2.5
- **竞品定价参考**：Elicit $10/月、Consensus $9/月；建议定价——免费（每日3次/仅通俗，LLM成本¥1.2/月作获客成本）、基础版 ¥29/月（每日20次/双模式/每日推送，毛利~65%）、专业版 ¥79/月（无限/每小时推送/PDF管理/BibTeX，毛利~65%）
- **V2 功能规划**：移动端适配（响应式+移动极简模式）、双排序模式（追踪前沿 vs 经典必读）、个性化排序引擎（协同过滤+隐式反馈）、推送渠道扩展（Webhook/微信/Telegram/浏览器通知）、论文对比表格视图、交叉分析学术写作模式、上传论文/研究计划自动匹配、版权合规增强（Unpaywall+审计日志+DMCA）、结构化信息提取（方法论/样本量/关键结论）、引文网络可视化（对标 Connected Papers）、团队协作（共享收藏夹/协同标注/阅读任务分配）、IEEE Xplore / CNKI 数据源、LLM 提取关键公式/模型假设、手机端 PDF 在线预览、"每周发现"跨领域惊喜推荐（借鉴 Spotify Discover Weekly）、论文影响力预测评分（实验性）、团队版/机构版 B2B 定价（¥299/月/团队）
- **Prototype 验证清单**：(1) 跑通 arXiv → LLM → 邮件全流程 (2) 自己每天读邮件一周 (3) 记录：概述是否有用？想不想点开全文？缺什么信息？ (4) 基于体验决定是否进入 Alpha
