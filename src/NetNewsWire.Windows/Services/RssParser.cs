using System.Diagnostics;
using System.ServiceModel.Syndication;
using System.Text;
using System.Text.Json;
using System.Xml;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// RSS/Atom/JSON Feed 解析服务实现
/// 支持多种订阅源格式的解析
/// </summary>
public class RssParser : IRssParser
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RssParser> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="httpClient">HTTP 客户端</param>
    /// <param name="logger">日志记录器</param>
    public RssParser(HttpClient httpClient, ILogger<RssParser> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// 从 URL 获取并解析订阅源
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解析结果</returns>
    public async Task<Result<ParsedFeed>> FetchAndParseAsync(string feedUrl, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("开始获取订阅源: {FeedUrl}", feedUrl);

            // 发送 HTTP 请求
            var response = await _httpClient.GetAsync(feedUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            // 获取内容类型
            var contentType = response.Content.Headers.ContentType?.MediaType;

            // 读取内容
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            // 解析内容
            var result = Parse(content, contentType);

            stopwatch.Stop();
            _logger.LogInformation("获取并解析订阅源完成: {FeedUrl}, 耗时: {Elapsed}ms", 
                feedUrl, stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "获取订阅源失败: {FeedUrl}", feedUrl);
            return Result<ParsedFeed>.Failure($"网络请求失败: {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "获取订阅源超时: {FeedUrl}", feedUrl);
            return Result<ParsedFeed>.Failure("请求超时", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取订阅源发生错误: {FeedUrl}", feedUrl);
            return Result<ParsedFeed>.Failure($"发生错误: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 解析订阅源内容
    /// </summary>
    /// <param name="content">订阅源内容字符串</param>
    /// <param name="contentType">内容类型（可选，用于自动检测格式）</param>
    /// <returns>解析结果</returns>
    public Result<ParsedFeed> Parse(string content, string? contentType = null)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Result<ParsedFeed>.Failure("内容为空");
        }

        try
        {
            // 检测格式
            var format = DetectFormat(content, contentType);

            _logger.LogDebug("检测到订阅源格式: {Format}", format);

            return format switch
            {
                FeedFormat.Rss20 or FeedFormat.Rss10 => ParseRss(content),
                FeedFormat.Atom10 => ParseAtom(content),
                FeedFormat.JsonFeed => ParseJsonFeed(content),
                _ => Result<ParsedFeed>.Failure("无法识别的订阅源格式")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解析订阅源失败");
            return Result<ParsedFeed>.Failure($"解析失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 检测订阅源格式
    /// </summary>
    /// <param name="content">订阅源内容</param>
    /// <param name="contentType">内容类型（可选）</param>
    /// <returns>检测到的格式类型</returns>
    public FeedFormat DetectFormat(string content, string? contentType = null)
    {
        // 首先检查内容类型
        if (!string.IsNullOrEmpty(contentType))
        {
            if (contentType.Contains("json", StringComparison.OrdinalIgnoreCase))
            {
                return FeedFormat.JsonFeed;
            }
            if (contentType.Contains("rss", StringComparison.OrdinalIgnoreCase))
            {
                return FeedFormat.Rss20;
            }
            if (contentType.Contains("atom", StringComparison.OrdinalIgnoreCase))
            {
                return FeedFormat.Atom10;
            }
        }

        // 检查是否为 JSON
        var trimmedContent = content.TrimStart();
        if (trimmedContent.StartsWith("{") || trimmedContent.StartsWith("["))
        {
            try
            {
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("version", out _))
                {
                    return FeedFormat.JsonFeed;
                }
            }
            catch
            {
                // 不是有效的 JSON
            }
        }

        // 检查 XML 格式
        try
        {
            using var reader = XmlReader.Create(new StringReader(content));
            reader.MoveToContent();

            if (reader.Name == "rss")
            {
                return FeedFormat.Rss20;
            }
            if (reader.Name == "rdf:RDF" || reader.Name == "RDF")
            {
                return FeedFormat.Rss10;
            }
            if (reader.Name == "feed")
            {
                return FeedFormat.Atom10;
            }
        }
        catch
        {
            // XML 解析失败
        }

        return FeedFormat.Unknown;
    }

    /// <summary>
    /// 验证 URL 是否为有效的订阅源
    /// </summary>
    /// <param name="url">URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    public async Task<Result<bool>> ValidateFeedUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await FetchAndParseAsync(url, cancellationToken);

            if (result.IsSuccess)
            {
                var feed = result.Value!;
                if (string.IsNullOrEmpty(feed.Title))
                {
                    return Result<bool>.Failure("订阅源缺少标题");
                }
                return Result<bool>.Success(true);
            }

            return Result<bool>.Failure(result.Error ?? "验证失败");
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"验证失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 解析 RSS 格式（RSS 2.0 和 RSS 1.0）
    /// </summary>
    /// <param name="content">RSS 内容</param>
    /// <returns>解析结果</returns>
    private Result<ParsedFeed> ParseRss(string content)
    {
        try
        {
            using var reader = XmlReader.Create(new StringReader(content));
            var feed = SyndicationFeed.Load(reader);

            if (feed == null)
            {
                return Result<ParsedFeed>.Failure("无法加载 RSS 内容");
            }

            var parsedFeed = new ParsedFeed
            {
                Title = feed.Title?.Text ?? "无标题",
                Description = feed.Description?.Text,
                SiteUrl = feed.Links.FirstOrDefault(l => l.RelationshipType == "alternate")?.Uri?.ToString()
                          ?? feed.Links.FirstOrDefault()?.Uri?.ToString(),
                ImageUrl = feed.ImageUrl?.ToString(),
                Language = feed.Language,
                Copyright = feed.Copyright?.Text,
                LastUpdated = feed.LastUpdatedTime.UtcDateTime,
                Articles = feed.Items.Select(item => new ParsedArticle
                {
                    Title = item.Title?.Text ?? "无标题",
                    Link = item.Links.FirstOrDefault()?.Uri?.ToString(),
                    Author = item.Authors.FirstOrDefault()?.Name,
                    PublishedAt = item.PublishDate.UtcDateTime,
                    UpdatedAt = item.LastUpdatedTime.UtcDateTime,
                    Summary = item.Summary?.Text,
                    Content = GetContentFromItem(item),
                    UniqueId = item.Id,
                    Categories = item.Categories.Select(c => c.Name).ToList()
                }).ToList()
            };

            return Result<ParsedFeed>.Success(parsedFeed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解析 RSS 失败");
            return Result<ParsedFeed>.Failure($"RSS 解析失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 解析 Atom 格式
    /// </summary>
    /// <param name="content">Atom 内容</param>
    /// <returns>解析结果</returns>
    private Result<ParsedFeed> ParseAtom(string content)
    {
        try
        {
            using var reader = XmlReader.Create(new StringReader(content));
            var formatter = new Atom10FeedFormatter();
            formatter.ReadFrom(reader);

            var feed = formatter.Feed;

            var parsedFeed = new ParsedFeed
            {
                Title = feed.Title?.Text ?? "无标题",
                Description = feed.Description?.Text,
                SiteUrl = feed.Links.FirstOrDefault(l => l.RelationshipType == "alternate")?.Uri?.ToString()
                          ?? feed.Links.FirstOrDefault(l => l.RelationshipType == "self")?.Uri?.ToString(),
                ImageUrl = feed.ImageUrl?.ToString(),
                Language = feed.Language,
                Copyright = feed.Copyright?.Text,
                LastUpdated = feed.LastUpdatedTime.UtcDateTime,
                Articles = feed.Items.Select(item => new ParsedArticle
                {
                    Title = item.Title?.Text ?? "无标题",
                    Link = item.Links.FirstOrDefault(l => l.RelationshipType == "alternate")?.Uri?.ToString()
                           ?? item.Links.FirstOrDefault()?.Uri?.ToString(),
                    Author = item.Authors.FirstOrDefault()?.Name,
                    PublishedAt = item.PublishDate.UtcDateTime,
                    UpdatedAt = item.LastUpdatedTime.UtcDateTime,
                    Summary = item.Summary?.Text,
                    Content = GetContentFromItem(item),
                    UniqueId = item.Id,
                    Categories = item.Categories.Select(c => c.Name).ToList()
                }).ToList()
            };

            return Result<ParsedFeed>.Success(parsedFeed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解析 Atom 失败");
            return Result<ParsedFeed>.Failure($"Atom 解析失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 解析 JSON Feed 格式
    /// </summary>
    /// <param name="content">JSON Feed 内容</param>
    /// <returns>解析结果</returns>
    private Result<ParsedFeed> ParseJsonFeed(string content)
    {
        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            var parsedFeed = new ParsedFeed
            {
                Title = root.TryGetProperty("title", out var title) ? title.GetString() ?? "无标题" : "无标题",
                Description = root.TryGetProperty("description", out var desc) ? desc.GetString() : null,
                SiteUrl = root.TryGetProperty("home_page_url", out var homePage) ? homePage.GetString() : null,
                ImageUrl = root.TryGetProperty("icon", out var icon) ? icon.GetString() : null,
                Language = root.TryGetProperty("language", out var lang) ? lang.GetString() : null
            };

            // 解析文章列表
            if (root.TryGetProperty("items", out var items))
            {
                foreach (var item in items.EnumerateArray())
                {
                    var article = new ParsedArticle
                    {
                        Title = item.TryGetProperty("title", out var itemTitle) ? itemTitle.GetString() ?? "无标题" : "无标题",
                        Link = item.TryGetProperty("url", out var url) ? url.GetString() : null,
                        Author = item.TryGetProperty("authors", out var authors) 
                            ? authors.EnumerateArray().FirstOrDefault().TryGetProperty("name", out var authorName) 
                                ? authorName.GetString() : null 
                            : null,
                        PublishedAt = item.TryGetProperty("date_published", out var pubDate) 
                            ? DateTime.TryParse(pubDate.GetString(), out var pubDt) ? pubDt : null : null,
                        UpdatedAt = item.TryGetProperty("date_modified", out var modDate) 
                            ? DateTime.TryParse(modDate.GetString(), out var modDt) ? modDt : null : null,
                        Summary = item.TryGetProperty("summary", out var summary) ? summary.GetString() : null,
                        Content = item.TryGetProperty("content_html", out var contentHtml) 
                            ? contentHtml.GetString() 
                            : item.TryGetProperty("content_text", out var contentText) ? contentText.GetString() : null,
                        UniqueId = item.TryGetProperty("id", out var id) ? id.GetString() : null,
                        ImageUrl = item.TryGetProperty("image", out var image) ? image.GetString() : null
                    };

                    // 解析标签
                    if (item.TryGetProperty("tags", out var tags))
                    {
                        article.Categories = tags.EnumerateArray()
                            .Select(t => t.GetString())
                            .Where(t => t != null)
                            .Cast<string>()
                            .ToList();
                    }

                    parsedFeed.Articles.Add(article);
                }
            }

            return Result<ParsedFeed>.Success(parsedFeed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解析 JSON Feed 失败");
            return Result<ParsedFeed>.Failure($"JSON Feed 解析失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 从 SyndicationItem 获取内容
    /// 处理不同类型的 SyndicationContent
    /// </summary>
    /// <param name="item">SyndicationItem</param>
    /// <returns>内容文本</returns>
    private string? GetContentFromItem(SyndicationItem item)
    {
        // 首先尝试获取 Content 属性
        if (item.Content != null)
        {
            var contentType = item.Content.GetType();
            _logger.LogDebug("Content type: {ContentType}", contentType.FullName);
            
            // 如果是 TextSyndicationContent，直接获取文本
            if (item.Content is TextSyndicationContent textContent)
            {
                // TextSyndicationContent.Text 属性直接返回文本内容
                if (!string.IsNullOrEmpty(textContent.Text))
                {
                    _logger.LogDebug("Using TextSyndicationContent.Text: {Length}", textContent.Text.Length);
                    return textContent.Text;
                }
            }
            
            // 尝试使用 WriteTo 方法获取内容
            try
            {
                using var stringWriter = new StringWriter();
                using var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { OmitXmlDeclaration = true });
                item.Content.WriteTo(xmlWriter, "content", "");
                xmlWriter.Flush();
                var xml = stringWriter.ToString();
                _logger.LogDebug("WriteTo result: {Xml}", xml?.Substring(0, Math.Min(100, xml?.Length ?? 0)));
                
                // 从 XML 中提取内容
                // 格式可能是 <content type="html">HTML内容</content> 或 <content>内容</content>
                if (!string.IsNullOrEmpty(xml))
                {
                    // 尝试提取 <content>...</content> 标签之间的所有内容（包括 HTML）
                    var contentMatch = System.Text.RegularExpressions.Regex.Match(xml, @"<content[^>]*>(.*?)</content>", System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    if (contentMatch.Success && !string.IsNullOrEmpty(contentMatch.Groups[1].Value))
                    {
                        var extractedContent = contentMatch.Groups[1].Value;
                        // 解码 XML 实体
                        extractedContent = extractedContent.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&").Replace("&quot;", "\"").Replace("&apos;", "'");
                        _logger.LogDebug("Extracted content from content tag: {Length}", extractedContent.Length);
                        return extractedContent;
                    }
                    
                    // 如果无法提取，返回去除外层标签后的内容
                    var text = System.Text.RegularExpressions.Regex.Replace(xml, "^<[^>]+>|</[^>]+>$", "");
                    if (!string.IsNullOrEmpty(text))
                    {
                        return text;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "WriteTo failed");
            }
        }
        
        // 如果 Content 为空，尝试从 ElementExtensions 获取 "content:encoded"
        foreach (var extension in item.ElementExtensions)
        {
            try
            {
                var outerName = extension.GetType().GetProperty("OuterName")?.GetValue(extension)?.ToString();
                var outerNamespace = extension.GetType().GetProperty("OuterNamespace")?.GetValue(extension)?.ToString();
                
                // 检查 content:encoded (RSS 2.0 扩展)
                if (outerName == "encoded" && outerNamespace?.Contains("content") == true)
                {
                    var reader = extension.GetReader();
                    reader.Read();
                    var encodedContent = reader.ReadInnerXml();
                    if (!string.IsNullOrEmpty(encodedContent))
                    {
                        _logger.LogDebug("Using content:encoded: {Length}", encodedContent.Length);
                        return encodedContent;
                    }
                }
            }
            catch
            {
                // 忽略扩展读取错误
            }
        }
        
        // 如果 Content 为空且没有 content:encoded，返回 Summary 作为内容
        if (!string.IsNullOrEmpty(item.Summary?.Text))
        {
            _logger.LogDebug("Using Summary as content: {Length}", item.Summary.Text.Length);
            return item.Summary.Text;
        }
        
        return null;
    }
}
