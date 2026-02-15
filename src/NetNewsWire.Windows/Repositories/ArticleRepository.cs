using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Repositories.Interfaces;

namespace NetNewsWire.Windows.Repositories;

/// <summary>
/// 文章数据访问实现
/// 提供文章的 CRUD 操作和查询方法
/// </summary>
public class ArticleRepository : IArticleRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ArticleRepository> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="logger">日志记录器</param>
    public ArticleRepository(AppDbContext context, ILogger<ArticleRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 添加新文章
    /// </summary>
    /// <param name="article">文章实体</param>
    /// <returns>添加后的文章（包含生成的 ID）</returns>
    public async Task<Article> AddAsync(Article article)
    {
        try
        {
            await _context.Articles.AddAsync(article);
            await _context.SaveChangesAsync();
            
            _logger.LogDebug("添加文章成功: {ArticleId}, {ArticleTitle}", article.Id, article.Title);
            return article;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加文章失败: {ArticleTitle}", article.Title);
            throw;
        }
    }

    /// <summary>
    /// 批量添加文章
    /// </summary>
    /// <param name="articles">文章集合</param>
    public async Task AddRangeAsync(IEnumerable<Article> articles)
    {
        try
        {
            var articleList = articles.ToList();
            await _context.Articles.AddRangeAsync(articleList);
            await _context.SaveChangesAsync();
            
            _logger.LogDebug("批量添加文章成功: {Count} 篇", articleList.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量添加文章失败");
            throw;
        }
    }

    /// <summary>
    /// 根据 ID 获取文章
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <returns>文章实体，不存在则返回 null</returns>
    public async Task<Article?> GetByIdAsync(Guid id)
    {
        return await _context.Articles
            .AsNoTracking()
            .Include(a => a.Feed)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    /// <summary>
    /// 根据订阅源 ID 获取文章
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <returns>文章集合</returns>
    public async Task<IEnumerable<Article>> GetByFeedIdAsync(Guid feedId, int skip = 0, int take = 50)
    {
        return await _context.Articles
            .AsNoTracking()
            .Where(a => a.FeedId == feedId)
            .OrderByDescending(a => a.PublishedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// 获取所有文章
    /// </summary>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <returns>文章集合</returns>
    public async Task<IEnumerable<Article>> GetAllAsync(int skip = 0, int take = 50)
    {
        return await _context.Articles
            .AsNoTracking()
            .Include(a => a.Feed)
            .OrderByDescending(a => a.PublishedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// 更新文章
    /// </summary>
    /// <param name="article">要更新的文章</param>
    /// <returns>更新后的文章</returns>
    public async Task<Article> UpdateAsync(Article article)
    {
        try
        {
            _context.Articles.Update(article);
            await _context.SaveChangesAsync();
            
            _logger.LogDebug("更新文章成功: {ArticleId}", article.Id);
            return article;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新文章失败: {ArticleId}", article.Id);
            throw;
        }
    }

    /// <summary>
    /// 删除文章
    /// </summary>
    /// <param name="id">文章 ID</param>
    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
                await _context.SaveChangesAsync();
                
                _logger.LogDebug("删除文章成功: {ArticleId}", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除文章失败: {ArticleId}", id);
            throw;
        }
    }

    /// <summary>
    /// 批量删除文章
    /// </summary>
    /// <param name="ids">文章 ID 集合</param>
    public async Task DeleteRangeAsync(IEnumerable<Guid> ids)
    {
        try
        {
            var idList = ids.ToList();
            var articles = await _context.Articles
                .Where(a => idList.Contains(a.Id))
                .ToListAsync();
            
            _context.Articles.RemoveRange(articles);
            await _context.SaveChangesAsync();
            
            _logger.LogDebug("批量删除文章成功: {Count} 篇", articles.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量删除文章失败");
            throw;
        }
    }

    /// <summary>
    /// 标记文章为已读
    /// </summary>
    /// <param name="id">文章 ID</param>
    public async Task MarkAsReadAsync(Guid id)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null && !article.IsRead)
            {
                article.IsRead = true;
                article.LastReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记文章已读失败: {ArticleId}", id);
            throw;
        }
    }

    /// <summary>
    /// 标记文章为未读
    /// </summary>
    /// <param name="id">文章 ID</param>
    public async Task MarkAsUnreadAsync(Guid id)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null && article.IsRead)
            {
                article.IsRead = false;
                article.LastReadAt = null;
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记文章未读失败: {ArticleId}", id);
            throw;
        }
    }

    /// <summary>
    /// 标记所有文章为已读
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    public async Task MarkAllAsReadAsync(Guid? feedId = null)
    {
        try
        {
            var query = _context.Articles.Where(a => !a.IsRead);
            
            if (feedId.HasValue)
            {
                query = query.Where(a => a.FeedId == feedId.Value);
            }
            
            var articles = await query.ToListAsync();
            var now = DateTime.UtcNow;
            
            foreach (var article in articles)
            {
                article.IsRead = true;
                article.LastReadAt = now;
            }
            
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("标记所有文章已读成功: {Count} 篇", articles.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记所有文章已读失败");
            throw;
        }
    }

    /// <summary>
    /// 收藏/取消收藏文章
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <param name="isStarred">是否收藏</param>
    public async Task SetStarredAsync(Guid id, bool isStarred)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null && article.IsStarred != isStarred)
            {
                article.IsStarred = isStarred;
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "设置文章收藏状态失败: {ArticleId}", id);
            throw;
        }
    }

    /// <summary>
    /// 获取未读文章
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <returns>未读文章集合</returns>
    public async Task<IEnumerable<Article>> GetUnreadAsync(Guid? feedId = null)
    {
        var query = _context.Articles
            .AsNoTracking()
            .Include(a => a.Feed)
            .Where(a => !a.IsRead);
        
        if (feedId.HasValue)
        {
            query = query.Where(a => a.FeedId == feedId.Value);
        }
        
        return await query
            .OrderByDescending(a => a.PublishedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 获取收藏文章
    /// </summary>
    /// <returns>收藏文章集合</returns>
    public async Task<IEnumerable<Article>> GetStarredAsync()
    {
        return await _context.Articles
            .AsNoTracking()
            .Include(a => a.Feed)
            .Where(a => a.IsStarred)
            .OrderByDescending(a => a.PublishedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 获取未读文章数量
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <returns>未读文章数量</returns>
    public async Task<int> GetUnreadCountAsync(Guid? feedId = null)
    {
        var query = _context.Articles.AsNoTracking().Where(a => !a.IsRead);
        
        if (feedId.HasValue)
        {
            query = query.Where(a => a.FeedId == feedId.Value);
        }
        
        return await query.CountAsync();
    }

    /// <summary>
    /// 检查文章是否已存在（通过 UniqueId）
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="uniqueId">文章唯一标识</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    public async Task<bool> ExistsByUniqueIdAsync(Guid feedId, string uniqueId)
    {
        if (string.IsNullOrEmpty(uniqueId))
            return false;
            
        return await _context.Articles
            .AsNoTracking()
            .AnyAsync(a => a.FeedId == feedId && a.UniqueId == uniqueId);
    }

    /// <summary>
    /// 删除订阅源的所有文章
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    public async Task DeleteByFeedIdAsync(Guid feedId)
    {
        try
        {
            var articles = await _context.Articles
                .Where(a => a.FeedId == feedId)
                .ToListAsync();
            
            _context.Articles.RemoveRange(articles);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("删除订阅源文章成功: {FeedId}, {Count} 篇", feedId, articles.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除订阅源文章失败: {FeedId}", feedId);
            throw;
        }
    }

    /// <summary>
    /// 获取文章总数
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <returns>文章总数</returns>
    public async Task<int> GetCountAsync(Guid? feedId = null)
    {
        if (feedId.HasValue)
        {
            return await _context.Articles
                .AsNoTracking()
                .CountAsync(a => a.FeedId == feedId.Value);
        }
        
        return await _context.Articles
            .AsNoTracking()
            .CountAsync();
    }

    /// <summary>
    /// 获取订阅源所有文章的 UniqueId 集合
    /// 用于刷新时检测新文章，避免加载完整文章实体
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <returns>UniqueId 集合</returns>
    public async Task<HashSet<string>> GetUniqueIdsByFeedIdAsync(Guid feedId)
    {
        var uniqueIds = await _context.Articles
            .AsNoTracking()
            .Where(a => a.FeedId == feedId && a.UniqueId != null)
            .Select(a => a.UniqueId!)
            .ToListAsync();

        return uniqueIds.ToHashSet();
    }

    /// <summary>
    /// 标记文章为已读并返回 FeedId
    /// 优化 N+1 查询问题：在一次数据库操作中完成标记和获取 FeedId
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <returns>文章的 FeedId，文章不存在返回 null</returns>
    public async Task<Guid?> MarkAsReadAndGetFeedIdAsync(Guid id)
    {
        try
        {
            // 性能优化：只查询需要的字段，减少数据传输
            var article = await _context.Articles
                .Select(a => new { a.Id, a.FeedId, a.IsRead })
                .FirstOrDefaultAsync(a => a.Id == id);
                
            if (article == null)
            {
                return null;
            }
            
            if (!article.IsRead)
            {
                // 标记为已读
                await _context.Articles
                    .Where(a => a.Id == id)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(a => a.IsRead, true)
                        .SetProperty(a => a.LastReadAt, DateTime.UtcNow));
            }
            
            return article.FeedId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记文章已读并获取 FeedId 失败: {ArticleId}", id);
            throw;
        }
    }
}
