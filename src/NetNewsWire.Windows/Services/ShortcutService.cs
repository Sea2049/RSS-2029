using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 快捷键服务实现
/// 管理 MAUI 应用程序快捷键
/// </summary>
public class ShortcutService : IShortcutService
{
    private readonly ILogger<ShortcutService> _logger;
    private readonly Dictionary<string, ShortcutDefinition> _shortcuts = new();
    private readonly ISettingsService _settingsService;

    /// <summary>
    /// 快捷键触发事件
    /// </summary>
    public event EventHandler<ShortcutEventArgs>? ShortcutTriggered;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="settingsService">设置服务</param>
    /// <param name="logger">日志记录器</param>
    public ShortcutService(ISettingsService settingsService, ILogger<ShortcutService> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    /// <summary>
    /// 初始化快捷键
    /// </summary>
    public void Initialize()
    {
        _logger.LogInformation("初始化快捷键服务");
        
        // 注册默认快捷键
        RegisterDefaultShortcuts();
    }

    /// <summary>
    /// 注册默认快捷键
    /// </summary>
    private void RegisterDefaultShortcuts()
    {
        var defaultShortcuts = new List<ShortcutDefinition>
        {
            new() { Key = "Refresh", Name = "刷新订阅", Description = "刷新所有订阅源", Ctrl = true, MainKey = "R" },
            new() { Key = "MarkAllRead", Name = "全部已读", Description = "标记所有文章为已读", Ctrl = true, Shift = true, MainKey = "A" },
            new() { Key = "AddFeed", Name = "添加订阅", Description = "打开添加订阅对话框", Ctrl = true, MainKey = "N" },
            new() { Key = "Search", Name = "搜索", Description = "打开搜索", Ctrl = true, MainKey = "F" },
            new() { Key = "Settings", Name = "设置", Description = "打开设置页面", Ctrl = true, MainKey = "," },
            new() { Key = "NextArticle", Name = "下一篇文章", Description = "跳转到下一篇文章", MainKey = "J" },
            new() { Key = "PrevArticle", Name = "上一篇文章", Description = "跳转到上一篇文章", MainKey = "K" },
            new() { Key = "ToggleRead", Name = "切换已读", Description = "切换当前文章已读状态", MainKey = "M" },
            new() { Key = "ToggleStar", Name = "切换收藏", Description = "切换当前文章收藏状态", MainKey = "S" },
            new() { Key = "OpenInBrowser", Name = "在浏览器打开", Description = "在浏览器中打开当前文章", MainKey = "O" },
            new() { Key = "FullScreen", Name = "全屏阅读", Description = "全屏阅读当前文章", MainKey = "F" },
            new() { Key = "Translate", Name = "翻译", Description = "翻译当前文章", MainKey = "T" },
            new() { Key = "Escape", Name = "返回/关闭", Description = "返回上一页或关闭对话框", MainKey = "Escape" },
        };

        foreach (var shortcut in defaultShortcuts)
        {
            RegisterShortcut(shortcut);
        }

        _logger.LogInformation("已注册 {Count} 个默认快捷键", defaultShortcuts.Count);
    }

    /// <summary>
    /// 注册快捷键
    /// </summary>
    /// <param name="shortcut">快捷键定义</param>
    /// <returns>是否注册成功</returns>
    public bool RegisterShortcut(ShortcutDefinition shortcut)
    {
        if (string.IsNullOrEmpty(shortcut.Key) || string.IsNullOrEmpty(shortcut.MainKey))
        {
            _logger.LogWarning("快捷键注册失败：Key 或 MainKey 为空");
            return false;
        }

        _shortcuts[shortcut.Key] = shortcut;
        _logger.LogDebug("注册快捷键：{Name} ({DisplayText})", shortcut.Name, shortcut.DisplayText);
        return true;
    }

    /// <summary>
    /// 注销快捷键
    /// </summary>
    /// <param name="key">快捷键标识</param>
    public void UnregisterShortcut(string key)
    {
        if (_shortcuts.Remove(key))
        {
            _logger.LogDebug("注销快捷键：{Key}", key);
        }
    }

    /// <summary>
    /// 获取所有快捷键
    /// </summary>
    /// <returns>快捷键列表</returns>
    public IEnumerable<ShortcutDefinition> GetShortcuts()
    {
        return _shortcuts.Values;
    }

    /// <summary>
    /// 处理键盘按键
    /// </summary>
    /// <param name="key">按键</param>
    /// <param name="ctrl">是否按下 Ctrl</param>
    /// <param name="shift">是否按下 Shift</param>
    /// <param name="alt">是否按下 Alt</param>
    /// <returns>是否匹配到快捷键</returns>
    public bool HandleKeyPress(string key, bool ctrl, bool shift, bool alt)
    {
        foreach (var shortcut in _shortcuts.Values)
        {
            if (shortcut.MainKey.Equals(key, StringComparison.OrdinalIgnoreCase) &&
                shortcut.Ctrl == ctrl &&
                shortcut.Shift == shift &&
                shortcut.Alt == alt)
            {
                _logger.LogDebug("触发快捷键：{Name}", shortcut.Name);
                ShortcutTriggered?.Invoke(this, new ShortcutEventArgs
                {
                    Key = shortcut.Key,
                    Shortcut = shortcut
                });
                return true;
            }
        }
        return false;
    }
}
