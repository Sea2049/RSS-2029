namespace NetNewsWire.Windows.Models;

/// <summary>
/// 应用程序配置模型
/// 对应 appsettings.json 中的 AppSettings 节点
/// </summary>
public class AppSettings
{
    /// <summary>
    /// 应用程序名称
    /// </summary>
    public string AppName { get; set; } = "NetNewsWire Windows";

    /// <summary>
    /// 应用程序版本
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// 默认刷新间隔（分钟）
    /// </summary>
    public int DefaultRefreshIntervalMinutes { get; set; } = 30;

    /// <summary>
    /// 最大并发刷新数
    /// </summary>
    public int MaxConcurrentRefreshes { get; set; } = 5;

    /// <summary>
    /// HTTP 请求超时时间（秒）
    /// </summary>
    public int RequestTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// 每个 Feed 最大文章数
    /// </summary>
    public int MaxArticlesPerFeed { get; set; } = 100;

    /// <summary>
    /// 后台刷新最大内存占用（MB）
    /// </summary>
    public int MaxMemoryMB { get; set; } = 100;
}
