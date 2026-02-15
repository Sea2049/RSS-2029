using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows;

/// <summary>
/// 应用程序外壳
/// 管理应用程序导航和页面生命周期
/// </summary>
public partial class AppShell : Shell
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IFeedService _feedService;
    private readonly IArticleService _articleService;
    private readonly ILogger<AppShell> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="feedService">订阅源服务</param>
    /// <param name="articleService">文章服务</param>
    /// <param name="logger">日志记录器</param>
    public AppShell(
        IServiceProvider serviceProvider,
        IFeedService feedService,
        IArticleService articleService,
        ILogger<AppShell> logger)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
        _feedService = feedService;
        _articleService = articleService;
        _logger = logger;

        // 设置主页面（直接使用 MainPage，Shell 会自动处理导航）
        var mainPage = _serviceProvider.GetRequiredService<MainPage>();
        
        CurrentItem = new ShellContent
        {
            Content = mainPage,
            Route = nameof(MainPage)
        };
        
        _logger.LogInformation("AppShell 初始化完成");
    }
}
