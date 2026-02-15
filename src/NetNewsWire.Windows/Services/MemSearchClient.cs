using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// MemSearch 云端客户端实现
/// 提供与 MemSearch API 服务的通信功能
/// 支持语义搜索和向量嵌入
/// </summary>
public class MemSearchClient : IMemSearchClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MemSearchClient> _logger;
    private readonly string _baseUrl;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="httpClient">HTTP 客户端</param>
    /// <param name="logger">日志服务</param>
    /// <param name="baseUrl">API 基础 URL</param>
    public MemSearchClient(
        HttpClient httpClient,
        ILogger<MemSearchClient> logger,
        string baseUrl = "http://localhost:8000")
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    /// <summary>
    /// 搜索记忆
    /// 使用语义搜索在云端查找相关记忆
    /// </summary>
    /// <param name="query">搜索查询</param>
    /// <param name="topK">返回结果数量</param>
    /// <returns>搜索结果列表</returns>
    public async Task<List<MemorySearchResult>> SearchAsync(string query, int topK = 5)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/search",
                new { query, top_k = topK });

            response.EnsureSuccessStatusCode();

            var results = await response.Content.ReadFromJsonAsync<List<MemSearchResponse>>();
            if (results == null || !results.Any())
            {
                return new List<MemorySearchResult>();
            }

            return results.Select(r => new MemorySearchResult
            {
                Memory = new Memory
                {
                    Id = Guid.TryParse(r.Id, out var id) ? id : Guid.NewGuid(),
                    Title = r.Title ?? "无标题",
                    Content = r.Content ?? "",
                    Type = MemoryType.SystemMemory,
                    Source = r.Source ?? "云端",
                    ImportanceScore = r.Score,
                    ContentHash = r.ContentHash ?? ""
                },
                Score = r.Score,
                Source = "cloud",
                HighlightedSnippet = r.Content?.Length > 200
                    ? r.Content.Substring(0, 200) + "..."
                    : r.Content
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "云端搜索失败: {Query}", query);
            throw;
        }
    }

    /// <summary>
    /// 索引记忆
    /// 将记忆上传到云端进行向量化索引
    /// </summary>
    /// <param name="memory">记忆实体</param>
    /// <returns>是否索引成功</returns>
    public async Task<bool> IndexMemoryAsync(Memory memory)
    {
        try
        {
            var request = new MemIndexRequest
            {
                Id = memory.Id.ToString(),
                Title = memory.Title,
                Content = memory.Content,
                Type = memory.Type.ToString(),
                Source = memory.Source,
                Tags = memory.TagsJson != null
                    ? JsonSerializer.Deserialize<List<string>>(memory.TagsJson)
                    : new List<string>(),
                ContentHash = memory.ContentHash
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/index",
                request);

            response.EnsureSuccessStatusCode();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "索引记忆失败: {Title}", memory.Title);
            return false;
        }
    }

    /// <summary>
    /// 批量索引记忆
    /// </summary>
    /// <param name="memories">记忆列表</param>
    /// <returns>成功索引的数量</returns>
    public async Task<int> IndexMemoriesAsync(IEnumerable<Memory> memories)
    {
        int successCount = 0;
        foreach (var memory in memories)
        {
            if (await IndexMemoryAsync(memory))
            {
                successCount++;
            }
        }
        return successCount;
    }

    /// <summary>
    /// 删除记忆
    /// 从云端删除指定的记忆
    /// </summary>
    /// <param name="memoryId">记忆 ID</param>
    /// <returns>是否删除成功</returns>
    public async Task<bool> DeleteMemoryAsync(Guid memoryId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                $"{_baseUrl}/memory/{memoryId}");

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除记忆失败: {Id}", memoryId);
            return false;
        }
    }

    /// <summary>
    /// 检查服务健康状态
    /// </summary>
    /// <returns>服务是否可用</returns>
    public async Task<bool> CheckHealthAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "MemSearch 服务不可用");
            return false;
        }
    }

    /// <summary>
    /// 获取嵌入向量
    /// 为文本内容生成向量嵌入
    /// </summary>
    /// <param name="text">文本内容</param>
    /// <returns>向量嵌入（JSON 格式）</returns>
    public async Task<string?> GetEmbeddingAsync(string text)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/embed",
                new { text });

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<EmbedResponse>();
            return result?.EmbeddingJson;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取嵌入向量失败");
            return null;
        }
    }

    /// <summary>
    /// 批量获取嵌入向量
    /// </summary>
    /// <param name="texts">文本列表</param>
    /// <returns>向量嵌入列表</returns>
    public async Task<List<string>> GetEmbeddingsAsync(IEnumerable<string> texts)
    {
        var embeddings = new List<string>();
        foreach (var text in texts)
        {
            var embedding = await GetEmbeddingAsync(text);
            if (embedding != null)
            {
                embeddings.Add(embedding);
            }
        }
        return embeddings;
    }
}

#region API 响应模型

/// <summary>
/// MemSearch 搜索响应模型
/// </summary>
internal class MemSearchResponse
{
    /// <summary>
    /// 记忆 ID
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// 内容
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// 来源
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// 相关性分数
    /// </summary>
    public double Score { get; set; }

    /// <summary>
    /// 内容哈希
    /// </summary>
    public string? ContentHash { get; set; }
}

/// <summary>
/// MemSearch 索引请求模型
/// </summary>
internal class MemIndexRequest
{
    /// <summary>
    /// 记忆 ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 内容
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 来源
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// 标签列表
    /// </summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// 内容哈希
    /// </summary>
    public string? ContentHash { get; set; }
}

/// <summary>
/// 嵌入向量响应模型
/// </summary>
internal class EmbedResponse
{
    /// <summary>
    /// 向量嵌入（JSON 格式）
    /// </summary>
    public string? EmbeddingJson { get; set; }
}

#endregion
