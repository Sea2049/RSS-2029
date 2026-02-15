namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 系统托盘服务接口
/// 提供系统托盘图标和菜单功能
/// </summary>
public interface ITrayService
{
    /// <summary>
    /// 初始化系统托盘
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 显示托盘图标
    /// </summary>
    void ShowIcon();

    /// <summary>
    /// 隐藏托盘图标
    /// </summary>
    void HideIcon();

    /// <summary>
    /// 显示通知
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="message">消息</param>
    void ShowNotification(string title, string message);

    /// <summary>
    /// 更新未读计数
    /// </summary>
    /// <param name="count">未读文章数量</param>
    void UpdateUnreadCount(int count);

    /// <summary>
    /// 最小化到托盘
    /// </summary>
    void MinimizeToTray();

    /// <summary>
    /// 从托盘恢复窗口
    /// </summary>
    void RestoreFromTray();

    /// <summary>
    /// 托盘图标是否可见
    /// </summary>
    bool IsIconVisible { get; }
}
