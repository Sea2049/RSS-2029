using System.Diagnostics;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace NetNewsWire.Windows.WinUI;

/// <summary>
/// Windows 平台应用程序入口点
/// 继承自 MauiWinUIApplication，提供 WinUI 特定的应用程序行为
/// </summary>
public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// 初始化单例应用程序对象
    /// 这是执行的第一行代码，相当于 main() 或 WinMain()
    /// </summary>
    public App()
    {
        // 捕获未处理的异常
        this.UnhandledException += OnUnhandledException;

        // 初始化组件
        this.InitializeComponent();
    }

    /// <summary>
    /// 创建 MAUI 应用程序
    /// </summary>
    /// <returns>配置完成的 MauiApp 实例</returns>
    protected override MauiApp CreateMauiApp()
    {
        try
        {
            return MauiProgram.CreateMauiApp();
        }
        catch (Exception ex)
        {
            // 记录异常到调试输出
            Debug.WriteLine($"[App.CreateMauiApp] 异常: {ex.GetType().FullName}");
            Debug.WriteLine($"[App.CreateMauiApp] 消息: {ex.Message}");
            Debug.WriteLine($"[App.CreateMauiApp] 堆栈: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                Debug.WriteLine($"[App.CreateMauiApp] 内部异常: {ex.InnerException.GetType().FullName}");
                Debug.WriteLine($"[App.CreateMauiApp] 内部异常消息: {ex.InnerException.Message}");
            }
            throw;
        }
    }

    /// <summary>
    /// 处理未处理的异常
    /// </summary>
    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        // 记录异常到调试输出
        Debug.WriteLine($"[App.UnhandledException] 异常: {e.Exception?.GetType().FullName}");
        Debug.WriteLine($"[App.UnhandledException] 消息: {e.Message}");
        Debug.WriteLine($"[App.UnhandledException] 堆栈: {e.Exception?.StackTrace}");

        // 尝试写入日志文件
        try
        {
            var logPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NetNewsWire.Debug",
                "crash.log");

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(logPath)!);

            System.IO.File.AppendAllText(logPath, 
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 未处理异常\n" +
                $"  类型: {e.Exception?.GetType().FullName}\n" +
                $"  消息: {e.Message}\n" +
                $"  堆栈: {e.Exception?.StackTrace}\n\n");
        }
        catch { }
    }
}

