using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 编辑订阅源 ViewModel
/// 处理编辑订阅源的用户交互逻辑
/// </summary>
public partial class EditFeedViewModel : ObservableObject
{
    private readonly IFeedService _feedService;
    private readonly ILogger<EditFeedViewModel> _logger;

    /// <summary>
    /// 当前编辑的订阅源
    /// </summary>
    private Feed? _originalFeed;

    /// <summary>
    /// 订阅源 ID
    /// </summary>
    public Guid FeedId { get; private set; }

    /// <summary>
    /// 订阅源 URL（只读）
    /// </summary>
    [ObservableProperty]
    private string _feedUrl = string.Empty;

    /// <summary>
    /// 订阅源标题
    /// </summary>
    [ObservableProperty]
    private string _title = string.Empty;

    /// <summary>
    /// 选中的文件夹
    /// </summary>
    [ObservableProperty]
    private Folder? _selectedFolder;

    /// <summary>
    /// 是否启用
    /// </summary>
    [ObservableProperty]
    private bool _isEnabled = true;

    /// <summary>
    /// 文件夹列表
    /// </summary>
    public ObservableCollection<Folder> Folders { get; } = new();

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
    /// <param name="feedService">订阅源服务</param>
    /// <param name="logger">日志记录器</param>
    public EditFeedViewModel(
        IFeedService feedService,
        ILogger<EditFeedViewModel> logger)
    {
        _feedService = feedService;
        _logger = logger;
    }

    /// <summary>
    /// 初始化 ViewModel
    /// </summary>
    /// <param name="feed">要编辑的订阅源</param>
    public async Task InitializeAsync(Feed feed)
    {
        _originalFeed = feed;
        FeedId = feed.Id;
        FeedUrl = feed.FeedUrl;
        Title = feed.Title;
        IsEnabled = feed.IsEnabled;

        // 加载文件夹列表
        Folders.Clear();
        Folders.Add(new Folder { Id = Guid.Empty, Name = "无文件夹" });

        // TODO: 从 FolderService 加载文件夹列表

        // 设置选中的文件夹
        if (feed.FolderId.HasValue)
        {
            SelectedFolder = Folders.FirstOrDefault(f => f.Id == feed.FolderId.Value);
        }
        else
        {
            SelectedFolder = Folders.FirstOrDefault(f => f.Id == Guid.Empty);
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// 保存命令
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "请输入订阅源标题";
            return;
        }

        ErrorMessage = string.Empty;

        try
        {
            _logger.LogInformation("保存订阅源编辑: {FeedId}", FeedId);

            // 创建更新对象
            var updatedFeed = new Feed
            {
                Id = FeedId,
                Title = Title,
                FeedUrl = FeedUrl,
                IsEnabled = IsEnabled,
                FolderId = SelectedFolder?.Id == Guid.Empty ? null : SelectedFolder?.Id
            };

            var result = await _feedService.UpdateFeedAsync(updatedFeed);

            if (result.IsSuccess)
            {
                _logger.LogInformation("保存订阅源成功: {Title}", Title);
                DialogClosed?.Invoke(this, true);
            }
            else
            {
                ErrorMessage = result.Error ?? "保存失败";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存订阅源异常: {FeedId}", FeedId);
            ErrorMessage = $"保存失败: {ex.Message}";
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
}
