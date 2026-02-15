namespace NetNewsWire.Windows.Models.Parsing;

/// <summary>
/// 解析后的文章模型
/// 从 RSS/Atom/JSON Feed 解析出的文章信息
/// </summary>
public class ParsedArticle
{
    /// <summary>
    /// 文章标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 文章链接
    /// </summary>
    public string? Link { get; set; }

    /// <summary>
    /// 作者
    /// </summary>
    public string? Author { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 文章摘要（纯文本）
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// 文章内容（HTML）
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// 文章唯一标识符
    /// 用于去重判断
    /// </summary>
    public string? UniqueId { get; set; }

    /// <summary>
    /// 文章封面图片 URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// 文章分类/标签
    /// </summary>
    public List<string> Categories { get; set; } = new();

    /// <summary>
    /// 文章阅读时间（分钟）
    /// </summary>
    public int? ReadingTime { get; set; }

    /// <summary>
    /// 生成用于去重的唯一标识
    /// 如果 UniqueId 为空，则使用 Link 或 Title 生成
    /// </summary>
    /// <returns>唯一标识字符串</returns>
    public string GetUniqueId()
    {
        if (!string.IsNullOrEmpty(UniqueId))
            return UniqueId;

        if (!string.IsNullOrEmpty(Link))
            return Link;

        return $"{Title}|{PublishedAt:yyyy-MM-dd}";
    }
}
