using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views.Dialogs;

/// <summary>
/// 编辑订阅源对话框
/// 提供用户编辑订阅源属性的界面
/// </summary>
public partial class EditFeedDialog : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">编辑订阅源 ViewModel</param>
    public EditFeedDialog(EditFeedViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
