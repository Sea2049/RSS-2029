using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 数据管理服务实现
/// 提供数据备份、恢复和清理功能
/// </summary>
public class DataManagementService : IDataManagementService
{
    private readonly ILogger<DataManagementService> _logger;
    private readonly string _databasePath;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="logger">日志记录器</param>
    public DataManagementService(ILogger<DataManagementService> logger)
    {
        _logger = logger;
        _databasePath = Path.Combine(FileSystem.AppDataDirectory, "netnewswire.db");
    }

    /// <summary>
    /// 备份数据库
    /// </summary>
    /// <param name="backupPath">备份路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>备份结果</returns>
    public async Task<Result<string>> BackupDatabaseAsync(string? backupPath = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始备份数据库");

            if (!File.Exists(_databasePath))
            {
                return Result<string>.Failure("数据库文件不存在");
            }

            backupPath ??= Path.Combine(
                FileSystem.CacheDirectory,
                $"netnewswire-backup-{DateTime.Now:yyyyMMdd-HHmmss}.db");

            // 确保目录存在
            var directory = Path.GetDirectoryName(backupPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 复制数据库文件
            await Task.Run(() => File.Copy(_databasePath, backupPath, overwrite: true), cancellationToken);

            _logger.LogInformation("数据库备份成功: {Path}", backupPath);
            return Result<string>.Success(backupPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "备份数据库失败");
            return Result<string>.Failure($"备份失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 恢复数据库
    /// </summary>
    /// <param name="backupFilePath">备份文件路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>恢复结果</returns>
    public async Task<Result<bool>> RestoreDatabaseAsync(string backupFilePath, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始恢复数据库: {Path}", backupFilePath);

            if (!File.Exists(backupFilePath))
            {
                return Result<bool>.Failure("备份文件不存在");
            }

            // 备份当前数据库
            if (File.Exists(_databasePath))
            {
                var tempBackup = _databasePath + ".temp";
                File.Copy(_databasePath, tempBackup, overwrite: true);
            }

            // 复制备份文件
            await Task.Run(() => File.Copy(backupFilePath, _databasePath, overwrite: true), cancellationToken);

            _logger.LogInformation("数据库恢复成功");
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "恢复数据库失败");
            return Result<bool>.Failure($"恢复失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 清理缓存数据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理结果</returns>
    public async Task<Result<long>> ClearCacheAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始清理缓存");

            var cacheDirectory = FileSystem.CacheDirectory;
            if (!Directory.Exists(cacheDirectory))
            {
                return Result<long>.Success(0);
            }

            long clearedBytes = 0;
            var files = Directory.GetFiles(cacheDirectory, "*", SearchOption.AllDirectories);

            await Task.Run(() =>
            {
                foreach (var file in files)
                {
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        clearedBytes += fileInfo.Length;
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "删除缓存文件失败: {File}", file);
                    }
                }
            }, cancellationToken);

            _logger.LogInformation("缓存清理完成，释放 {Bytes} 字节", clearedBytes);
            return Result<long>.Success(clearedBytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理缓存失败");
            return Result<long>.Failure($"清理缓存失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取数据存储位置
    /// </summary>
    /// <returns>数据存储路径</returns>
    public string GetDataStorageLocation()
    {
        return FileSystem.AppDataDirectory;
    }

    /// <summary>
    /// 获取数据库大小
    /// </summary>
    /// <returns>数据库大小（字节）</returns>
    public Task<long> GetDatabaseSizeAsync()
    {
        try
        {
            if (File.Exists(_databasePath))
            {
                var fileInfo = new FileInfo(_databasePath);
                return Task.FromResult(fileInfo.Length);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取数据库大小失败");
        }

        return Task.FromResult(0L);
    }

    /// <summary>
    /// 获取缓存大小
    /// </summary>
    /// <returns>缓存大小（字节）</returns>
    public Task<long> GetCacheSizeAsync()
    {
        try
        {
            var cacheDirectory = FileSystem.CacheDirectory;
            if (!Directory.Exists(cacheDirectory))
            {
                return Task.FromResult(0L);
            }

            var files = Directory.GetFiles(cacheDirectory, "*", SearchOption.AllDirectories);
            long totalSize = files.Sum(f => new FileInfo(f).Length);
            return Task.FromResult(totalSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取缓存大小失败");
            return Task.FromResult(0L);
        }
    }
}
