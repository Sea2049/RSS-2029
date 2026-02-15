using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views.Dialogs;

/// <summary>
/// 添加订阅源对话框
/// 提供用户输入订阅源 URL 的界面
/// </summary>
public partial class AddFeedDialog : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">添加订阅源 ViewModel</param>
    public AddFeedDialog(AddFeedViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    /// <summary>
    /// 默认构造函数（用于设计时）
    /// </summary>
    public AddFeedDialog() : this(new AddFeedViewModel(
        null!, null!, null!))
    {
    }
}
