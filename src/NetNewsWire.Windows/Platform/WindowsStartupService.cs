using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace NetNewsWire.Windows.Platform;

/// <summary>
/// Windows 启动管理服务
/// 管理应用程序的开机自启动设置
/// </summary>
public class WindowsStartupService
{
    private readonly ILogger<WindowsStartupService> _logger;
    private const string RunRegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "NetNewsWire";

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="logger">日志记录器</param>
    public WindowsStartupService(ILogger<WindowsStartupService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 检查是否已设置开机自启动
    /// </summary>
    /// <returns>是否已设置</returns>
    public bool IsAutoStartEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, false);
            var value = key?.GetValue(AppName);
            return value != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查开机自启动状态失败");
            return false;
        }
    }

    /// <summary>
    /// 启用开机自启动
    /// </summary>
    /// <returns>是否成功</returns>
    public bool EnableAutoStart()
    {
        try
        {
            var exePath = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exePath))
            {
                _logger.LogWarning("无法获取应用程序路径");
                return false;
            }

            using var key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, true);
            key?.SetValue(AppName, $"\"{exePath}\"");
            
            _logger.LogInformation("已启用开机自启动: {Path}", exePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "启用开机自启动失败");
            return false;
        }
    }

    /// <summary>
    /// 禁用开机自启动
    /// </summary>
    /// <returns>是否成功</returns>
    public bool DisableAutoStart()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, true);
            key?.DeleteValue(AppName, false);
            
            _logger.LogInformation("已禁用开机自启动");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "禁用开机自启动失败");
            return false;
        }
    }

    /// <summary>
    /// 设置开机自启动状态
    /// </summary>
    /// <param name="enabled">是否启用</param>
    /// <returns>是否成功</returns>
    public bool SetAutoStart(bool enabled)
    {
        return enabled ? EnableAutoStart() : DisableAutoStart();
    }
}
