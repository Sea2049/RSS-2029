using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 分享服务接口
/// 提供文章分享功能
/// </summary>
public interface IShareService
{
    /// <summary>
    /// 分享文章链接
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    Task<Result<bool>> ShareLinkAsync(Article article, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分享文章内容
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    Task<Result<bool>> ShareContentAsync(Article article, CancellationToken cancellationToken = default);

    /// <summary>
    /// 复制文章链接到剪贴板
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>复制结果</returns>
    Task<Result<bool>> CopyLinkAsync(Article article, CancellationToken cancellationToken = default);

    /// <summary>
    /// 通过邮件分享
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    Task<Result<bool>> ShareViaEmailAsync(Article article, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分享到 Twitter
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    Task<Result<bool>> ShareToTwitterAsync(Article article, CancellationToken cancellationToken = default);
}
