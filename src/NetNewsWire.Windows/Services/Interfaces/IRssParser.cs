using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// RSS/Atom/JSON Feed 解析服务接口
/// 提供订阅源内容的获取和解析功能
/// </summary>
public interface IRssParser
{
    /// <summary>
    /// 从 URL 获取并解析订阅源
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解析结果</returns>
    Task<Result<ParsedFeed>> FetchAndParseAsync(string feedUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 解析订阅源内容
    /// </summary>
    /// <param name="content">订阅源内容字符串</param>
    /// <param name="contentType">内容类型（可选，用于自动检测格式）</param>
    /// <returns>解析结果</returns>
    Result<ParsedFeed> Parse(string content, string? contentType = null);

    /// <summary>
    /// 检测订阅源格式
    /// </summary>
    /// <param name="content">订阅源内容</param>
    /// <param name="contentType">内容类型（可选）</param>
    /// <returns>检测到的格式类型</returns>
    FeedFormat DetectFormat(string content, string? contentType = null);

    /// <summary>
    /// 验证 URL 是否为有效的订阅源
    /// </summary>
    /// <param name="url">URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<Result<bool>> ValidateFeedUrlAsync(string url, CancellationToken cancellationToken = default);
}

/// <summary>
/// 订阅源格式类型
/// </summary>
public enum FeedFormat
{
    /// <summary>
    /// 未知格式
    /// </summary>
    Unknown,

    /// <summary>
    /// RSS 2.0
    /// </summary>
    Rss20,

    /// <summary>
    /// RSS 1.0
    /// </summary>
    Rss10,

    /// <summary>
    /// Atom 1.0
    /// </summary>
    Atom10,

    /// <summary>
    /// JSON Feed
    /// </summary>
    JsonFeed
}
