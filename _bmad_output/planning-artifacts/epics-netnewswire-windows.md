---
stepsCompleted: ['step-01-validate-prerequisites', 'step-02-design-epics', 'step-03-create-stories', 'step-04-final-validation']
workflowType: 'epics-and-stories'
status: 'complete'
completedAt: '2026-02-14'
inputDocuments:
  - 'prd-netnewswire-windows.md'
  - 'architecture-netnewswire-windows.md'
workflowType: 'epics-and-stories'
project_name: 'NetNewsWire Windows'
user_name: 'bob'
date: '2026-02-14'
---

# NetNewsWire Windows - Epic Breakdown

## Overview

本文档提供 NetNewsWire Windows 的完整史诗和用户故事分解，将 PRD、架构文档中的需求分解为可实施的用户故事。

## Requirements Inventory

### Functional Requirements

**Feed Management (订阅管理)**
- FR1: 用户可以添加 RSS/Atom/JSON Feed 订阅源
- FR2: 用户可以删除订阅源
- FR3: 用户可以编辑订阅源名称和分类
- FR4: 用户可以创建、编辑、删除订阅分类文件夹
- FR5: 用户可以通过 OPML 文件批量导入订阅源
- FR6: 用户可以导出订阅源为 OPML 文件
- FR7: 用户可以通过双击 .opml 文件启动应用并导入
- FR8: 用户可以手动刷新单个订阅源
- FR9: 用户可以手动刷新所有订阅源

**Article Reading (文章阅读)**
- FR10: 用户可以在三栏布局中浏览订阅源和文章列表
- FR11: 用户可以阅读文章标题和摘要
- FR12: 用户可以阅读文章完整内容
- FR13: 用户可以在浏览器中打开文章原文链接
- FR14: 用户可以标记单篇文章为已读/未读
- FR15: 用户可以批量标记所有文章为已读
- FR16: 用户可以按订阅源筛选文章
- FR17: 用户可以按已读/未读状态筛选文章
- FR18: 用户可以按时间顺序排序文章（最新/最早）

**First-Time Experience (首次体验)**
- FR19: 新用户首次启动时可以看到欢迎向导
- FR20: 新用户可以选择加载精选默认订阅源
- FR21: 新用户可以在欢迎向导中导入 OPML 文件
- FR22: 新用户可以跳过欢迎向导直接进入应用

**System Integration (系统集成)**
- FR23: 用户可以将应用最小化到系统托盘
- FR24: 用户可以通过托盘图标快速访问常用操作
- FR25: 用户可以通过托盘菜单标记所有文章为已读
- FR26: 用户可以通过托盘菜单手动刷新订阅
- FR27: 用户可以通过托盘菜单退出应用
- FR28: 用户可以设置应用开机自动启动

**Background Services (后台服务)**
- FR29: 用户可以启用/禁用后台自动刷新
- FR30: 用户可以配置自动刷新频率
- FR31: 应用在后台刷新时显示新文章数量
- FR32: 应用在后台刷新时保持低资源占用

**Data Management (数据管理)**
- FR33: 用户的所有订阅和文章数据存储在本地
- FR34: 用户可以在无网络连接时阅读已缓存的文章
- FR35: 用户可以在无网络连接时管理订阅（本地操作）
- FR36: 用户可以查看本地数据存储位置
- FR37: 用户可以备份本地数据库

**Application Lifecycle (应用生命周期)**
- FR38: 用户可以在应用启动时自动检查更新
- FR39: 用户可以选择下载并安装更新
- FR40: 用户可以查看当前版本信息
- FR41: 用户可以手动检查更新

**Settings & Preferences (设置与偏好)**
- FR42: 用户可以配置刷新频率
- FR43: 用户可以配置是否开机自启
- FR44: 用户可以配置关闭按钮行为（最小化到托盘/退出）
- FR45: 用户可以配置默认订阅源分类

### Non-Functional Requirements

**Performance (性能)**
- NFR1: 应用启动时间 - 冷启动 < 3 秒，热启动 < 1 秒
- NFR2: 文章列表加载 - 1000 篇文章列表渲染 < 500ms
- NFR3: 订阅源刷新 - 单个订阅源刷新超时 < 30 秒
- NFR4: 后台刷新资源占用 - 内存占用 < 100MB，CPU < 5%
- NFR5: 数据库操作 - 增删改查操作 < 100ms
- NFR6: UI 响应时间 - 用户操作响应 < 200ms
- NFR7: 大量订阅支持 - 支持 500+ 订阅源无性能下降

**Reliability (可靠性)**
- NFR8: 应用崩溃率 < 0.1% 会话崩溃率
- NFR9: 后台服务稳定性 - 后台刷新连续运行 7 天无崩溃
- NFR10: 数据持久化 - 本地数据不丢失，支持异常关闭恢复
- NFR11: 网络容错 - 网络失败时优雅降级，不影响已缓存数据
- NFR12: RSS 解析容错 - 无效/损坏的 RSS 源不影响其他订阅

**Security (安全)**
- NFR13: 本地数据存储 - 数据存储在用户 AppData 目录，权限受限
- NFR14: 网络通信 - HTTPS Only，不支持 HTTP 明文传输
- NFR15: 更新包验证 - 更新包需数字签名验证
- NFR16: 无遥测数据 - 不收集用户阅读行为数据
- NFR17: 无第三方追踪 - 不集成任何第三方分析/追踪 SDK

**Accessibility (可访问性)**
- NFR18: 键盘导航 - 所有功能可通过键盘访问
- NFR19: 屏幕阅读器 - 支持 Windows Narrator
- NFR20: 高对比度模式 - 支持 Windows 高对比度主题
- NFR21: 字体缩放 - 支持 Windows 文本缩放设置
- NFR22: 焦点指示 - 清晰的键盘焦点指示器

**Integration (集成)**
- NFR23: Windows 版本兼容 - Windows 10 1809+，Windows 11
- NFR24: .NET Runtime - .NET 8.0 Runtime
- NFR25: 文件关联 - .opml 文件关联注册
- NFR26: URL 协议 - feed:// 协议注册（Phase 2）
- NFR27: 系统托盘 - 标准 Windows 系统托盘 API
- NFR28: 开机自启 - Windows 注册表启动项

**Usability (可用性)**
- NFR29: 首次成功时间 - 新用户 5 分钟内完成首次订阅
- NFR30: 学习曲线 - 无需文档即可完成基本操作
- NFR31: 错误提示 - 所有错误提供用户友好的中文提示
- NFR32: 响应反馈 - 所有长时间操作显示进度指示器

### Additional Requirements (From Architecture)

**Starter Template:**
- 使用 .NET MAUI 默认模板创建项目
- 添加 CommunityToolkit.Mvvm 8.3.0 作为 MVVM 框架
- 添加 Microsoft.EntityFrameworkCore.Sqlite 8.0.0 作为数据库
- 添加 Microsoft.Extensions.Hosting 用于后台服务
- 添加 Serilog 用于日志记录
- 添加 Polly 用于 HTTP 重试策略
- 添加 FluentValidation 用于数据验证

**Data Model:**
- Folder 实体：支持嵌套文件夹（ParentId 自引用）
- Feed 实体：RSS/Atom 订阅源，关联 Folder
- Article 实体：文章内容，关联 Feed
- FeedCredential 实体：Feed 认证凭据（加密存储）

**Architecture Patterns:**
- MVVM 架构模式
- Repository Pattern 数据访问层
- Service Layer 业务逻辑层
- Result Pattern 错误处理

**Platform Integration:**
- Windows 系统托盘集成
- Windows Toast 通知
- Windows DPAPI 数据加密
- Windows 注册表启动项配置

### FR Coverage Map

| Epic | 覆盖的 FR | 覆盖的 NFR |
|------|----------|-----------|
| Epic 1: 项目基础设施 | - | NFR23, NFR24, NFR13 |
| Epic 2: 订阅管理 | FR1-FR9 | NFR3, NFR11, NFR12 |
| Epic 3: 文章阅读 | FR10-FR18 | NFR1, NFR2, NFR5, NFR6 |
| Epic 4: 首次体验 | FR19-FR22 | NFR29, NFR30 |
| Epic 5: 系统集成 | FR23-FR28 | NFR27, NFR28 |
| Epic 6: 后台服务 | FR29-FR32 | NFR4, NFR9 |
| Epic 7: 数据管理 | FR33-FR37 | NFR10, NFR13 |
| Epic 8: 应用生命周期 | FR38-FR41 | NFR15 |
| Epic 9: 设置与偏好 | FR42-FR45 | - |

## Epic List

### Epic 1: 项目初始化与数据基础

用户可以启动应用，应用具备完整的数据存储能力，所有订阅和文章数据安全存储在本地 SQLite 数据库中。

**FRs covered:** FR33
**NFRs covered:** NFR5, NFR10, NFR13, NFR23, NFR24

**用户价值：**
- 应用可正常启动和运行
- 数据安全存储在本地
- 支持 Windows 10 1809+ 和 Windows 11

---

### Epic 2: 订阅管理

用户可以添加、删除、编辑 RSS/Atom 订阅源，可以创建文件夹组织订阅，可以通过 OPML 文件批量导入导出订阅。

**FRs covered:** FR1, FR2, FR3, FR4, FR5, FR6, FR7, FR8, FR9
**NFRs covered:** NFR3, NFR11, NFR12, NFR25

**用户价值：**
- 完整的订阅源管理能力
- 从其他阅读器迁移订阅
- 灵活组织订阅结构

---

### Epic 3: 文章阅读

用户可以在三栏布局中浏览订阅源和文章列表，阅读文章内容，标记已读/未读，筛选和排序文章。

**FRs covered:** FR10, FR11, FR12, FR13, FR14, FR15, FR16, FR17, FR18
**NFRs covered:** NFR1, NFR2, NFR6, NFR7, NFR18, NFR19, NFR20, NFR21, NFR22

**用户价值：**
- 核心阅读体验
- 高效浏览大量文章
- 可访问性支持

---

### Epic 4: 首次体验

新用户首次启动时可以看到欢迎向导，选择加载精选默认订阅源，或导入 OPML 文件，快速开始使用。

**FRs covered:** FR19, FR20, FR21, FR22
**NFRs covered:** NFR29, NFR30, NFR31

**用户价值：**
- 新用户快速上手
- 5 分钟内完成首次订阅
- 无需文档即可使用

---

### Epic 5: 系统集成

用户可以将应用最小化到系统托盘，通过托盘菜单快速访问常用操作，设置开机自动启动。

**FRs covered:** FR23, FR24, FR25, FR26, FR27, FR28
**NFRs covered:** NFR27, NFR28

**用户价值：**
- Windows 原生体验
- 后台常驻运行
- 快捷操作入口

---

### Epic 6: 后台服务

用户可以启用后台自动刷新，配置刷新频率，应用在后台自动检查新文章并保持低资源占用。

**FRs covered:** FR29, FR30, FR31, FR32
**NFRs covered:** NFR4, NFR9

**用户价值：**
- 自动获取新文章
- 省心省力
- 低资源占用

---

### Epic 7: 数据管理

用户可以查看本地数据存储位置，备份本地数据库，在无网络连接时阅读已缓存的文章。

**FRs covered:** FR34, FR35, FR36, FR37
**NFRs covered:** NFR10, NFR11

**用户价值：**
- 数据自主可控
- 离线阅读支持
- 数据备份能力

---

### Epic 8: 应用更新

用户可以在应用启动时自动检查更新，下载并安装更新，查看当前版本信息。

**FRs covered:** FR38, FR39, FR40, FR41
**NFRs covered:** NFR15

**用户价值：**
- 保持最新版本
- 安全更新机制
- 版本信息透明

---

### Epic 9: 设置与偏好

用户可以配置刷新频率、开机自启、关闭按钮行为等应用偏好设置。

**FRs covered:** FR42, FR43, FR44, FR45
**NFRs covered:** NFR31, NFR32

**用户价值：**
- 个性化配置
- 灵活的使用习惯
- 用户友好体验

---

## Epic 1: 项目初始化与数据基础

用户可以启动应用，应用具备完整的数据存储能力，所有订阅和文章数据安全存储在本地 SQLite 数据库中。

**FRs covered:** FR33
**NFRs covered:** NFR5, NFR10, NFR13, NFR23, NFR24

### Story 1.1: 创建 .NET MAUI 项目结构

As a 开发者,
I want 创建基于 .NET MAUI 的项目基础结构,
So that 应用可以在 Windows 上运行并具备扩展能力。

**Acceptance Criteria:**

**Given** 开发环境已安装 .NET 8.0 SDK
**When** 执行项目创建命令
**Then** 生成标准 .NET MAUI 项目结构
**And** 项目可成功编译运行
**And** 包含 Models, ViewModels, Views, Services, Repositories, Data 目录

### Story 1.2: 配置依赖注入和服务容器

As a 开发者,
I want 配置依赖注入容器和服务注册,
So that 应用各层可以解耦并支持测试。

**Acceptance Criteria:**

**Given** 项目基础结构已创建
**When** 配置 MauiProgram.cs
**Then** 所有服务通过构造函数注入
**And** 支持 ILogger 日志服务
**And** 支持 IConfiguration 配置服务

### Story 1.3: 创建 SQLite 数据库上下文

As a 开发者,
I want 创建 EF Core SQLite 数据库上下文,
So that 应用可以持久化存储订阅和文章数据。

**Acceptance Criteria:**

**Given** 项目已配置依赖注入
**When** 创建 AppDbContext 类
**Then** 数据库文件存储在用户 AppData 目录
**And** 支持 Code First 迁移
**And** 数据库操作 < 100ms (NFR5)

### Story 1.4: 创建 Folder 实体模型

As a 开发者,
I want 创建 Folder 实体模型,
So that 用户可以组织订阅源到文件夹中。

**Acceptance Criteria:**

**Given** 数据库上下文已创建
**When** 定义 Folder 实体类
**Then** 支持嵌套文件夹（ParentId 自引用）
**And** 包含 Id, Name, ParentId, SortOrder 字段
**And** 创建对应数据库迁移

### Story 1.5: 创建 Feed 实体模型

As a 开发者,
I want 创建 Feed 实体模型,
So that 应用可以存储订阅源信息。

**Acceptance Criteria:**

**Given** Folder 实体已创建
**When** 定义 Feed 实体类
**Then** 包含 Id, Title, FeedUrl, SiteUrl, LastUpdated, FaviconUrl, FolderId 字段
**And** 与 Folder 建立外键关系
**And** 创建对应数据库迁移

### Story 1.6: 创建 Article 实体模型

As a 开发者,
I want 创建 Article 实体模型,
So that 应用可以存储文章内容供离线阅读。

**Acceptance Criteria:**

**Given** Feed 实体已创建
**When** 定义 Article 实体类
**Then** 包含 Id, Title, Link, Author, PublishedAt, Summary, Content, IsRead, IsStarred, FeedId 字段
**And** 与 Feed 建立外键关系
**And** 创建对应数据库迁移

### Story 1.7: 实现数据库初始化

As a 用户,
I want 应用首次启动时自动创建数据库,
So that 我可以直接开始使用应用。

**Acceptance Criteria:**

**Given** 应用首次启动
**When** 应用初始化
**Then** 自动创建 SQLite 数据库文件
**And** 应用所有表结构
**And** 数据库存储在用户 AppData\Local\NetNewsWire 目录 (NFR13)
**And** 启动时间 < 3 秒 (NFR1)

---

## Epic 2: 订阅管理

用户可以添加、删除、编辑 RSS/Atom 订阅源，可以创建文件夹组织订阅，可以通过 OPML 文件批量导入导出订阅。

**FRs covered:** FR1, FR2, FR3, FR4, FR5, FR6, FR7, FR8, FR9
**NFRs covered:** NFR3, NFR11, NFR12, NFR25

### Story 2.1: 创建 FeedRepository 数据访问层

As a 开发者,
I want 创建 FeedRepository 实现数据访问,
So that 应用可以对订阅源进行增删改查操作。

**Acceptance Criteria:**

**Given** Feed 实体模型已创建
**When** 实现 IFeedRepository 接口
**Then** 支持 AddAsync, GetByIdAsync, GetAllAsync, UpdateAsync, DeleteAsync 方法
**And** 所有数据库操作 < 100ms (NFR5)
**And** 使用 EF Core 异步方法

### Story 2.2: 创建 RSS 解析服务

As a 开发者,
I want 创建 RSS/Atom 解析服务,
So that 应用可以解析订阅源内容。

**Acceptance Criteria:**

**Given** HTTP 客户端已配置
**When** 创建 RssParser 服务
**Then** 支持 RSS 2.0 和 Atom 格式解析
**And** 支持 JSON Feed 格式解析
**And** 无效/损坏的 RSS 源不抛出异常 (NFR12)
**And** 返回 Result<Article> 模式

### Story 2.3: 创建 FeedService 业务服务

As a 开发者,
I want 创建 FeedService 业务服务,
So that 应用可以管理订阅源的业务逻辑。

**Acceptance Criteria:**

**Given** FeedRepository 和 RssParser 已创建
**When** 实现 IFeedService 接口
**Then** 支持 AddFeedAsync, DeleteFeedAsync, UpdateFeedAsync, RefreshFeedAsync 方法
**And** 使用 Result<T> 模式返回结果
**And** 记录所有操作日志

### Story 2.4: 添加订阅源 UI

As a 用户,
I want 通过 UI 添加新的 RSS 订阅源,
So that 我可以订阅感兴趣的内容源。

**Acceptance Criteria:**

**Given** 应用已启动
**When** 点击"添加订阅"按钮
**Then** 显示添加订阅对话框
**And** 可输入订阅源 URL
**And** 自动获取订阅源标题
**And** 验证 URL 格式有效性
**And** 显示添加成功/失败提示

### Story 2.5: 删除订阅源

As a 用户,
I want 删除不需要的订阅源,
So that 我的订阅列表保持整洁。

**Acceptance Criteria:**

**Given** 订阅列表中有订阅源
**When** 右键点击订阅源并选择"删除"
**Then** 显示确认删除对话框
**And** 确认后删除订阅源及其所有文章
**And** 订阅列表自动更新

### Story 2.6: 编辑订阅源

As a 用户,
I want 编辑订阅源的名称和分类,
So that 我可以自定义订阅源的组织方式。

**Acceptance Criteria:**

**Given** 订阅列表中有订阅源
**When** 右键点击订阅源并选择"编辑"
**Then** 显示编辑对话框
**And** 可修改订阅源名称
**And** 可选择所属文件夹
**And** 保存后订阅列表更新

### Story 2.7: 创建文件夹管理

As a 用户,
I want 创建、编辑、删除文件夹,
So that 我可以按主题组织订阅源。

**Acceptance Criteria:**

**Given** 应用已启动
**When** 点击"新建文件夹"按钮
**Then** 显示创建文件夹对话框
**And** 可输入文件夹名称
**And** 支持嵌套文件夹（选择父文件夹）
**And** 文件夹显示在订阅列表中

### Story 2.8: OPML 文件导入

As a 用户,
I want 通过 OPML 文件批量导入订阅源,
So that 我可以从其他阅读器迁移订阅。

**Acceptance Criteria:**

**Given** 用户有 OPML 文件
**When** 选择"导入 OPML"菜单
**Then** 显示文件选择对话框
**And** 解析 OPML 文件内容
**And** 显示导入预览（订阅源数量）
**And** 导入成功后显示结果统计
**And** 网络失败时优雅降级 (NFR11)

### Story 2.9: OPML 文件导出

As a 用户,
I want 导出订阅源为 OPML 文件,
So that 我可以备份或迁移订阅到其他阅读器。

**Acceptance Criteria:**

**Given** 订阅列表中有订阅源
**When** 选择"导出 OPML"菜单
**Then** 显示文件保存对话框
**And** 生成标准 OPML 格式文件
**And** 包含所有文件夹和订阅源
**And** 显示导出成功提示

### Story 2.10: 双击 OPML 文件导入

As a 用户,
I want 双击 .opml 文件自动启动应用并导入,
So that 我可以快速导入订阅。

**Acceptance Criteria:**

**Given** 应用已安装
**When** 双击 .opml 文件
**Then** 应用自动启动
**And** 自动开始导入流程
**And** 显示导入进度和结果 (NFR25)

### Story 2.11: 手动刷新订阅源

As a 用户,
I want 手动刷新单个或所有订阅源,
So that 我可以立即获取最新内容。

**Acceptance Criteria:**

**Given** 订阅列表中有订阅源
**When** 点击"刷新"按钮或右键选择"刷新"
**Then** 开始获取新文章
**And** 显示刷新进度指示器
**And** 单个订阅源刷新超时 < 30 秒 (NFR3)
**And** 刷新完成后显示新文章数量

---

## Epic 3: 文章阅读

用户可以在三栏布局中浏览订阅源和文章列表，阅读文章内容，标记已读/未读，筛选和排序文章。

**FRs covered:** FR10, FR11, FR12, FR13, FR14, FR15, FR16, FR17, FR18
**NFRs covered:** NFR1, NFR2, NFR6, NFR7, NFR18, NFR19, NFR20, NFR21, NFR22

### Story 3.1: 创建 ArticleRepository 数据访问层

As a 开发者,
I want 创建 ArticleRepository 实现数据访问,
So that 应用可以对文章进行增删改查操作。

**Acceptance Criteria:**

**Given** Article 实体模型已创建
**When** 实现 IArticleRepository 接口
**Then** 支持 AddAsync, GetByIdAsync, GetByFeedIdAsync, UpdateAsync, DeleteAsync 方法
**And** 支持分页查询
**And** 所有数据库操作 < 100ms (NFR5)

### Story 3.2: 创建 ArticleService 业务服务

As a 开发者,
I want 创建 ArticleService 业务服务,
So that 应用可以管理文章的业务逻辑。

**Acceptance Criteria:**

**Given** ArticleRepository 已创建
**When** 实现 IArticleService 接口
**Then** 支持 GetArticlesAsync, MarkAsReadAsync, MarkAllAsReadAsync, ToggleStarAsync 方法
**And** 支持筛选和排序功能
**And** 使用 Result<T> 模式返回结果

### Story 3.3: 创建三栏布局主界面

As a 用户,
I want 在三栏布局中浏览订阅源和文章,
So that 我可以高效地浏览和管理内容。

**Acceptance Criteria:**

**Given** 应用已启动且有订阅源
**When** 显示主界面
**Then** 左栏显示订阅源树形列表
**And** 中栏显示文章列表
**And** 右栏显示文章内容
**And** 栏宽可调整
**And** 支持 1000 篇文章列表渲染 < 500ms (NFR2)

### Story 3.4: 订阅源列表视图

As a 用户,
I want 在左侧栏查看所有订阅源,
So that 我可以快速导航到感兴趣的订阅。

**Acceptance Criteria:**

**Given** 三栏布局已创建
**When** 显示订阅源列表
**Then** 显示文件夹和订阅源树形结构
**And** 显示每个订阅源未读文章数
**And** 支持展开/折叠文件夹
**And** 支持键盘导航 (NFR18)

### Story 3.5: 文章列表视图

As a 用户,
I want 在中间栏查看文章列表,
So that 我可以快速浏览文章标题和摘要。

**Acceptance Criteria:**

**Given** 三栏布局已创建
**When** 选择订阅源
**Then** 显示该订阅源的文章列表
**And** 显示文章标题、发布时间、作者
**And** 已读/未读状态视觉区分
**And** 支持虚拟滚动（大量文章性能）
**And** UI 响应时间 < 200ms (NFR6)

### Story 3.6: 文章内容视图

As a 用户,
I want 在右侧栏阅读文章完整内容,
So that 我可以在应用内直接阅读文章。

**Acceptance Criteria:**

**Given** 三栏布局已创建
**When** 选择文章
**Then** 显示文章完整内容
**And** 支持 HTML 渲染
**And** 支持图片显示
**And** 支持字体缩放 (NFR21)
**And** 支持高对比度模式 (NFR20)

### Story 3.7: 在浏览器中打开原文

As a 用户,
I want 在浏览器中打开文章原文链接,
So that 我可以查看完整网页或参与评论。

**Acceptance Criteria:**

**Given** 正在阅读文章
**When** 点击"在浏览器中打开"按钮
**Then** 使用默认浏览器打开文章链接
**And** 使用 HTTPS 协议 (NFR14)

### Story 3.8: 标记文章已读/未读

As a 用户,
I want 标记单篇文章为已读或未读,
So that 我可以跟踪阅读进度。

**Acceptance Criteria:**

**Given** 文章列表显示
**When** 右键点击文章并选择"标记已读/未读"
**Then** 切换文章已读状态
**And** 更新订阅源未读计数
**And** 视觉状态立即更新

### Story 3.9: 批量标记已读

As a 用户,
I want 批量标记所有文章为已读,
So that 我可以快速清理阅读列表。

**Acceptance Criteria:**

**Given** 文章列表有未读文章
**When** 点击"全部标记已读"按钮
**Then** 所有当前显示的文章标记为已读
**And** 订阅源未读计数归零
**And** 显示操作成功提示

### Story 3.10: 文章筛选功能

As a 用户,
I want 按订阅源或已读状态筛选文章,
So that 我可以专注于想看的内容。

**Acceptance Criteria:**

**Given** 文章列表显示
**When** 选择筛选条件
**Then** 可按订阅源筛选
**And** 可按已读/未读状态筛选
**And** 筛选结果实时更新
**And** 支持 500+ 订阅源无性能下降 (NFR7)

### Story 3.11: 文章排序功能

As a 用户,
I want 按时间顺序排序文章,
So that 我可以按时间顺序阅读内容。

**Acceptance Criteria:**

**Given** 文章列表显示
**When** 选择排序方式
**Then** 可按发布时间升序/降序排序
**And** 排序结果即时更新
**And** 记住用户排序偏好

### Story 3.12: 可访问性支持

As a 视障用户,
I want 使用屏幕阅读器和键盘操作应用,
So that 我可以无障碍使用应用。

**Acceptance Criteria:**

**Given** Windows Narrator 运行
**When** 使用应用
**Then** 所有 UI 元素有正确的自动化属性
**And** 支持键盘导航所有功能 (NFR18)
**And** 支持屏幕阅读器 (NFR19)
**And** 清晰的键盘焦点指示器 (NFR22)

---

## Epic 4: 首次体验

新用户首次启动时可以看到欢迎向导，选择加载精选默认订阅源，或导入 OPML 文件，快速开始使用。

**FRs covered:** FR19, FR20, FR21, FR22
**NFRs covered:** NFR29, NFR30, NFR31

### Story 4.1: 创建首次启动检测服务

As a 开发者,
I want 创建首次启动检测服务,
So that 应用可以判断是否需要显示欢迎向导。

**Acceptance Criteria:**

**Given** 应用启动
**When** 检查是否首次启动
**Then** 检查本地数据库是否存在
**And** 检查用户设置是否已初始化
**And** 返回是否首次启动结果

### Story 4.2: 创建欢迎向导页面

As a 新用户,
I want 首次启动时看到欢迎向导,
So that 我可以了解应用功能并快速上手。

**Acceptance Criteria:**

**Given** 应用首次启动
**When** 显示欢迎向导
**Then** 显示欢迎页面和简要介绍
**And** 显示"开始使用"按钮
**And** 显示"跳过"选项
**And** 无需文档即可理解 (NFR30)

### Story 4.3: 精选默认订阅源

As a 新用户,
I want 选择加载精选默认订阅源,
So that 我可以立即开始阅读内容。

**Acceptance Criteria:**

**Given** 欢迎向导显示
**When** 选择"加载默认订阅源"
**Then** 显示精选订阅源分类列表（科技、新闻、娱乐等）
**And** 可勾选感兴趣的分类
**And** 一键添加所选分类的订阅源
**And** 5 分钟内完成首次订阅 (NFR29)

### Story 4.4: 欢迎向导中导入 OPML

As a 新用户,
I want 在欢迎向导中导入 OPML 文件,
So that 我可以从其他阅读器迁移订阅。

**Acceptance Criteria:**

**Given** 欢迎向导显示
**When** 选择"导入 OPML 文件"
**Then** 显示文件选择对话框
**And** 解析并导入 OPML 内容
**And** 显示导入进度和结果
**And** 导入完成后进入主界面

### Story 4.5: 跳过欢迎向导

As a 新用户,
I want 跳过欢迎向导直接进入应用,
So that 我可以自行探索应用功能。

**Acceptance Criteria:**

**Given** 欢迎向导显示
**When** 点击"跳过"按钮
**Then** 直接进入主界面
**And** 不添加任何默认订阅源
**And** 下次启动不再显示欢迎向导

### Story 4.6: 用户友好错误提示

As a 用户,
I want 所有错误都有用户友好的中文提示,
So that 我可以理解发生了什么问题。

**Acceptance Criteria:**

**Given** 应用运行过程中
**When** 发生任何错误
**Then** 显示用户友好的中文错误提示
**And** 不显示技术性错误信息
**And** 提供可能的解决方案建议 (NFR31)

---

## Epic 5: 系统集成

用户可以将应用最小化到系统托盘，通过托盘菜单快速访问常用操作，设置开机自动启动。

**FRs covered:** FR23, FR24, FR25, FR26, FR27, FR28
**NFRs covered:** NFR27, NFR28

### Story 5.1: 创建系统托盘服务

As a 开发者,
I want 创建系统托盘服务,
So that 应用可以最小化到托盘并显示托盘图标。

**Acceptance Criteria:**

**Given** 应用运行在 Windows 平台
**When** 创建 TrayIconService
**Then** 在系统托盘显示应用图标
**And** 支持 Windows 标准 TrayIcon API (NFR27)
**And** 图标支持右键菜单

### Story 5.2: 最小化到托盘

As a 用户,
I want 点击关闭按钮时最小化到托盘而非退出,
So that 应用可以在后台持续运行。

**Acceptance Criteria:**

**Given** 应用正在运行
**When** 点击窗口关闭按钮
**Then** 窗口隐藏到系统托盘
**And** 应用继续在后台运行
**And** 托盘图标显示应用状态

### Story 5.3: 托盘快捷菜单

As a 用户,
I want 通过托盘图标快速访问常用操作,
So that 我可以快速执行常用功能。

**Acceptance Criteria:**

**Given** 应用在托盘运行
**When** 右键点击托盘图标
**Then** 显示快捷菜单
**And** 包含"打开主窗口"选项
**And** 包含"刷新所有订阅"选项
**And** 包含"标记全部已读"选项
**And** 包含"退出"选项

### Story 5.4: 托盘标记全部已读

As a 用户,
I want 通过托盘菜单标记所有文章为已读,
So that 我可以快速清理阅读列表。

**Acceptance Criteria:**

**Given** 托盘菜单显示
**When** 点击"标记全部已读"
**Then** 所有未读文章标记为已读
**And** 显示操作完成提示
**And** 更新托盘图标未读计数

### Story 5.5: 托盘刷新订阅

As a 用户,
I want 通过托盘菜单手动刷新订阅,
So that 我可以立即获取最新内容。

**Acceptance Criteria:**

**Given** 托盘菜单显示
**When** 点击"刷新所有订阅"
**Then** 开始刷新所有订阅源
**And** 托盘图标显示刷新状态
**And** 刷新完成后显示新文章数量

### Story 5.6: 托盘退出应用

As a 用户,
I want 通过托盘菜单完全退出应用,
So that 我可以彻底关闭应用。

**Acceptance Criteria:**

**Given** 托盘菜单显示
**When** 点击"退出"
**Then** 显示确认对话框
**And** 确认后完全退出应用
**And** 释放所有系统资源

### Story 5.7: 开机自动启动

As a 用户,
I want 设置应用开机自动启动,
So that 应用可以在系统启动时自动运行。

**Acceptance Criteria:**

**Given** 应用已安装
**When** 启用"开机自启"选项
**Then** 在 Windows 注册表启动项中注册
**And** 下次系统启动时应用自动运行
**And** 支持 Windows 注册表启动项 (NFR28)

### Story 5.8: 托盘新文章通知

As a 用户,
I want 托盘图标显示新文章数量,
So that 我可以快速了解是否有新内容。

**Acceptance Criteria:**

**Given** 应用在托盘运行
**When** 有新文章到达
**Then** 托盘图标显示未读文章数量
**And** 显示 Windows Toast 通知
**And** 点击通知打开主窗口

---

## Epic 6: 后台服务

用户可以启用后台自动刷新，配置刷新频率，应用在后台自动检查新文章并保持低资源占用。

**FRs covered:** FR29, FR30, FR31, FR32
**NFRs covered:** NFR4, NFR9

### Story 6.1: 创建后台刷新服务

As a 开发者,
I want 创建后台刷新服务,
So that 应用可以在后台自动检查新文章。

**Acceptance Criteria:**

**Given** 应用运行中
**When** 创建 BackgroundRefreshService
**Then** 使用 IHostedService 实现后台任务
**And** 支持定时触发刷新
**And** 支持启动/停止控制

### Story 6.2: 启用/禁用后台刷新

As a 用户,
I want 启用或禁用后台自动刷新,
So that 我可以控制应用的后台行为。

**Acceptance Criteria:**

**Given** 应用设置页面
**When** 切换"后台刷新"开关
**Then** 启用/禁用后台刷新服务
**And** 设置保存到本地
**And** 状态立即生效

### Story 6.3: 配置刷新频率

As a 用户,
I want 配置自动刷新频率,
So that 我可以根据需要调整刷新间隔。

**Acceptance Criteria:**

**Given** 应用设置页面
**When** 选择刷新频率
**Then** 可选择 15/30/60/120 分钟间隔
**And** 默认值为 30 分钟
**And** 设置保存并立即生效

### Story 6.4: 后台刷新资源控制

As a 用户,
I want 后台刷新时保持低资源占用,
So that 应用不会影响系统性能。

**Acceptance Criteria:**

**Given** 后台刷新运行中
**When** 执行刷新任务
**Then** 内存占用 < 100MB (NFR4)
**And** CPU 占用 < 5% (NFR4)
**And** 使用限流策略控制并发请求

### Story 6.5: 显示新文章数量

As a 用户,
I want 后台刷新完成后显示新文章数量,
So that 我可以知道是否有新内容。

**Acceptance Criteria:**

**Given** 后台刷新完成
**When** 发现新文章
**Then** 托盘图标显示未读数量
**And** 显示 Windows Toast 通知
**And** 主窗口标题栏显示新文章数

### Story 6.6: 后台服务稳定性

As a 用户,
I want 后台服务长时间稳定运行,
So that 我不需要频繁重启应用。

**Acceptance Criteria:**

**Given** 后台刷新服务运行中
**When** 连续运行 7 天
**Then** 服务不崩溃 (NFR9)
**And** 内存不泄漏
**And** 网络失败时自动重试

### Story 6.7: 网络失败重试策略

As a 用户,
I want 网络失败时自动重试,
So that 临时网络问题不影响刷新。

**Acceptance Criteria:**

**Given** 后台刷新执行中
**When** 网络请求失败
**Then** 使用指数退避重试策略
**And** 最大重试 3 次
**And** 记录失败日志
**And** 不影响其他订阅源刷新

---

## Epic 7: 数据管理

用户可以查看本地数据存储位置，备份本地数据库，在无网络连接时阅读已缓存的文章。

**FRs covered:** FR34, FR35, FR36, FR37
**NFRs covered:** NFR10, NFR11

### Story 7.1: 离线文章缓存

As a 用户,
I want 文章内容自动缓存到本地,
So that 我可以在无网络时阅读文章。

**Acceptance Criteria:**

**Given** 订阅源刷新成功
**When** 获取新文章
**Then** 文章内容存储到本地数据库
**And** 图片缓存到本地目录
**And** 支持离线阅读完整内容

### Story 7.2: 离线订阅管理

As a 用户,
I want 在无网络时管理订阅,
So that 我的操作不会因网络问题而受阻。

**Acceptance Criteria:**

**Given** 无网络连接
**When** 执行订阅管理操作
**Then** 本地操作正常执行
**And** 网络恢复后自动同步
**And** 显示离线状态提示

### Story 7.3: 查看数据存储位置

As a 用户,
I want 查看本地数据存储位置,
So that 我可以了解数据存储在哪里。

**Acceptance Criteria:**

**Given** 应用设置页面
**When** 查看"数据存储"选项
**Then** 显示数据库文件路径
**And** 显示缓存目录路径
**And** 显示当前数据大小
**And** 提供"打开目录"按钮

### Story 7.4: 备份数据库

As a 用户,
I want 备份本地数据库,
So that 我可以保护我的订阅和阅读数据。

**Acceptance Criteria:**

**Given** 应用设置页面
**When** 点击"备份数据"按钮
**Then** 显示文件保存对话框
**And** 导出完整数据库副本
**And** 包含所有订阅、文章、设置
**And** 显示备份成功提示

### Story 7.5: 恢复数据库

As a 用户,
I want 从备份恢复数据库,
So that 我可以在数据丢失后恢复。

**Acceptance Criteria:**

**Given** 应用设置页面
**When** 点击"恢复数据"按钮
**Then** 显示文件选择对话框
**And** 验证备份文件有效性
**And** 显示确认对话框（将覆盖当前数据）
**And** 恢复后自动刷新界面

### Story 7.6: 数据持久化保障

As a 用户,
I want 本地数据不会丢失,
So that 我的订阅和阅读记录安全保存。

**Acceptance Criteria:**

**Given** 应用正常运行
**When** 应用异常关闭
**Then** 数据库事务完整性保持 (NFR10)
**And** 下次启动数据完整
**And** 支持自动恢复机制

### Story 7.7: 清理缓存数据

As a 用户,
I want 清理过期的缓存数据,
So that 我可以释放磁盘空间。

**Acceptance Criteria:**

**Given** 应用设置页面
**When** 点击"清理缓存"按钮
**Then** 显示可清理的缓存大小
**And** 确认后清理图片缓存
**And** 保留文章文本内容
**And** 显示清理结果

---

## Epic 8: 应用更新

用户可以在应用启动时自动检查更新，下载并安装更新，查看当前版本信息。

**FRs covered:** FR38, FR39, FR40, FR41
**NFRs covered:** NFR15

### Story 8.1: 创建更新检查服务

As a 开发者,
I want 创建更新检查服务,
So that 应用可以自动检查新版本。

**Acceptance Criteria:**

**Given** 应用启动
**When** 创建 UpdateService
**Then** 从 GitHub Releases API 获取最新版本信息
**And** 比较当前版本与最新版本
**And** 返回是否有新版本

### Story 8.2: 启动时自动检查更新

As a 用户,
I want 应用启动时自动检查更新,
So that 我可以及时了解新版本。

**Acceptance Criteria:**

**Given** 应用启动
**When** 启动完成后
**Then** 后台检查是否有新版本
**And** 有新版本时显示通知
**And** 无新版本时静默完成
**And** 检查失败不影响应用使用

### Story 8.3: 手动检查更新

As a 用户,
I want 手动检查更新,
So that 我可以主动获取最新版本信息。

**Acceptance Criteria:**

**Given** 应用运行中
**When** 点击"检查更新"菜单
**Then** 立即检查新版本
**And** 显示检查进度
**And** 显示检查结果（有/无新版本）

### Story 8.4: 下载更新包

As a 用户,
I want 下载更新安装包,
So that 我可以安装新版本。

**Acceptance Criteria:**

**Given** 发现新版本
**When** 点击"下载更新"按钮
**Then** 显示下载进度
**And** 下载完成后提示安装
**And** 支持断点续传
**And** 使用 HTTPS 下载 (NFR14)

### Story 8.5: 安装更新

As a 用户,
I want 安装下载的更新,
So that 我可以使用新版本功能。

**Acceptance Criteria:**

**Given** 更新包下载完成
**When** 点击"安装更新"按钮
**Then** 验证更新包数字签名 (NFR15)
**And** 启动安装程序
**And** 关闭当前应用
**And** 安装完成后自动启动新版本

### Story 8.6: 查看版本信息

As a 用户,
I want 查看当前版本信息,
So that 我可以了解应用版本。

**Acceptance Criteria:**

**Given** 应用运行中
**When** 打开"关于"对话框
**Then** 显示应用名称和版本号
**And** 显示版权信息
**And** 显示项目主页链接
**And** 显示许可证信息

---

## Epic 9: 设置与偏好

用户可以配置刷新频率、开机自启、关闭按钮行为等应用偏好设置。

**FRs covered:** FR42, FR43, FR44, FR45
**NFRs covered:** NFR31, NFR32

### Story 9.1: 创建设置服务

As a 开发者,
I want 创建设置服务,
So that 应用可以持久化用户偏好设置。

**Acceptance Criteria:**

**Given** 应用运行中
**When** 创建 SettingsService
**Then** 支持读取/保存设置
**And** 设置存储在本地 JSON 文件
**And** 支持默认值

### Story 9.2: 创建设置页面 UI

As a 用户,
I want 在设置页面配置应用偏好,
So that 我可以自定义应用行为。

**Acceptance Criteria:**

**Given** 应用运行中
**When** 打开设置页面
**Then** 显示所有可配置选项
**And** 分类显示设置项
**And** 支持即时保存或保存按钮

### Story 9.3: 配置刷新频率

As a 用户,
I want 在设置中配置刷新频率,
So that 我可以控制后台刷新间隔。

**Acceptance Criteria:**

**Given** 设置页面显示
**When** 修改刷新频率
**Then** 可选择 15/30/60/120 分钟
**And** 默认值为 30 分钟
**And** 设置立即生效

### Story 9.4: 配置开机自启

As a 用户,
I want 在设置中配置开机自启,
So that 我可以控制应用是否随系统启动。

**Acceptance Criteria:**

**Given** 设置页面显示
**When** 切换开机自启开关
**Then** 注册/取消注册启动项
**And** 设置立即生效
**And** 显示当前状态

### Story 9.5: 配置关闭按钮行为

As a 用户,
I want 配置关闭按钮的行为,
So that 我可以选择最小化到托盘或完全退出。

**Acceptance Criteria:**

**Given** 设置页面显示
**When** 选择关闭按钮行为
**Then** 可选择"最小化到托盘"或"退出应用"
**And** 默认为"最小化到托盘"
**And** 设置立即生效

### Story 9.6: 配置默认订阅分类

As a 用户,
I want 配置新订阅源的默认分类,
So that 新订阅自动归类到指定文件夹。

**Acceptance Criteria:**

**Given** 设置页面显示
**When** 选择默认分类
**Then** 显示现有文件夹列表
**And** 可选择"无分类"选项
**And** 新订阅源自动添加到选中文件夹

### Story 9.7: 设置页面响应反馈

As a 用户,
I want 设置页面操作有即时反馈,
So that 我知道设置已保存。

**Acceptance Criteria:**

**Given** 设置页面操作
**When** 修改任何设置
**Then** 显示保存成功提示 (NFR32)
**And** 长时间操作显示进度指示器
**And** 用户友好的错误提示 (NFR31)

---

## Summary

### 项目统计

| 指标 | 数值 |
|------|------|
| **总 Epics** | 9 |
| **总 Stories** | 71 |
| **Functional Requirements** | 45 |
| **Non-Functional Requirements** | 32 |

### Epic 概览

| Epic | 名称 | Stories | FRs | NFRs |
|------|------|---------|-----|------|
| 1 | 项目初始化与数据基础 | 7 | FR33 | NFR5, NFR10, NFR13, NFR23, NFR24 |
| 2 | 订阅管理 | 11 | FR1-FR9 | NFR3, NFR11, NFR12, NFR25 |
| 3 | 文章阅读 | 12 | FR10-FR18 | NFR1, NFR2, NFR6, NFR7, NFR18-NFR22 |
| 4 | 首次体验 | 6 | FR19-FR22 | NFR29, NFR30, NFR31 |
| 5 | 系统集成 | 8 | FR23-FR28 | NFR27, NFR28 |
| 6 | 后台服务 | 7 | FR29-FR32 | NFR4, NFR9 |
| 7 | 数据管理 | 7 | FR34-FR37 | NFR10, NFR11 |
| 8 | 应用更新 | 6 | FR38-FR41 | NFR15 |
| 9 | 设置与偏好 | 7 | FR42-FR45 | NFR31, NFR32 |

### 实施建议

1. **优先级排序**: 按 Epic 1-9 顺序实施，每个 Epic 内按 Story 顺序开发
2. **依赖关系**: Epic 1 是基础，Epic 2-3 是核心功能，Epic 4-9 是增强功能
3. **MVP 范围**: Epic 1-3 构成最小可行产品
4. **迭代交付**: 每个 Epic 完成后可进行集成测试和用户反馈
