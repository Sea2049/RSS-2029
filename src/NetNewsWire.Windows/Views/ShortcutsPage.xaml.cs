using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Views;

/// <summary>
/// 快捷键帮助页面
/// 显示所有可用快捷键
/// </summary>
public partial class ShortcutsPage : ContentPage
{
    private readonly IShortcutService _shortcutService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="shortcutService">快捷键服务</param>
    public ShortcutsPage(IShortcutService shortcutService)
    {
        InitializeComponent();
        _shortcutService = shortcutService;
        
        // 绑定快捷键列表
        ShortcutsCollectionView.ItemsSource = _shortcutService.GetShortcuts().ToList();
    }
}
