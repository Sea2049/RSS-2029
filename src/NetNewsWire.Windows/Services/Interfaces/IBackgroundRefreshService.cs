namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 后台刷新服务接口
/// 提供自动刷新订阅源功能
/// </summary>
public interface IBackgroundRefreshService
{
    /// <summary>
    /// 启动后台刷新
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 停止后台刷新
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    Task StopAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 是否正在运行
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 获取或设置刷新间隔（分钟）
    /// </summary>
    int RefreshIntervalMinutes { get; set; }

    /// <summary>
    /// 触发立即刷新
    /// </summary>
    Task RefreshNowAsync();
}
