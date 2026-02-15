using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Helpers;
using Serilog;

namespace NetNewsWire.Windows;

/// <summary>
/// MAUI 应用程序入口类
/// 配置依赖注入、日志和应用程序服务
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// 创建并配置 MAUI 应用程序
    /// </summary>
    /// <returns>配置完成的 MauiApp 实例</returns>
    public static MauiApp CreateMauiApp()
    {
        try
        {
            Debug.WriteLine("[MauiProgram] 开始创建 MauiApp");
            
            // 配置 Serilog 日志
            Debug.WriteLine("[MauiProgram] 配置 Serilog...");
            SerilogConfiguration.ConfigureSerilog();
            Log.Information("MauiProgram 启动");

            var builder = MauiApp.CreateBuilder();
            Debug.WriteLine("[MauiProgram] MauiApp.CreateBuilder() 成功");

        // 配置应用程序
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 配置 IConfiguration - 加载 appsettings.json
        var assembly = typeof(MauiProgram).Assembly;
        using var stream = assembly.GetManifestResourceStream("NetNewsWire.Windows.appsettings.json");
        
        if (stream != null)
        {
            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();
            builder.Configuration.AddConfiguration(config);
        }

        // 注册配置服务
        builder.Services.AddAppConfiguration(builder.Configuration);

        // 注册数据库上下文
        builder.Services.AddDatabase();

        // 注册 HTTP 客户端和 RSS 解析服务
        builder.Services.AddHttpServices();

        // 注册记忆系统服务（MemSearch 集成）
        builder.Services.AddMemoryServices(builder.Configuration);

        // 注册应用程序服务
        builder.Services.AddAppServices();

        // 注册数据访问层
        builder.Services.AddRepositories();

        // 注册视图模型
        builder.Services.AddViewModels();

        // 配置 Serilog 与 Microsoft.Extensions.Logging 集成
        builder.Logging.AddSerilog(Log.Logger, dispose: true);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // 配置全局异常处理
        ConfigureUnhandledExceptionHandling();

        Debug.WriteLine("[MauiProgram] 构建 MauiApp...");
        var app = builder.Build();
        Debug.WriteLine("[MauiProgram] MauiApp 构建成功");

        // 初始化数据库
        // 统一异常处理：数据库初始化失败会记录日志但允许应用继续运行
        // 边界情况：网络失败、权限问题、磁盘空间不足
        Debug.WriteLine("[MauiProgram] 初始化数据库...");
        try
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.EnsureCreated();
            Debug.WriteLine("[MauiProgram] 数据库初始化成功");
            Log.Information("数据库初始化成功");
        }
        catch (Exception dbEx)
        {
            // 统一异常处理模式：记录详细日志
            var errorMessage = $"[MauiProgram] 数据库初始化失败: {dbEx.Message}";
            Debug.WriteLine(errorMessage);
            Debug.WriteLine($"[MauiProgram] 堆栈: {dbEx.StackTrace}");
            Log.Error(dbEx, "数据库初始化失败");
            
            // 根据异常类型决定是否阻止应用启动
            // 安全风险：数据库不可用可能导致应用功能异常
            if (dbEx is Microsoft.Data.Sqlite.SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 14)
            {
                // 错误码 14: 无法打开数据库文件，可能是权限问题
                Log.Fatal("数据库文件无法访问，应用可能无法正常工作");
            }
        }

        // 设置 App 的服务提供者
        Debug.WriteLine("[MauiProgram] 设置服务提供者...");
        var appInstance = app.Services.GetRequiredService<IApplication>() as App;
        appInstance?.SetServiceProvider(app.Services);
        Debug.WriteLine("[MauiProgram] 服务提供者设置完成");

        Log.Information("MauiProgram 创建完成");
        return app;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MauiProgram] 异常: {ex.GetType().FullName}");
            Debug.WriteLine($"[MauiProgram] 消息: {ex.Message}");
            Debug.WriteLine($"[MauiProgram] 堆栈: {ex.StackTrace}");
            
            // 写入崩溃日志文件
            try
            {
                var crashLogPath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "NetNewsWire.Crash.log");
                System.IO.File.WriteAllText(crashLogPath, 
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] MauiProgram 异常\n" +
                    $"  类型: {ex.GetType().FullName}\n" +
                    $"  消息: {ex.Message}\n" +
                    $"  堆栈: {ex.StackTrace}\n");
            }
            catch { }
            
            throw;
        }
    }

    /// <summary>
    /// 配置全局未处理异常处理
    /// 捕获应用程序中未处理的异常并记录日志
    /// </summary>
    private static void ConfigureUnhandledExceptionHandling()
    {
        // 处理 UI 线程未处理异常
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                Log.Error(ex, "UI 线程未处理异常: {Message}", ex.Message);
            }
        };

        // 处理 Task 未观察到的异常
        TaskScheduler.UnobservedTaskException += (sender, e) =>
        {
            Log.Error(e.Exception, "Task 未观察到异常: {Message}", e.Exception.Message);
            e.SetObserved(); // 标记为已观察，防止应用程序崩溃
        };
    }
}
