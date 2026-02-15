using System.ComponentModel.DataAnnotations;

namespace NetNewsWire.Windows.Models.Entities;

/// <summary>
/// 文章实体
/// 表示订阅源中的一篇文章
/// 支持智能记忆系统的向量嵌入和语义搜索
/// </summary>
public class Article : BaseEntity
{
    /// <summary>
    /// 文章标题
    /// 显示在文章列表中的名称
    /// </summary>
    [Required]
    [MaxLength(1000)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 文章链接
    /// 文章的原始链接地址
    /// </summary>
    [MaxLength(2000)]
    public string? Link { get; set; }

    /// <summary>
    /// 作者
    /// 文章的作者名称
    /// </summary>
    [MaxLength(200)]
    public string? Author { get; set; }

    /// <summary>
    /// 发布时间
    /// 文章的原始发布时间
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// 文章的最后更新时间（如果有）
    /// </summary>
    public DateTime? UpdatedAtOriginal { get; set; }

    /// <summary>
    /// 摘要
    /// 文章的纯文本摘要，用于列表显示
    /// </summary>
    [MaxLength(4000)]
    public string? Summary { get; set; }

    /// <summary>
    /// 内容
    /// 文章的完整 HTML 内容，支持离线阅读
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// 是否已读
    /// 标记用户是否已阅读此文章
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// 是否收藏
    /// 标记用户是否收藏此文章
    /// </summary>
    public bool IsStarred { get; set; }

    /// <summary>
    /// 所属订阅源 ID
    /// 文章来源的订阅源
    /// </summary>
    [Required]
    public Guid FeedId { get; set; }

    /// <summary>
    /// 唯一标识符
    /// 文章在订阅源中的唯一标识（用于去重）
    /// </summary>
    [MaxLength(500)]
    public string? UniqueId { get; set; }

    /// <summary>
    /// 封面图片 URL
    /// 文章的封面图片地址
    /// </summary>
    [MaxLength(2000)]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// 阅读进度
    /// 记录用户的阅读位置（百分比）
    /// </summary>
    public int ReadingProgress { get; set; }

    /// <summary>
    /// 最后阅读时间
    /// 用户最后一次阅读此文章的时间
    /// </summary>
    public DateTime? LastReadAt { get; set; }

    #region 智能记忆系统字段

    /// <summary>
    /// 向量嵌入 JSON
    /// 存储文章内容的向量嵌入表示，用于语义搜索
    /// 由云端 MemSearch API 生成
    /// </summary>
    public string? EmbeddingJson { get; set; }

    /// <summary>
    /// AI 生成的摘要
    /// 使用 AI 生成的文章摘要，用于智能推荐
    /// </summary>
    [MaxLength(2000)]
    public string? AiSummary { get; set; }

    /// <summary>
    /// 关键词标签 JSON
    /// 存储从文章中提取的关键词标签，用于分类和推荐
    /// </summary>
    [MaxLength(2000)]
    public string? KeywordsJson { get; set; }

    /// <summary>
    /// 内容哈希值
    /// 用于检测内容变化，避免重复嵌入计算
    /// 使用 SHA-256 算法
    /// </summary>
    [MaxLength(64)]
    public string? ContentHash { get; set; }

    /// <summary>
    /// 嵌入更新时间
    /// 记录向量嵌入最后更新的时间
    /// </summary>
    public DateTime? EmbeddingUpdatedAt { get; set; }

    /// <summary>
    /// 是否已索引
    /// 标记文章是否已被 MemSearch 索引
    /// </summary>
    public bool IsIndexed { get; set; }

    #endregion

    #region 导航属性

    /// <summary>
    /// 所属订阅源导航属性
    /// 指向文章来源的订阅源
    /// </summary>
    public Feed Feed { get; set; } = null!;

    #endregion
}
