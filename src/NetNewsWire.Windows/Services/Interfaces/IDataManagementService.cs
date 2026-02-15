using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 数据管理服务接口
/// 提供数据备份、恢复和清理功能
/// </summary>
public interface IDataManagementService
{
    /// <summary>
    /// 备份数据库
    /// </summary>
    /// <param name="backupPath">备份路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>备份结果</returns>
    Task<Result<string>> BackupDatabaseAsync(string? backupPath = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 恢复数据库
    /// </summary>
    /// <param name="backupFilePath">备份文件路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>恢复结果</returns>
    Task<Result<bool>> RestoreDatabaseAsync(string backupFilePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// 清理缓存数据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理结果</returns>
    Task<Result<long>> ClearCacheAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取数据存储位置
    /// </summary>
    /// <returns>数据存储路径</returns>
    string GetDataStorageLocation();

    /// <summary>
    /// 获取数据库大小
    /// </summary>
    /// <returns>数据库大小（字节）</returns>
    Task<long> GetDatabaseSizeAsync();

    /// <summary>
    /// 获取缓存大小
    /// </summary>
    /// <returns>缓存大小（字节）</returns>
    Task<long> GetCacheSizeAsync();
}
