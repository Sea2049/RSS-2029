using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// MemSearch 云端客户端接口
/// 提供与 MemSearch API 服务的通信功能
/// </summary>
public interface IMemSearchClient
{
    /// <summary>
    /// 搜索记忆
    /// 使用语义搜索在云端查找相关记忆
    /// </summary>
    /// <param name="query">搜索查询</param>
    /// <param name="topK">返回结果数量</param>
    /// <returns>搜索结果列表</returns>
    Task<List<MemorySearchResult>> SearchAsync(string query, int topK = 5);

    /// <summary>
    /// 索引记忆
    /// 将记忆上传到云端进行向量化索引
    /// </summary>
    /// <param name="memory">记忆实体</param>
    /// <returns>是否索引成功</returns>
    Task<bool> IndexMemoryAsync(Memory memory);

    /// <summary>
    /// 批量索引记忆
    /// </summary>
    /// <param name="memories">记忆列表</param>
    /// <returns>成功索引的数量</returns>
    Task<int> IndexMemoriesAsync(IEnumerable<Memory> memories);

    /// <summary>
    /// 删除记忆
    /// 从云端删除指定的记忆
    /// </summary>
    /// <param name="memoryId">记忆 ID</param>
    /// <returns>是否删除成功</returns>
    Task<bool> DeleteMemoryAsync(Guid memoryId);

    /// <summary>
    /// 检查服务健康状态
    /// </summary>
    /// <returns>服务是否可用</returns>
    Task<bool> CheckHealthAsync();

    /// <summary>
    /// 获取嵌入向量
    /// 为文本内容生成向量嵌入
    /// </summary>
    /// <param name="text">文本内容</param>
    /// <returns>向量嵌入（JSON 格式）</returns>
    Task<string?> GetEmbeddingAsync(string text);

    /// <summary>
    /// 批量获取嵌入向量
    /// </summary>
    /// <param name="texts">文本列表</param>
    /// <returns>向量嵌入列表</returns>
    Task<List<string>> GetEmbeddingsAsync(IEnumerable<string> texts);
}
