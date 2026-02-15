using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models;
using NetNewsWire.Windows.Platform;
using NetNewsWire.Windows.Repositories;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services;
using NetNewsWire.Windows.Services.Interfaces;
using NetNewsWire.Windows.ViewModels;
using NetNewsWire.Windows.Views;
using Polly;

namespace NetNewsWire.Windows.Helpers;

/// <summary>
/// 服务集合扩展方法类
/// 提供依赖注入容器的服务注册扩展方法
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册应用程序配置
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置对象</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddAppConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 绑定 AppSettings 配置节
        services.Configure<AppSettings>(
            configuration.GetSection("AppSettings"));

        return services;
    }

    /// <summary>
    /// 注册数据库上下文
    /// 配置 SQLite 数据库连接
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        // 数据库文件存储在用户 AppData 目录
        // 使用 Environment.SpecialFolder.LocalApplicationData 获取正确的 Windows 路径
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dbFolder = Path.Combine(appDataPath, "NetNewsWire");
        
        // 确保数据库目录存在
        if (!Directory.Exists(dbFolder))
        {
            Directory.CreateDirectory(dbFolder);
        }
        
        var dbPath = Path.Combine(dbFolder, "netnewswire.db");

        // 注册 AppDbContext 为 Singleton（SQLite 单文件数据库）
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite($"Data Source={dbPath}");
            
#if DEBUG
            // 开发模式下启用敏感数据日志
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
#endif
        });

        // 确保数据库创建 - 使用后台服务，不阻塞启动
        // 注意：IHostedService 会阻塞启动，改为在首次使用时初始化
        // services.AddHostedService<DatabaseInitializationService>();

        return services;
    }

    /// <summary>
    /// 注册 HTTP 客户端和 RSS 解析服务
    /// 配置 Polly 重试策略
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddHttpServices(this IServiceCollection services)
    {
        // 配置带 Polly 重试策略的 HttpClient
        services.AddHttpClient<IRssParser, RssParser>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("NetNewsWire-Windows/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/rss+xml, application/atom+xml, application/json, text/xml, */*");
        })
        .AddTransientHttpErrorPolicy(builder => builder
            .WaitAndRetryAsync(3, retryAttempt => 
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timeSpan, retryCount, context) =>
                {
                    // 可以在这里记录重试日志
                }));

        return services;
    }

    /// <summary>
    /// 注册应用程序服务层
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        // 注册示例服务（用于验证 DI 配置）
        services.AddSingleton<ISampleService, SampleService>();

        // 注册订阅源业务服务
        services.AddSingleton<IFeedService, FeedService>();

        // 注册文件夹业务服务
        services.AddSingleton<IFolderService, FolderService>();

        // 注册文章业务服务
        services.AddSingleton<IArticleService, ArticleService>();

        // 注册首次启动服务
        services.AddSingleton<IFirstLaunchService, FirstLaunchService>();

        // 注册 Windows 平台特定的系统托盘服务
        services.AddSingleton<ITrayService, WindowsTrayService>();

        // 注册后台刷新服务
        services.AddSingleton<IBackgroundRefreshService, BackgroundRefreshService>();

        // 注册数据管理服务
        services.AddSingleton<IDataManagementService, DataManagementService>();

        // 注册更新服务（使用 HttpClient）
        services.AddHttpClient<IUpdateService, UpdateService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("NetNewsWire-Windows/1.0");
        });

        // 注册设置服务
        services.AddSingleton<ISettingsService, SettingsService>();

        // 注册记忆服务（智能记忆系统）
        services.AddSingleton<IMemoryService, MemoryService>();

        // 注册翻译服务
        services.AddSingleton<ITranslationService, TranslationService>();

        // 注册 Phase 2 服务
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ISearchService, SearchService>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IFilterService, FilterService>();
        
        // 注册图片缓存服务（使用 HttpClient）
        services.AddHttpClient<IImageCacheService, ImageCacheService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("NetNewsWire-Windows/1.0");
        });

        // 注册快捷键服务
        services.AddSingleton<IShortcutService, ShortcutService>();

        // 注册分享服务
        services.AddSingleton<IShareService, ShareService>();

        // 注册 Windows 平台特定的启动管理服务
        services.AddSingleton<WindowsStartupService>();

        return services;
    }

    /// <summary>
    /// 注册记忆系统服务
    /// 配置 MemSearch 云端客户端和本地记忆服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置对象</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddMemoryServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 获取 MemSearch API 配置
        var memSearchUrl = configuration["MemSearch:BaseUrl"] ?? "http://localhost:8000";
        var memSearchEnabled = configuration.GetValue<bool>("MemSearch:Enabled", false);

        if (memSearchEnabled)
        {
            // 注册 MemSearch 云端客户端
            services.AddHttpClient<IMemSearchClient, MemSearchClient>(client =>
            {
                client.BaseAddress = new Uri(memSearchUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("NetNewsWire-Windows/1.0");
            });
        }

        return services;
    }

    /// <summary>
    /// 注册数据访问层
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // 注册订阅源 Repository
        services.AddSingleton<IFeedRepository, FeedRepository>();

        // 注册文件夹 Repository
        services.AddSingleton<IFolderRepository, FolderRepository>();

        // 注册文章 Repository
        services.AddSingleton<IArticleRepository, ArticleRepository>();

        // 注册记忆 Repository（智能记忆系统）
        services.AddSingleton<IMemoryRepository, MemoryRepository>();

        return services;
    }

    /// <summary>
    /// 注册视图模型层
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合（支持链式调用）</returns>
    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        // 注册 AppShell（应用程序外壳）
        services.AddSingleton<AppShell>();

        // 注册主页面
        services.AddSingleton<MainPage>();

        // 注册添加订阅源 ViewModel
        services.AddTransient<AddFeedViewModel>();

        // 注册编辑订阅源 ViewModel
        services.AddTransient<EditFeedViewModel>();

        // 注册新建文件夹 ViewModel
        services.AddTransient<AddFolderViewModel>();

        // 注册欢迎向导 ViewModel
        services.AddTransient<WelcomeViewModel>();

        // 注册欢迎向导页面
        services.AddTransient<WelcomePage>();

        // 注册设置 ViewModel
        services.AddTransient<SettingsViewModel>();

        // 注册设置页面
        services.AddTransient<SettingsPage>();

        // 注册智能搜索 ViewModel（MemSearch 集成）
        services.AddTransient<SmartSearchViewModel>();

        // 注册智能搜索页面（MemSearch 集成）
        services.AddTransient<SmartSearchPage>();

        // 注册搜索页面（Phase 2）
        services.AddTransient<SearchViewModel>();
        services.AddTransient<SearchPage>();

        // TODO: 后续添加更多 ViewModel
        // services.AddTransient<MainViewModel>();
        // services.AddTransient<FeedListViewModel>();
        // services.AddTransient<ArticleListViewModel>();
        // services.AddTransient<ArticleDetailViewModel>();

        return services;
    }
}

/// <summary>
/// 数据库初始化服务
/// 在应用启动时确保数据库已创建
/// </summary>
public class DatabaseInitializationService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    public DatabaseInitializationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// 启动时执行
    /// 确保数据库已创建
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        // 确保数据库和表已创建
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }

    /// <summary>
    /// 停止时执行
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
