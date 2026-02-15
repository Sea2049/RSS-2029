using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 系统通知服务实现
/// 提供 Windows 系统通知功能
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ISettingsService _settingsService;
    private readonly ITrayService _trayService;
    private readonly ILogger<NotificationService> _logger;

    /// <summary>
    /// 是否启用通知
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="settingsService">设置服务</param>
    /// <param name="trayService">托盘服务</param>
    /// <param name="logger">日志记录器</param>
    public NotificationService(
        ISettingsService settingsService,
        ITrayService trayService,
        ILogger<NotificationService> logger)
    {
        _settingsService = settingsService;
        _trayService = trayService;
        _logger = logger;
        
        IsEnabled = _settingsService.NewArticleNotificationEnabled;
    }

    /// <summary>
    /// 显示新文章通知
    /// </summary>
    /// <param name="articles">新文章列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task ShowNewArticlesNotificationAsync(IEnumerable<Article> articles, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!IsEnabled || !_settingsService.NewArticleNotificationEnabled)
            {
                return Task.CompletedTask;
            }

            var articleList = articles.ToList();
            if (!articleList.Any())
            {
                return Task.CompletedTask;
            }

            var count = articleList.Count;
            var title = count == 1 ? "新文章" : $"新文章 ({count} 篇)";
            
            string message;
            if (count == 1)
            {
                var article = articleList.First();
                message = $"{article.Title}\n{article.Feed?.Title ?? "未知来源"}";
            }
            else
            {
                var firstArticle = articleList.First();
                message = $"{firstArticle.Title}\n还有 {count - 1} 篇新文章...";
            }

            // 使用托盘服务显示通知
            _trayService.ShowNotification(title, message);
            
            _logger.LogInformation("显示新文章通知: {Count} 篇", count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "显示新文章通知失败");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 显示简单通知
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="message">消息</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task ShowNotificationAsync(string title, string message, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!IsEnabled)
            {
                return Task.CompletedTask;
            }

            _trayService.ShowNotification(title, message);
            _logger.LogInformation("显示通知: {Title}", title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "显示通知失败");
        }

        return Task.CompletedTask;
    }
}
