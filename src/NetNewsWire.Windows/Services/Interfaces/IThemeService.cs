namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 主题服务接口
/// 提供应用程序主题管理功能
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// 当前主题模式
    /// </summary>
    AppThemeMode CurrentTheme { get; }

    /// <summary>
    /// 主题变更事件
    /// </summary>
    event EventHandler<AppThemeMode>? ThemeChanged;

    /// <summary>
    /// 设置主题
    /// </summary>
    /// <param name="themeMode">主题模式</param>
    void SetTheme(AppThemeMode themeMode);

    /// <summary>
    /// 获取实际的主题（解析 System 模式）
    /// </summary>
    /// <returns>实际的深色/浅色主题</returns>
    AppTheme GetActualTheme();
}
