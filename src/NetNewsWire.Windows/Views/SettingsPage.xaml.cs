using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views;

/// <summary>
/// 设置页面
/// 提供应用程序设置的用户界面
/// </summary>
public partial class SettingsPage : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">设置 ViewModel</param>
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
