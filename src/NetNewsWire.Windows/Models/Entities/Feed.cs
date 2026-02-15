using System.ComponentModel.DataAnnotations;

namespace NetNewsWire.Windows.Models.Entities;

/// <summary>
/// 订阅源实体
/// 表示一个 RSS/Atom 订阅源
/// </summary>
public class Feed : BaseEntity
{
    /// <summary>
    /// 订阅源标题
    /// 显示在订阅列表中的名称
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 订阅源 URL
    /// RSS/Atom Feed 的地址
    /// </summary>
    [Required]
    [MaxLength(2000)]
    public string FeedUrl { get; set; } = string.Empty;

    /// <summary>
    /// 网站 URL
    /// 订阅源对应的网站主页地址
    /// </summary>
    [MaxLength(2000)]
    public string? SiteUrl { get; set; }

    /// <summary>
    /// 描述
    /// 订阅源的描述信息
    /// </summary>
    [MaxLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// 最后更新时间
    /// 订阅源最后一次成功刷新的时间
    /// </summary>
    public DateTime? LastUpdated { get; set; }

    /// <summary>
    /// 最后刷新尝试时间
    /// 记录最后一次刷新尝试的时间（无论成功与否）
    /// </summary>
    public DateTime? LastRefreshAttempt { get; set; }

    /// <summary>
    /// 刷新错误信息
    /// 最后一次刷新失败时的错误信息
    /// </summary>
    [MaxLength(2000)]
    public string? LastError { get; set; }

    /// <summary>
    /// Favicon URL
    /// 订阅源网站的图标地址
    /// </summary>
    [MaxLength(2000)]
    public string? FaviconUrl { get; set; }

    /// <summary>
    /// 所属文件夹 ID
    /// null 表示未分类（在根级别）
    /// </summary>
    public Guid? FolderId { get; set; }

    /// <summary>
    /// 是否启用
    /// 用户可以禁用订阅源以停止刷新
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 未读文章数
    /// 缓存的未读文章数量，用于 UI 显示
    /// </summary>
    public int UnreadCount { get; set; }

    /// <summary>
    /// 刷新间隔（分钟）
    /// 自定义刷新间隔，null 表示使用全局默认值
    /// </summary>
    public int? RefreshIntervalMinutes { get; set; }

    #region 导航属性

    /// <summary>
    /// 所属文件夹导航属性
    /// 指向包含此订阅源的文件夹
    /// </summary>
    public Folder? Folder { get; set; }

    /// <summary>
    /// 文章集合
    /// 该订阅源下的所有文章
    /// </summary>
    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

    #endregion
}
