using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 文件夹业务服务接口
/// 提供文件夹管理的业务逻辑操作
/// </summary>
public interface IFolderService
{
    /// <summary>
    /// 创建新文件夹
    /// </summary>
    /// <param name="name">文件夹名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建结果</returns>
    Task<Result<Folder>> CreateFolderAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// 重命名文件夹
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="newName">新名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>重命名结果</returns>
    Task<Result<Folder>> RenameFolderAsync(Guid folderId, string newName, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除文件夹
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="moveFeedsToRoot">是否将订阅源移动到根目录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    Task<Result<bool>> DeleteFolderAsync(Guid folderId, bool moveFeedsToRoot = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有文件夹
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件夹列表</returns>
    Task<Result<IEnumerable<Folder>>> GetAllFoldersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据 ID 获取文件夹
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件夹</returns>
    Task<Result<Folder?>> GetFolderByIdAsync(Guid folderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取文件夹内的订阅源数量
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源数量</returns>
    Task<int> GetFeedCountAsync(Guid folderId, CancellationToken cancellationToken = default);
}
