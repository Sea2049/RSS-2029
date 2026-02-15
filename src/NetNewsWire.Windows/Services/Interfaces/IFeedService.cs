using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 订阅源业务服务接口
/// 提供订阅源管理的业务逻辑操作
/// </summary>
public interface IFeedService
{
    /// <summary>
    /// 添加新的订阅源
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <param name="folderId">所属文件夹 ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加结果，包含新创建的 Feed</returns>
    Task<Result<Feed>> AddFeedAsync(string feedUrl, Guid? folderId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除订阅源
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    Task<Result<bool>> DeleteFeedAsync(Guid feedId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新订阅源信息
    /// </summary>
    /// <param name="feed">要更新的订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    Task<Result<Feed>> UpdateFeedAsync(Feed feed, CancellationToken cancellationToken = default);

    /// <summary>
    /// 刷新订阅源（获取新文章）
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新结果，包含更新后的 Feed</returns>
    Task<Result<Feed>> RefreshFeedAsync(Guid feedId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 刷新所有订阅源
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新结果</returns>
    Task<Result<bool>> RefreshAllFeedsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有订阅源
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源列表</returns>
    Task<Result<IEnumerable<Feed>>> GetAllFeedsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据文件夹获取订阅源
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源列表</returns>
    Task<Result<IEnumerable<Feed>>> GetFeedsByFolderAsync(Guid? folderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据 ID 获取订阅源
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源</returns>
    Task<Result<Feed?>> GetFeedByIdAsync(Guid feedId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取订阅源的新文章
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>新文章列表</returns>
    Task<Result<IEnumerable<Article>>> GetNewArticlesAsync(Guid feedId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 导入 OPML 文件
    /// </summary>
    /// <param name="opmlContent">OPML 文件内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导入的订阅源数量</returns>
    Task<Result<int>> ImportOpmlAsync(string opmlContent, CancellationToken cancellationToken = default);

    /// <summary>
    /// 导出 OPML 文件
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>OPML 文件内容</returns>
    Task<Result<string>> ExportOpmlAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 标记订阅源所有文章为已读
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<Result<bool>> MarkAllAsReadAsync(Guid feedId, CancellationToken cancellationToken = default);
}
