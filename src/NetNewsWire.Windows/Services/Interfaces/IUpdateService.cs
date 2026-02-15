using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 应用更新服务接口
/// 提供自动检查和安装更新功能
/// </summary>
public interface IUpdateService
{
    /// <summary>
    /// 检查更新
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新检查结果</returns>
    Task<Result<UpdateInfo?>> CheckForUpdateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 下载更新包
    /// </summary>
    /// <param name="updateInfo">更新信息</param>
    /// <param name="progress">进度回调</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>下载结果</returns>
    Task<Result<string>> DownloadUpdateAsync(UpdateInfo updateInfo, IProgress<int>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 安装更新
    /// </summary>
    /// <param name="updateFilePath">更新文件路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安装结果</returns>
    Task<Result<bool>> InstallUpdateAsync(string updateFilePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取当前版本
    /// </summary>
    /// <returns>当前版本号</returns>
    Version GetCurrentVersion();

    /// <summary>
    /// 是否启用自动检查更新
    /// </summary>
    bool AutoCheckEnabled { get; set; }

    /// <summary>
    /// 上次检查更新时间
    /// </summary>
    DateTime? LastCheckTime { get; }
}

/// <summary>
/// 更新信息
/// </summary>
public class UpdateInfo
{
    /// <summary>
    /// 版本号
    /// </summary>
    public required Version Version { get; init; }

    /// <summary>
    /// 下载地址
    /// </summary>
    public required string DownloadUrl { get; init; }

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? ReleaseNotes { get; init; }

    /// <summary>
    /// 发布日期
    /// </summary>
    public DateTime ReleaseDate { get; init; }

    /// <summary>
    /// 文件大小（字节）
    /// </summary>
    public long FileSize { get; init; }

    /// <summary>
    /// 是否为强制更新
    /// </summary>
    public bool IsMandatory { get; init; }
}
