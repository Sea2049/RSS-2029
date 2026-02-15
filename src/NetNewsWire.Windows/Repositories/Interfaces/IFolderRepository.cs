using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Repositories.Interfaces;

/// <summary>
/// 文件夹数据访问接口
/// 定义文件夹的 CRUD 操作和查询方法
/// </summary>
public interface IFolderRepository
{
    /// <summary>
    /// 添加新文件夹
    /// </summary>
    /// <param name="folder">文件夹实体</param>
    /// <returns>添加后的文件夹（包含生成的 ID）</returns>
    Task<Folder> AddAsync(Folder folder);

    /// <summary>
    /// 根据 ID 获取文件夹
    /// </summary>
    /// <param name="id">文件夹 ID</param>
    /// <returns>文件夹实体，不存在则返回 null</returns>
    Task<Folder?> GetByIdAsync(Guid id);

    /// <summary>
    /// 获取所有文件夹
    /// </summary>
    /// <returns>所有文件夹集合</returns>
    Task<IEnumerable<Folder>> GetAllAsync();

    /// <summary>
    /// 获取根级文件夹（无父文件夹）
    /// </summary>
    /// <returns>根级文件夹集合</returns>
    Task<IEnumerable<Folder>> GetRootFoldersAsync();

    /// <summary>
    /// 获取子文件夹
    /// </summary>
    /// <param name="parentId">父文件夹 ID</param>
    /// <returns>子文件夹集合</returns>
    Task<IEnumerable<Folder>> GetChildrenAsync(Guid parentId);

    /// <summary>
    /// 更新文件夹
    /// </summary>
    /// <param name="folder">要更新的文件夹</param>
    /// <returns>更新后的文件夹</returns>
    Task<Folder> UpdateAsync(Folder folder);

    /// <summary>
    /// 删除文件夹
    /// </summary>
    /// <param name="id">文件夹 ID</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// 检查文件夹名称是否已存在
    /// </summary>
    /// <param name="name">文件夹名称</param>
    /// <param name="parentId">父文件夹 ID（可选）</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    Task<bool> ExistsByNameAsync(string name, Guid? parentId = null);

    /// <summary>
    /// 获取文件夹及其所有子文件夹（递归）
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <returns>文件夹及其所有子文件夹</returns>
    Task<IEnumerable<Folder>> GetWithAllChildrenAsync(Guid folderId);
}
