using Serilog;

namespace NetNewsWire.Windows.Helpers;

/// <summary>
/// Serilog 日志配置类
/// 提供应用程序的结构化日志配置
/// </summary>
public static class SerilogConfiguration
{
    /// <summary>
    /// 配置 Serilog 日志记录器
    /// 日志文件存储在用户 AppData 目录下的 logs 文件夹中
    /// </summary>
    /// <returns>配置完成的 Serilog Logger</returns>
    public static ILogger ConfigureSerilog()
    {
        // 获取应用数据目录
        // 使用 Environment.SpecialFolder.LocalApplicationData 获取正确的 Windows 路径
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var logsPath = Path.Combine(appDataPath, "NetNewsWire", "logs");

        // 确保日志目录存在
        if (!Directory.Exists(logsPath))
        {
            Directory.CreateDirectory(logsPath);
        }

        // 配置 Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "NetNewsWire.Windows")
            .WriteTo.File(
                path: Path.Combine(logsPath, "netnewswire-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
            )
#if DEBUG
            .WriteTo.Console(
                outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
            )
#endif
            .CreateLogger();

        return Log.Logger;
    }

    /// <summary>
    /// 关闭并刷新日志记录器
    /// 应在应用程序退出时调用
    /// </summary>
    public static void CloseAndFlush()
    {
        Log.CloseAndFlush();
    }
}
