using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 记忆服务接口
/// 提供智能记忆系统的核心功能，灵感来自 MemSearch
/// </summary>
public interface IMemoryService
{
    /// <summary>
    /// 保存记忆
    /// 将内容保存为 Markdown 格式的记忆
    /// </summary>
    /// <param name="title">记忆标题</param>
    /// <param name="content">记忆内容（Markdown 格式）</param>
    /// <param name="type">记忆类型</param>
    /// <param name="source">记忆来源</param>
    /// <param name="tags">标签列表</param>
    /// <returns>创建的记忆实体</returns>
    Task<Memory> SaveMemoryAsync(
        string title,
        string content,
        MemoryType type = MemoryType.UserPreference,
        string? source = null,
        List<string>? tags = null);

    /// <summary>
    /// 搜索记忆
    /// 支持本地全文搜索和云端语义搜索
    /// </summary>
    /// <param name="query">搜索查询</param>
    /// <param name="topK">返回结果数量</param>
    /// <param name="useCloudSearch">是否使用云端语义搜索</param>
    /// <returns>搜索结果列表</returns>
    Task<List<MemorySearchResult>> SearchAsync(
        string query,
        int topK = 5,
        bool useCloudSearch = false);

    /// <summary>
    /// 索引文章
    /// 将文章内容索引到记忆系统
    /// </summary>
    /// <param name="article">文章实体</param>
    /// <returns>是否索引成功</returns>
    Task<bool> IndexArticleAsync(Article article);

    /// <summary>
    /// 批量索引文章
    /// </summary>
    /// <param name="articles">文章列表</param>
    /// <returns>成功索引的数量</returns>
    Task<int> IndexArticlesAsync(IEnumerable<Article> articles);

    /// <summary>
    /// 记录用户阅读行为
    /// 自动生成阅读历史记忆
    /// </summary>
    /// <param name="article">阅读的文章</param>
    /// <param name="readingDuration">阅读时长（秒）</param>
    /// <param name="readingProgress">阅读进度（百分比）</param>
    /// <returns>创建的记忆实体</returns>
    Task<Memory> RecordReadingAsync(
        Article article,
        int readingDuration,
        int readingProgress);

    /// <summary>
    /// 记录用户偏好
    /// </summary>
    /// <param name="preference">偏好内容</param>
    /// <param name="category">偏好类别</param>
    /// <returns>创建的记忆实体</returns>
    Task<Memory> RecordPreferenceAsync(string preference, string category);

    /// <summary>
    /// 获取用户偏好
    /// </summary>
    /// <param name="category">偏好类别（可选）</param>
    /// <returns>偏好记忆列表</returns>
    Task<List<Memory>> GetPreferencesAsync(string? category = null);

    /// <summary>
    /// 获取相关记忆
    /// 根据上下文获取相关的记忆
    /// </summary>
    /// <param name="context">上下文内容</param>
    /// <param name="topK">返回结果数量</param>
    /// <returns>相关记忆列表</returns>
    Task<List<Memory>> GetRelevantMemoriesAsync(string context, int topK = 5);

    /// <summary>
    /// 同步到云端
    /// 将本地记忆同步到 MemSearch 云端服务
    /// </summary>
    /// <returns>同步的记忆数量</returns>
    Task<int> SyncToCloudAsync();

    /// <summary>
    /// 导出记忆为 Markdown
    /// </summary>
    /// <param name="memoryId">记忆 ID</param>
    /// <returns>Markdown 格式的记忆内容</returns>
    Task<string> ExportAsMarkdownAsync(Guid memoryId);

    /// <summary>
    /// 导出所有记忆为 Markdown 文件
    /// </summary>
    /// <param name="outputDirectory">输出目录</param>
    /// <returns>导出的文件数量</returns>
    Task<int> ExportAllAsMarkdownAsync(string outputDirectory);

    /// <summary>
    /// 从 Markdown 导入记忆
    /// </summary>
    /// <param name="markdownContent">Markdown 内容</param>
    /// <param name="type">记忆类型</param>
    /// <returns>导入的记忆实体</returns>
    Task<Memory> ImportFromMarkdownAsync(string markdownContent, MemoryType type = MemoryType.UserNote);

    /// <summary>
    /// 清理过期记忆
    /// </summary>
    /// <param name="olderThanDays">超过指定天数的记忆</param>
    /// <returns>清理的记忆数量</returns>
    Task<int> CleanupOldMemoriesAsync(int olderThanDays = 90);

    /// <summary>
    /// 获取记忆统计信息
    /// </summary>
    /// <returns>统计信息字典</returns>
    Task<Dictionary<string, object>> GetStatisticsAsync();
}

/// <summary>
/// 记忆搜索结果
/// 包含记忆内容和相关性分数
/// </summary>
public class MemorySearchResult
{
    /// <summary>
    /// 记忆实体
    /// </summary>
    public required Memory Memory { get; set; }

    /// <summary>
    /// 相关性分数（0-1）
    /// </summary>
    public double Score { get; set; }

    /// <summary>
    /// 搜索来源（本地/云端）
    /// </summary>
    public string Source { get; set; } = "local";

    /// <summary>
    /// 高亮的匹配片段
    /// </summary>
    public string? HighlightedSnippet { get; set; }
}
