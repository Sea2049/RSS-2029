using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Repositories.Interfaces;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NetNewsWire.Windows.Repositories;

/// <summary>
/// 记忆仓储实现
/// 提供记忆数据的访问操作，支持全文搜索和智能去重
/// </summary>
public class MemoryRepository : IMemoryRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<MemoryRepository> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="logger">日志服务</param>
    public MemoryRepository(AppDbContext context, ILogger<MemoryRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有记忆
    /// </summary>
    /// <returns>记忆列表</returns>
    public async Task<List<Memory>> GetAllAsync()
    {
        return await _context.Memories
            .Include(m => m.Article)
            .Include(m => m.Feed)
            .OrderByDescending(m => m.UpdatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 根据类型获取记忆
    /// </summary>
    /// <param name="type">记忆类型</param>
    /// <param name="includeArchived">是否包含已归档的记忆</param>
    /// <returns>记忆列表</returns>
    public async Task<List<Memory>> GetByTypeAsync(MemoryType type, bool includeArchived = false)
    {
        var query = _context.Memories
            .Include(m => m.Article)
            .Include(m => m.Feed)
            .Where(m => m.Type == type);

        if (!includeArchived)
        {
            query = query.Where(m => !m.IsArchived);
        }

        return await query
            .OrderByDescending(m => m.ImportanceScore)
            .ThenByDescending(m => m.UpdatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 根据 ID 获取记忆
    /// </summary>
    /// <param name="id">记忆 ID</param>
    /// <returns>记忆实体或 null</returns>
    public async Task<Memory?> GetByIdAsync(Guid id)
    {
        return await _context.Memories
            .Include(m => m.Article)
            .Include(m => m.Feed)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    /// <summary>
    /// 添加记忆
    /// 自动计算内容哈希值
    /// </summary>
    /// <param name="memory">记忆实体</param>
    /// <returns>添加的记忆</returns>
    public async Task<Memory> AddAsync(Memory memory)
    {
        // 计算内容哈希值
        memory.ContentHash = ComputeContentHash(memory.Content);

        _context.Memories.Add(memory);
        await _context.SaveChangesAsync();

        _logger.LogInformation("添加记忆: {Title}, 类型: {Type}", memory.Title, memory.Type);
        return memory;
    }

    /// <summary>
    /// 更新记忆
    /// </summary>
    /// <param name="memory">记忆实体</param>
    /// <returns>更新的记忆</returns>
    public async Task<Memory> UpdateAsync(Memory memory)
    {
        // 重新计算内容哈希值
        memory.ContentHash = ComputeContentHash(memory.Content);

        _context.Memories.Update(memory);
        await _context.SaveChangesAsync();

        _logger.LogInformation("更新记忆: {Title}", memory.Title);
        return memory;
    }

    /// <summary>
    /// 删除记忆
    /// </summary>
    /// <param name="id">记忆 ID</param>
    /// <returns>是否删除成功</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var memory = await _context.Memories.FindAsync(id);
        if (memory == null)
        {
            return false;
        }

        _context.Memories.Remove(memory);
        await _context.SaveChangesAsync();

        _logger.LogInformation("删除记忆: {Title}", memory.Title);
        return true;
    }

    /// <summary>
    /// 全文搜索记忆
    /// 使用 SQLite LIKE 进行简单全文搜索（FTS5 需要额外配置）
    /// </summary>
    /// <param name="query">搜索关键词</param>
    /// <param name="limit">返回结果数量限制</param>
    /// <returns>匹配的记忆列表</returns>
    public async Task<List<Memory>> SearchAsync(string query, int limit = 10)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<Memory>();
        }

        // 使用 LIKE 进行简单全文搜索
        // 注意：生产环境应使用 FTS5 虚拟表
        var searchPattern = $"%{query}%";

        return await _context.Memories
            .Include(m => m.Article)
            .Include(m => m.Feed)
            .Where(m => !m.IsArchived)
            .Where(m => EF.Functions.Like(m.Title, searchPattern) ||
                        EF.Functions.Like(m.Content, searchPattern))
            .OrderByDescending(m => m.ImportanceScore)
            .ThenByDescending(m => m.AccessCount)
            .Take(limit)
            .ToListAsync();
    }

    /// <summary>
    /// 根据内容哈希查找记忆
    /// 用于去重检测
    /// </summary>
    /// <param name="contentHash">内容哈希值</param>
    /// <returns>记忆实体或 null</returns>
    public async Task<Memory?> GetByContentHashAsync(string contentHash)
    {
        return await _context.Memories
            .FirstOrDefaultAsync(m => m.ContentHash == contentHash);
    }

    /// <summary>
    /// 获取未同步的记忆
    /// </summary>
    /// <param name="limit">返回结果数量限制</param>
    /// <returns>未同步的记忆列表</returns>
    public async Task<List<Memory>> GetUnsyncedAsync(int limit = 100)
    {
        return await _context.Memories
            .Where(m => !m.IsSynced && !m.IsArchived)
            .OrderBy(m => m.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }

    /// <summary>
    /// 批量更新同步状态
    /// </summary>
    /// <param name="ids">记忆 ID 列表</param>
    /// <param name="isSynced">同步状态</param>
    /// <returns>更新的记录数</returns>
    public async Task<int> UpdateSyncStatusAsync(IEnumerable<Guid> ids, bool isSynced)
    {
        var idList = ids.ToList();
        var memories = await _context.Memories
            .Where(m => idList.Contains(m.Id))
            .ToListAsync();

        foreach (var memory in memories)
        {
            memory.IsSynced = isSynced;
        }

        await _context.SaveChangesAsync();
        return memories.Count;
    }

    /// <summary>
    /// 增加访问计数
    /// </summary>
    /// <param name="id">记忆 ID</param>
    /// <returns>是否更新成功</returns>
    public async Task<bool> IncrementAccessCountAsync(Guid id)
    {
        var memory = await _context.Memories.FindAsync(id);
        if (memory == null)
        {
            return false;
        }

        memory.AccessCount++;
        memory.LastAccessedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// 获取热门记忆
    /// 按访问次数和重要性排序
    /// </summary>
    /// <param name="limit">返回结果数量限制</param>
    /// <returns>热门记忆列表</returns>
    public async Task<List<Memory>> GetTopMemoriesAsync(int limit = 10)
    {
        return await _context.Memories
            .Where(m => !m.IsArchived)
            .OrderByDescending(m => m.ImportanceScore * 0.6 + (m.AccessCount / 100.0) * 0.4)
            .ThenByDescending(m => m.LastAccessedAt)
            .Take(limit)
            .ToListAsync();
    }

    /// <summary>
    /// 根据文章 ID 获取相关记忆
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <returns>相关记忆列表</returns>
    public async Task<List<Memory>> GetByArticleIdAsync(Guid articleId)
    {
        return await _context.Memories
            .Include(m => m.Article)
            .Where(m => m.ArticleId == articleId)
            .OrderByDescending(m => m.UpdatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 根据订阅源 ID 获取相关记忆
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <returns>相关记忆列表</returns>
    public async Task<List<Memory>> GetByFeedIdAsync(Guid feedId)
    {
        return await _context.Memories
            .Include(m => m.Feed)
            .Where(m => m.FeedId == feedId)
            .OrderByDescending(m => m.UpdatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 计算内容哈希值
    /// 使用 SHA-256 算法
    /// </summary>
    /// <param name="content">内容字符串</param>
    /// <returns>哈希值（十六进制字符串）</returns>
    private static string ComputeContentHash(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return string.Empty;
        }

        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
