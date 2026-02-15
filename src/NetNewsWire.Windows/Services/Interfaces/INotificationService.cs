using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 系统通知服务接口
/// 提供 Windows 系统通知功能
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// 显示新文章通知
    /// </summary>
    /// <param name="articles">新文章列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ShowNewArticlesNotificationAsync(IEnumerable<Article> articles, CancellationToken cancellationToken = default);

    /// <summary>
    /// 显示简单通知
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="message">消息</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ShowNotificationAsync(string title, string message, CancellationToken cancellationToken = default);

    /// <summary>
    /// 是否启用通知
    /// </summary>
    bool IsEnabled { get; set; }
}
