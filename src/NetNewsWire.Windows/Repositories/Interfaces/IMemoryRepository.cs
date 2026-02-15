using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Repositories.Interfaces;

/// <summary>
/// 记忆仓储接口
/// 定义记忆数据的访问操作
/// </summary>
public interface IMemoryRepository
{
    /// <summary>
    /// 获取所有记忆
    /// </summary>
    /// <returns>记忆列表</returns>
    Task<List<Memory>> GetAllAsync();

    /// <summary>
    /// 根据类型获取记忆
    /// </summary>
    /// <param name="type">记忆类型</param>
    /// <param="includeArchived">是否包含已归档的记忆</param>
    /// <returns>记忆列表</returns>
    Task<List<Memory>> GetByTypeAsync(MemoryType type, bool includeArchived = false);

    /// <summary>
    /// 根据 ID 获取记忆
    /// </summary>
    /// <param name="id">记忆 ID</param>
    /// <returns>记忆实体或 null</returns>
    Task<Memory?> GetByIdAsync(Guid id);

    /// <summary>
    /// 添加记忆
    /// </summary>
    /// <param name="memory">记忆实体</param>
    /// <returns>添加的记忆</returns>
    Task<Memory> AddAsync(Memory memory);

    /// <summary>
    /// 更新记忆
    /// </summary>
    /// <param name="memory">记忆实体</param>
    /// <returns>更新的记忆</returns>
    Task<Memory> UpdateAsync(Memory memory);

    /// <summary>
    /// 删除记忆
    /// </summary>
    /// <param name="id">记忆 ID</param>
    /// <returns>是否删除成功</returns>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// 全文搜索记忆
    /// 使用 SQLite FTS5 进行全文搜索
    /// </summary>
    /// <param name="query">搜索关键词</param>
    /// <param name="limit">返回结果数量限制</param>
    /// <returns>匹配的记忆列表</returns>
    Task<List<Memory>> SearchAsync(string query, int limit = 10);

    /// <summary>
    /// 根据内容哈希查找记忆
    /// 用于去重检测
    /// </summary>
    /// <param name="contentHash">内容哈希值</param>
    /// <returns>记忆实体或 null</returns>
    Task<Memory?> GetByContentHashAsync(string contentHash);

    /// <summary>
    /// 获取未同步的记忆
    /// </summary>
    /// <param name="limit">返回结果数量限制</param>
    /// <returns>未同步的记忆列表</returns>
    Task<List<Memory>> GetUnsyncedAsync(int limit = 100);

    /// <summary>
    /// 批量更新同步状态
    /// </summary>
    /// <param name="ids">记忆 ID 列表</param>
    /// <param name="isSynced">同步状态</param>
    /// <returns>更新的记录数</returns>
    Task<int> UpdateSyncStatusAsync(IEnumerable<Guid> ids, bool isSynced);

    /// <summary>
    /// 增加访问计数
    /// </summary>
    /// <param name="id">记忆 ID</param>
    /// <returns>是否更新成功</returns>
    Task<bool> IncrementAccessCountAsync(Guid id);

    /// <summary>
    /// 获取热门记忆
    /// 按访问次数和重要性排序
    /// </summary>
    /// <param name="limit">返回结果数量限制</param>
    /// <returns>热门记忆列表</returns>
    Task<List<Memory>> GetTopMemoriesAsync(int limit = 10);

    /// <summary>
    /// 根据文章 ID 获取相关记忆
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <returns>相关记忆列表</returns>
    Task<List<Memory>> GetByArticleIdAsync(Guid articleId);

    /// <summary>
    /// 根据订阅源 ID 获取相关记忆
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <returns>相关记忆列表</returns>
    Task<List<Memory>> GetByFeedIdAsync(Guid feedId);
}
