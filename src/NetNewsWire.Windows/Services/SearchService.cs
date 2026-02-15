using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 搜索服务实现
/// 提供文章搜索功能
/// </summary>
public class SearchService : ISearchService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<SearchService> _logger;
    private readonly string _searchHistoryPath;
    private readonly int _maxHistoryItems = 20;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="logger">日志记录器</param>
    public SearchService(
        AppDbContext dbContext,
        ILogger<SearchService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
        _searchHistoryPath = Path.Combine(FileSystem.AppDataDirectory, "search_history.txt");
    }

    /// <summary>
    /// 搜索文章
    /// </summary>
    /// <param name="keyword">搜索关键词</param>
    /// <param name="searchInContent">是否搜索内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    public async Task<Result<IEnumerable<Article>>> SearchAsync(string keyword, bool searchInContent = false, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Result<IEnumerable<Article>>.Success(Enumerable.Empty<Article>());
            }

            _logger.LogInformation("搜索文章: {Keyword}", keyword);

            // 保存搜索历史
            await SaveSearchHistoryAsync(keyword);

            var query = _dbContext.Articles
                .Include(a => a.Feed)
                .AsQueryable();

            // 构建搜索条件
            var searchPattern = $"%{keyword.Trim()}%";
            
            if (searchInContent)
            {
                query = query.Where(a => 
                    EF.Functions.Like(a.Title, searchPattern) ||
                    EF.Functions.Like(a.Content ?? "", searchPattern) ||
                    EF.Functions.Like(a.Summary ?? "", searchPattern));
            }
            else
            {
                query = query.Where(a => 
                    EF.Functions.Like(a.Title, searchPattern));
            }

            // 按发布时间降序排序
            query = query.OrderByDescending(a => a.PublishedAt);

            var results = await query.Take(100).ToListAsync(cancellationToken);

            _logger.LogInformation("搜索完成，找到 {Count} 篇文章", results.Count);
            return Result<IEnumerable<Article>>.Success(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索文章失败");
            return Result<IEnumerable<Article>>.Failure($"搜索失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 高级搜索
    /// </summary>
    /// <param name="query">搜索查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    public async Task<Result<IEnumerable<Article>>> AdvancedSearchAsync(SearchQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query.Keyword))
            {
                return Result<IEnumerable<Article>>.Success(Enumerable.Empty<Article>());
            }

            _logger.LogInformation("高级搜索: {Keyword}", query.Keyword);

            // 保存搜索历史
            await SaveSearchHistoryAsync(query.Keyword);

            var dbQuery = _dbContext.Articles
                .Include(a => a.Feed)
                .AsQueryable();

            // 构建搜索条件
            var searchPattern = $"%{query.Keyword.Trim()}%";
            var searchConditions = new List<System.Linq.Expressions.Expression<Func<Article, bool>>>();

            if (query.SearchInTitle)
            {
                dbQuery = dbQuery.Where(a => EF.Functions.Like(a.Title, searchPattern));
            }

            if (query.SearchInContent)
            {
                dbQuery = dbQuery.Where(a => 
                    EF.Functions.Like(a.Content ?? "", searchPattern) ||
                    EF.Functions.Like(a.Summary ?? "", searchPattern));
            }

            if (query.SearchInAuthor)
            {
                dbQuery = dbQuery.Where(a => EF.Functions.Like(a.Author ?? "", searchPattern));
            }

            // 订阅源筛选
            if (query.FeedIds != null && query.FeedIds.Any())
            {
                dbQuery = dbQuery.Where(a => query.FeedIds.Contains(a.FeedId));
            }

            // 日期筛选
            if (query.StartDate.HasValue)
            {
                dbQuery = dbQuery.Where(a => a.PublishedAt >= query.StartDate.Value);
            }

            if (query.EndDate.HasValue)
            {
                dbQuery = dbQuery.Where(a => a.PublishedAt <= query.EndDate.Value);
            }

            // 未读筛选
            if (query.UnreadOnly == true)
            {
                dbQuery = dbQuery.Where(a => !a.IsRead);
            }

            // 收藏筛选
            if (query.StarredOnly == true)
            {
                dbQuery = dbQuery.Where(a => a.IsStarred);
            }

            // 排序和分页
            dbQuery = dbQuery.OrderByDescending(a => a.PublishedAt);

            var results = await dbQuery.Take(query.MaxResults).ToListAsync(cancellationToken);

            _logger.LogInformation("高级搜索完成，找到 {Count} 篇文章", results.Count);
            return Result<IEnumerable<Article>>.Success(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "高级搜索失败");
            return Result<IEnumerable<Article>>.Failure($"搜索失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取搜索历史
    /// </summary>
    /// <returns>搜索历史列表</returns>
    public async Task<IEnumerable<string>> GetSearchHistoryAsync()
    {
        try
        {
            if (!File.Exists(_searchHistoryPath))
            {
                return Enumerable.Empty<string>();
            }

            var lines = await File.ReadAllLinesAsync(_searchHistoryPath);
            return lines.Reverse().Take(_maxHistoryItems);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "读取搜索历史失败");
            return Enumerable.Empty<string>();
        }
    }

    /// <summary>
    /// 清除搜索历史
    /// </summary>
    public Task ClearSearchHistoryAsync()
    {
        try
        {
            if (File.Exists(_searchHistoryPath))
            {
                File.Delete(_searchHistoryPath);
            }
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "清除搜索历史失败");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 保存搜索历史
    /// </summary>
    /// <param name="keyword">搜索关键词</param>
    private async Task SaveSearchHistoryAsync(string keyword)
    {
        try
        {
            var history = (await GetSearchHistoryAsync()).ToList();
            
            // 移除重复项
            history.RemoveAll(h => h.Equals(keyword, StringComparison.OrdinalIgnoreCase));
            
            // 添加新项到开头
            history.Insert(0, keyword);
            
            // 限制数量
            if (history.Count > _maxHistoryItems)
            {
                history = history.Take(_maxHistoryItems).ToList();
            }

            await File.WriteAllLinesAsync(_searchHistoryPath, history);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "保存搜索历史失败");
        }
    }
}
