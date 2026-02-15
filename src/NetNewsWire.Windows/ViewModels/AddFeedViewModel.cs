using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 添加订阅源 ViewModel
/// 处理添加订阅源的用户交互逻辑
/// </summary>
public partial class AddFeedViewModel : ObservableObject
{
    private readonly IFeedService _feedService;
    private readonly IRssParser _rssParser;
    private readonly ILogger<AddFeedViewModel> _logger;

    /// <summary>
    /// 订阅源 URL
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasUrlError))]
    [NotifyPropertyChangedFor(nameof(UrlValidationMessage))]
    private string _feedUrl = string.Empty;

    /// <summary>
    /// 订阅源标题
    /// </summary>
    [ObservableProperty]
    private string _title = string.Empty;

    /// <summary>
    /// 是否正在加载
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAdd))]
    private bool _isLoading;

    /// <summary>
    /// 选中的文件夹
    /// </summary>
    [ObservableProperty]
    private Folder? _selectedFolder;

    /// <summary>
    /// 文件夹列表
    /// </summary>
    public ObservableCollection<Folder> Folders { get; } = new();

    /// <summary>
    /// 是否有 URL 错误
    /// </summary>
    public bool HasUrlError => !string.IsNullOrEmpty(UrlValidationMessage);

    /// <summary>
    /// URL 验证消息
    /// </summary>
    public string UrlValidationMessage { get; private set; } = string.Empty;

    /// <summary>
    /// 是否有错误
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = string.Empty;

    /// <summary>
    /// 是否显示错误
    /// </summary>
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>
    /// 成功消息
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSuccess))]
    private string _successMessage = string.Empty;

    /// <summary>
    /// 是否显示成功消息
    /// </summary>
    public bool HasSuccess => !string.IsNullOrEmpty(SuccessMessage);

    /// <summary>
    /// 是否可以添加
    /// </summary>
    public bool CanAdd => !IsLoading && !string.IsNullOrWhiteSpace(FeedUrl);

    /// <summary>
    /// 对话框关闭事件
    /// </summary>
    public event EventHandler<bool>? DialogClosed;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="feedService">订阅源服务</param>
    /// <param name="rssParser">RSS 解析服务</param>
    /// <param name="logger">日志记录器</param>
    public AddFeedViewModel(
        IFeedService feedService,
        IRssParser rssParser,
        ILogger<AddFeedViewModel> logger)
    {
        _feedService = feedService;
        _rssParser = rssParser;
        _logger = logger;
    }

    /// <summary>
    /// 初始化 ViewModel
    /// 加载文件夹列表
    /// </summary>
    public Task InitializeAsync()
    {
        try
        {
            // 加载文件夹列表（暂时使用空列表，后续实现）
            Folders.Clear();
            
            // 添加"无文件夹"选项
            Folders.Add(new Folder { Id = Guid.Empty, Name = "无文件夹" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "初始化 AddFeedViewModel 失败");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// FeedUrl 属性变化时调用
    /// 自动验证 URL 并获取标题
    /// </summary>
    /// <param name="value">新的 URL 值</param>
    partial void OnFeedUrlChanged(string value)
    {
        // 清除之前的错误
        UrlValidationMessage = string.Empty;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        // 验证 URL 格式
        if (!string.IsNullOrWhiteSpace(value))
        {
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            {
                UrlValidationMessage = "请输入有效的 URL";
                return;
            }

            // 检查协议
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                UrlValidationMessage = "URL 必须以 http:// 或 https:// 开头";
                return;
            }

            // 自动获取标题（防抖处理）
            _ = FetchTitleAsync(value);
        }

        OnPropertyChanged(nameof(CanAdd));
    }

    /// <summary>
    /// 获取订阅源标题
    /// </summary>
    /// <param name="url">订阅源 URL</param>
    private async Task FetchTitleAsync(string url)
    {
        // 简单的防抖处理
        await Task.Delay(500);

        // 检查 URL 是否还是当前值
        if (FeedUrl != url)
            return;

        IsLoading = true;

        try
        {
            var result = await _rssParser.FetchAndParseAsync(url);

            if (result.IsSuccess && result.Value != null)
            {
                // 更新标题（如果用户没有手动修改）
                if (string.IsNullOrWhiteSpace(Title))
                {
                    Title = result.Value.Title;
                }
            }
            else
            {
                _logger.LogWarning("获取订阅源标题失败: {Error}", result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取订阅源标题异常: {Url}", url);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// 添加订阅源命令
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddAsync()
    {
        if (string.IsNullOrWhiteSpace(FeedUrl))
        {
            ErrorMessage = "请输入订阅源 URL";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        try
        {
            _logger.LogInformation("开始添加订阅源: {FeedUrl}", FeedUrl);

            // 确定文件夹 ID
            Guid? folderId = SelectedFolder?.Id == Guid.Empty ? null : SelectedFolder?.Id;

            // 调用服务添加订阅源
            var result = await _feedService.AddFeedAsync(FeedUrl, folderId);

            if (result.IsSuccess)
            {
                SuccessMessage = $"成功添加订阅源: {result.Value?.Title}";
                _logger.LogInformation("添加订阅源成功: {Title}", result.Value?.Title);

                // 延迟关闭对话框
                await Task.Delay(1000);
                DialogClosed?.Invoke(this, true);
            }
            else
            {
                ErrorMessage = result.Error ?? "添加订阅源失败";
                _logger.LogWarning("添加订阅源失败: {Error}", result.Error);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"添加订阅源时发生错误: {ex.Message}";
            _logger.LogError(ex, "添加订阅源异常: {FeedUrl}", FeedUrl);
        }
        finally
        {
            IsLoading = false;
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
        FeedUrl = string.Empty;
        Title = string.Empty;
        SelectedFolder = null;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        UrlValidationMessage = string.Empty;
        IsLoading = false;
    }
}
