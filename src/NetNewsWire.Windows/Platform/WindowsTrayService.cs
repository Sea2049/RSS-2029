using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Services.Interfaces;

// Windows Forms 命名空间用于系统托盘
using NotifyIcon = System.Windows.Forms.NotifyIcon;
using ContextMenuStrip = System.Windows.Forms.ContextMenuStrip;
using ToolStripMenuItem = System.Windows.Forms.ToolStripMenuItem;
using ToolStripSeparator = System.Windows.Forms.ToolStripSeparator;
using ToolTipIcon = System.Windows.Forms.ToolTipIcon;

namespace NetNewsWire.Windows.Platform;

/// <summary>
/// Windows 系统托盘服务实现
/// 使用 NotifyIcon 实现 Windows 系统托盘功能
/// </summary>
public class WindowsTrayService : ITrayService, IDisposable
{
    private readonly ILogger<WindowsTrayService> _logger;
    private readonly ISettingsService _settingsService;
    private readonly IServiceProvider _serviceProvider;
    
    private NotifyIcon? _notifyIcon;
    private Window? _mainWindow;
    private bool _disposed;
    private int _unreadCount;

    /// <summary>
    /// 托盘图标是否可见
    /// </summary>
    public bool IsIconVisible => _notifyIcon?.Visible ?? false;

    /// <summary>
    /// 托盘图标双击事件
    /// </summary>
    public event EventHandler? TrayIconDoubleClicked;

    /// <summary>
    /// 标记全部已读事件
    /// </summary>
    public event EventHandler? MarkAllReadRequested;

    /// <summary>
    /// 刷新订阅事件
    /// </summary>
    public event EventHandler? RefreshRequested;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="settingsService">设置服务</param>
    /// <param name="serviceProvider">服务提供者（用于延迟解析后台刷新服务，避免循环依赖）</param>
    /// <param name="logger">日志记录器</param>
    public WindowsTrayService(
        ISettingsService settingsService,
        IServiceProvider serviceProvider,
        ILogger<WindowsTrayService> logger)
    {
        _settingsService = settingsService;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// 初始化系统托盘
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("初始化 Windows 系统托盘");

            // 在 UI 线程上创建托盘图标
            if (Application.Current?.Dispatcher?.IsDispatchRequired ?? false)
            {
                Application.Current.Dispatcher.Dispatch(() => CreateNotifyIcon());
            }
            else
            {
                CreateNotifyIcon();
            }

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "初始化系统托盘失败");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 创建托盘图标
    /// </summary>
    private void CreateNotifyIcon()
    {
        try
        {
            _notifyIcon = new NotifyIcon
            {
                Text = "NetNewsWire",
                Visible = _settingsService.TrayIconEnabled,
                Icon = CreateIcon()
            };

            // 创建上下文菜单
            _notifyIcon.ContextMenuStrip = CreateContextMenu();

            // 双击事件 - 恢复窗口
            _notifyIcon.DoubleClick += (s, e) =>
            {
                RestoreFromTray();
                TrayIconDoubleClicked?.Invoke(this, EventArgs.Empty);
            };

            _logger.LogInformation("托盘图标创建成功");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建托盘图标失败");
        }
    }

    /// <summary>
    /// 创建托盘图标
    /// 修复资源泄露：正确使用 using 语句释放流资源
    /// </summary>
    /// <returns>图标对象</returns>
    private Icon CreateIcon()
    {
        // 创建一个简单的图标（使用默认应用程序图标或创建新图标）
        try
        {
            // 尝试加载嵌入资源中的图标
            // 安全风险：流资源未正确释放可能导致内存泄露
            var assembly = Assembly.GetExecutingAssembly();
            var iconStream = assembly.GetManifestResourceStream("NetNewsWire.Windows.Resources.appicon.ico");
            
            if (iconStream != null)
            {
                // 使用 using 确保流被正确释放
                using (iconStream)
                {
                    return new Icon(iconStream);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "加载嵌入图标失败，使用默认图标");
        }

        // 创建默认图标
        return SystemIcons.Application;
    }

    /// <summary>
    /// 创建上下文菜单
    /// </summary>
    /// <returns>上下文菜单</returns>
    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();

        // 显示主窗口
        var showItem = new ToolStripMenuItem("显示主窗口", null, (s, e) => RestoreFromTray());
        menu.Items.Add(showItem);

        menu.Items.Add(new ToolStripSeparator());

        // 刷新订阅
        var refreshItem = new ToolStripMenuItem("刷新所有订阅", null, async (s, e) =>
        {
            try
            {
                // 延迟解析后台刷新服务，避免循环依赖
                var backgroundRefreshService = _serviceProvider.GetService<IBackgroundRefreshService>();
                if (backgroundRefreshService != null)
                {
                    await backgroundRefreshService.RefreshNowAsync();
                }
                RefreshRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "托盘刷新订阅失败");
            }
        });
        menu.Items.Add(refreshItem);

        // 标记全部已读
        var markAllReadItem = new ToolStripMenuItem("标记全部已读", null, (s, e) =>
        {
            MarkAllReadRequested?.Invoke(this, EventArgs.Empty);
        });
        menu.Items.Add(markAllReadItem);

        menu.Items.Add(new ToolStripSeparator());

        // 退出
        var exitItem = new ToolStripMenuItem("退出", null, (s, e) =>
        {
            _settingsService.CloseButtonBehavior = CloseButtonBehavior.Exit;
            Application.Current?.Quit();
        });
        menu.Items.Add(exitItem);

        return menu;
    }

    /// <summary>
    /// 显示托盘图标
    /// </summary>
    public void ShowIcon()
    {
        try
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = true;
                _logger.LogInformation("显示托盘图标");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "显示托盘图标失败");
        }
    }

    /// <summary>
    /// 隐藏托盘图标
    /// </summary>
    public void HideIcon()
    {
        try
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _logger.LogInformation("隐藏托盘图标");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "隐藏托盘图标失败");
        }
    }

    /// <summary>
    /// 显示通知
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="message">消息</param>
    public void ShowNotification(string title, string message)
    {
        try
        {
            if (_notifyIcon != null && _settingsService.NewArticleNotificationEnabled)
            {
                _notifyIcon.ShowBalloonTip(3000, title, message, ToolTipIcon.Info);
                _logger.LogInformation("显示托盘通知: {Title}", title);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "显示托盘通知失败");
        }
    }

    /// <summary>
    /// 更新未读计数
    /// </summary>
    /// <param name="count">未读文章数量</param>
    public void UpdateUnreadCount(int count)
    {
        try
        {
            _unreadCount = count;
            
            if (_notifyIcon != null)
            {
                _notifyIcon.Text = count > 0 
                    ? $"NetNewsWire - {count} 篇未读" 
                    : "NetNewsWire";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新托盘未读计数失败");
        }
    }

    /// <summary>
    /// 最小化到托盘
    /// </summary>
    public void MinimizeToTray()
    {
        try
        {
            if (_mainWindow == null)
            {
                _mainWindow = Application.Current?.Windows.FirstOrDefault();
            }

            if (_mainWindow != null)
            {
                // 获取窗口句柄并隐藏窗口
                var windowHandle = GetWindowHandle(_mainWindow);
                if (windowHandle != IntPtr.Zero)
                {
                    ShowWindow(windowHandle, SW_HIDE);
                }
                
                ShowIcon();
                
                // 首次最小化时显示提示
                if (_settingsService.TrayIconEnabled)
                {
                    ShowNotification("NetNewsWire", "应用程序已最小化到系统托盘");
                }
                
                _logger.LogInformation("最小化到托盘");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "最小化到托盘失败");
        }
    }

    /// <summary>
    /// 从托盘恢复窗口
    /// </summary>
    public void RestoreFromTray()
    {
        try
        {
            if (_mainWindow == null)
            {
                _mainWindow = Application.Current?.Windows.FirstOrDefault();
            }

            if (_mainWindow != null)
            {
                // 获取窗口句柄并显示窗口
                var windowHandle = GetWindowHandle(_mainWindow);
                if (windowHandle != IntPtr.Zero)
                {
                    ShowWindow(windowHandle, SW_SHOW);
                    SetForegroundWindow(windowHandle);
                }
                
                _logger.LogInformation("从托盘恢复窗口");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "从托盘恢复窗口失败");
        }
    }

    /// <summary>
    /// 获取窗口句柄
    /// </summary>
    /// <param name="window">MAUI 窗口</param>
    /// <returns>窗口句柄</returns>
    private IntPtr GetWindowHandle(Window window)
    {
        try
        {
            // 获取 WinUI 3 窗口句柄
            var handler = window.Handler;
            if (handler?.PlatformView is Microsoft.UI.Xaml.Window winuiWindow)
            {
                var windowHandle = WinRT.Interop.WindowNative.GetWindowHandle(winuiWindow);
                return windowHandle;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "获取窗口句柄失败");
        }
        
        return IntPtr.Zero;
    }

    /// <summary>
    /// 设置主窗口引用
    /// </summary>
    /// <param name="window">主窗口</param>
    public void SetMainWindow(Window window)
    {
        _mainWindow = window;
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        _notifyIcon?.Dispose();
        _disposed = true;
    }

    #region Win32 API

    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    #endregion
}
