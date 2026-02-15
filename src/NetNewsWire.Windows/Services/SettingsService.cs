using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 设置服务实现
/// 提供应用程序设置的存储和读取
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly ILogger<SettingsService> _logger;
    private readonly string _settingsFilePath;

    /// <summary>
    /// 设置缓存
    /// </summary>
    private Dictionary<string, object> _settings = new();

    /// <summary>
    /// 刷新间隔（分钟）
    /// </summary>
    public int RefreshIntervalMinutes
    {
        get => Get(nameof(RefreshIntervalMinutes), 30);
        set => Set(nameof(RefreshIntervalMinutes), value);
    }

    /// <summary>
    /// 是否开机自启动
    /// </summary>
    public bool AutoStartOnBoot
    {
        get => Get(nameof(AutoStartOnBoot), false);
        set => Set(nameof(AutoStartOnBoot), value);
    }

    /// <summary>
    /// 关闭按钮行为
    /// </summary>
    public CloseButtonBehavior CloseButtonBehavior
    {
        get => Get(nameof(CloseButtonBehavior), CloseButtonBehavior.MinimizeToTray);
        set => Set(nameof(CloseButtonBehavior), value);
    }

    /// <summary>
    /// 是否启用后台刷新
    /// </summary>
    public bool BackgroundRefreshEnabled
    {
        get => Get(nameof(BackgroundRefreshEnabled), true);
        set => Set(nameof(BackgroundRefreshEnabled), value);
    }

    /// <summary>
    /// 是否启用托盘图标
    /// </summary>
    public bool TrayIconEnabled
    {
        get => Get(nameof(TrayIconEnabled), true);
        set => Set(nameof(TrayIconEnabled), value);
    }

    /// <summary>
    /// 是否启用新文章通知
    /// </summary>
    public bool NewArticleNotificationEnabled
    {
        get => Get(nameof(NewArticleNotificationEnabled), true);
        set => Set(nameof(NewArticleNotificationEnabled), value);
    }

    /// <summary>
    /// 默认文章排序方式
    /// </summary>
    public string DefaultArticleSort
    {
        get => Get(nameof(DefaultArticleSort), "PublishedAt");
        set => Set(nameof(DefaultArticleSort), value);
    }

    /// <summary>
    /// 主题模式
    /// </summary>
    public AppThemeMode ThemeMode
    {
        get => Get(nameof(ThemeMode), AppThemeMode.System);
        set => Set(nameof(ThemeMode), value);
    }

    /// <summary>
    /// 阅读字体大小
    /// </summary>
    public int ReadingFontSize
    {
        get => Get(nameof(ReadingFontSize), 18);
        set => Set(nameof(ReadingFontSize), value);
    }

    /// <summary>
    /// 阅读行间距
    /// </summary>
    public double ReadingLineHeight
    {
        get => Get(nameof(ReadingLineHeight), 1.8);
        set => Set(nameof(ReadingLineHeight), value);
    }

    /// <summary>
    /// 阅读内容最大宽度
    /// </summary>
    public int ReadingMaxWidth
    {
        get => Get(nameof(ReadingMaxWidth), 900);
        set => Set(nameof(ReadingMaxWidth), value);
    }

    /// <summary>
    /// 阅读字体
    /// </summary>
    public string ReadingFontFamily
    {
        get => Get(nameof(ReadingFontFamily), "Segoe UI");
        set => Set(nameof(ReadingFontFamily), value);
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="logger">日志记录器</param>
    public SettingsService(ILogger<SettingsService> logger)
    {
        _logger = logger;
        _settingsFilePath = Path.Combine(FileSystem.AppDataDirectory, "settings.json");
        LoadSettings();
    }

    /// <summary>
    /// 获取设置值
    /// </summary>
    /// <typeparam name="T">值类型</typeparam>
    /// <param name="key">设置键</param>
    /// <param name="defaultValue">默认值</param>
    /// <returns>设置值</returns>
    public T Get<T>(string key, T defaultValue = default!)
    {
        try
        {
            if (_settings.TryGetValue(key, out var value))
            {
                if (value is T typedValue)
                {
                    return typedValue;
                }

                // 尝试转换类型
                var converted = (T)Convert.ChangeType(value, typeof(T));
                return converted;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "获取设置失败: {Key}", key);
        }

        return defaultValue;
    }

    /// <summary>
    /// 设置值
    /// </summary>
    /// <typeparam name="T">值类型</typeparam>
    /// <param name="key">设置键</param>
    /// <param name="value">值</param>
    public void Set<T>(string key, T value)
    {
        try
        {
            _settings[key] = value!;
            SaveSettings();
            _logger.LogDebug("设置已更新: {Key} = {Value}", key, value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "设置值失败: {Key}", key);
        }
    }

    /// <summary>
    /// 加载设置
    /// </summary>
    private void LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                var json = File.ReadAllText(_settingsFilePath);
                var settings = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                if (settings != null)
                {
                    _settings = settings;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "加载设置失败，使用默认设置");
        }
    }

    /// <summary>
    /// 保存设置
    /// </summary>
    private void SaveSettings()
    {
        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(_settings, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_settingsFilePath, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存设置失败");
        }
    }
}
