namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 设置服务接口
/// 提供应用程序设置的存储和读取
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// 获取设置值
    /// </summary>
    /// <typeparam name="T">值类型</typeparam>
    /// <param name="key">设置键</param>
    /// <param name="defaultValue">默认值</param>
    /// <returns>设置值</returns>
    T Get<T>(string key, T defaultValue = default!);

    /// <summary>
    /// 设置值
    /// </summary>
    /// <typeparam name="T">值类型</typeparam>
    /// <param name="key">设置键</param>
    /// <param name="value">值</param>
    void Set<T>(string key, T value);

    /// <summary>
    /// 刷新间隔（分钟）
    /// </summary>
    int RefreshIntervalMinutes { get; set; }

    /// <summary>
    /// 是否开机自启动
    /// </summary>
    bool AutoStartOnBoot { get; set; }

    /// <summary>
    /// 关闭按钮行为
    /// </summary>
    CloseButtonBehavior CloseButtonBehavior { get; set; }

    /// <summary>
    /// 是否启用后台刷新
    /// </summary>
    bool BackgroundRefreshEnabled { get; set; }

    /// <summary>
    /// 是否启用托盘图标
    /// </summary>
    bool TrayIconEnabled { get; set; }

    /// <summary>
    /// 是否启用新文章通知
    /// </summary>
    bool NewArticleNotificationEnabled { get; set; }

    /// <summary>
    /// 默认文章排序方式
    /// </summary>
    string DefaultArticleSort { get; set; }

    /// <summary>
    /// 主题模式
    /// </summary>
    AppThemeMode ThemeMode { get; set; }

    /// <summary>
    /// 阅读字体大小
    /// </summary>
    int ReadingFontSize { get; set; }

    /// <summary>
    /// 阅读行间距（倍数，如 1.5 表示 1.5 倍行距）
    /// </summary>
    double ReadingLineHeight { get; set; }

    /// <summary>
    /// 阅读内容最大宽度（像素）
    /// </summary>
    int ReadingMaxWidth { get; set; }

    /// <summary>
    /// 阅读字体
    /// </summary>
    string ReadingFontFamily { get; set; }
}

/// <summary>
/// 关闭按钮行为
/// </summary>
public enum CloseButtonBehavior
{
    /// <summary>
    /// 最小化到托盘
    /// </summary>
    MinimizeToTray,

    /// <summary>
    /// 直接退出
    /// </summary>
    Exit
}

/// <summary>
/// 应用主题模式
/// </summary>
public enum AppThemeMode
{
    /// <summary>
    /// 跟随系统
    /// </summary>
    System,

    /// <summary>
    /// 浅色主题
    /// </summary>
    Light,

    /// <summary>
    /// 深色主题
    /// </summary>
    Dark
}
