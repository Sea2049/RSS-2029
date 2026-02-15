using System.ComponentModel.DataAnnotations;

namespace NetNewsWire.Windows.Models.Entities;

/// <summary>
/// 记忆实体
/// 存储用户交互记忆，支持智能搜索和 AI 助手上下文
/// 灵感来自 MemSearch 的 Markdown-first 记忆架构
/// </summary>
public class Memory : BaseEntity
{
    /// <summary>
    /// 记忆标题
    /// 简短描述记忆内容
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 记忆内容
    /// Markdown 格式的详细内容
    /// </summary>
    [Required]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 记忆类型
    /// 区分不同类型的记忆（用户偏好、阅读历史、搜索历史等）
    /// </summary>
    [Required]
    [MaxLength(50)]
    public MemoryType Type { get; set; } = MemoryType.UserPreference;

    /// <summary>
    /// 来源
    /// 记忆的来源（用户输入、系统生成、文章摘要等）
    /// </summary>
    [MaxLength(200)]
    public string? Source { get; set; }

    /// <summary>
    /// 关联文章 ID
    /// 如果记忆与特定文章相关，存储文章 ID
    /// </summary>
    public Guid? ArticleId { get; set; }

    /// <summary>
    /// 关联订阅源 ID
    /// 如果记忆与特定订阅源相关，存储订阅源 ID
    /// </summary>
    public Guid? FeedId { get; set; }

    /// <summary>
    /// 标签 JSON
    /// 存储记忆的标签列表，用于分类和过滤
    /// </summary>
    [MaxLength(2000)]
    public string? TagsJson { get; set; }

    /// <summary>
    /// 向量嵌入 JSON
    /// 存储记忆内容的向量嵌入，用于语义搜索
    /// </summary>
    public string? EmbeddingJson { get; set; }

    /// <summary>
    /// 内容哈希值
    /// 用于检测内容变化，避免重复嵌入计算
    /// </summary>
    [MaxLength(64)]
    public string? ContentHash { get; set; }

    /// <summary>
    /// 重要性分数
    /// 记忆的重要性评分（0-1），用于排序和过滤
    /// </summary>
    public double ImportanceScore { get; set; } = 0.5;

    /// <summary>
    /// 访问次数
    /// 记录记忆被检索的次数，用于热度计算
    /// </summary>
    public int AccessCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// 记录记忆最后一次被检索的时间
    /// </summary>
    public DateTime? LastAccessedAt { get; set; }

    /// <summary>
    /// 是否已同步到云端
    /// 标记记忆是否已同步到 MemSearch 云端服务
    /// </summary>
    public bool IsSynced { get; set; }

    /// <summary>
    /// 是否已归档
    /// 标记记忆是否已归档，归档的记忆不参与常规搜索
    /// </summary>
    public bool IsArchived { get; set; }

    #region 导航属性

    /// <summary>
    /// 关联文章导航属性
    /// </summary>
    public Article? Article { get; set; }

    /// <summary>
    /// 关联订阅源导航属性
    /// </summary>
    public Feed? Feed { get; set; }

    #endregion
}

/// <summary>
/// 记忆类型枚举
/// 定义不同类型的记忆
/// </summary>
public enum MemoryType
{
    /// <summary>
    /// 用户偏好
    /// 存储用户的阅读偏好、兴趣标签等
    /// </summary>
    UserPreference,

    /// <summary>
    /// 阅读历史
    /// 记录用户的阅读行为和习惯
    /// </summary>
    ReadingHistory,

    /// <summary>
    /// 搜索历史
    /// 记录用户的搜索查询和结果
    /// </summary>
    SearchHistory,

    /// <summary>
    /// 文章摘要
    /// AI 生成的文章摘要和关键信息
    /// </summary>
    ArticleSummary,

    /// <summary>
    /// 用户笔记
    /// 用户对文章的笔记和标注
    /// </summary>
    UserNote,

    /// <summary>
    /// 系统记忆
    /// 系统自动生成的记忆（如统计信息、模式识别等）
    /// </summary>
    SystemMemory,

    /// <summary>
    /// 对话上下文
    /// 与 AI 助手的对话历史
    /// </summary>
    ConversationContext
}
