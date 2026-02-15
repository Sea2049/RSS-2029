using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 文章业务服务实现
/// 提供文章管理的业务逻辑操作
/// </summary>
public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;
    private readonly IFeedRepository _feedRepository;
    private readonly ILogger<ArticleService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="articleRepository">文章数据访问</param>
    /// <param name="feedRepository">订阅源数据访问</param>
    /// <param name="logger">日志记录器</param>
    public ArticleService(
        IArticleRepository articleRepository,
        IFeedRepository feedRepository,
        ILogger<ArticleService> logger)
    {
        _articleRepository = articleRepository;
        _feedRepository = feedRepository;
        _logger = logger;
    }

    /// <summary>
    /// 获取文章列表
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文章列表</returns>
    public async Task<Result<IEnumerable<Article>>> GetArticlesAsync(Guid? feedId = null, int skip = 0, int take = 50, CancellationToken cancellationToken = default)
    {
        try
        {
            IEnumerable<Article> articles;

            if (feedId.HasValue)
            {
                articles = await _articleRepository.GetByFeedIdAsync(feedId.Value, skip, take);
            }
            else
            {
                articles = await _articleRepository.GetAllAsync(skip, take);
            }

            return Result<IEnumerable<Article>>.Success(articles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取文章列表失败: FeedId={FeedId}", feedId);
            return Result<IEnumerable<Article>>.Failure($"获取文章列表失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取单篇文章
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文章</returns>
    public async Task<Result<Article?>> GetArticleByIdAsync(Guid articleId, CancellationToken cancellationToken = default)
    {
        try
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            return Result<Article?>.Success(article);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取文章失败: {ArticleId}", articleId);
            return Result<Article?>.Failure($"获取文章失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 标记文章为已读
    /// 优化 N+1 查询：使用 MarkAsReadAndGetFeedIdAsync 替代两次查询
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> MarkAsReadAsync(Guid articleId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("标记文章已读: {ArticleId}", articleId);

            // 性能优化：使用新方法在一次数据库操作中完成标记和获取 FeedId
            // 避免 N+1 查询问题（之前需要两次查询：MarkAsRead + GetById）
            var feedId = await _articleRepository.MarkAsReadAndGetFeedIdAsync(articleId);
            
            // 更新订阅源未读计数
            if (feedId.HasValue)
            {
                await UpdateFeedUnreadCountAsync(feedId.Value);
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记文章已读失败: {ArticleId}", articleId);
            return Result<bool>.Failure($"标记文章已读失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 标记文章为未读
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> MarkAsUnreadAsync(Guid articleId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("标记文章未读: {ArticleId}", articleId);

            await _articleRepository.MarkAsUnreadAsync(articleId);

            // 更新订阅源未读计数
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article != null)
            {
                await UpdateFeedUnreadCountAsync(article.FeedId);
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记文章未读失败: {ArticleId}", articleId);
            return Result<bool>.Failure($"标记文章未读失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 批量标记所有文章为已读
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> MarkAllAsReadAsync(Guid? feedId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("批量标记所有文章已读: FeedId={FeedId}", feedId);

            await _articleRepository.MarkAllAsReadAsync(feedId);

            // 更新订阅源未读计数
            if (feedId.HasValue)
            {
                await UpdateFeedUnreadCountAsync(feedId.Value);
            }
            else
            {
                // 更新所有订阅源的未读计数
                var feeds = await _feedRepository.GetAllAsync();
                foreach (var feed in feeds)
                {
                    await UpdateFeedUnreadCountAsync(feed.Id);
                }
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量标记所有文章已读失败: FeedId={FeedId}", feedId);
            return Result<bool>.Failure($"批量标记所有文章已读失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 切换文章收藏状态
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> ToggleStarAsync(Guid articleId, CancellationToken cancellationToken = default)
    {
        try
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article == null)
            {
                return Result<bool>.Failure("文章不存在");
            }

            var newStarredState = !article.IsStarred;
            await _articleRepository.SetStarredAsync(articleId, newStarredState);

            _logger.LogInformation("切换文章收藏状态: {ArticleId}, {NewState}", articleId, newStarredState);

            return Result<bool>.Success(newStarredState);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "切换文章收藏状态失败: {ArticleId}", articleId);
            return Result<bool>.Failure($"切换文章收藏状态失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 设置文章收藏状态
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="isStarred">是否收藏</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> SetStarredAsync(Guid articleId, bool isStarred, CancellationToken cancellationToken = default)
    {
        try
        {
            await _articleRepository.SetStarredAsync(articleId, isStarred);

            _logger.LogInformation("设置文章收藏状态: {ArticleId}, {IsStarred}", articleId, isStarred);

            return Result<bool>.Success(isStarred);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "设置文章收藏状态失败: {ArticleId}", articleId);
            return Result<bool>.Failure($"设置文章收藏状态失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取未读文章
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>未读文章列表</returns>
    public async Task<Result<IEnumerable<Article>>> GetUnreadArticlesAsync(Guid? feedId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var articles = await _articleRepository.GetUnreadAsync(feedId);
            return Result<IEnumerable<Article>>.Success(articles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取未读文章失败: FeedId={FeedId}", feedId);
            return Result<IEnumerable<Article>>.Failure($"获取未读文章失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取收藏文章
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>收藏文章列表</returns>
    public async Task<Result<IEnumerable<Article>>> GetStarredArticlesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var articles = await _articleRepository.GetStarredAsync();
            return Result<IEnumerable<Article>>.Success(articles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取收藏文章失败");
            return Result<IEnumerable<Article>>.Failure($"获取收藏文章失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取收藏文章数量
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>收藏文章数量</returns>
    public async Task<Result<int>> GetStarredArticlesCountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var articles = await _articleRepository.GetStarredAsync();
            return Result<int>.Success(articles.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取收藏文章数量失败");
            return Result<int>.Failure($"获取收藏文章数量失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取未读文章数量
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>未读文章数量</returns>
    public async Task<Result<int>> GetUnreadCountAsync(Guid? feedId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var count = await _articleRepository.GetUnreadCountAsync(feedId);
            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取未读文章数量失败: FeedId={FeedId}", feedId);
            return Result<int>.Failure($"获取未读文章数量失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 筛选文章
    /// </summary>
    /// <param name="filter">筛选条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>筛选后的文章列表</returns>
    public async Task<Result<IEnumerable<Article>>> FilterArticlesAsync(ArticleFilter filter, CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取基础数据
            IEnumerable<Article> articles;

            if (filter.FeedIds != null && filter.FeedIds.Any())
            {
                var allArticles = new List<Article>();
                foreach (var feedId in filter.FeedIds)
                {
                    var feedArticles = await _articleRepository.GetByFeedIdAsync(feedId, 0, int.MaxValue);
                    allArticles.AddRange(feedArticles);
                }
                articles = allArticles;
            }
            else
            {
                articles = await _articleRepository.GetAllAsync(0, int.MaxValue);
            }

            // 应用筛选条件
            var query = articles.AsQueryable();

            // 未读筛选
            if (filter.UnreadOnly == true)
            {
                query = query.Where(a => !a.IsRead);
            }

            // 收藏筛选
            if (filter.StarredOnly == true)
            {
                query = query.Where(a => a.IsStarred);
            }

            // 关键词搜索
            if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            {
                var keyword = filter.SearchKeyword.ToLower();
                query = query.Where(a =>
                    a.Title.ToLower().Contains(keyword) ||
                    (a.Summary != null && a.Summary.ToLower().Contains(keyword)) ||
                    (a.Content != null && a.Content.ToLower().Contains(keyword)));
            }

            // 日期范围
            if (filter.StartDate.HasValue)
            {
                query = query.Where(a => a.PublishedAt >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(a => a.PublishedAt <= filter.EndDate.Value);
            }

            // 排序
            query = filter.SortField switch
            {
                ArticleSortField.Title => filter.SortDirection == SortDirection.Ascending
                    ? query.OrderBy(a => a.Title)
                    : query.OrderByDescending(a => a.Title),
                ArticleSortField.Author => filter.SortDirection == SortDirection.Ascending
                    ? query.OrderBy(a => a.Author)
                    : query.OrderByDescending(a => a.Author),
                ArticleSortField.FeedName => filter.SortDirection == SortDirection.Ascending
                    ? query.OrderBy(a => a.Feed != null ? a.Feed.Title : string.Empty)
                    : query.OrderByDescending(a => a.Feed != null ? a.Feed.Title : string.Empty),
                _ => filter.SortDirection == SortDirection.Ascending
                    ? query.OrderBy(a => a.PublishedAt)
                    : query.OrderByDescending(a => a.PublishedAt)
            };

            // 分页
            var result = query.Skip(filter.Skip).Take(filter.Take).ToList();

            return Result<IEnumerable<Article>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "筛选文章失败");
            return Result<IEnumerable<Article>>.Failure($"筛选文章失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 删除文章
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> DeleteArticleAsync(Guid articleId, CancellationToken cancellationToken = default)
    {
        try
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article == null)
            {
                return Result<bool>.Failure("文章不存在");
            }

            await _articleRepository.DeleteAsync(articleId);

            // 更新订阅源未读计数
            await UpdateFeedUnreadCountAsync(article.FeedId);

            _logger.LogInformation("删除文章成功: {ArticleId}", articleId);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除文章失败: {ArticleId}", articleId);
            return Result<bool>.Failure($"删除文章失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 更新订阅源未读计数
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    private async Task UpdateFeedUnreadCountAsync(Guid feedId)
    {
        try
        {
            var feed = await _feedRepository.GetByIdAsync(feedId);
            if (feed != null)
            {
                feed.UnreadCount = await _articleRepository.GetUnreadCountAsync(feedId);
                await _feedRepository.UpdateAsync(feed);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新订阅源未读计数失败: {FeedId}", feedId);
        }
    }
}
