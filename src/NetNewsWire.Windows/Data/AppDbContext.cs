using Microsoft.EntityFrameworkCore;
using NetNewsWire.Windows.Models.Entities;

namespace NetNewsWire.Windows.Data;

/// <summary>
/// 应用程序数据库上下文
/// 管理 EF Core SQLite 数据库连接和实体映射
/// 支持智能记忆系统的全文搜索和向量存储
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// 文件夹表
    /// 存储用户创建的文件夹结构
    /// </summary>
    public DbSet<Folder> Folders { get; set; } = null!;

    /// <summary>
    /// 订阅源表
    /// 存储用户订阅的 RSS/Atom 源
    /// </summary>
    public DbSet<Feed> Feeds { get; set; } = null!;

    /// <summary>
    /// 文章表
    /// 存储从订阅源获取的文章内容
    /// </summary>
    public DbSet<Article> Articles { get; set; } = null!;

    /// <summary>
    /// 记忆表
    /// 存储用户交互记忆，支持智能搜索和 AI 助手上下文
    /// </summary>
    public DbSet<Memory> Memories { get; set; } = null!;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="options">数据库上下文选项</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // 数据库会在首次使用时自动创建
        // 不在构造函数中执行异步操作，避免竞争条件
    }

    /// <summary>
    /// 确保数据库已创建
    /// 应在应用程序启动时调用
    /// </summary>
    public async Task EnsureDatabaseCreatedAsync()
    {
        try
        {
            await Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[AppDbContext] 数据库创建失败: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// 配置实体映射
    /// 使用 Fluent API 配置实体关系和约束
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 Folder 实体
        ConfigureFolder(modelBuilder);

        // 配置 Feed 实体
        ConfigureFeed(modelBuilder);

        // 配置 Article 实体
        ConfigureArticle(modelBuilder);

        // 配置 Memory 实体
        ConfigureMemory(modelBuilder);
    }

    /// <summary>
    /// 配置 Folder 实体映射
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private static void ConfigureFolder(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Folder>();

        // 表名
        entity.ToTable("Folders");

        // 主键
        entity.HasKey(f => f.Id);

        // 属性配置
        entity.Property(f => f.Name)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(f => f.SortOrder)
            .HasDefaultValue(0);

        entity.Property(f => f.IsExpanded)
            .HasDefaultValue(true);

        // 自引用关系 - 支持嵌套文件夹
        entity.HasOne(f => f.Parent)
            .WithMany(f => f.Children)
            .HasForeignKey(f => f.ParentId)
            .OnDelete(DeleteBehavior.Restrict); // 防止级联删除

        // 索引
        entity.HasIndex(f => f.ParentId);
        entity.HasIndex(f => f.SortOrder);
    }

    /// <summary>
    /// 配置 Feed 实体映射
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private static void ConfigureFeed(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Feed>();

        // 表名
        entity.ToTable("Feeds");

        // 主键
        entity.HasKey(f => f.Id);

        // 属性配置
        entity.Property(f => f.Title)
            .IsRequired()
            .HasMaxLength(500);

        entity.Property(f => f.FeedUrl)
            .IsRequired()
            .HasMaxLength(2000);

        entity.Property(f => f.SiteUrl)
            .HasMaxLength(2000);

        entity.Property(f => f.Description)
            .HasMaxLength(2000);

        entity.Property(f => f.LastError)
            .HasMaxLength(2000);

        entity.Property(f => f.FaviconUrl)
            .HasMaxLength(2000);

        entity.Property(f => f.IsEnabled)
            .HasDefaultValue(true);

        entity.Property(f => f.UnreadCount)
            .HasDefaultValue(0);

        // 与 Folder 的关系
        entity.HasOne(f => f.Folder)
            .WithMany(f => f.Feeds)
            .HasForeignKey(f => f.FolderId)
            .OnDelete(DeleteBehavior.SetNull); // 删除文件夹时，订阅源移到根级别

        // 索引
        entity.HasIndex(f => f.FeedUrl)
            .IsUnique();

        entity.HasIndex(f => f.FolderId);
        entity.HasIndex(f => f.IsEnabled);
        entity.HasIndex(f => f.LastUpdated);
    }

    /// <summary>
    /// 配置 Article 实体映射
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private static void ConfigureArticle(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Article>();

        // 表名
        entity.ToTable("Articles");

        // 主键
        entity.HasKey(a => a.Id);

        // 属性配置
        entity.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(1000);

        entity.Property(a => a.Link)
            .HasMaxLength(2000);

        entity.Property(a => a.Author)
            .HasMaxLength(200);

        entity.Property(a => a.Summary)
            .HasMaxLength(4000);

        // Content 不限制长度，支持长文章
        entity.Property(a => a.Content)
            .HasColumnType("TEXT");

        entity.Property(a => a.UniqueId)
            .HasMaxLength(500);

        entity.Property(a => a.ImageUrl)
            .HasMaxLength(2000);

        entity.Property(a => a.IsRead)
            .HasDefaultValue(false);

        entity.Property(a => a.IsStarred)
            .HasDefaultValue(false);

        entity.Property(a => a.ReadingProgress)
            .HasDefaultValue(0);

        // 与 Feed 的关系
        entity.HasOne(a => a.Feed)
            .WithMany(f => f.Articles)
            .HasForeignKey(a => a.FeedId)
            .OnDelete(DeleteBehavior.Cascade); // 删除订阅源时级联删除文章

        // 索引
        entity.HasIndex(a => a.FeedId);
        entity.HasIndex(a => a.IsRead);
        entity.HasIndex(a => a.IsStarred);
        entity.HasIndex(a => a.PublishedAt);
        entity.HasIndex(a => new { a.FeedId, a.UniqueId });

        // 智能记忆系统字段索引
        entity.HasIndex(a => a.IsIndexed);
        entity.HasIndex(a => a.ContentHash);
    }

    /// <summary>
    /// 配置 Memory 实体映射
    /// 支持智能记忆系统的存储和检索
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private static void ConfigureMemory(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Memory>();

        // 表名
        entity.ToTable("Memories");

        // 主键
        entity.HasKey(m => m.Id);

        // 属性配置
        entity.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(500);

        entity.Property(m => m.Content)
            .IsRequired()
            .HasColumnType("TEXT");

        entity.Property(m => m.Type)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        entity.Property(m => m.Source)
            .HasMaxLength(200);

        entity.Property(m => m.TagsJson)
            .HasMaxLength(2000);

        entity.Property(m => m.ContentHash)
            .HasMaxLength(64);

        entity.Property(m => m.ImportanceScore)
            .HasDefaultValue(0.5);

        entity.Property(m => m.AccessCount)
            .HasDefaultValue(0);

        entity.Property(m => m.IsSynced)
            .HasDefaultValue(false);

        entity.Property(m => m.IsArchived)
            .HasDefaultValue(false);

        // 与 Article 的关系
        entity.HasOne(m => m.Article)
            .WithMany()
            .HasForeignKey(m => m.ArticleId)
            .OnDelete(DeleteBehavior.SetNull);

        // 与 Feed 的关系
        entity.HasOne(m => m.Feed)
            .WithMany()
            .HasForeignKey(m => m.FeedId)
            .OnDelete(DeleteBehavior.SetNull);

        // 索引
        entity.HasIndex(m => m.Type);
        entity.HasIndex(m => m.IsSynced);
        entity.HasIndex(m => m.IsArchived);
        entity.HasIndex(m => m.ImportanceScore);
        entity.HasIndex(m => m.LastAccessedAt);
        entity.HasIndex(m => m.ContentHash);
        entity.HasIndex(m => new { m.Type, m.IsArchived });
    }

    /// <summary>
    /// 保存更改前的自动处理
    /// 自动更新 CreatedAt 和 UpdatedAt 时间戳
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    /// <summary>
    /// 异步保存更改前的自动处理
    /// 自动更新 CreatedAt 和 UpdatedAt 时间戳
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// 更新时间戳
    /// 自动设置 CreatedAt 和 UpdatedAt
    /// </summary>
    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            var now = DateTime.UtcNow;

            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    // 防止修改 CreatedAt
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    break;
            }
        }
    }
}
