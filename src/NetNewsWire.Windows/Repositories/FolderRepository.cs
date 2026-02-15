using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Repositories.Interfaces;

namespace NetNewsWire.Windows.Repositories;

/// <summary>
/// 文件夹数据访问实现
/// 提供文件夹的 CRUD 操作和查询方法
/// </summary>
public class FolderRepository : IFolderRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<FolderRepository> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="logger">日志记录器</param>
    public FolderRepository(AppDbContext context, ILogger<FolderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 添加新文件夹
    /// </summary>
    /// <param name="folder">文件夹实体</param>
    /// <returns>添加后的文件夹（包含生成的 ID）</returns>
    public async Task<Folder> AddAsync(Folder folder)
    {
        try
        {
            await _context.Folders.AddAsync(folder);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("添加文件夹成功: {FolderId}, {FolderName}", folder.Id, folder.Name);
            return folder;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加文件夹失败: {FolderName}", folder.Name);
            throw;
        }
    }

    /// <summary>
    /// 根据 ID 获取文件夹
    /// </summary>
    /// <param name="id">文件夹 ID</param>
    /// <returns>文件夹实体，不存在则返回 null</returns>
    public async Task<Folder?> GetByIdAsync(Guid id)
    {
        return await _context.Folders
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    /// <summary>
    /// 获取所有文件夹
    /// </summary>
    /// <returns>所有文件夹集合</returns>
    public async Task<IEnumerable<Folder>> GetAllAsync()
    {
        return await _context.Folders
            .AsNoTracking()
            .OrderBy(f => f.SortOrder)
            .ThenBy(f => f.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取根级文件夹（无父文件夹）
    /// </summary>
    /// <returns>根级文件夹集合</returns>
    public async Task<IEnumerable<Folder>> GetRootFoldersAsync()
    {
        return await _context.Folders
            .AsNoTracking()
            .Where(f => f.ParentId == null)
            .OrderBy(f => f.SortOrder)
            .ThenBy(f => f.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取子文件夹
    /// </summary>
    /// <param name="parentId">父文件夹 ID</param>
    /// <returns>子文件夹集合</returns>
    public async Task<IEnumerable<Folder>> GetChildrenAsync(Guid parentId)
    {
        return await _context.Folders
            .AsNoTracking()
            .Where(f => f.ParentId == parentId)
            .OrderBy(f => f.SortOrder)
            .ThenBy(f => f.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 更新文件夹
    /// </summary>
    /// <param name="folder">要更新的文件夹</param>
    /// <returns>更新后的文件夹</returns>
    public async Task<Folder> UpdateAsync(Folder folder)
    {
        try
        {
            // 由于 GetByIdAsync 使用 AsNoTracking，需要先分离再附加
            var existingEntry = _context.ChangeTracker.Entries<Folder>()
                .FirstOrDefault(e => e.Entity.Id == folder.Id);
            
            if (existingEntry != null)
            {
                // 如果实体已被跟踪，更新其值
                existingEntry.CurrentValues.SetValues(folder);
            }
            else
            {
                // 如果实体未被跟踪，附加并标记为修改
                _context.Folders.Attach(folder);
                _context.Entry(folder).State = EntityState.Modified;
            }
            
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("更新文件夹成功: {FolderId}, {FolderName}", folder.Id, folder.Name);
            return folder;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新文件夹失败: {FolderId}", folder.Id);
            throw;
        }
    }

    /// <summary>
    /// 删除文件夹
    /// </summary>
    /// <param name="id">文件夹 ID</param>
    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var folder = await _context.Folders.FindAsync(id);
            if (folder != null)
            {
                _context.Folders.Remove(folder);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("删除文件夹成功: {FolderId}, {FolderName}", folder.Id, folder.Name);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除文件夹失败: {FolderId}", id);
            throw;
        }
    }

    /// <summary>
    /// 检查文件夹名称是否已存在
    /// </summary>
    /// <param name="name">文件夹名称</param>
    /// <param name="parentId">父文件夹 ID（可选）</param>
    /// <returns>存在返回 true，否则返回 false</returns>
    public async Task<bool> ExistsByNameAsync(string name, Guid? parentId = null)
    {
        return await _context.Folders
            .AsNoTracking()
            .AnyAsync(f => f.Name == name && f.ParentId == parentId);
    }

    /// <summary>
    /// 获取文件夹及其所有子文件夹（使用迭代避免栈溢出）
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <returns>文件夹及其所有子文件夹</returns>
    public async Task<IEnumerable<Folder>> GetWithAllChildrenAsync(Guid folderId)
    {
        var result = new List<Folder>();
        
        // 获取当前文件夹
        var folder = await GetByIdAsync(folderId);
        if (folder == null)
        {
            return result;
        }
        
        result.Add(folder);
        
        // 使用栈进行迭代遍历，避免递归导致的栈溢出
        // 安全风险：递归深度过大可能导致栈溢出
        var stack = new Stack<Guid>();
        stack.Push(folderId);
        
        while (stack.Count > 0)
        {
            var currentParentId = stack.Pop();
            var children = await GetChildrenAsync(currentParentId);
            
            foreach (var child in children)
            {
                result.Add(child);
                stack.Push(child.Id);
            }
        }
        
        return result;
    }
}
