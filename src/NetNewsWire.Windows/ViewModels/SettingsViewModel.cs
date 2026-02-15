using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Platform;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 设置页面 ViewModel
/// 处理应用程序设置的用户交互
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IDataManagementService _dataManagementService;
    private readonly IUpdateService _updateService;
    private readonly IBackgroundRefreshService _backgroundRefreshService;
    private readonly WindowsStartupService _startupService;
    private readonly IThemeService _themeService;
    private readonly ILogger<SettingsViewModel> _logger;

    /// <summary>
    /// 刷新间隔选项
    /// </summary>
    public ObservableCollection<int> RefreshIntervalOptions { get; } = new() { 5, 10, 15, 30, 60, 120 };

    /// <summary>
    /// 选择的刷新间隔
    /// </summary>
    [ObservableProperty]
    private int _selectedRefreshInterval;

    /// <summary>
    /// 是否启用后台刷新
    /// </summary>
    [ObservableProperty]
    private bool _backgroundRefreshEnabled;

    /// <summary>
    /// 是否启用新文章通知
    /// </summary>
    [ObservableProperty]
    private bool _newArticleNotificationEnabled;

    /// <summary>
    /// 是否启用托盘图标
    /// </summary>
    [ObservableProperty]
    private bool _trayIconEnabled;

    /// <summary>
    /// 是否开机自启动
    /// </summary>
    [ObservableProperty]
    private bool _autoStartOnBoot;

    /// <summary>
    /// 关闭按钮行为选项
    /// </summary>
    public ObservableCollection<string> CloseBehaviorOptions { get; } = new() { "最小化到托盘", "直接退出" };

    /// <summary>
    /// 选择的关闭按钮行为
    /// </summary>
    [ObservableProperty]
    private string _selectedCloseBehavior = "最小化到托盘";

    /// <summary>
    /// 主题模式选项
    /// </summary>
    public ObservableCollection<string> ThemeModeOptions { get; } = new() { "跟随系统", "浅色", "深色" };

    /// <summary>
    /// 选择的主题模式
    /// </summary>
    [ObservableProperty]
    private string _selectedThemeMode = "跟随系统";

    /// <summary>
    /// 排序选项
    /// </summary>
    public ObservableCollection<string> SortOptions { get; } = new() { "发布时间", "标题", "作者" };

    /// <summary>
    /// 选择的排序方式
    /// </summary>
    [ObservableProperty]
    private string _selectedSort = "发布时间";

    /// <summary>
    /// 数据存储位置
    /// </summary>
    [ObservableProperty]
    private string _dataStorageLocation = string.Empty;

    /// <summary>
    /// 数据库大小
    /// </summary>
    [ObservableProperty]
    private string _databaseSize = "计算中...";

    /// <summary>
    /// 缓存大小
    /// </summary>
    [ObservableProperty]
    private string _cacheSize = "计算中...";

    /// <summary>
    /// 应用版本
    /// </summary>
    [ObservableProperty]
    private string _appVersion = string.Empty;

    /// <summary>
    /// 是否正在下载更新
    /// </summary>
    [ObservableProperty]
    private bool _isDownloadingUpdate;

    /// <summary>
    /// 下载进度
    /// </summary>
    [ObservableProperty]
    private int _downloadProgress;

    /// <summary>
    /// 阅读字体大小
    /// </summary>
    [ObservableProperty]
    private int _readingFontSize;

    /// <summary>
    /// 阅读行间距
    /// </summary>
    [ObservableProperty]
    private double _readingLineHeight;

    /// <summary>
    /// 内容宽度选项
    /// </summary>
    public ObservableCollection<string> ContentWidthOptions { get; } = new() { "窄 (600px)", "中 (800px)", "宽 (1000px)", "全宽" };

    /// <summary>
    /// 选择的内容宽度
    /// </summary>
    [ObservableProperty]
    private string _selectedContentWidth = "中 (800px)";

    /// <summary>
    /// 字体选项
    /// </summary>
    public ObservableCollection<string> FontFamilyOptions { get; } = new() { "Segoe UI", "微软雅黑", "宋体", "楷体", "Arial", "Georgia", "Times New Roman" };

    /// <summary>
    /// 选择的字体
    /// </summary>
    [ObservableProperty]
    private string _selectedFontFamily = "Segoe UI";

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="settingsService">设置服务</param>
    /// <param name="dataManagementService">数据管理服务</param>
    /// <param name="updateService">更新服务</param>
    /// <param name="backgroundRefreshService">后台刷新服务</param>
    /// <param name="startupService">启动管理服务</param>
    /// <param name="themeService">主题服务</param>
    /// <param name="logger">日志记录器</param>
    public SettingsViewModel(
        ISettingsService settingsService,
        IDataManagementService dataManagementService,
        IUpdateService updateService,
        IBackgroundRefreshService backgroundRefreshService,
        WindowsStartupService startupService,
        IThemeService themeService,
        ILogger<SettingsViewModel> logger)
    {
        _settingsService = settingsService;
        _dataManagementService = dataManagementService;
        _updateService = updateService;
        _backgroundRefreshService = backgroundRefreshService;
        _startupService = startupService;
        _themeService = themeService;
        _logger = logger;

        LoadSettings();
        _ = LoadDataInfoAsync();
    }

    /// <summary>
    /// 加载设置
    /// </summary>
    private void LoadSettings()
    {
        SelectedRefreshInterval = _settingsService.RefreshIntervalMinutes;
        BackgroundRefreshEnabled = _settingsService.BackgroundRefreshEnabled;
        NewArticleNotificationEnabled = _settingsService.NewArticleNotificationEnabled;
        TrayIconEnabled = _settingsService.TrayIconEnabled;
        AutoStartOnBoot = _settingsService.AutoStartOnBoot;
        SelectedCloseBehavior = _settingsService.CloseButtonBehavior == CloseButtonBehavior.MinimizeToTray
            ? "最小化到托盘"
            : "直接退出";
        SelectedThemeMode = _settingsService.ThemeMode switch
        {
            AppThemeMode.Light => "浅色",
            AppThemeMode.Dark => "深色",
            _ => "跟随系统"
        };
        SelectedSort = _settingsService.DefaultArticleSort switch
        {
            "Title" => "标题",
            "Author" => "作者",
            _ => "发布时间"
        };
        
        // 加载阅读设置
        ReadingFontSize = _settingsService.ReadingFontSize;
        ReadingLineHeight = _settingsService.ReadingLineHeight;
        SelectedFontFamily = _settingsService.ReadingFontFamily;
        SelectedContentWidth = _settingsService.ReadingMaxWidth switch
        {
            600 => "窄 (600px)",
            1000 => "宽 (1000px)",
            int.MaxValue => "全宽",
            _ => "中 (800px)"
        };
        
        AppVersion = _updateService.GetCurrentVersion().ToString();
        DataStorageLocation = _dataManagementService.GetDataStorageLocation();
    }

    /// <summary>
    /// 加载数据信息
    /// </summary>
    private async Task LoadDataInfoAsync()
    {
        try
        {
            var dbSize = await _dataManagementService.GetDatabaseSizeAsync();
            var cacheSize = await _dataManagementService.GetCacheSizeAsync();

            DatabaseSize = FormatFileSize(dbSize);
            CacheSize = FormatFileSize(cacheSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载数据信息失败");
        }
    }

    /// <summary>
    /// 格式化文件大小
    /// </summary>
    /// <param name="bytes">字节数</param>
    /// <returns>格式化后的字符串</returns>
    private static string FormatFileSize(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB" };
        int i = 0;
        double size = bytes;

        while (size >= 1024 && i < suffixes.Length - 1)
        {
            size /= 1024;
            i++;
        }

        return $"{size:F2} {suffixes[i]}";
    }

    /// <summary>
    /// 保存设置
    /// </summary>
    partial void OnSelectedRefreshIntervalChanged(int value)
    {
        _settingsService.RefreshIntervalMinutes = value;
        
        // 同步更新后台刷新服务的间隔
        _backgroundRefreshService.RefreshIntervalMinutes = value;
    }

    partial void OnBackgroundRefreshEnabledChanged(bool value)
    {
        _settingsService.BackgroundRefreshEnabled = value;
        
        // 同步启动/停止后台刷新服务
        if (value)
        {
            _backgroundRefreshService.RefreshIntervalMinutes = _settingsService.RefreshIntervalMinutes;
            _ = _backgroundRefreshService.StartAsync();
        }
        else
        {
            _ = _backgroundRefreshService.StopAsync();
        }
    }

    partial void OnNewArticleNotificationEnabledChanged(bool value)
    {
        _settingsService.NewArticleNotificationEnabled = value;
    }

    partial void OnTrayIconEnabledChanged(bool value)
    {
        _settingsService.TrayIconEnabled = value;
    }

    partial void OnAutoStartOnBootChanged(bool value)
    {
        _settingsService.AutoStartOnBoot = value;
        
        // 同步设置到 Windows 注册表
        _startupService.SetAutoStart(value);
    }

    partial void OnSelectedCloseBehaviorChanged(string value)
    {
        _settingsService.CloseButtonBehavior = value == "最小化到托盘"
            ? CloseButtonBehavior.MinimizeToTray
            : CloseButtonBehavior.Exit;
    }

    partial void OnSelectedThemeModeChanged(string value)
    {
        var themeMode = value switch
        {
            "浅色" => AppThemeMode.Light,
            "深色" => AppThemeMode.Dark,
            _ => AppThemeMode.System
        };
        
        _settingsService.ThemeMode = themeMode;
        _themeService.SetTheme(themeMode);
    }

    partial void OnSelectedSortChanged(string value)
    {
        _settingsService.DefaultArticleSort = value switch
        {
            "标题" => "Title",
            "作者" => "Author",
            _ => "PublishedAt"
        };
    }

    /// <summary>
    /// 备份命令
    /// </summary>
    [RelayCommand]
    private async Task BackupAsync()
    {
        try
        {
            var result = await _dataManagementService.BackupDatabaseAsync();

            if (result.IsSuccess)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "备份成功",
                    $"数据库已备份到:\n{result.Value}",
                    "确定");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert(
                    "备份失败",
                    result.Error ?? "备份失败",
                    "确定");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "备份失败");
        }
    }

    /// <summary>
    /// 恢复命令
    /// </summary>
    [RelayCommand]
    private async Task RestoreAsync()
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".db" } },
                    { DevicePlatform.macOS, new[] { "db" } }
                }),
                PickerTitle = "选择备份文件"
            });

            if (result == null)
                return;

            var confirm = await Application.Current.MainPage.DisplayAlert(
                "确认恢复",
                "恢复数据库将覆盖当前数据，是否继续？",
                "确定",
                "取消");

            if (!confirm)
                return;

            var restoreResult = await _dataManagementService.RestoreDatabaseAsync(result.FullPath);

            if (restoreResult.IsSuccess)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "恢复成功",
                    "数据库已恢复，请重启应用程序。",
                    "确定");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert(
                    "恢复失败",
                    restoreResult.Error ?? "恢复失败",
                    "确定");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "恢复失败");
        }
    }

    /// <summary>
    /// 清理缓存命令
    /// </summary>
    [RelayCommand]
    private async Task ClearCacheAsync()
    {
        try
        {
            var confirm = await Application.Current.MainPage.DisplayAlert(
                "确认清理",
                "确定要清理缓存吗？",
                "确定",
                "取消");

            if (!confirm)
                return;

            var result = await _dataManagementService.ClearCacheAsync();

            if (result.IsSuccess)
            {
                await LoadDataInfoAsync();
                await Application.Current.MainPage.DisplayAlert(
                    "清理完成",
                    $"已清理 {FormatFileSize(result.Value)} 缓存数据",
                    "确定");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert(
                    "清理失败",
                    result.Error ?? "清理失败",
                    "确定");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理缓存失败");
        }
    }

    /// <summary>
    /// 检查更新命令
    /// </summary>
    [RelayCommand]
    private async Task CheckUpdateAsync()
    {
        try
        {
            var result = await _updateService.CheckForUpdateAsync();

            if (result.IsSuccess && result.Value != null)
            {
                var update = result.Value;
                var confirm = await Application.Current.MainPage.DisplayAlert(
                    "发现新版本",
                    $"版本 {update.Version} 已发布\n\n{update.ReleaseNotes}",
                    "下载",
                    "取消");

                if (confirm)
                {
                    await DownloadAndInstallUpdateAsync(update);
                }
            }
            else if (result.IsSuccess)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "已是最新版本",
                    "您正在使用最新版本",
                    "确定");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert(
                    "检查失败",
                    result.Error ?? "检查更新失败",
                    "确定");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查更新失败");
        }
    }

    /// <summary>
    /// 下载并安装更新
    /// </summary>
    /// <param name="updateInfo">更新信息</param>
    private async Task DownloadAndInstallUpdateAsync(UpdateInfo updateInfo)
    {
        try
        {
            IsDownloadingUpdate = true;
            DownloadProgress = 0;

            var progress = new Progress<int>(p => DownloadProgress = p);
            var downloadResult = await _updateService.DownloadUpdateAsync(updateInfo, progress);

            if (!downloadResult.IsSuccess)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "下载失败",
                    downloadResult.Error ?? "下载更新失败",
                    "确定");
                return;
            }

            var confirm = await Application.Current.MainPage.DisplayAlert(
                "下载完成",
                "更新已下载完成，是否立即安装？\n应用程序将关闭并启动安装程序。",
                "安装",
                "稍后");

            if (confirm)
            {
                var installResult = await _updateService.InstallUpdateAsync(downloadResult.Value);
                
                if (installResult.IsSuccess)
                {
                    // 关闭应用程序
                    Application.Current?.Quit();
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "安装失败",
                        installResult.Error ?? "安装更新失败",
                        "确定");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "下载安装更新失败");
            await Application.Current.MainPage.DisplayAlert(
                "错误",
                $"下载安装更新失败: {ex.Message}",
                "确定");
        }
        finally
        {
            IsDownloadingUpdate = false;
            DownloadProgress = 0;
        }
    }

    /// <summary>
    /// 增加字体大小
    /// </summary>
    [RelayCommand]
    private void IncreaseFontSize()
    {
        if (ReadingFontSize < 32)
        {
            ReadingFontSize += 2;
            _settingsService.ReadingFontSize = ReadingFontSize;
        }
    }

    /// <summary>
    /// 减小字体大小
    /// </summary>
    [RelayCommand]
    private void DecreaseFontSize()
    {
        if (ReadingFontSize > 12)
        {
            ReadingFontSize -= 2;
            _settingsService.ReadingFontSize = ReadingFontSize;
        }
    }

    /// <summary>
    /// 增加行间距
    /// </summary>
    [RelayCommand]
    private void IncreaseLineHeight()
    {
        if (ReadingLineHeight < 3.0)
        {
            ReadingLineHeight += 0.2;
            _settingsService.ReadingLineHeight = ReadingLineHeight;
        }
    }

    /// <summary>
    /// 减小行间距
    /// </summary>
    [RelayCommand]
    private void DecreaseLineHeight()
    {
        if (ReadingLineHeight > 1.2)
        {
            ReadingLineHeight -= 0.2;
            _settingsService.ReadingLineHeight = ReadingLineHeight;
        }
    }

    /// <summary>
    /// 内容宽度变化处理
    /// </summary>
    partial void OnSelectedContentWidthChanged(string value)
    {
        _settingsService.ReadingMaxWidth = value switch
        {
            "窄 (600px)" => 600,
            "宽 (1000px)" => 1000,
            "全宽" => int.MaxValue,
            _ => 800
        };
    }

    /// <summary>
    /// 字体变化处理
    /// </summary>
    partial void OnSelectedFontFamilyChanged(string value)
    {
        _settingsService.ReadingFontFamily = value;
    }
}
