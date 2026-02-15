using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 首次启动检测服务实现
/// 判断应用是否首次启动
/// </summary>
public class FirstLaunchService : IFirstLaunchService
{
    private readonly IFeedRepository _feedRepository;
    private readonly ILogger<FirstLaunchService> _logger;
    private DateTime? _firstLaunchTime;
    private bool? _isFirstLaunch;

    /// <summary>
    /// 首次启动标记文件名
    /// </summary>
    private const string FirstLaunchFileName = "first_launch.txt";

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="feedRepository">订阅源数据访问</param>
    /// <param name="logger">日志记录器</param>
    public FirstLaunchService(
        IFeedRepository feedRepository,
        ILogger<FirstLaunchService> logger)
    {
        _feedRepository = feedRepository;
        _logger = logger;
    }

    /// <summary>
    /// 检查是否首次启动
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否首次启动</returns>
    public async Task<bool> IsFirstLaunchAsync(CancellationToken cancellationToken = default)
    {
        // 使用缓存结果
        if (_isFirstLaunch.HasValue)
        {
            return _isFirstLaunch.Value;
        }

        try
        {
            // 检查首次启动标记文件
            var firstLaunchFilePath = GetFirstLaunchFilePath();
            if (File.Exists(firstLaunchFilePath))
            {
                var content = await File.ReadAllTextAsync(firstLaunchFilePath, cancellationToken);
                if (DateTime.TryParse(content, out var launchTime))
                {
                    _firstLaunchTime = launchTime;
                    _isFirstLaunch = false;
                    return false;
                }
            }

            // 检查数据库中是否有订阅源
            var feeds = await _feedRepository.GetAllAsync();
            if (feeds.Any())
            {
                // 有订阅源，不是首次启动
                await MarkFirstLaunchCompleteAsync(cancellationToken);
                _isFirstLaunch = false;
                return false;
            }

            _isFirstLaunch = true;
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查首次启动失败");
            return false;
        }
    }

    /// <summary>
    /// 标记已完成首次启动
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task MarkFirstLaunchCompleteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var firstLaunchFilePath = GetFirstLaunchFilePath();
            var directory = Path.GetDirectoryName(firstLaunchFilePath);
            
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var now = DateTime.UtcNow;
            await File.WriteAllTextAsync(firstLaunchFilePath, now.ToString("O"), cancellationToken);
            
            _firstLaunchTime = now;
            _isFirstLaunch = false;

            _logger.LogInformation("标记首次启动完成: {Time}", now);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记首次启动完成失败");
        }
    }

    /// <summary>
    /// 获取首次启动时间
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>首次启动时间，null 表示尚未启动过</returns>
    public async Task<DateTime?> GetFirstLaunchTimeAsync(CancellationToken cancellationToken = default)
    {
        if (_firstLaunchTime.HasValue)
        {
            return _firstLaunchTime;
        }

        try
        {
            var firstLaunchFilePath = GetFirstLaunchFilePath();
            if (File.Exists(firstLaunchFilePath))
            {
                var content = await File.ReadAllTextAsync(firstLaunchFilePath, cancellationToken);
                if (DateTime.TryParse(content, out var launchTime))
                {
                    _firstLaunchTime = launchTime;
                    return launchTime;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取首次启动时间失败");
            return null;
        }
    }

    /// <summary>
    /// 获取首次启动标记文件路径
    /// </summary>
    /// <returns>文件路径</returns>
    private static string GetFirstLaunchFilePath()
    {
        var appDataPath = FileSystem.AppDataDirectory;
        return Path.Combine(appDataPath, FirstLaunchFileName);
    }
}
