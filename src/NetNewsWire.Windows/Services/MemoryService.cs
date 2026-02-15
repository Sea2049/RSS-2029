using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 记忆服务实现
/// 提供智能记忆系统的核心功能，灵感来自 MemSearch
/// 支持 Markdown-first 的记忆存储和语义搜索
/// </summary>
public class MemoryService : IMemoryService
{
    private readonly IMemoryRepository _memoryRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly ILogger<MemoryService> _logger;

    /// <summary>
    /// 云端搜索客户端（可选）
    /// </summary>
    private readonly IMemSearchClient? _memSearchClient;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="memoryRepository">记忆仓储</param>
    /// <param name="articleRepository">文章仓储</param>
    /// <param name="logger">日志服务</param>
    /// <param name="memSearchClient">云端搜索客户端（可选）</param>
    public MemoryService(
        IMemoryRepository memoryRepository,
        IArticleRepository articleRepository,
        ILogger<MemoryService> logger,
        IMemSearchClient? memSearchClient = null)
    {
        _memoryRepository = memoryRepository;
        _articleRepository = articleRepository;
        _logger = logger;
        _memSearchClient = memSearchClient;
    }

    /// <summary>
    /// 保存记忆
    /// 将内容保存为 Markdown 格式的记忆
    /// 自动检测重复内容
    /// </summary>
    /// <param name="title">记忆标题</param>
    /// <param name="content">记忆内容（Markdown 格式）</param>
    /// <param name="type">记忆类型</param>
    /// <param name="source">记忆来源</param>
    /// <param name="tags">标签列表</param>
    /// <returns>创建的记忆实体</returns>
    public async Task<Memory> SaveMemoryAsync(
        string title,
        string content,
        MemoryType type = MemoryType.UserPreference,
        string? source = null,
        List<string>? tags = null)
    {
        // 计算内容哈希值
        var contentHash = ComputeContentHash(content);

        // 检查是否已存在相同内容的记忆
        var existingMemory = await _memoryRepository.GetByContentHashAsync(contentHash);
        if (existingMemory != null)
        {
            _logger.LogInformation("发现重复记忆，跳过保存: {Title}", title);
            return existingMemory;
        }

        // 创建新记忆
        var memory = new Memory
        {
            Title = title,
            Content = content,
            Type = type,
            Source = source,
            ContentHash = contentHash,
            TagsJson = tags != null ? JsonSerializer.Serialize(tags) : null,
            ImportanceScore = CalculateInitialImportance(type)
        };

        return await _memoryRepository.AddAsync(memory);
    }

    /// <summary>
    /// 搜索记忆
    /// 支持本地全文搜索和云端语义搜索
    /// </summary>
    /// <param name="query">搜索查询</param>
    /// <param name="topK">返回结果数量</param>
    /// <param name="useCloudSearch">是否使用云端语义搜索</param>
    /// <returns>搜索结果列表</returns>
    public async Task<List<MemorySearchResult>> SearchAsync(
        string query,
        int topK = 5,
        bool useCloudSearch = false)
    {
        var results = new List<MemorySearchResult>();

        // 本地搜索
        var localMemories = await _memoryRepository.SearchAsync(query, topK);
        foreach (var memory in localMemories)
        {
            // 增加访问计数
            await _memoryRepository.IncrementAccessCountAsync(memory.Id);

            results.Add(new MemorySearchResult
            {
                Memory = memory,
                Score = CalculateLocalRelevanceScore(memory, query),
                Source = "local",
                HighlightedSnippet = GenerateHighlightedSnippet(memory.Content, query)
            });
        }

        // 云端语义搜索（如果启用且有客户端）
        if (useCloudSearch && _memSearchClient != null)
        {
            try
            {
                var cloudResults = await _memSearchClient.SearchAsync(query, topK);
                foreach (var cloudResult in cloudResults)
                {
                    // 合并云端结果，避免重复
                    if (!results.Any(r => r.Memory.ContentHash == cloudResult.Memory.ContentHash))
                    {
                        results.Add(cloudResult);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "云端搜索失败，使用本地结果");
            }
        }

        // 按相关性分数排序
        return results
            .OrderByDescending(r => r.Score)
            .Take(topK)
            .ToList();
    }

    /// <summary>
    /// 索引文章
    /// 将文章内容索引到记忆系统
    /// </summary>
    /// <param name="article">文章实体</param>
    /// <returns>是否索引成功</returns>
    public async Task<bool> IndexArticleAsync(Article article)
    {
        try
        {
            // 检查文章是否已索引
            if (article.IsIndexed && !string.IsNullOrEmpty(article.ContentHash))
            {
                var newHash = ComputeContentHash(article.Content ?? article.Summary ?? "");
                if (newHash == article.ContentHash)
                {
                    _logger.LogDebug("文章已索引且内容未变化，跳过: {Title}", article.Title);
                    return true;
                }
            }

            // 创建文章摘要记忆
            var content = BuildArticleMemoryContent(article);
            var memory = await SaveMemoryAsync(
                title: $"文章: {article.Title}",
                content: content,
                type: MemoryType.ArticleSummary,
                source: article.Link,
                tags: ExtractKeywords(article));

            // 关联文章
            memory.ArticleId = article.Id;
            memory.FeedId = article.FeedId;
            await _memoryRepository.UpdateAsync(memory);

            // 更新文章索引状态
            article.IsIndexed = true;
            article.ContentHash = ComputeContentHash(article.Content ?? article.Summary ?? "");
            article.EmbeddingUpdatedAt = DateTime.UtcNow;

            _logger.LogInformation("索引文章: {Title}", article.Title);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "索引文章失败: {Title}", article.Title);
            return false;
        }
    }

    /// <summary>
    /// 批量索引文章
    /// </summary>
    /// <param name="articles">文章列表</param>
    /// <returns>成功索引的数量</returns>
    public async Task<int> IndexArticlesAsync(IEnumerable<Article> articles)
    {
        int successCount = 0;
        foreach (var article in articles)
        {
            if (await IndexArticleAsync(article))
            {
                successCount++;
            }
        }
        return successCount;
    }

    /// <summary>
    /// 记录用户阅读行为
    /// 自动生成阅读历史记忆
    /// </summary>
    /// <param name="article">阅读的文章</param>
    /// <param name="readingDuration">阅读时长（秒）</param>
    /// <param name="readingProgress">阅读进度（百分比）</param>
    /// <returns>创建的记忆实体</returns>
    public async Task<Memory> RecordReadingAsync(
        Article article,
        int readingDuration,
        int readingProgress)
    {
        var content = $@"## 阅读记录

**文章**: {article.Title}
**作者**: {article.Author ?? "未知"}
**来源**: {article.Feed?.Title ?? "未知"}
**阅读时长**: {readingDuration} 秒
**阅读进度**: {readingProgress}%
**时间**: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}

### 摘要
{article.Summary ?? "无摘要"}
";

        var memory = await SaveMemoryAsync(
            title: $"阅读: {article.Title}",
            content: content,
            type: MemoryType.ReadingHistory,
            source: article.Link,
            tags: new List<string> { "阅读记录", article.Feed?.Title ?? "" });

        memory.ArticleId = article.Id;
        memory.FeedId = article.FeedId;
        memory.ImportanceScore = CalculateReadingImportance(readingDuration, readingProgress);

        return await _memoryRepository.UpdateAsync(memory);
    }

    /// <summary>
    /// 记录用户偏好
    /// </summary>
    /// <param name="preference">偏好内容</param>
    /// <param name="category">偏好类别</param>
    /// <returns>创建的记忆实体</returns>
    public async Task<Memory> RecordPreferenceAsync(string preference, string category)
    {
        var content = $@"## 用户偏好

**类别**: {category}
**偏好**: {preference}
**记录时间**: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}
";

        return await SaveMemoryAsync(
            title: $"偏好: {category}",
            content: content,
            type: MemoryType.UserPreference,
            source: "用户输入",
            tags: new List<string> { "用户偏好", category });
    }

    /// <summary>
    /// 获取用户偏好
    /// </summary>
    /// <param name="category">偏好类别（可选）</param>
    /// <returns>偏好记忆列表</returns>
    public async Task<List<Memory>> GetPreferencesAsync(string? category = null)
    {
        var preferences = await _memoryRepository.GetByTypeAsync(MemoryType.UserPreference);

        if (!string.IsNullOrEmpty(category))
        {
            preferences = preferences
                .Where(m => m.TagsJson != null && m.TagsJson.Contains(category))
                .ToList();
        }

        return preferences;
    }

    /// <summary>
    /// 获取相关记忆
    /// 根据上下文获取相关的记忆
    /// </summary>
    /// <param name="context">上下文内容</param>
    /// <param name="topK">返回结果数量</param>
    /// <returns>相关记忆列表</returns>
    public async Task<List<Memory>> GetRelevantMemoriesAsync(string context, int topK = 5)
    {
        var results = await SearchAsync(context, topK, useCloudSearch: false);
        return results.Select(r => r.Memory).ToList();
    }

    /// <summary>
    /// 同步到云端
    /// 将本地记忆同步到 MemSearch 云端服务
    /// </summary>
    /// <returns>同步的记忆数量</returns>
    public async Task<int> SyncToCloudAsync()
    {
        if (_memSearchClient == null)
        {
            _logger.LogWarning("云端客户端未配置，跳过同步");
            return 0;
        }

        var unsyncedMemories = await _memoryRepository.GetUnsyncedAsync(100);
        if (!unsyncedMemories.Any())
        {
            return 0;
        }

        int syncCount = 0;
        var syncedIds = new List<Guid>();

        foreach (var memory in unsyncedMemories)
        {
            try
            {
                await _memSearchClient.IndexMemoryAsync(memory);
                syncedIds.Add(memory.Id);
                syncCount++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "同步记忆失败: {Title}", memory.Title);
            }
        }

        // 批量更新同步状态
        if (syncedIds.Any())
        {
            await _memoryRepository.UpdateSyncStatusAsync(syncedIds, true);
        }

        _logger.LogInformation("同步 {Count} 条记忆到云端", syncCount);
        return syncCount;
    }

    /// <summary>
    /// 导出记忆为 Markdown
    /// </summary>
    /// <param name="memoryId">记忆 ID</param>
    /// <returns>Markdown 格式的记忆内容</returns>
    public async Task<string> ExportAsMarkdownAsync(Guid memoryId)
    {
        var memory = await _memoryRepository.GetByIdAsync(memoryId);
        if (memory == null)
        {
            throw new InvalidOperationException($"记忆不存在: {memoryId}");
        }

        return $@"# {memory.Title}

**类型**: {memory.Type}
**来源**: {memory.Source ?? "未知"}
**创建时间**: {memory.CreatedAt:yyyy-MM-dd HH:mm:ss}
**重要性**: {memory.ImportanceScore:P}

{memory.Content}

---
*导出自 NetNewsWire 智能记忆系统*
";
    }

    /// <summary>
    /// 导出所有记忆为 Markdown 文件
    /// </summary>
    /// <param name="outputDirectory">输出目录</param>
    /// <returns>导出的文件数量</returns>
    public async Task<int> ExportAllAsMarkdownAsync(string outputDirectory)
    {
        var memories = await _memoryRepository.GetAllAsync();
        Directory.CreateDirectory(outputDirectory);

        int count = 0;
        foreach (var memory in memories)
        {
            var fileName = $"{memory.CreatedAt:yyyyMMdd}_{memory.Id:N}.md";
            var filePath = Path.Combine(outputDirectory, fileName);
            var content = await ExportAsMarkdownAsync(memory.Id);

            await File.WriteAllTextAsync(filePath, content);
            count++;
        }

        _logger.LogInformation("导出 {Count} 条记忆到 {Directory}", count, outputDirectory);
        return count;
    }

    /// <summary>
    /// 从 Markdown 导入记忆
    /// </summary>
    /// <param name="markdownContent">Markdown 内容</param>
    /// <param name="type">记忆类型</param>
    /// <returns>导入的记忆实体</returns>
    public async Task<Memory> ImportFromMarkdownAsync(string markdownContent, MemoryType type = MemoryType.UserNote)
    {
        // 解析 Markdown 标题
        var lines = markdownContent.Split('\n');
        var title = "导入的记忆";

        foreach (var line in lines)
        {
            if (line.StartsWith("# "))
            {
                title = line.Substring(2).Trim();
                break;
            }
        }

        return await SaveMemoryAsync(
            title: title,
            content: markdownContent,
            type: type,
            source: "Markdown 导入");
    }

    /// <summary>
    /// 清理过期记忆
    /// </summary>
    /// <param name="olderThanDays">超过指定天数的记忆</param>
    /// <returns>清理的记忆数量</returns>
    public async Task<int> CleanupOldMemoriesAsync(int olderThanDays = 90)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
        var memories = await _memoryRepository.GetAllAsync();

        int count = 0;
        foreach (var memory in memories)
        {
            if (memory.CreatedAt < cutoffDate && memory.AccessCount == 0 && memory.ImportanceScore < 0.3)
            {
                await _memoryRepository.DeleteAsync(memory.Id);
                count++;
            }
        }

        _logger.LogInformation("清理 {Count} 条过期记忆", count);
        return count;
    }

    /// <summary>
    /// 获取记忆统计信息
    /// </summary>
    /// <returns>统计信息字典</returns>
    public async Task<Dictionary<string, object>> GetStatisticsAsync()
    {
        var allMemories = await _memoryRepository.GetAllAsync();

        return new Dictionary<string, object>
        {
            ["总记忆数"] = allMemories.Count,
            ["用户偏好数"] = allMemories.Count(m => m.Type == MemoryType.UserPreference),
            ["阅读历史数"] = allMemories.Count(m => m.Type == MemoryType.ReadingHistory),
            ["搜索历史数"] = allMemories.Count(m => m.Type == MemoryType.SearchHistory),
            ["文章摘要数"] = allMemories.Count(m => m.Type == MemoryType.ArticleSummary),
            ["用户笔记数"] = allMemories.Count(m => m.Type == MemoryType.UserNote),
            ["已同步数"] = allMemories.Count(m => m.IsSynced),
            ["未同步数"] = allMemories.Count(m => !m.IsSynced),
            ["平均重要性"] = allMemories.Any() ? allMemories.Average(m => m.ImportanceScore) : 0,
            ["总访问次数"] = allMemories.Sum(m => m.AccessCount)
        };
    }

    #region 私有辅助方法

    /// <summary>
    /// 计算内容哈希值
    /// 使用 SHA-256 算法
    /// </summary>
    private static string ComputeContentHash(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return string.Empty;
        }

        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    /// <summary>
    /// 计算初始重要性分数
    /// 根据记忆类型设置初始重要性
    /// </summary>
    private static double CalculateInitialImportance(MemoryType type)
    {
        return type switch
        {
            MemoryType.UserPreference => 0.8,
            MemoryType.UserNote => 0.7,
            MemoryType.ArticleSummary => 0.5,
            MemoryType.ReadingHistory => 0.4,
            MemoryType.SearchHistory => 0.3,
            MemoryType.SystemMemory => 0.6,
            MemoryType.ConversationContext => 0.7,
            _ => 0.5
        };
    }

    /// <summary>
    /// 计算本地相关性分数
    /// </summary>
    private static double CalculateLocalRelevanceScore(Memory memory, string query)
    {
        double score = 0.5;

        // 标题匹配加分
        if (!string.IsNullOrEmpty(memory.Title) && memory.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
        {
            score += 0.3;
        }

        // 重要性加分
        score += memory.ImportanceScore * 0.2;

        // 访问次数加分
        score += Math.Min(memory.AccessCount * 0.01, 0.1);

        // 最近访问加分
        if (memory.LastAccessedAt.HasValue)
        {
            var daysSinceAccess = (DateTime.UtcNow - memory.LastAccessedAt.Value).Days;
            score += Math.Max(0, 0.1 - daysSinceAccess * 0.005);
        }

        return Math.Min(score, 1.0);
    }

    /// <summary>
    /// 生成高亮片段
    /// </summary>
    private static string? GenerateHighlightedSnippet(string content, string query)
    {
        if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(query))
        {
            return null;
        }

        var index = content.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return content.Length > 200 ? content.Substring(0, 200) + "..." : content;
        }

        var start = Math.Max(0, index - 50);
        var length = Math.Min(200, content.Length - start);
        var snippet = content.Substring(start, length);

        if (start > 0) snippet = "..." + snippet;
        if (start + length < content.Length) snippet = snippet + "...";

        return snippet;
    }

    /// <summary>
    /// 构建文章记忆内容
    /// </summary>
    private static string BuildArticleMemoryContent(Article article)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# {article.Title}");
        sb.AppendLine();

        if (!string.IsNullOrEmpty(article.Author))
        {
            sb.AppendLine($"**作者**: {article.Author}");
        }

        if (article.PublishedAt.HasValue)
        {
            sb.AppendLine($"**发布时间**: {article.PublishedAt:yyyy-MM-dd}");
        }

        if (!string.IsNullOrEmpty(article.Link))
        {
            sb.AppendLine($"**链接**: {article.Link}");
        }

        sb.AppendLine();
        sb.AppendLine("## 摘要");
        sb.AppendLine(article.Summary ?? "无摘要");
        sb.AppendLine();

        if (!string.IsNullOrEmpty(article.Content))
        {
            sb.AppendLine("## 内容片段");
            var contentPreview = article.Content.Length > 500
                ? article.Content.Substring(0, 500) + "..."
                : article.Content;
            sb.AppendLine(contentPreview);
        }

        return sb.ToString();
    }

    /// <summary>
    /// 提取关键词
    /// </summary>
    private static List<string> ExtractKeywords(Article article)
    {
        var keywords = new List<string>();

        if (!string.IsNullOrEmpty(article.Author))
        {
            keywords.Add(article.Author);
        }

        if (article.Feed != null && !string.IsNullOrEmpty(article.Feed.Title))
        {
            keywords.Add(article.Feed.Title);
        }

        // 简单的关键词提取（实际应用中可使用 NLP）
        if (!string.IsNullOrEmpty(article.Title))
        {
            var words = article.Title.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            keywords.AddRange(words.Where(w => w.Length > 3).Take(5));
        }

        return keywords.Distinct().ToList();
    }

    /// <summary>
    /// 计算阅读重要性
    /// </summary>
    private static double CalculateReadingImportance(int readingDuration, int readingProgress)
    {
        // 阅读时长越长，进度越高，重要性越大
        var durationScore = Math.Min(readingDuration / 300.0, 1.0) * 0.5;
        var progressScore = readingProgress / 100.0 * 0.5;
        return durationScore + progressScore;
    }

    #endregion
}
