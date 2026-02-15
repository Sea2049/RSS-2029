using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Repositories.Interfaces;

/// <summary>
/// 文章数据访问接口
/// 定义文章的 CRUD 操作和查询方法
/// </summary>
public interface IArticleRepository
{
    /// <summary>
    /// 添加新文章
    /// </summary>
    /// <param name="article">文章实体</param>
    /// <returns>添加后的文章（包含生成的 ID）</returns>
    Task<Article> AddAsync(Article article);

    /// <summary>
    /// 批量添加文章
    /// </summary>
    /// <param name="articles">文章集合</param>
    Task AddRangeAsync(IEnumerable<Article> articles);

    /// <summary>
    /// 根据 ID 获取文章
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <returns>文章实体，不存在则返回 null</returns>
    Task<Article?> GetByIdAsync(Guid id);

    /// <summary>
    /// 根据订阅源 ID 获取文章
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <returns>文章集合</returns>
    Task<IEnumerable<Article>> GetByFeedIdAsync(Guid feedId, int skip = 0, int take = 50);

    /// <summary>
    /// 获取所有文章
    /// </summary>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <returns>文章集合</returns>
    Task<IEnumerable<Article>> GetAllAsync(int skip = 0, int take = 50);

    /// <summary>
    /// 更新文章
    /// </summary>
    /// <param name="article">要更新的文章</param>
    /// <returns>更新后的文章</returns>
    Task<Article> UpdateAsync(Article article);

    /// <summary>
    /// 删除文章
    /// </summary>
    /// <param name="id">文章 ID</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// 批量删除文章
    /// </summary>
    /// <param name="ids">文章 ID 集合</param>
    Task DeleteRangeAsync(IEnumerable<Guid> ids);

    /// <summary>
    /// 标记文章为已读
    /// </summary>
    /// <param name="id">文章 ID</param>
    Task MarkAsReadAsync(Guid id);

    /// <summary>
    /// 标记文章为未读
    /// </summary>
    /// <param name="id">文章 ID</param>
    Task MarkAsUnreadAsync(Guid id);

    /// <summary>
    /// 标记所有文章为已读
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    Task MarkAllAsReadAsync(Guid? feedId = null);

    /// <summary>
    /// 收藏/取消收藏文章
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <param name="isStarred">是否收藏</param>
    Task SetStarredAsync(Guid id, bool isStarred);

    /// <summary>
    /// 获取未读文章
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <returns>未读文章集合</returns>
    Task<IEnumerable<Article>> GetUnreadAsync(Guid? feedId = null);

    /// <summary>
    /// 获取收藏文章
    /// </summary>
    /// <returns>收藏文章集合</returns>
    Task<IEnumerable<Article>> GetStarredAsync();

    /// <summary>
    /// 获取未读文章数量
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <returns>未读文章数量</returns>
    Task<int> GetUnreadCountAsync(Guid? feedId = null);

    /// <summary>
    /// 检查文章是否已存在（通过 UniqueId）
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="uniqueId">文章唯一标识</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    Task<bool> ExistsByUniqueIdAsync(Guid feedId, string uniqueId);

    /// <summary>
    /// 删除订阅源的所有文章
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    Task DeleteByFeedIdAsync(Guid feedId);

    /// <summary>
    /// 获取文章总数
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <returns>文章总数</returns>
    Task<int> GetCountAsync(Guid? feedId = null);

    /// <summary>
    /// 获取订阅源所有文章的 UniqueId 集合
    /// 用于刷新时检测新文章，避免加载完整文章实体
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <returns>UniqueId 集合</returns>
    Task<HashSet<string>> GetUniqueIdsByFeedIdAsync(Guid feedId);

    /// <summary>
    /// 标记文章为已读并返回 FeedId
    /// 优化 N+1 查询问题
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <returns>文章的 FeedId，文章不存在返回 null</returns>
    Task<Guid?> MarkAsReadAndGetFeedIdAsync(Guid id);
}
