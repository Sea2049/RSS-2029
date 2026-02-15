using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Repositories.Interfaces;

namespace NetNewsWire.Windows.Repositories;

/// <summary>
/// 订阅源数据访问实现
/// 提供订阅源的 CRUD 操作和查询方法
/// </summary>
public class FeedRepository : IFeedRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<FeedRepository> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="logger">日志记录器</param>
    public FeedRepository(AppDbContext context, ILogger<FeedRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 添加新订阅源
    /// </summary>
    /// <param name="feed">订阅源实体</param>
    /// <returns>添加后的订阅源（包含生成的 ID）</returns>
    public async Task<Feed> AddAsync(Feed feed)
    {
        try
        {
            await _context.Feeds.AddAsync(feed);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("添加订阅源成功: {FeedId}, {FeedTitle}", feed.Id, feed.Title);
            return feed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加订阅源失败: {FeedTitle}", feed.Title);
            throw;
        }
    }

    /// <summary>
    /// 根据 ID 获取订阅源
    /// </summary>
    /// <param name="id">订阅源 ID</param>
    /// <returns>订阅源实体，不存在则返回 null</returns>
    public async Task<Feed?> GetByIdAsync(Guid id)
    {
        return await _context.Feeds
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    /// <summary>
    /// 根据 URL 获取订阅源
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <returns>订阅源实体，不存在则返回 null</returns>
    public async Task<Feed?> GetByUrlAsync(string feedUrl)
    {
        return await _context.Feeds
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FeedUrl == feedUrl);
    }

    /// <summary>
    /// 获取所有订阅源
    /// </summary>
    /// <returns>所有订阅源集合</returns>
    public async Task<IEnumerable<Feed>> GetAllAsync()
    {
        return await _context.Feeds
            .AsNoTracking()
            .OrderBy(f => f.Title)
            .ToListAsync();
    }

    /// <summary>
    /// 根据文件夹 ID 获取订阅源
    /// </summary>
    /// <param name="folderId">文件夹 ID，null 表示未分类</param>
    /// <returns>该文件夹下的订阅源集合</returns>
    public async Task<IEnumerable<Feed>> GetByFolderIdAsync(Guid? folderId)
    {
        return await _context.Feeds
            .AsNoTracking()
            .Where(f => f.FolderId == folderId)
            .OrderBy(f => f.Title)
            .ToListAsync();
    }

    /// <summary>
    /// 更新订阅源
    /// </summary>
    /// <param name="feed">要更新的订阅源</param>
    /// <returns>更新后的订阅源</returns>
    public async Task<Feed> UpdateAsync(Feed feed)
    {
        try
        {
            // 检查实体是否已被跟踪
            var trackedEntity = _context.ChangeTracker.Entries<Feed>()
                .FirstOrDefault(e => e.Entity.Id == feed.Id);
            
            if (trackedEntity != null)
            {
                // 如果已被跟踪，直接更新属性值
                trackedEntity.CurrentValues.SetValues(feed);
            }
            else
            {
                // 如果未被跟踪，则附加并标记为修改
                _context.Feeds.Update(feed);
            }
            
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("更新订阅源成功: {FeedId}, {FeedTitle}", feed.Id, feed.Title);
            return feed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新订阅源失败: {FeedId}", feed.Id);
            throw;
        }
    }

    /// <summary>
    /// 删除订阅源
    /// </summary>
    /// <param name="id">订阅源 ID</param>
    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var feed = await _context.Feeds.FindAsync(id);
            if (feed != null)
            {
                _context.Feeds.Remove(feed);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("删除订阅源成功: {FeedId}, {FeedTitle}", feed.Id, feed.Title);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除订阅源失败: {FeedId}", id);
            throw;
        }
    }

    /// <summary>
    /// 获取订阅源的未读文章数
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <returns>未读文章数量</returns>
    public async Task<int> GetUnreadCountAsync(Guid feedId)
    {
        return await _context.Articles
            .AsNoTracking()
            .CountAsync(a => a.FeedId == feedId && !a.IsRead);
    }

    /// <summary>
    /// 更新订阅源的未读文章数
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="count">未读文章数</param>
    public async Task UpdateUnreadCountAsync(Guid feedId, int count)
    {
        try
        {
            var feed = await _context.Feeds.FindAsync(feedId);
            if (feed != null)
            {
                feed.UnreadCount = count;
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新未读数失败: {FeedId}", feedId);
            throw;
        }
    }

    /// <summary>
    /// 获取所有启用的订阅源
    /// </summary>
    /// <returns>启用的订阅源集合</returns>
    public async Task<IEnumerable<Feed>> GetEnabledAsync()
    {
        return await _context.Feeds
            .AsNoTracking()
            .Where(f => f.IsEnabled)
            .OrderBy(f => f.Title)
            .ToListAsync();
    }

    /// <summary>
    /// 检查订阅源 URL 是否已存在
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    public async Task<bool> ExistsByUrlAsync(string feedUrl)
    {
        return await _context.Feeds
            .AsNoTracking()
            .AnyAsync(f => f.FeedUrl == feedUrl);
    }
}
