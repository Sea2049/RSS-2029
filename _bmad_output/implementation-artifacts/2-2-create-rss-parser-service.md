# Story 2.2: 创建 RSS 解析服务

Status: review

## Story

As a 开发者,
I want 创建 RSS/Atom 解析服务,
so that 应用可以解析订阅源内容。

## Acceptance Criteria

1. **AC1**: 支持 RSS 2.0 格式解析 ✅
2. **AC2**: 支持 Atom 格式解析 ✅
3. **AC3**: 支持 JSON Feed 格式解析 ✅
4. **AC4**: 无效/损坏的 RSS 源不抛出异常 (NFR12) ✅
5. **AC5**: 返回 Result 模式处理错误 ✅
6. **AC6**: 配置 HttpClient Factory 和 Polly 重试策略 ✅

## Tasks / Subtasks

- [x] Task 1: 创建解析结果模型 (AC: #5)
  - [x] 1.1 创建 Result 模式类
  - [x] 1.2 创建 ParsedFeed 模型
  - [x] 1.3 创建 ParsedArticle 模型

- [x] Task 2: 创建 IRssParser 接口 (AC: #1, #2, #3)
  - [x] 2.1 创建 IRssParser 接口
  - [x] 2.2 定义 ParseAsync 方法
  - [x] 2.3 定义 FetchAndParseAsync 方法

- [x] Task 3: 实现 RssParser 服务 (AC: #1, #2, #3, #4)
  - [x] 3.1 创建 RssParser 类
  - [x] 3.2 实现 RSS 2.0 解析
  - [x] 3.3 实现 Atom 解析
  - [x] 3.4 实现 JSON Feed 解析
  - [x] 3.5 实现格式自动检测
  - [x] 3.6 实现错误处理

- [x] Task 4: 配置 HttpClient (AC: #6)
  - [x] 4.1 创建 HttpClient 配置
  - [x] 4.2 配置 Polly 重试策略
  - [x] 4.3 配置超时设置

- [x] Task 5: 注册到 DI 容器 (AC: #6)
  - [x] 5.1 更新 ServiceCollectionExtensions
  - [x] 5.2 注册 HttpClient 和 RssParser

- [x] Task 6: 验证实现 (AC: #4)
  - [x] 6.1 编译项目验证无错误
  - [x] 6.2 验证 DI 注册正确

## Dev Notes

### 解析结果模型

```csharp
// Result 模式
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public Exception? Exception { get; }
}

// 解析后的 Feed
public class ParsedFeed
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public string? SiteUrl { get; set; }
    public string? ImageUrl { get; set; }
    public List<ParsedArticle> Articles { get; set; }
}

// 解析后的文章
public class ParsedArticle
{
    public string Title { get; set; }
    public string? Link { get; set; }
    public string? Author { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? Summary { get; set; }
    public string? Content { get; set; }
    public string? UniqueId { get; set; }
    public string? ImageUrl { get; set; }
}
```

### RSS 解析策略

使用 System.ServiceModel.Syndication 解析 RSS/Atom：
- Rss20FeedFormatter - RSS 2.0
- Atom10FeedFormatter - Atom 1.0

JSON Feed 使用 System.Text.Json 解析。

### HttpClient 配置

```csharp
services.AddHttpClient<IRssParser, RssParser>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("NetNewsWire-Windows/1.0");
})
.AddTransientHttpErrorPolicy(builder => builder
    .WaitAndRetryAsync(3, retryAttempt => 
        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));
```

### 错误处理

- 无效 XML: 返回 Result.Failure
- 网络错误: 返回 Result.Failure
- 空内容: 返回 Result.Failure
- 格式不支持: 返回 Result.Failure

### 项目结构更新

```
src/NetNewsWire.Windows/
├── Models/
│   ├── Parsing/
│   │   ├── Result.cs
│   │   ├── ParsedFeed.cs
│   │   └── ParsedArticle.cs
├── Services/
│   ├── Interfaces/
│   │   └── IRssParser.cs
│   └── RssParser.cs
└── Helpers/
    └── ServiceCollectionExtensions.cs
```

### 架构约束

- **异步方法**: 所有网络请求使用异步方法
- **超时控制**: 默认 30 秒超时
- **重试策略**: 指数退避重试 3 次
- **User-Agent**: 标识客户端身份

### 命名规范

- **接口**: IParser (如 IRssParser)
- **实现**: Parser (如 RssParser)
- **模型**: ParsedXxx (如 ParsedFeed, ParsedArticle)

### References

- [Source: architecture-netnewswire-windows.md#RSS 解析]
- [Source: architecture-netnewswire-windows.md#网络请求策略]
- [Source: epics-netnewswire-windows.md#Story 2.2]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

修复了两个编译错误：
1. SyndicationFeed 没有 Subtitle 属性，改为 Description
2. JSON Feed 解析中 dt 变量重复定义，改为 pubDt 和 modDt

### Completion Notes List

1. ✅ 创建 Models/Parsing 目录
2. ✅ 创建 Result.cs 通用结果模式类
3. ✅ 创建 ParsedFeed.cs 解析后订阅源模型
4. ✅ 创建 ParsedArticle.cs 解析后文章模型
5. ✅ 创建 IRssParser.cs 接口 (5 个方法)
6. ✅ 实现 RssParser.cs 服务类
   - 支持 RSS 2.0 解析 (使用 SyndicationFeed)
   - 支持 Atom 1.0 解析 (使用 Atom10FeedFormatter)
   - 支持 JSON Feed 解析 (使用 System.Text.Json)
   - 实现格式自动检测
   - 实现错误处理和日志记录
7. ✅ 添加 NuGet 包
   - System.ServiceModel.Syndication 8.0.0
   - Microsoft.Extensions.Http.Polly 8.0.1
8. ✅ 更新 ServiceCollectionExtensions.cs
   - 添加 AddHttpServices 方法
   - 配置 HttpClient Factory
   - 配置 Polly 重试策略 (指数退避 3 次)
9. ✅ 更新 MauiProgram.cs 注册 HTTP 服务
10. ✅ 项目编译成功 (0 错误, 0 警告)

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Models/Parsing/Result.cs` - 通用结果模式类
- `src/NetNewsWire.Windows/Models/Parsing/ParsedFeed.cs` - 解析后订阅源模型
- `src/NetNewsWire.Windows/Models/Parsing/ParsedArticle.cs` - 解析后文章模型
- `src/NetNewsWire.Windows/Services/Interfaces/IRssParser.cs` - RSS 解析服务接口
- `src/NetNewsWire.Windows/Services/RssParser.cs` - RSS 解析服务实现

**修改文件:**
- `src/NetNewsWire.Windows/NetNewsWire.Windows.csproj` - 添加 NuGet 包引用
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs` - 添加 AddHttpServices 方法
- `src/NetNewsWire.Windows/MauiProgram.cs` - 注册 HTTP 服务

**功能统计:**
- IRssParser: 5 个方法
- FeedFormat 枚举: 5 个值
- 支持格式: RSS 2.0, RSS 1.0, Atom 1.0, JSON Feed
