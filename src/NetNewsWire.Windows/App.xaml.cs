using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Platform;
using NetNewsWire.Windows.Services.Interfaces;
using NetNewsWire.Windows.Views;
using NetNewsWire.Windows.Views.Dialogs;

namespace NetNewsWire.Windows;

/// <summary>
/// 应用程序主类
/// 处理应用程序生命周期和文件关联
/// </summary>
public partial class App : Application
{
    private IServiceProvider? _serviceProvider;
    private ITrayService? _trayService;
    private IBackgroundRefreshService? _backgroundRefreshService;
    private ISettingsService? _settingsService;
    private WindowsStartupService? _startupService;
    private IThemeService? _themeService;
    private INotificationService? _notificationService;

    /// <summary>
    /// 构造函数
    /// 注意：不在此处设置 MainPage，等待服务提供者设置后再创建
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 设置服务提供者
    /// 在 MauiProgram 中调用
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    public void SetServiceProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        
        // 同步初始化数据库（确保数据库在UI显示前创建）
        InitializeDatabase();
        
        // 创建 AppShell（通过依赖注入）
        MainPage = _serviceProvider.GetRequiredService<AppShell>();
        
        // 初始化平台服务
        InitializePlatformServices();
    }
    
    /// <summary>
    /// 同步初始化数据库
    /// 必须在UI线程同步执行，确保数据库文件创建成功
    /// </summary>
    private void InitializeDatabase()
    {
        if (_serviceProvider == null) return;
        
        try
        {
            System.Diagnostics.Debug.WriteLine("[App] 初始化数据库...");
            
            // 获取数据库上下文并确保数据库已创建
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            // 同步等待数据库创建
            dbContext.Database.EnsureCreated();
            
            System.Diagnostics.Debug.WriteLine("[App] 数据库初始化完成");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[App] 数据库初始化失败: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"[App] 堆栈: {ex.StackTrace}");
            // 记录但不阻止应用程序启动
        }
    }

    /// <summary>
    /// 初始化平台服务
    /// </summary>
    private void InitializePlatformServices()
    {
        if (_serviceProvider == null) return;

        try
        {
            // 获取平台服务
            _trayService = _serviceProvider.GetService<ITrayService>();
            _backgroundRefreshService = _serviceProvider.GetService<IBackgroundRefreshService>();
            _settingsService = _serviceProvider.GetService<ISettingsService>();
            _startupService = _serviceProvider.GetService<WindowsStartupService>();
            _themeService = _serviceProvider.GetService<IThemeService>();
            _notificationService = _serviceProvider.GetService<INotificationService>();

            // 初始化主题服务
            if (_themeService != null)
            {
                // 主题服务在构造函数中已自动应用保存的主题
                System.Diagnostics.Debug.WriteLine("[App] 主题服务已初始化");
            }

            // 初始化托盘服务
            if (_trayService is WindowsTrayService windowsTrayService)
            {
                // 设置托盘事件处理
                windowsTrayService.MarkAllReadRequested += async (s, e) =>
                {
                    if (_serviceProvider != null)
                    {
                        var articleService = _serviceProvider.GetRequiredService<IArticleService>();
                        await articleService.MarkAllAsReadAsync();
                    }
                };

                // 初始化托盘图标
                _ = windowsTrayService.InitializeAsync();
            }

            // 初始化后台刷新服务
            if (_backgroundRefreshService != null && _settingsService != null)
            {
                if (_settingsService.BackgroundRefreshEnabled)
                {
                    _backgroundRefreshService.RefreshIntervalMinutes = _settingsService.RefreshIntervalMinutes;
                    _ = _backgroundRefreshService.StartAsync();
                }
            }

            // 同步开机自启动设置
            if (_startupService != null && _settingsService != null)
            {
                var currentAutoStart = _startupService.IsAutoStartEnabled();
                if (currentAutoStart != _settingsService.AutoStartOnBoot)
                {
                    _startupService.SetAutoStart(_settingsService.AutoStartOnBoot);
                }
            }

            System.Diagnostics.Debug.WriteLine("[App] 平台服务初始化完成");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[App] 平台服务初始化失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 应用启动时检查首次启动
    /// </summary>
    protected override async void OnStart()
    {
        base.OnStart();

        if (_serviceProvider == null)
            return;

        try
        {
            var firstLaunchService = _serviceProvider.GetRequiredService<IFirstLaunchService>();
            var isFirstLaunch = await firstLaunchService.IsFirstLaunchAsync();

            if (isFirstLaunch)
            {
                var logger = _serviceProvider.GetRequiredService<ILogger<App>>();
                logger.LogInformation("首次启动，显示欢迎向导");

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await ShowWelcomeWizardAsync();
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"检查首次启动失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 显示欢迎向导
    /// </summary>
    private async Task ShowWelcomeWizardAsync()
    {
        if (_serviceProvider == null)
            return;

        var welcomePage = _serviceProvider.GetRequiredService<WelcomePage>();
        var viewModel = _serviceProvider.GetRequiredService<ViewModels.WelcomeViewModel>();

        viewModel.WizardCompleted += async (s, e) =>
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                // 返回主页面（通过依赖注入创建）
                MainPage = _serviceProvider.GetRequiredService<AppShell>();
            });
        };

        MainPage = welcomePage;
    }

    /// <summary>
    /// 处理应用链接请求
    /// 用于处理文件关联激活
    /// </summary>
    /// <param name="uri">URI</param>
    protected override async void OnAppLinkRequestReceived(Uri uri)
    {
        base.OnAppLinkRequestReceived(uri);

        // 处理 OPML 文件
        if (uri.Scheme == "file" && uri.LocalPath.EndsWith(".opml", StringComparison.OrdinalIgnoreCase))
        {
            await ImportOpmlFileAsync(uri.LocalPath);
        }
    }

    /// <summary>
    /// 处理文件激活
    /// 当用户双击 OPML 文件时调用
    /// </summary>
    /// <param name="filePath">文件路径</param>
    private async Task ImportOpmlFileAsync(string filePath)
    {
        if (_serviceProvider == null)
            return;

        try
        {
            var logger = _serviceProvider.GetRequiredService<ILogger<App>>();
            var feedService = _serviceProvider.GetRequiredService<IFeedService>();

            logger.LogInformation("处理 OPML 文件激活: {FilePath}", filePath);

            // 读取文件内容
            var content = await File.ReadAllTextAsync(filePath);

            // 导入 OPML
            var result = await feedService.ImportOpmlAsync(content);

            if (result.IsSuccess)
            {
                logger.LogInformation("OPML 导入成功: {Count} 个订阅源", result.Value);
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "导入成功",
                        $"成功导入 {result.Value} 个订阅源",
                        "确定");
                });
            }
            else
            {
                logger.LogWarning("OPML 导入失败: {Error}", result.Error);
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "导入失败",
                        result.Error ?? "导入失败",
                        "确定");
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"导入 OPML 文件失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 应用进入后台时
    /// </summary>
    protected override void OnSleep()
    {
        base.OnSleep();
        
        // 如果设置为最小化到托盘，则隐藏窗口
        if (_settingsService?.CloseButtonBehavior == CloseButtonBehavior.MinimizeToTray && _trayService != null)
        {
            _trayService.MinimizeToTray();
        }
    }

    /// <summary>
    /// 应用恢复时
    /// </summary>
    protected override void OnResume()
    {
        base.OnResume();
        
        // 从托盘恢复窗口
        if (_trayService != null)
        {
            _trayService.RestoreFromTray();
        }
    }
}
