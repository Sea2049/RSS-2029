using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NetNewsWire.Windows.Models;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 示例服务实现
/// 演示依赖注入和日志服务的使用方式
/// </summary>
public class SampleService : ISampleService
{
    private readonly AppSettings _settings;
    private readonly ILogger<SampleService> _logger;

    /// <summary>
    /// 构造函数 - 通过依赖注入获取配置和日志服务
    /// </summary>
    /// <param name="settings">应用程序配置</param>
    /// <param name="logger">日志记录器</param>
    public SampleService(
        IOptions<AppSettings> settings,
        ILogger<SampleService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    /// <summary>
    /// 获取应用程序名称
    /// </summary>
    /// <returns>应用程序名称字符串</returns>
    public string GetAppName()
    {
        _logger.LogInformation("获取应用程序名称: {AppName}", _settings.AppName);
        return _settings.AppName;
    }

    /// <summary>
    /// 记录测试日志
    /// </summary>
    /// <param name="message">日志消息</param>
    public void LogTestMessage(string message)
    {
        _logger.LogInformation("测试日志消息: {Message}", message);
    }
}
