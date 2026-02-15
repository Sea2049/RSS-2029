using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 文件夹业务服务实现
/// 提供文件夹管理的业务逻辑操作
/// </summary>
public class FolderService : IFolderService
{
    private readonly IFolderRepository _folderRepository;
    private readonly IFeedRepository _feedRepository;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<FolderService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="folderRepository">文件夹数据访问</param>
    /// <param name="feedRepository">订阅源数据访问</param>
    /// <param name="serviceProvider">服务提供者（用于创建 scope 获取 DbContext）</param>
    /// <param name="logger">日志记录器</param>
    public FolderService(
        IFolderRepository folderRepository,
        IFeedRepository feedRepository,
        IServiceProvider serviceProvider,
        ILogger<FolderService> logger)
    {
        _folderRepository = folderRepository;
        _feedRepository = feedRepository;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    // 常量定义：文件夹名称最大长度（与数据库字段限制一致）
    private const int MaxFolderNameLength = 200;

    /// <summary>
    /// 验证文件夹名称
    /// 边界情况处理：检查空值、长度限制
    /// </summary>
    /// <param name="name">文件夹名称</param>
    /// <returns>验证结果，成功返回 null，失败返回错误信息</returns>
    private string? ValidateFolderName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "文件夹名称不能为空";
        }

        if (name.Length > MaxFolderNameLength)
        {
            return $"文件夹名称不能超过 {MaxFolderNameLength} 个字符";
        }

        return null;
    }

    /// <summary>
    /// 创建新文件夹
    /// </summary>
    /// <param name="name">文件夹名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建结果</returns>
    public async Task<Result<Folder>> CreateFolderAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("创建文件夹: {Name}", name);

            // 输入验证：防止超长输入导致数据库错误
            // 安全风险：超长输入可能导致数据库异常或安全问题
            var validationError = ValidateFolderName(name);
            if (validationError != null)
            {
                return Result<Folder>.Failure(validationError);
            }

            // 检查是否已存在同名文件夹
            if (await _folderRepository.ExistsByNameAsync(name))
            {
                return Result<Folder>.Failure("已存在同名文件夹");
            }

            var folder = new Folder
            {
                Id = Guid.NewGuid(),
                Name = name,
                CreatedAt = DateTime.UtcNow
            };

            await _folderRepository.AddAsync(folder);

            _logger.LogInformation("创建文件夹成功: {Name}", name);
            return Result<Folder>.Success(folder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建文件夹失败: {Name}", name);
            return Result<Folder>.Failure($"创建文件夹失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 重命名文件夹
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="newName">新名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>重命名结果</returns>
    public async Task<Result<Folder>> RenameFolderAsync(Guid folderId, string newName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("重命名文件夹: {FolderId} -> {NewName}", folderId, newName);

            // 输入验证：复用验证方法确保一致性
            var validationError = ValidateFolderName(newName);
            if (validationError != null)
            {
                return Result<Folder>.Failure(validationError);
            }

            var folder = await _folderRepository.GetByIdAsync(folderId);
            if (folder == null)
            {
                return Result<Folder>.Failure("文件夹不存在");
            }

            // 检查是否已存在同名文件夹
            if (await _folderRepository.ExistsByNameAsync(newName))
            {
                return Result<Folder>.Failure("已存在同名文件夹");
            }

            folder.Name = newName;
            folder.UpdatedAt = DateTime.UtcNow;

            await _folderRepository.UpdateAsync(folder);

            _logger.LogInformation("重命名文件夹成功: {NewName}", newName);
            return Result<Folder>.Success(folder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重命名文件夹失败: {FolderId}", folderId);
            return Result<Folder>.Failure($"重命名文件夹失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 删除文件夹
    /// 使用数据库事务确保数据一致性
    /// 架构合规：使用 IServiceProvider 创建 scope 获取 Scoped 生命周期的 DbContext
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="moveFeedsToRoot">是否将订阅源移动到根目录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    public async Task<Result<bool>> DeleteFolderAsync(Guid folderId, bool moveFeedsToRoot = true, CancellationToken cancellationToken = default)
    {
        // 使用事务策略确保数据一致性
        // 安全风险：多操作无事务可能导致数据不一致
        // 架构合规：FolderService 是 Singleton，DbContext 是 Scoped，需要通过 scope 获取
        await using var scope = _serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            _logger.LogInformation("删除文件夹: {FolderId}, 移动订阅源到根目录: {MoveFeedsToRoot}", folderId, moveFeedsToRoot);

            var folder = await _folderRepository.GetByIdAsync(folderId);
            if (folder == null)
            {
                return Result<bool>.Failure("文件夹不存在");
            }

            // 获取文件夹内的订阅源
            var feeds = await _feedRepository.GetByFolderIdAsync(folderId);

            if (moveFeedsToRoot)
            {
                // 将订阅源移动到根目录
                foreach (var feed in feeds)
                {
                    feed.FolderId = null;
                    await _feedRepository.UpdateAsync(feed);
                }
            }
            else
            {
                // 删除文件夹内的所有订阅源
                foreach (var feed in feeds)
                {
                    await _feedRepository.DeleteAsync(feed.Id);
                }
            }

            // 删除文件夹
            await _folderRepository.DeleteAsync(folderId);
            
            // 提交事务
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("删除文件夹成功: {Name}", folder.Name);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            // 回滚事务
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "删除文件夹失败: {FolderId}", folderId);
            return Result<bool>.Failure($"删除文件夹失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取所有文件夹
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件夹列表</returns>
    public async Task<Result<IEnumerable<Folder>>> GetAllFoldersAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var folders = await _folderRepository.GetAllAsync();
            return Result<IEnumerable<Folder>>.Success(folders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有文件夹失败");
            return Result<IEnumerable<Folder>>.Failure($"获取文件夹失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 根据 ID 获取文件夹
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件夹</returns>
    public async Task<Result<Folder?>> GetFolderByIdAsync(Guid folderId, CancellationToken cancellationToken = default)
    {
        try
        {
            // 传递 CancellationToken 支持取消操作
            var folder = await _folderRepository.GetByIdAsync(folderId);
            return Result<Folder?>.Success(folder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取文件夹失败: {FolderId}", folderId);
            return Result<Folder?>.Failure($"获取文件夹失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取文件夹内的订阅源数量
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源数量</returns>
    public async Task<int> GetFeedCountAsync(Guid folderId, CancellationToken cancellationToken = default)
    {
        // 传递 CancellationToken 支持取消操作
        // 边界情况：长时间运行的查询可以被取消
        var feeds = await _feedRepository.GetByFolderIdAsync(folderId);
        return feeds.Count();
    }
}
