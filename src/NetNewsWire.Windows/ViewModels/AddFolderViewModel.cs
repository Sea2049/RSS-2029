using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 新建文件夹 ViewModel
/// 处理创建文件夹的用户交互逻辑
/// </summary>
public partial class AddFolderViewModel : ObservableObject
{
    private readonly IFolderService _folderService;
    private readonly ILogger<AddFolderViewModel> _logger;

    /// <summary>
    /// 文件夹名称
    /// </summary>
    [ObservableProperty]
    private string _folderName = string.Empty;

    /// <summary>
    /// 是否有错误
    /// </summary>
    [ObservableProperty]
    private string _errorMessage = string.Empty;

    /// <summary>
    /// 是否显示错误
    /// </summary>
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>
    /// 对话框关闭事件
    /// </summary>
    public event EventHandler<bool>? DialogClosed;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="folderService">文件夹服务</param>
    /// <param name="logger">日志记录器</param>
    public AddFolderViewModel(
        IFolderService folderService,
        ILogger<AddFolderViewModel> logger)
    {
        _folderService = folderService;
        _logger = logger;
    }

    /// <summary>
    /// 创建命令
    /// </summary>
    [RelayCommand]
    private async Task CreateAsync()
    {
        if (string.IsNullOrWhiteSpace(FolderName))
        {
            ErrorMessage = "请输入文件夹名称";
            return;
        }

        ErrorMessage = string.Empty;

        try
        {
            _logger.LogInformation("创建文件夹: {Name}", FolderName);

            var result = await _folderService.CreateFolderAsync(FolderName);

            if (result.IsSuccess)
            {
                _logger.LogInformation("创建文件夹成功: {Name}", FolderName);
                DialogClosed?.Invoke(this, true);
            }
            else
            {
                ErrorMessage = result.Error ?? "创建失败";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建文件夹异常: {Name}", FolderName);
            ErrorMessage = $"创建失败: {ex.Message}";
        }
    }

    /// <summary>
    /// 取消命令
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        DialogClosed?.Invoke(this, false);
    }

    /// <summary>
    /// 重置表单
    /// </summary>
    public void Reset()
    {
        FolderName = string.Empty;
        ErrorMessage = string.Empty;
    }
}
