using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views;

/// <summary>
/// 欢迎向导页面
/// 首次启动时显示
/// </summary>
public partial class WelcomePage : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">欢迎向导 ViewModel</param>
    public WelcomePage(WelcomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
