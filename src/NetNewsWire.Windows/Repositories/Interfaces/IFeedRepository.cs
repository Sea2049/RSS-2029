using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Repositories.Interfaces;

/// <summary>
/// 订阅源数据访问接口
/// 定义订阅源的 CRUD 操作和查询方法
/// </summary>
public interface IFeedRepository
{
    /// <summary>
    /// 添加新订阅源
    /// </summary>
    /// <param name="feed">订阅源实体</param>
    /// <returns>添加后的订阅源（包含生成的 ID）</returns>
    Task<Feed> AddAsync(Feed feed);

    /// <summary>
    /// 根据 ID 获取订阅源
    /// </summary>
    /// <param name="id">订阅源 ID</param>
    /// <returns>订阅源实体，不存在则返回 null</returns>
    Task<Feed?> GetByIdAsync(Guid id);

    /// <summary>
    /// 根据 URL 获取订阅源
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <returns>订阅源实体，不存在则返回 null</returns>
    Task<Feed?> GetByUrlAsync(string feedUrl);

    /// <summary>
    /// 获取所有订阅源
    /// </summary>
    /// <returns>所有订阅源集合</returns>
    Task<IEnumerable<Feed>> GetAllAsync();

    /// <summary>
    /// 根据文件夹 ID 获取订阅源
    /// </summary>
    /// <param name="folderId">文件夹 ID，null 表示未分类</param>
    /// <returns>该文件夹下的订阅源集合</returns>
    Task<IEnumerable<Feed>> GetByFolderIdAsync(Guid? folderId);

    /// <summary>
    /// 更新订阅源
    /// </summary>
    /// <param name="feed">要更新的订阅源</param>
    /// <returns>更新后的订阅源</returns>
    Task<Feed> UpdateAsync(Feed feed);

    /// <summary>
    /// 删除订阅源
    /// </summary>
    /// <param name="id">订阅源 ID</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// 获取订阅源的未读文章数
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <returns>未读文章数量</returns>
    Task<int> GetUnreadCountAsync(Guid feedId);

    /// <summary>
    /// 更新订阅源的未读文章数
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="count">未读文章数</param>
    Task UpdateUnreadCountAsync(Guid feedId, int count);

    /// <summary>
    /// 获取所有启用的订阅源
    /// </summary>
    /// <returns>启用的订阅源集合</returns>
    Task<IEnumerable<Feed>> GetEnabledAsync();

    /// <summary>
    /// 检查订阅源 URL 是否已存在
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    Task<bool> ExistsByUrlAsync(string feedUrl);
}
