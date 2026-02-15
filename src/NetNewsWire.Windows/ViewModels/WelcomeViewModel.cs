using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 欢迎向导 ViewModel
/// 处理首次启动向导的用户交互
/// </summary>
public partial class WelcomeViewModel : ObservableObject
{
    private readonly IFirstLaunchService _firstLaunchService;
    private readonly IFeedService _feedService;
    private readonly ILogger<WelcomeViewModel> _logger;

    /// <summary>
    /// 当前步骤 (1-3)
    /// </summary>
    [ObservableProperty]
    private int _currentStep = 1;

    /// <summary>
    /// 是否正在加载
    /// </summary>
    [ObservableProperty]
    private bool _isLoading;

    /// <summary>
    /// 选择科技分类
    /// </summary>
    [ObservableProperty]
    private bool _selectTechnology = true;

    /// <summary>
    /// 选择新闻分类
    /// </summary>
    [ObservableProperty]
    private bool _selectNews = true;

    /// <summary>
    /// 选择商业分类
    /// </summary>
    [ObservableProperty]
    private bool _selectBusiness;

    /// <summary>
    /// 选择娱乐分类
    /// </summary>
    [ObservableProperty]
    private bool _selectEntertainment;

    /// <summary>
    /// 选择科学分类
    /// </summary>
    [ObservableProperty]
    private bool _selectScience;

    /// <summary>
    /// 选择体育分类
    /// </summary>
    [ObservableProperty]
    private bool _selectSports;

    /// <summary>
    /// 是否步骤 1
    /// </summary>
    public bool IsStep1 => CurrentStep == 1;

    /// <summary>
    /// 是否步骤 2
    /// </summary>
    public bool IsStep2 => CurrentStep == 2;

    /// <summary>
    /// 是否步骤 3
    /// </summary>
    public bool IsStep3 => CurrentStep == 3;

    /// <summary>
    /// 是否显示上一步按钮
    /// </summary>
    public bool ShowPrevious => CurrentStep > 1 && CurrentStep < 3;

    /// <summary>
    /// 是否显示下一步按钮
    /// </summary>
    public bool ShowNext => CurrentStep < 3;

    /// <summary>
    /// 摘要文本
    /// </summary>
    public string SummaryText => $"已选择 {SelectedCategoriesCount} 个分类，共 {SelectedFeedsCount} 个订阅源";

    /// <summary>
    /// 选择的分类数量
    /// </summary>
    private int SelectedCategoriesCount =>
        (SelectTechnology ? 1 : 0) +
        (SelectNews ? 1 : 0) +
        (SelectBusiness ? 1 : 0) +
        (SelectEntertainment ? 1 : 0) +
        (SelectScience ? 1 : 0) +
        (SelectSports ? 1 : 0);

    /// <summary>
    /// 选择的订阅源数量
    /// </summary>
    private int SelectedFeedsCount => SelectedCategoriesCount * 3;

    /// <summary>
    /// 向导完成事件
    /// </summary>
    public event EventHandler? WizardCompleted;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="firstLaunchService">首次启动服务</param>
    /// <param name="feedService">订阅源服务</param>
    /// <param name="logger">日志记录器</param>
    public WelcomeViewModel(
        IFirstLaunchService firstLaunchService,
        IFeedService feedService,
        ILogger<WelcomeViewModel> logger)
    {
        _firstLaunchService = firstLaunchService;
        _feedService = feedService;
        _logger = logger;
    }

    /// <summary>
    /// 下一步命令
    /// </summary>
    [RelayCommand]
    private void Next()
    {
        if (CurrentStep < 3)
        {
            CurrentStep++;
            UpdateStepProperties();
        }
    }

    /// <summary>
    /// 上一步命令
    /// </summary>
    [RelayCommand]
    private void Previous()
    {
        if (CurrentStep > 1)
        {
            CurrentStep--;
            UpdateStepProperties();
        }
    }

    /// <summary>
    /// 跳过命令
    /// </summary>
    [RelayCommand]
    private async Task SkipAsync()
    {
        _logger.LogInformation("用户跳过欢迎向导");
        await CompleteWizardAsync();
    }

    /// <summary>
    /// 完成命令
    /// </summary>
    [RelayCommand]
    private async Task FinishAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            _logger.LogInformation("完成欢迎向导，开始添加订阅源");

            // 在后台添加默认订阅源，不阻塞 UI
            // 使用 Task.Run 避免网络请求阻塞主线程
            _ = Task.Run(async () =>
            {
                try
                {
                    await AddDefaultFeedsAsync();
                    _logger.LogInformation("后台添加默认订阅源完成");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "后台添加默认订阅源失败");
                }
            });

            // 立即完成向导，不等待订阅源添加完成
            await CompleteWizardAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "完成欢迎向导失败");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// 导入 OPML 命令
    /// </summary>
    [RelayCommand]
    private async Task ImportOpmlAsync()
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".opml", ".xml" } },
                    { DevicePlatform.macOS, new[] { "opml", "xml" } }
                }),
                PickerTitle = "选择 OPML 文件"
            });

            if (result == null)
                return;

            _logger.LogInformation("选择 OPML 文件: {FileName}", result.FileName);

            using var stream = await result.OpenReadAsync();
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();

            IsLoading = true;

            var importResult = await _feedService.ImportOpmlAsync(content);

            if (importResult.IsSuccess)
            {
                _logger.LogInformation("OPML 导入成功: {Count} 个订阅源", importResult.Value);
                await CompleteWizardAsync();
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("导入失败", importResult.Error ?? "导入失败", "确定");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导入 OPML 失败");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// 更新步骤属性
    /// </summary>
    private void UpdateStepProperties()
    {
        OnPropertyChanged(nameof(IsStep1));
        OnPropertyChanged(nameof(IsStep2));
        OnPropertyChanged(nameof(IsStep3));
        OnPropertyChanged(nameof(ShowPrevious));
        OnPropertyChanged(nameof(ShowNext));
        OnPropertyChanged(nameof(SummaryText));
    }

    /// <summary>
    /// 添加默认订阅源
    /// </summary>
    private async Task AddDefaultFeedsAsync()
    {
        var defaultFeeds = new List<(string Title, string Url, string Category)>();

        if (SelectTechnology)
        {
            defaultFeeds.Add(("TechCrunch", "https://techcrunch.com/feed/", "科技"));
            defaultFeeds.Add(("The Verge", "https://www.theverge.com/rss/index.xml", "科技"));
            defaultFeeds.Add(("Ars Technica", "https://feeds.arstechnica.com/arstechnica/index", "科技"));
        }

        if (SelectNews)
        {
            defaultFeeds.Add(("BBC News", "https://feeds.bbci.co.uk/news/rss.xml", "新闻"));
            defaultFeeds.Add(("Reuters", "https://www.reutersagency.com/feed/", "新闻"));
            defaultFeeds.Add(("NPR News", "https://feeds.npr.org/1001/rss.xml", "新闻"));
        }

        if (SelectBusiness)
        {
            defaultFeeds.Add(("Bloomberg", "https://www.bloomberg.com/feed/podcast/bloomberg-technology.xml", "商业"));
            defaultFeeds.Add(("Forbes", "https://www.forbes.com/real-time/feed2/", "商业"));
            defaultFeeds.Add(("Harvard Business Review", "https://hbr.org/feed", "商业"));
        }

        if (SelectEntertainment)
        {
            defaultFeeds.Add(("Entertainment Weekly", "https://ew.com/feed/", "娱乐"));
            defaultFeeds.Add(("Variety", "https://variety.com/feed/", "娱乐"));
            defaultFeeds.Add(("IGN", "https://www.ign.com/rss/news", "娱乐"));
        }

        if (SelectScience)
        {
            defaultFeeds.Add(("Science Daily", "https://www.sciencedaily.com/rss/all.xml", "科学"));
            defaultFeeds.Add(("Nature", "https://www.nature.com/nature.rss", "科学"));
            defaultFeeds.Add(("Scientific American", "https://www.scientificamerican.com/feed/", "科学"));
        }

        if (SelectSports)
        {
            defaultFeeds.Add(("ESPN", "https://www.espn.com/espn/rss/news", "体育"));
            defaultFeeds.Add(("Sports Illustrated", "https://www.si.com/feed", "体育"));
            defaultFeeds.Add(("BBC Sport", "https://feeds.bbci.co.uk/sport/rss.xml", "体育"));
        }

        foreach (var feed in defaultFeeds)
        {
            try
            {
                await _feedService.AddFeedAsync(feed.Url);
                _logger.LogInformation("添加默认订阅源: {Title}", feed.Title);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "添加默认订阅源失败: {Title}", feed.Title);
            }
        }
    }

    /// <summary>
    /// 完成向导
    /// </summary>
    private async Task CompleteWizardAsync()
    {
        await _firstLaunchService.MarkFirstLaunchCompleteAsync();
        WizardCompleted?.Invoke(this, EventArgs.Empty);
    }
}
