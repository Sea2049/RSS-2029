using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 主题服务实现
/// 提供应用程序主题管理功能
/// </summary>
public class ThemeService : IThemeService
{
    private readonly ISettingsService _settingsService;
    private readonly ILogger<ThemeService> _logger;
    
    /// <summary>
    /// 主题变更事件
    /// </summary>
    public event EventHandler<AppThemeMode>? ThemeChanged;

    /// <summary>
    /// 当前主题模式
    /// </summary>
    public AppThemeMode CurrentTheme => _settingsService.ThemeMode;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="settingsService">设置服务</param>
    /// <param name="logger">日志记录器</param>
    public ThemeService(
        ISettingsService settingsService,
        ILogger<ThemeService> logger)
    {
        _settingsService = settingsService;
        _logger = logger;

        // 应用保存的主题
        ApplyTheme(_settingsService.ThemeMode);
    }

    /// <summary>
    /// 设置主题
    /// </summary>
    /// <param name="themeMode">主题模式</param>
    public void SetTheme(AppThemeMode themeMode)
    {
        try
        {
            _logger.LogInformation("设置主题: {Theme}", themeMode);
            
            _settingsService.ThemeMode = themeMode;
            ApplyTheme(themeMode);
            
            ThemeChanged?.Invoke(this, themeMode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "设置主题失败");
        }
    }

    /// <summary>
    /// 应用主题到应用程序
    /// </summary>
    /// <param name="themeMode">主题模式</param>
    private void ApplyTheme(AppThemeMode themeMode)
    {
        try
        {
            if (Application.Current == null)
                return;

            var actualTheme = GetActualTheme();
            
            // 设置应用程序主题
            Application.Current.UserAppTheme = actualTheme;
            
            _logger.LogInformation("主题已应用: {Theme}", actualTheme);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "应用主题失败");
        }
    }

    /// <summary>
    /// 获取实际的主题（解析 System 模式）
    /// </summary>
    /// <returns>实际的深色/浅色主题</returns>
    public AppTheme GetActualTheme()
    {
        return CurrentTheme switch
        {
            AppThemeMode.Light => AppTheme.Light,
            AppThemeMode.Dark => AppTheme.Dark,
            _ => Application.Current?.PlatformAppTheme ?? AppTheme.Light
        };
    }
}
