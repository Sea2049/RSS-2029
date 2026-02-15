using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views;

/// <summary>
/// 智能搜索页面
/// 提供语义搜索和记忆管理功能
/// </summary>
public partial class SmartSearchPage : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">智能搜索视图模型</param>
    public SmartSearchPage(SmartSearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
