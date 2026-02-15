using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views;

/// <summary>
/// 搜索页面
/// 提供文章搜索功能
/// </summary>
public partial class SearchPage : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">搜索视图模型</param>
    public SearchPage(SearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
