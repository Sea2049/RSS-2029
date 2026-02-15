# NetNewsWire Windows - 框架文档

## 项目概述

NetNewsWire Windows 是一个基于 .NET MAUI 开发的 Windows 平台 RSS 阅读器，具有智能记忆系统、语义搜索和 AI 辅助功能。

---

## 技术架构

### 技术栈

| 层级 | 技术 | 版本 | 用途 |
|------|------|------|------|
| **UI 框架** | .NET MAUI | 8.0 | 跨平台 UI 框架 |
| **目标平台** | Windows App SDK | 10.0.19041.0 | Windows 原生应用 |
| **数据库** | SQLite + EF Core | 8.0 | 本地数据存储 |
| **日志系统** | Serilog | 4.2.0 | 结构化日志记录 |
| **HTTP 客户端** | HttpClient + Polly | 8.5.0 | 网络请求与重试 |
| **RSS 解析** | System.ServiceModel.Syndication | 8.0.0 | RSS/Atom 解析 |
| **MVVM 框架** | CommunityToolkit.Mvvm | 8.3.0 | 视图模型绑定 |
| **智能搜索** | MemSearch API | - | 向量嵌入与语义搜索 |

### 架构模式

```
┌─────────────────────────────────────────────────────────────┐
│                        表示层 (UI)                          │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │   Views     │ │  ViewModels │ │    Converters       │   │
│  │  (XAML)     │ │   (MVVM)    │ │  (数据转换)          │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
├─────────────────────────────────────────────────────────────┤
│                        业务逻辑层                            │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │  Services   │ │   Parsers   │ │   Background Svcs   │   │
│  │  (业务服务)  │ │  (RSS解析)   │ │   (后台刷新)         │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
├─────────────────────────────────────────────────────────────┤
│                        数据访问层                            │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │Repositories │ │ DbContext   │ │   MemSearchClient   │   │
│  │  (仓储模式)  │ │  (EF Core)  │ │   (记忆系统客户端)    │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
├─────────────────────────────────────────────────────────────┤
│                        数据模型层                            │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │  Entities   │ │   Models    │ │   AppSettings       │   │
│  │  (数据库实体)│ │  (业务模型)  │ │   (应用配置)         │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
```

---

## 核心模块

### 1. 订阅管理模块

**功能**: RSS/Atom 订阅源的添加、编辑、删除、刷新

**核心类**:
- `FeedService` - 订阅源业务逻辑
- `FeedRepository` - 订阅源数据访问
- `RssParser` - RSS/Atom 解析器
- `BackgroundRefreshService` - 后台自动刷新

**数据流**:
```
用户操作 → ViewModel → FeedService → FeedRepository → SQLite
                     ↓
              HTTP Request → RSS Feed → RssParser → ArticleService
```

### 2. 文章管理模块

**功能**: 文章的阅读、标记、收藏、搜索

**核心类**:
- `ArticleService` - 文章业务逻辑
- `ArticleRepository` - 文章数据访问
- `FilterService` - 文章筛选服务
- `SearchService` - 本地搜索服务

**特性**:
- 离线阅读支持
- 阅读进度保存
- 全文搜索
- 智能推荐

### 3. 文件夹管理模块

**功能**: 订阅源分组管理

**核心类**:
- `FolderService` - 文件夹业务逻辑
- `FolderRepository` - 文件夹数据访问

### 4. 智能记忆系统

**功能**: AI 驱动的语义搜索和文章推荐

**核心类**:
- `MemoryService` - 记忆系统服务
- `MemSearchClient` - MemSearch API 客户端
- `SmartSearchViewModel` - 智能搜索视图模型

**技术实现**:
- 向量嵌入存储 (EmbeddingJson)
- 语义相似度搜索
- AI 生成摘要
- 关键词提取

### 5. 系统服务模块

**功能**: 应用级服务和平台集成

**核心类**:
- `ThemeService` - 主题管理
- `SettingsService` - 应用设置
- `NotificationService` - 通知服务
- `TrayService` - 系统托盘
- `UpdateService` - 自动更新
- `TranslationService` - 翻译服务

---

## 数据模型

### 实体关系图

```
┌─────────────┐       ┌─────────────┐       ┌─────────────┐
│   Folder    │1     *│    Feed     │1     *│   Article   │
├─────────────┤◄──────├─────────────┤◊──────├─────────────┤
│ Id (PK)     │       │ Id (PK)     │       │ Id (PK)     │
│ Name        │       │ Title       │       │ Title       │
│ CreatedAt   │       │ FeedUrl     │       │ Content     │
│ UpdatedAt   │       │ FolderId(FK)│       │ FeedId (FK) │
└─────────────┘       │ IsEnabled   │       │ IsRead      │
                      │ UnreadCount │       │ IsStarred   │
                      └─────────────┘       │ Embedding   │
                                            └─────────────┘
```

### 核心实体

#### Feed (订阅源)
- 基本信息: Title, FeedUrl, SiteUrl, Description
- 状态: IsEnabled, UnreadCount, LastUpdated
- 配置: RefreshIntervalMinutes, FolderId

#### Article (文章)
- 基本信息: Title, Author, Link, PublishedAt
- 内容: Summary, Content, ImageUrl
- 状态: IsRead, IsStarred, ReadingProgress
- 智能字段: EmbeddingJson, AiSummary, KeywordsJson, IsIndexed

#### Folder (文件夹)
- 基本信息: Name, OrderIndex
- 关系: 包含多个 Feed

---

## 安全设计

### 数据安全
- ✅ SQLite 数据库存储在应用数据目录
- ✅ 无敏感信息硬编码
- ✅ 配置通过 appsettings.json 管理

### 网络安全
- ✅ HTTPS 强制
- ✅ 请求重试策略 (Polly)
- ✅ 超时控制

### 自问清单
- ✅ 无 SQL 注入风险 (使用 EF Core 参数化查询)
- ✅ 无 XSS 风险 (WebView2 内容隔离)
- ✅ 边界情况处理 (空值、网络失败)
- ✅ 符合命名规范
- ✅ 可被单元测试覆盖

---

## 性能优化

### 数据库优化
- 索引: FeedId, IsRead, PublishedAt, IsStarred
- 懒加载导航属性
- 批量操作支持

### UI 优化
- 虚拟化列表
- 图片缓存
- 异步加载

### 后台优化
- 定时刷新间隔控制
- 增量更新
- 内存管理

---

## 扩展性设计

### 插件系统预留
- 服务接口定义清晰
- 依赖注入容器支持
- 配置外部化

### 多平台支持
- MAUI 跨平台架构
- Windows 特定代码隔离在 Platform 目录

---

## 开发规范

### 代码组织
```
src/
├── NetNewsWire.Windows/          # 主项目
│   ├── Converters/               # 值转换器
│   ├── Data/                     # 数据库上下文
│   ├── Helpers/                  # 辅助类
│   ├── Models/                   # 数据模型
│   │   ├── Entities/             # 数据库实体
│   │   └── Parsing/              # 解析模型
│   ├── Platform/                 # 平台特定代码
│   ├── Repositories/             # 数据访问层
│   │   └── Interfaces/           # 仓储接口
│   ├── Services/                 # 业务服务层
│   │   └── Interfaces/           # 服务接口
│   ├── ViewModels/               # 视图模型
│   ├── Views/                    # 视图页面
│   │   └── Dialogs/              # 对话框
│   └── Platforms/                # MAUI 平台代码
└── NetNewsWire.Windows.Tests/    # 测试项目
```

### 命名规范
- 类名: PascalCase (如 `FeedService`)
- 接口名: I + PascalCase (如 `IFeedService`)
- 方法名: PascalCase (如 `GetFeedById`)
- 私有字段: _camelCase (如 `_dbContext`)
- 常量: UPPER_SNAKE_CASE

### 注释规范
- 所有公共 API 必须有 XML 文档注释
- 复杂逻辑需要行内注释说明
- 边界情况和异常处理需要注释

---

## 版本历史

| 版本 | 日期 | 说明 |
|------|------|------|
| V0.100 | 2026-02-15 | 初始版本，基础 RSS 功能完成 |

---

## 相关文档

- [README.md](README.md) - 项目说明
- [CODE_DIRECTORY.md](CODE_DIRECTORY.md) - 代码目录
- [CHANGELOG.md](CHANGELOG.md) - 变更日志
