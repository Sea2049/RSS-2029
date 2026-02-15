using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views.Dialogs;

/// <summary>
/// 新建文件夹对话框
/// 提供用户创建文件夹的界面
/// </summary>
public partial class AddFolderDialog : ContentPage
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">新建文件夹 ViewModel</param>
    public AddFolderDialog(AddFolderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
