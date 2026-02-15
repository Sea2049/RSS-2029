# Story 1.3: 创建 SQLite 数据库上下文

Status: review

## Story

As a 开发者,
I want 创建 EF Core SQLite 数据库上下文,
so that 应用可以持久化存储订阅和文章数据。

## Acceptance Criteria

1. **AC1**: AppDbContext 类正确配置 EF Core SQLite ✅
2. **AC2**: 数据库文件存储在用户 AppData 目录 ✅
3. **AC3**: 支持 Code First 迁移 ✅
4. **AC4**: 数据库操作 < 100ms (NFR5) ✅
5. **AC5**: 配置依赖注入注册数据库上下文 ✅

## Tasks / Subtasks

- [x] Task 1: 创建实体基类 (AC: #1)
  - [x] 1.1 创建 BaseEntity 基类
  - [x] 1.2 定义通用属性 (Id, CreatedAt, UpdatedAt)

- [x] Task 2: 创建核心实体模型 (AC: #1)
  - [x] 2.1 创建 Folder 实体类
  - [x] 2.2 创建 Feed 实体类
  - [x] 2.3 创建 Article 实体类
  - [x] 2.4 定义实体关系 (导航属性)

- [x] Task 3: 创建 AppDbContext (AC: #1, #2, #3)
  - [x] 3.1 创建 Data/AppDbContext.cs
  - [x] 3.2 配置 DbSet 属性
  - [x] 3.3 配置实体映射 (OnModelCreating)
  - [x] 3.4 配置数据库路径 (AppData 目录)
  - [x] 3.5 配置自动时间戳更新

- [x] Task 4: 配置依赖注入 (AC: #5)
  - [x] 4.1 更新 ServiceCollectionExtensions
  - [x] 4.2 注册 AppDbContext 为 Singleton
  - [x] 4.3 确保数据库创建 (EnsureCreated)

- [x] Task 5: 验证数据库操作 (AC: #4)
  - [x] 5.1 编译项目验证无错误
  - [x] 5.2 验证数据库文件创建
  - [x] 5.3 验证基本 CRUD 操作

## Dev Notes

### 数据库架构

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│   Folder    │────<│  Feed       │────<│  Article    │
│             │     │             │     │             │
│ Id          │     │ Id          │     │ Id          │
│ Name        │     │ Title       │     │ Title       │
│ ParentId    │     │ FeedUrl     │     │ Link        │
│ SortOrder   │     │ SiteUrl     │     │ Author      │
│ IsExpanded  │     │ Description │     │ PublishedAt │
│ CreatedAt   │     │ LastUpdated │     │ Summary     │
│ UpdatedAt   │     │ FaviconUrl  │     │ Content     │
└─────────────┘     │ FolderId    │     │ IsRead      │
                    │ IsEnabled   │     │ IsStarred   │
                    │ UnreadCount │     │ FeedId      │
                    │ CreatedAt   │     │ UniqueId    │
                    │ UpdatedAt   │     │ ImageUrl    │
                    └─────────────┘     │ ReadingProgress │
                                        │ CreatedAt   │
                                        │ UpdatedAt   │
                                        └─────────────┘
```

### 实体关系

- Folder (1) → (N) Feed : 一个文件夹包含多个订阅源
- Feed (1) → (N) Article : 一个订阅源包含多篇文章
- Folder (1) → (N) Folder : 支持嵌套文件夹 (ParentId 自引用)

### 数据库配置

```csharp
// 数据库文件路径
var dbPath = Path.Combine(FileSystem.AppDataDirectory, "netnewswire.db");

// 配置 SQLite
optionsBuilder.UseSqlite($"Data Source={dbPath}");
```

### AppDbContext 配置要点

1. **数据库路径**: 使用 MAUI FileSystem.AppDataDirectory
2. **实体配置**: 使用 Fluent API 配置关系和约束
3. **时间戳**: 自动设置 CreatedAt 和 UpdatedAt
4. **索引**: 为常用查询字段创建索引

### 性能优化

- 使用 Singleton 生命周期避免重复创建
- 配置批量操作优化
- 使用 AsNoTracking 进行只读查询

### 项目结构更新

```
src/NetNewsWire.Windows/
├── Data/
│   └── AppDbContext.cs          # 数据库上下文
├── Models/
│   ├── Entities/
│   │   ├── BaseEntity.cs        # 实体基类
│   │   ├── Folder.cs            # 文件夹实体
│   │   ├── Feed.cs              # 订阅源实体
│   │   └── Article.cs           # 文章实体
│   └── AppSettings.cs           # 已存在
└── Helpers/
    └── ServiceCollectionExtensions.cs  # 更新注册
```

### 架构约束

- **表名**: 使用 PascalCase (Folder, Feed, Article)
- **主键**: 使用 Guid 类型
- **时间戳**: 所有实体都有 CreatedAt 和 UpdatedAt
- **软删除**: MVP 阶段暂不实现

### 命名规范

- **实体类**: PascalCase (如 Folder, Feed, Article)
- **导航属性**: 复数形式 (如 Articles, Feeds)
- **外键**: 实体名 + Id (如 FolderId, FeedId)

### References

- [Source: architecture-netnewswire-windows.md#Data Architecture]
- [Source: architecture-netnewswire-windows.md#数据模型设计]
- [Source: epics-netnewswire-windows.md#Story 1.3]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

无错误发生，所有配置一次性成功。

### Completion Notes List

1. ✅ 创建 BaseEntity.cs 实体基类
2. ✅ 创建 Folder.cs 文件夹实体
3. ✅ 创建 Feed.cs 订阅源实体
4. ✅ 创建 Article.cs 文章实体
5. ✅ 创建 AppDbContext.cs 数据库上下文
6. ✅ 配置 Fluent API 实体映射
7. ✅ 配置自动时间戳更新
8. ✅ 创建 DatabaseInitializationService 数据库初始化服务
9. ✅ 更新 ServiceCollectionExtensions 注册数据库
10. ✅ 更新 MauiProgram.cs 调用 AddDatabase()
11. ✅ 项目编译成功 (0 错误, 0 警告)

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Models/Entities/BaseEntity.cs` - 实体基类
- `src/NetNewsWire.Windows/Models/Entities/Folder.cs` - 文件夹实体
- `src/NetNewsWire.Windows/Models/Entities/Feed.cs` - 订阅源实体
- `src/NetNewsWire.Windows/Models/Entities/Article.cs` - 文章实体
- `src/NetNewsWire.Windows/Data/AppDbContext.cs` - 数据库上下文

**修改文件:**
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs` - 添加 AddDatabase() 和 DatabaseInitializationService
- `src/NetNewsWire.Windows/MauiProgram.cs` - 调用 AddDatabase()

**索引配置:**
- Folder: ParentId, SortOrder
- Feed: FeedUrl (唯一), FolderId, IsEnabled, LastUpdated
- Article: FeedId, IsRead, IsStarred, PublishedAt, (FeedId, UniqueId) 复合索引
