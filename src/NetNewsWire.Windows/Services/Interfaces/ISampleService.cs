namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 示例服务接口
/// 用于验证依赖注入配置是否正常工作
/// </summary>
public interface ISampleService
{
    /// <summary>
    /// 获取应用程序名称
    /// </summary>
    /// <returns>应用程序名称字符串</returns>
    string GetAppName();

    /// <summary>
    /// 记录测试日志
    /// </summary>
    /// <param name="message">日志消息</param>
    void LogTestMessage(string message);
}
