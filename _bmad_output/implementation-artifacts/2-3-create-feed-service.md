# Story 2.3: 创建 FeedService 业务服务

Status: in-progress

## Story

As a 开发者,
I want 创建 FeedService 业务服务,
so that 应用可以管理订阅源的业务逻辑。

## Acceptance Criteria

1. **AC1**: 创建 IFeedService 接口定义业务方法 ✅
2. **AC2**: 实现 AddFeedAsync 方法（验证 URL、解析 Feed、保存到数据库） ✅
3. **AC3**: 实现 DeleteFeedAsync 方法 ✅
4. **AC4**: 实现 UpdateFeedAsync 方法 ✅
5. **AC5**: 实现 RefreshFeedAsync 方法（获取新文章、更新未读计数） ✅
6. **AC6**: 使用 Result<T> 模式返回结果 ✅
7. **AC7**: 记录所有操作日志 ✅

## Tasks / Subtasks

- [x] Task 1: 创建 IFeedService 接口 (AC: #1)
  - [x] 1.1 创建 Services/Interfaces/IFeedService.cs
  - [x] 1.2 定义 AddFeedAsync 方法
  - [x] 1.3 定义 DeleteFeedAsync 方法
  - [x] 1.4 定义 UpdateFeedAsync 方法
  - [x] 1.5 定义 RefreshFeedAsync 方法
  - [x] 1.6 定义 GetFeedsAsync 等查询方法

- [x] Task 2: 实现 FeedService 类 (AC: #2, #3, #4, #5, #6, #7)
  - [x] 2.1 创建 Services/FeedService.cs
  - [x] 2.2 注入 IFeedRepository 和 IRssParser
  - [x] 2.3 实现 AddFeedAsync（验证、解析、保存）
  - [x] 2.4 实现 DeleteFeedAsync
  - [x] 2.5 实现 UpdateFeedAsync
  - [x] 2.6 实现 RefreshFeedAsync
  - [x] 2.7 实现查询方法
  - [x] 2.8 添加日志记录

- [x] Task 3: 注册到 DI 容器 (AC: #7)
  - [x] 3.1 更新 ServiceCollectionExtensions
  - [x] 3.2 注册 FeedService

- [x] Task 4: 验证实现 (AC: #6)
  - [x] 4.1 编译项目验证无错误
  - [x] 4.2 验证 DI 注册正确

## Review Follow-ups (AI)

- [x] [AI-Review][HIGH] Issue #1: 添加单元测试覆盖 - 创建 FeedServiceTests.cs ✅ (已完成)
- [ ] [AI-Review][LOW] Issue #8: 已添加参数空值检查 ✅ (已修复)
- [ ] [AI-Review][LOW] Issue #9: 考虑使用 SecurityElement.Escape 替代手动 XML 转义
- [ ] [AI-Review][LOW] Issue #10: 如添加 HttpClient 等资源，实现 IDisposable

## Dev Notes

### IFeedService 接口设计

```csharp
public interface IFeedService
{
    Task<Result<Feed>> AddFeedAsync(string feedUrl, Guid? folderId = null, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteFeedAsync(Guid feedId, CancellationToken cancellationToken = default);
    Task<Result<Feed>> UpdateFeedAsync(Feed feed, CancellationToken cancellationToken = default);
    Task<Result<Feed>> RefreshFeedAsync(Guid feedId, CancellationToken cancellationToken = default);
    Task<Result<bool>> RefreshAllFeedsAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Feed>>> GetAllFeedsAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Feed>>> GetFeedsByFolderAsync(Guid? folderId, CancellationToken cancellationToken = default);
    Task<Result<Feed?>> GetFeedByIdAsync(Guid feedId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Article>>> GetNewArticlesAsync(Guid feedId, CancellationToken cancellationToken = default);
    Task<Result<int>> ImportOpmlAsync(string opmlContent, CancellationToken cancellationToken = default);
    Task<Result<string>> ExportOpmlAsync(CancellationToken cancellationToken = default);
    Task<Result<bool>> MarkAllAsReadAsync(Guid feedId, CancellationToken cancellationToken = default);
}
```

### References

- [Source: architecture-netnewswire-windows.md#Service Layer]
- [Source: epics-netnewswire-windows.md#Story 2.3]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

修复了多个编译错误：
1. Feed 实体使用 FaviconUrl 而非 ImageUrl
2. Feed 实体使用 LastRefreshAttempt 而非 LastRefreshedAt
3. Article 实体使用 IsStarred 而非 IsFavorite
4. 更正命名空间引用 (Models.Entities)

### Code Review Fixes Applied (2026-02-14)

1. ✅ **Issue #2**: 修复 XXE 漏洞 - 使用安全的 XmlReaderSettings 禁用外部实体
2. ✅ **Issue #3**: 优化 RefreshFeedAsync 性能 - 添加 GetUniqueIdsByFeedIdAsync 方法
3. ✅ **Issue #4**: 添加 URL 协议验证 - 仅允许 HTTP/HTTPS
4. ✅ **Issue #5**: 添加并发控制 - 使用 SemaphoreSlim 限制最多 5 个并发请求
5. ✅ **Issue #6**: 改进 ImportOpmlAsync 错误处理 - 记录失败详情
6. ✅ **Issue #7**: 添加参数空值检查

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Services/Interfaces/IFeedService.cs` - 订阅源业务服务接口
- `src/NetNewsWire.Windows/Services/FeedService.cs` - 订阅源业务服务实现

**修改文件:**
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs` - 注册 FeedService
- `src/NetNewsWire.Windows/Repositories/Interfaces/IArticleRepository.cs` - 添加 GetUniqueIdsByFeedIdAsync
- `src/NetNewsWire.Windows/Repositories/ArticleRepository.cs` - 实现 GetUniqueIdsByFeedIdAsync

**方法统计:**
- IFeedService: 13 个方法
- FeedService: 13 个方法实现
- 额外功能: OPML 导入/导出
