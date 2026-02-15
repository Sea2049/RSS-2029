namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 首次启动检测服务接口
/// 判断应用是否首次启动
/// </summary>
public interface IFirstLaunchService
{
    /// <summary>
    /// 检查是否首次启动
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否首次启动</returns>
    Task<bool> IsFirstLaunchAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 标记已完成首次启动
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    Task MarkFirstLaunchCompleteAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取首次启动时间
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>首次启动时间，null 表示尚未启动过</returns>
    Task<DateTime?> GetFirstLaunchTimeAsync(CancellationToken cancellationToken = default);
}
