namespace NetNewsWire.Windows.Models.Parsing;

/// <summary>
/// 解析后的订阅源模型
/// 从 RSS/Atom/JSON Feed 解析出的订阅源信息
/// </summary>
public class ParsedFeed
{
    /// <summary>
    /// 订阅源标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 订阅源描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 网站主页 URL
    /// </summary>
    public string? SiteUrl { get; set; }

    /// <summary>
    /// 订阅源图标 URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// 订阅源语言
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// 订阅源版权信息
    /// </summary>
    public string? Copyright { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime? LastUpdated { get; set; }

    /// <summary>
    /// 解析出的文章列表
    /// </summary>
    public List<ParsedArticle> Articles { get; set; } = new();

    /// <summary>
    /// 解析时遇到的非致命错误
    /// </summary>
    public List<string> Warnings { get; set; } = new();
}
