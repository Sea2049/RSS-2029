using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 文章业务服务接口
/// 提供文章管理的业务逻辑操作
/// </summary>
public interface IArticleService
{
    /// <summary>
    /// 获取文章列表
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文章列表</returns>
    Task<Result<IEnumerable<Article>>> GetArticlesAsync(Guid? feedId = null, int skip = 0, int take = 50, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取单篇文章
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文章</returns>
    Task<Result<Article?>> GetArticleByIdAsync(Guid articleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 标记文章为已读
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> MarkAsReadAsync(Guid articleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 标记文章为未读
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> MarkAsUnreadAsync(Guid articleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量标记所有文章为已读
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> MarkAllAsReadAsync(Guid? feedId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 切换文章收藏状态
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> ToggleStarAsync(Guid articleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 设置文章收藏状态
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="isStarred">是否收藏</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> SetStarredAsync(Guid articleId, bool isStarred, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取未读文章
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>未读文章列表</returns>
    Task<Result<IEnumerable<Article>>> GetUnreadArticlesAsync(Guid? feedId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取收藏文章
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>收藏文章列表</returns>
    Task<Result<IEnumerable<Article>>> GetStarredArticlesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取收藏文章数量
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>收藏文章数量</returns>
    Task<Result<int>> GetStarredArticlesCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取未读文章数量
    /// </summary>
    /// <param name="feedId">订阅源 ID，null 表示所有订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>未读文章数量</returns>
    Task<Result<int>> GetUnreadCountAsync(Guid? feedId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 筛选文章
    /// </summary>
    /// <param name="filter">筛选条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>筛选后的文章列表</returns>
    Task<Result<IEnumerable<Article>>> FilterArticlesAsync(ArticleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除文章
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> DeleteArticleAsync(Guid articleId, CancellationToken cancellationToken = default);
}

/// <summary>
/// 文章筛选条件
/// </summary>
public class ArticleFilter
{
    /// <summary>
    /// 订阅源 ID 列表（null 表示所有订阅源）
    /// </summary>
    public List<Guid>? FeedIds { get; set; }

    /// <summary>
    /// 是否只显示未读文章
    /// </summary>
    public bool? UnreadOnly { get; set; }

    /// <summary>
    /// 是否只显示收藏文章
    /// </summary>
    public bool? StarredOnly { get; set; }

    /// <summary>
    /// 搜索关键词
    /// </summary>
    public string? SearchKeyword { get; set; }

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 排序字段
    /// </summary>
    public ArticleSortField SortField { get; set; } = ArticleSortField.PublishedAt;

    /// <summary>
    /// 排序方向
    /// </summary>
    public SortDirection SortDirection { get; set; } = SortDirection.Descending;

    /// <summary>
    /// 跳过数量
    /// </summary>
    public int Skip { get; set; } = 0;

    /// <summary>
    /// 获取数量
    /// </summary>
    public int Take { get; set; } = 50;
}

/// <summary>
/// 文章排序字段
/// </summary>
public enum ArticleSortField
{
    /// <summary>
    /// 发布时间
    /// </summary>
    PublishedAt,

    /// <summary>
    /// 标题
    /// </summary>
    Title,

    /// <summary>
    /// 作者
    /// </summary>
    Author,

    /// <summary>
    /// 订阅源名称
    /// </summary>
    FeedName
}

/// <summary>
/// 排序方向
/// </summary>
public enum SortDirection
{
    /// <summary>
    /// 升序
    /// </summary>
    Ascending,

    /// <summary>
    /// 降序
    /// </summary>
    Descending
}
