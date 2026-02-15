using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 后台刷新服务实现
/// 提供自动刷新订阅源功能
/// </summary>
public class BackgroundRefreshService : IBackgroundRefreshService, IDisposable
{
    private readonly IFeedService _feedService;
    private readonly ITrayService _trayService;
    private readonly ILogger<BackgroundRefreshService> _logger;
    private readonly IServiceProvider _serviceProvider;

    private System.Timers.Timer? _refreshTimer;
    private bool _isRunning;
    private bool _disposed;

    /// <summary>
    /// 是否正在运行
    /// </summary>
    public bool IsRunning => _isRunning;

    /// <summary>
    /// 获取或设置刷新间隔（分钟）
    /// </summary>
    public int RefreshIntervalMinutes { get; set; } = 30;

    /// <summary>
    /// 刷新完成事件
    /// </summary>
    public event EventHandler<RefreshCompletedEventArgs>? RefreshCompleted;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="feedService">订阅源服务</param>
    /// <param name="trayService">托盘服务</param>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="logger">日志记录器</param>
    public BackgroundRefreshService(
        IFeedService feedService,
        ITrayService trayService,
        IServiceProvider serviceProvider,
        ILogger<BackgroundRefreshService> logger)
    {
        _feedService = feedService;
        _trayService = trayService;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// 启动后台刷新
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (_isRunning)
        {
            _logger.LogWarning("后台刷新服务已在运行");
            return Task.CompletedTask;
        }

        try
        {
            _logger.LogInformation("启动后台刷新服务，间隔: {Interval} 分钟", RefreshIntervalMinutes);

            _refreshTimer = new System.Timers.Timer(RefreshIntervalMinutes * 60 * 1000);
            _refreshTimer.Elapsed += async (s, e) => await OnTimerElapsedAsync();
            _refreshTimer.AutoReset = true;
            _refreshTimer.Start();

            _isRunning = true;
            _logger.LogInformation("后台刷新服务已启动");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "启动后台刷新服务失败");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 停止后台刷新
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (!_isRunning)
        {
            return Task.CompletedTask;
        }

        try
        {
            _logger.LogInformation("停止后台刷新服务");

            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
            _refreshTimer = null;

            _isRunning = false;
            _logger.LogInformation("后台刷新服务已停止");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "停止后台刷新服务失败");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 触发立即刷新
    /// </summary>
    public async Task RefreshNowAsync()
    {
        _logger.LogInformation("手动触发刷新");
        await RefreshFeedsAsync();
    }

    /// <summary>
    /// 定时器触发事件
    /// </summary>
    private async Task OnTimerElapsedAsync()
    {
        _logger.LogInformation("定时刷新触发");
        await RefreshFeedsAsync();
    }

    /// <summary>
    /// 刷新所有订阅源
    /// </summary>
    private async Task RefreshFeedsAsync()
    {
        try
        {
            var result = await _feedService.RefreshAllFeedsAsync();

            if (result.IsSuccess)
            {
                _logger.LogInformation("后台刷新完成");

                // 获取未读文章数量
                var articleService = _serviceProvider.GetService<IArticleService>();
                if (articleService != null)
                {
                    var unreadResult = await articleService.GetUnreadCountAsync();
                    if (unreadResult.IsSuccess && unreadResult.Value > 0)
                    {
                        _trayService.UpdateUnreadCount(unreadResult.Value);
                        _trayService.ShowNotification(
                            "NetNewsWire",
                            $"您有 {unreadResult.Value} 篇未读文章");
                    }
                }

                RefreshCompleted?.Invoke(this, new RefreshCompletedEventArgs(true, null));
            }
            else
            {
                _logger.LogWarning("后台刷新失败: {Error}", result.Error);
                RefreshCompleted?.Invoke(this, new RefreshCompletedEventArgs(false, result.Error));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "后台刷新异常");
            RefreshCompleted?.Invoke(this, new RefreshCompletedEventArgs(false, ex.Message));
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        _refreshTimer?.Dispose();
        _disposed = true;
    }
}

/// <summary>
/// 刷新完成事件参数
/// </summary>
public class RefreshCompletedEventArgs : EventArgs
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// 错误消息
    /// </summary>
    public string? ErrorMessage { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="isSuccess">是否成功</param>
    /// <param name="errorMessage">错误消息</param>
    public RefreshCompletedEventArgs(bool isSuccess, string? errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }
}
