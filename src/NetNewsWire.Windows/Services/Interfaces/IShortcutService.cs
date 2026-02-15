namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 快捷键服务接口
/// 管理应用程序快捷键
/// </summary>
public interface IShortcutService
{
    /// <summary>
    /// 初始化快捷键
    /// </summary>
    void Initialize();
    
    /// <summary>
    /// 注册快捷键
    /// </summary>
    /// <param name="shortcut">快捷键定义</param>
    /// <returns>是否注册成功</returns>
    bool RegisterShortcut(ShortcutDefinition shortcut);
    
    /// <summary>
    /// 注销快捷键
    /// </summary>
    /// <param name="key">快捷键标识</param>
    void UnregisterShortcut(string key);
    
    /// <summary>
    /// 获取所有快捷键
    /// </summary>
    /// <returns>快捷键列表</returns>
    IEnumerable<ShortcutDefinition> GetShortcuts();
    
    /// <summary>
    /// 快捷键触发事件
    /// </summary>
    event EventHandler<ShortcutEventArgs>? ShortcutTriggered;
}

/// <summary>
/// 快捷键定义
/// </summary>
public class ShortcutDefinition
{
    /// <summary>
    /// 快捷键标识
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// 快捷键名称（显示用）
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 快捷键描述
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// 是否需要 Ctrl 键
    /// </summary>
    public bool Ctrl { get; set; }
    
    /// <summary>
    /// 是否需要 Shift 键
    /// </summary>
    public bool Shift { get; set; }
    
    /// <summary>
    /// 是否需要 Alt 键
    /// </summary>
    public bool Alt { get; set; }
    
    /// <summary>
    /// 主键
    /// </summary>
    public string MainKey { get; set; } = string.Empty;
    
    /// <summary>
    /// 快捷键显示文本
    /// </summary>
    public string DisplayText
    {
        get
        {
            var parts = new List<string>();
            if (Ctrl) parts.Add("Ctrl");
            if (Shift) parts.Add("Shift");
            if (Alt) parts.Add("Alt");
            parts.Add(MainKey.ToUpper());
            return string.Join(" + ", parts);
        }
    }
}

/// <summary>
/// 快捷键事件参数
/// </summary>
public class ShortcutEventArgs : EventArgs
{
    /// <summary>
    /// 快捷键标识
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// 快捷键定义
    /// </summary>
    public ShortcutDefinition? Shortcut { get; set; }
}
