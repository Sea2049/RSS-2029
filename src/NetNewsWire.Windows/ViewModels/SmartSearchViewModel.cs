using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 智能搜索视图模型
/// 提供语义搜索和记忆管理功能
/// </summary>
public partial class SmartSearchViewModel : ObservableObject
{
    private readonly IMemoryService _memoryService;
    private readonly ILogger<SmartSearchViewModel> _logger;

    /// <summary>
    /// 搜索查询文本
    /// </summary>
    [ObservableProperty]
    private string _searchQuery = string.Empty;

    /// <summary>
    /// 是否正在搜索
    /// </summary>
    [ObservableProperty]
    private bool _isSearching;

    /// <summary>
    /// 是否使用云端搜索
    /// </summary>
    [ObservableProperty]
    private bool _useCloudSearch;

    /// <summary>
    /// 搜索结果列表
    /// </summary>
    public ObservableCollection<MemorySearchResultItem> SearchResults { get; } = new();

    /// <summary>
    /// 最近记忆列表
    /// </summary>
    public ObservableCollection<MemoryItem> RecentMemories { get; } = new();

    /// <summary>
    /// 统计信息
    /// </summary>
    [ObservableProperty]
    private Dictionary<string, object> _statistics = new();

    /// <summary>
    /// 搜索命令
    /// </summary>
    public IAsyncRelayCommand SearchCommand { get; }

    /// <summary>
    /// 保存记忆命令
    /// </summary>
    public IAsyncRelayCommand<string> SaveMemoryCommand { get; }

    /// <summary>
    /// 同步到云端命令
    /// </summary>
    public IAsyncRelayCommand SyncToCloudCommand { get; }

    /// <summary>
    /// 清理过期记忆命令
    /// </summary>
    public IAsyncRelayCommand CleanupMemoriesCommand { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="memoryService">记忆服务</param>
    /// <param name="logger">日志服务</param>
    public SmartSearchViewModel(
        IMemoryService memoryService,
        ILogger<SmartSearchViewModel> logger)
    {
        _memoryService = memoryService;
        _logger = logger;

        SearchCommand = new AsyncRelayCommand(ExecuteSearchAsync);
        SaveMemoryCommand = new AsyncRelayCommand<string>(ExecuteSaveMemoryAsync);
        SyncToCloudCommand = new AsyncRelayCommand(ExecuteSyncToCloudAsync);
        CleanupMemoriesCommand = new AsyncRelayCommand(ExecuteCleanupMemoriesAsync);

        // 初始化时加载统计信息
        _ = LoadStatisticsAsync();
    }

    /// <summary>
    /// 执行搜索
    /// </summary>
    private async Task ExecuteSearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            return;
        }

        IsSearching = true;
        SearchResults.Clear();

        try
        {
            var results = await _memoryService.SearchAsync(
                SearchQuery,
                topK: 10,
                useCloudSearch: UseCloudSearch);

            foreach (var result in results)
            {
                SearchResults.Add(new MemorySearchResultItem(result));
            }

            // 记录搜索历史
            await _memoryService.SaveMemoryAsync(
                title: $"搜索: {SearchQuery}",
                content: $"搜索查询: {SearchQuery}\n结果数: {results.Count}",
                type: MemoryType.SearchHistory);

            _logger.LogInformation("搜索完成: {Query}, 结果数: {Count}", SearchQuery, results.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索失败: {Query}", SearchQuery);
        }
        finally
        {
            IsSearching = false;
        }
    }

    /// <summary>
    /// 保存记忆
    /// </summary>
    /// <param name="content">记忆内容</param>
    private async Task ExecuteSaveMemoryAsync(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        try
        {
            await _memoryService.SaveMemoryAsync(
                title: $"用户笔记: {content.Substring(0, Math.Min(50, content.Length))}...",
                content: content,
                type: MemoryType.UserNote,
                source: "用户输入");

            await LoadStatisticsAsync();
            _logger.LogInformation("保存记忆成功");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存记忆失败");
        }
    }

    /// <summary>
    /// 同步到云端
    /// </summary>
    private async Task ExecuteSyncToCloudAsync()
    {
        try
        {
            var count = await _memoryService.SyncToCloudAsync();
            _logger.LogInformation("同步完成，共 {Count} 条记忆", count);
            await LoadStatisticsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "同步失败");
        }
    }

    /// <summary>
    /// 清理过期记忆
    /// </summary>
    private async Task ExecuteCleanupMemoriesAsync()
    {
        try
        {
            var count = await _memoryService.CleanupOldMemoriesAsync(90);
            _logger.LogInformation("清理完成，共 {Count} 条记忆", count);
            await LoadStatisticsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理失败");
        }
    }

    /// <summary>
    /// 加载统计信息
    /// </summary>
    public async Task LoadStatisticsAsync()
    {
        try
        {
            Statistics = await _memoryService.GetStatisticsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载统计信息失败");
        }
    }

    /// <summary>
    /// 记录阅读行为
    /// </summary>
    /// <param name="article">文章实体</param>
    /// <param name="readingDuration">阅读时长（秒）</param>
    /// <param name="readingProgress">阅读进度</param>
    public async Task RecordReadingAsync(Article article, int readingDuration, int readingProgress)
    {
        try
        {
            await _memoryService.RecordReadingAsync(article, readingDuration, readingProgress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录阅读行为失败");
        }
    }

    /// <summary>
    /// 索引文章
    /// </summary>
    /// <param name="article">文章实体</param>
    public async Task IndexArticleAsync(Article article)
    {
        try
        {
            await _memoryService.IndexArticleAsync(article);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "索引文章失败");
        }
    }
}

/// <summary>
/// 记忆搜索结果项
/// 用于 UI 显示
/// </summary>
public class MemorySearchResultItem
{
    /// <summary>
    /// 记忆 ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 内容预览
    /// </summary>
    public string ContentPreview { get; set; } = string.Empty;

    /// <summary>
    /// 相关性分数
    /// </summary>
    public double Score { get; set; }

    /// <summary>
    /// 搜索来源
    /// </summary>
    public string Source { get; set; } = "local";

    /// <summary>
    /// 记忆类型
    /// </summary>
    public MemoryType Type { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 高亮片段
    /// </summary>
    public string? HighlightedSnippet { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="result">搜索结果</param>
    public MemorySearchResultItem(MemorySearchResult result)
    {
        Id = result.Memory.Id;
        Title = result.Memory.Title;
        ContentPreview = result.Memory.Content.Length > 200
            ? result.Memory.Content.Substring(0, 200) + "..."
            : result.Memory.Content;
        Score = result.Score;
        Source = result.Source;
        Type = result.Memory.Type;
        CreatedAt = result.Memory.CreatedAt;
        HighlightedSnippet = result.HighlightedSnippet;
    }
}

/// <summary>
/// 记忆项
/// 用于 UI 显示
/// </summary>
public class MemoryItem
{
    /// <summary>
    /// 记忆 ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 内容预览
    /// </summary>
    public string ContentPreview { get; set; } = string.Empty;

    /// <summary>
    /// 记忆类型
    /// </summary>
    public MemoryType Type { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 重要性分数
    /// </summary>
    public double ImportanceScore { get; set; }

    /// <summary>
    /// 访问次数
    /// </summary>
    public int AccessCount { get; set; }
}
