using System.Diagnostics;
using System.Text;
using System.Xml;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 订阅源业务服务实现
/// 提供订阅源管理的业务逻辑操作
/// </summary>
public class FeedService : IFeedService
{
    private readonly IFeedRepository _feedRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly IFolderRepository _folderRepository;
    private readonly IRssParser _rssParser;
    private readonly ILogger<FeedService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="feedRepository">订阅源数据访问</param>
    /// <param name="articleRepository">文章数据访问</param>
    /// <param name="folderRepository">文件夹数据访问</param>
    /// <param name="rssParser">RSS 解析服务</param>
    /// <param name="logger">日志记录器</param>
    public FeedService(
        IFeedRepository feedRepository,
        IArticleRepository articleRepository,
        IFolderRepository folderRepository,
        IRssParser rssParser,
        ILogger<FeedService> logger)
    {
        _feedRepository = feedRepository;
        _articleRepository = articleRepository;
        _folderRepository = folderRepository;
        _rssParser = rssParser;
        _logger = logger;
    }

    /// <summary>
    /// 添加新的订阅源
    /// </summary>
    /// <param name="feedUrl">订阅源 URL</param>
    /// <param name="folderId">所属文件夹 ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加结果，包含新创建的 Feed</returns>
    public async Task<Result<Feed>> AddFeedAsync(string feedUrl, Guid? folderId = null, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        // 参数验证
        if (string.IsNullOrWhiteSpace(feedUrl))
        {
            return Result<Feed>.Failure("订阅源 URL 不能为空");
        }

        try
        {
            _logger.LogInformation("开始添加订阅源: {FeedUrl}", feedUrl);

            // 验证 URL 格式和协议
            if (!Uri.TryCreate(feedUrl, UriKind.Absolute, out var uri))
            {
                return Result<Feed>.Failure("无效的 URL 格式");
            }

            if (uri.Scheme != "http" && uri.Scheme != "https")
            {
                return Result<Feed>.Failure("仅支持 HTTP/HTTPS 协议的订阅源");
            }

            // 检查是否已存在
            if (await _feedRepository.ExistsByUrlAsync(feedUrl))
            {
                return Result<Feed>.Failure("该订阅源已存在");
            }

            // 验证文件夹是否存在（如果指定）
            if (folderId.HasValue)
            {
                var folder = await _folderRepository.GetByIdAsync(folderId.Value);
                if (folder == null)
                {
                    return Result<Feed>.Failure("指定的文件夹不存在");
                }
            }

            // 获取并解析 Feed
            var parseResult = await _rssParser.FetchAndParseAsync(feedUrl, cancellationToken);
            if (parseResult.IsFailure)
            {
                return Result<Feed>.Failure($"解析订阅源失败: {parseResult.Error}");
            }

            var parsedFeed = parseResult.Value!;

            // 创建 Feed 实体
            var feed = new Feed
            {
                Id = Guid.NewGuid(),
                Title = parsedFeed.Title,
                FeedUrl = feedUrl,
                SiteUrl = parsedFeed.SiteUrl,
                Description = parsedFeed.Description,
                FaviconUrl = parsedFeed.ImageUrl,
                FolderId = folderId,
                IsEnabled = true,
                CreatedAt = DateTime.UtcNow,
                LastRefreshAttempt = DateTime.UtcNow,
                UnreadCount = parsedFeed.Articles.Count
            };

            // 保存 Feed
            await _feedRepository.AddAsync(feed);

            // 创建文章实体
            var articles = parsedFeed.Articles.Select(parsedArticle => new Article
            {
                Id = Guid.NewGuid(),
                FeedId = feed.Id,
                Title = parsedArticle.Title,
                Link = parsedArticle.Link,
                Author = parsedArticle.Author,
                PublishedAt = parsedArticle.PublishedAt ?? DateTime.UtcNow,
                Summary = parsedArticle.Summary,
                Content = parsedArticle.Content,
                UniqueId = parsedArticle.GetUniqueId(),
                ImageUrl = parsedArticle.ImageUrl,
                IsRead = false,
                IsStarred = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            // 批量保存文章
            if (articles.Any())
            {
                await _articleRepository.AddRangeAsync(articles);
            }

            stopwatch.Stop();
            _logger.LogInformation("添加订阅源成功: {FeedTitle}, 文章数: {ArticleCount}, 耗时: {Elapsed}ms",
                feed.Title, articles.Count, stopwatch.ElapsedMilliseconds);

            return Result<Feed>.Success(feed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加订阅源失败: {FeedUrl}", feedUrl);
            return Result<Feed>.Failure($"添加订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 删除订阅源
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    public async Task<Result<bool>> DeleteFeedAsync(Guid feedId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始删除订阅源: {FeedId}", feedId);

            // 检查订阅源是否存在
            var feed = await _feedRepository.GetByIdAsync(feedId);
            if (feed == null)
            {
                return Result<bool>.Failure("订阅源不存在");
            }

            // 删除关联的文章
            await _articleRepository.DeleteByFeedIdAsync(feedId);

            // 删除订阅源
            await _feedRepository.DeleteAsync(feedId);

            _logger.LogInformation("删除订阅源成功: {FeedTitle}", feed.Title);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除订阅源失败: {FeedId}", feedId);
            return Result<bool>.Failure($"删除订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 更新订阅源信息
    /// </summary>
    /// <param name="feed">要更新的订阅源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    public async Task<Result<Feed>> UpdateFeedAsync(Feed feed, CancellationToken cancellationToken = default)
    {
        // 参数验证
        if (feed == null)
        {
            return Result<Feed>.Failure("订阅源不能为空");
        }

        try
        {
            _logger.LogInformation("开始更新订阅源: {FeedId}", feed.Id);

            // 检查订阅源是否存在
            var existingFeed = await _feedRepository.GetByIdAsync(feed.Id);
            if (existingFeed == null)
            {
                return Result<Feed>.Failure("订阅源不存在");
            }

            // 更新属性
            existingFeed.Title = feed.Title;
            existingFeed.Description = feed.Description;
            existingFeed.IsEnabled = feed.IsEnabled;
            existingFeed.FolderId = feed.FolderId;
            existingFeed.UpdatedAt = DateTime.UtcNow;

            // 保存更新
            await _feedRepository.UpdateAsync(existingFeed);

            _logger.LogInformation("更新订阅源成功: {FeedTitle}", existingFeed.Title);
            return Result<Feed>.Success(existingFeed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新订阅源失败: {FeedId}", feed.Id);
            return Result<Feed>.Failure($"更新订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 刷新订阅源（获取新文章）
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新结果，包含更新后的 Feed</returns>
    public async Task<Result<Feed>> RefreshFeedAsync(Guid feedId, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("开始刷新订阅源: {FeedId}", feedId);

            // 获取订阅源
            var feed = await _feedRepository.GetByIdAsync(feedId);
            if (feed == null)
            {
                return Result<Feed>.Failure("订阅源不存在");
            }

            // 获取并解析 Feed
            var parseResult = await _rssParser.FetchAndParseAsync(feed.FeedUrl, cancellationToken);
            if (parseResult.IsFailure)
            {
                feed.LastError = parseResult.Error;
                feed.LastRefreshAttempt = DateTime.UtcNow;
                await _feedRepository.UpdateAsync(feed);
                return Result<Feed>.Failure($"刷新失败: {parseResult.Error}");
            }

            var parsedFeed = parseResult.Value!;

            // 获取现有文章的 UniqueId（优化：只获取 ID 而非完整实体）
            var existingIds = await _articleRepository.GetUniqueIdsByFeedIdAsync(feedId);

            // 筛选新文章
            var newArticles = parsedFeed.Articles
                .Where(a => !existingIds.Contains(a.GetUniqueId()))
                .Select(parsedArticle => new Article
                {
                    Id = Guid.NewGuid(),
                    FeedId = feed.Id,
                    Title = parsedArticle.Title,
                    Link = parsedArticle.Link,
                    Author = parsedArticle.Author,
                    PublishedAt = parsedArticle.PublishedAt ?? DateTime.UtcNow,
                    Summary = parsedArticle.Summary,
                    Content = parsedArticle.Content,
                    UniqueId = parsedArticle.GetUniqueId(),
                    ImageUrl = parsedArticle.ImageUrl,
                    IsRead = false,
                    IsStarred = false,
                    CreatedAt = DateTime.UtcNow
                })
                .ToList();

            // 保存新文章
            if (newArticles.Any())
            {
                await _articleRepository.AddRangeAsync(newArticles);
            }

            // 更新 Feed 信息
            feed.Title = parsedFeed.Title ?? feed.Title;
            feed.Description = parsedFeed.Description ?? feed.Description;
            feed.SiteUrl = parsedFeed.SiteUrl ?? feed.SiteUrl;
            feed.FaviconUrl = parsedFeed.ImageUrl ?? feed.FaviconUrl;
            feed.LastRefreshAttempt = DateTime.UtcNow;
            feed.LastError = null;
            feed.UnreadCount = await _articleRepository.GetUnreadCountAsync(feedId);

            await _feedRepository.UpdateAsync(feed);

            stopwatch.Stop();
            _logger.LogInformation("刷新订阅源成功: {FeedTitle}, 新文章数: {NewArticleCount}, 耗时: {Elapsed}ms",
                feed.Title, newArticles.Count, stopwatch.ElapsedMilliseconds);

            return Result<Feed>.Success(feed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新订阅源失败: {FeedId}", feedId);
            return Result<Feed>.Failure($"刷新订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 刷新所有订阅源
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新结果</returns>
    public async Task<Result<bool>> RefreshAllFeedsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始刷新所有订阅源");

            var feeds = await _feedRepository.GetEnabledAsync();
            var successCount = 0;
            var failCount = 0;
            var errors = new List<string>();

            // 使用 SemaphoreSlim 限制并发数量，避免同时请求过多订阅源
            var semaphore = new SemaphoreSlim(5); // 最多 5 个并发请求

            var tasks = feeds.Select(async feed =>
            {
                await semaphore.WaitAsync(cancellationToken);
                try
                {
                    var result = await RefreshFeedAsync(feed.Id, cancellationToken);
                    lock (errors)
                    {
                        if (result.IsSuccess)
                            successCount++;
                        else
                        {
                            failCount++;
                            errors.Add($"{feed.Title}: {result.Error}");
                        }
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);

            _logger.LogInformation("刷新所有订阅源完成: 成功 {SuccessCount}, 失败 {FailCount}", successCount, failCount);
            
            if (failCount > 0)
            {
                _logger.LogWarning("刷新失败的订阅源: {Errors}", string.Join("; ", errors.Take(5)));
            }
            
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新所有订阅源失败");
            return Result<bool>.Failure($"刷新所有订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取所有订阅源
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源列表</returns>
    public async Task<Result<IEnumerable<Feed>>> GetAllFeedsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var feeds = await _feedRepository.GetAllAsync();
            return Result<IEnumerable<Feed>>.Success(feeds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有订阅源失败");
            return Result<IEnumerable<Feed>>.Failure($"获取订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 根据文件夹获取订阅源
    /// </summary>
    /// <param name="folderId">文件夹 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源列表</returns>
    public async Task<Result<IEnumerable<Feed>>> GetFeedsByFolderAsync(Guid? folderId, CancellationToken cancellationToken = default)
    {
        try
        {
            var feeds = await _feedRepository.GetByFolderIdAsync(folderId);
            return Result<IEnumerable<Feed>>.Success(feeds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取文件夹订阅源失败: {FolderId}", folderId);
            return Result<IEnumerable<Feed>>.Failure($"获取订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 根据 ID 获取订阅源
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订阅源</returns>
    public async Task<Result<Feed?>> GetFeedByIdAsync(Guid feedId, CancellationToken cancellationToken = default)
    {
        try
        {
            var feed = await _feedRepository.GetByIdAsync(feedId);
            return Result<Feed?>.Success(feed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取订阅源失败: {FeedId}", feedId);
            return Result<Feed?>.Failure($"获取订阅源失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取订阅源的新文章
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>新文章列表</returns>
    public async Task<Result<IEnumerable<Article>>> GetNewArticlesAsync(Guid feedId, CancellationToken cancellationToken = default)
    {
        try
        {
            var articles = await _articleRepository.GetUnreadAsync(feedId);
            return Result<IEnumerable<Article>>.Success(articles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取新文章失败: {FeedId}", feedId);
            return Result<IEnumerable<Article>>.Failure($"获取新文章失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 导入 OPML 文件
    /// </summary>
    /// <param name="opmlContent">OPML 文件内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导入的订阅源数量</returns>
    public async Task<Result<int>> ImportOpmlAsync(string opmlContent, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始导入 OPML 文件");

            var feedUrls = ParseOpml(opmlContent);
            var importedCount = 0;
            var failedImports = new List<(string Url, string Error)>();

            foreach (var feedUrl in feedUrls)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                var result = await AddFeedAsync(feedUrl, null, cancellationToken);
                if (result.IsSuccess)
                {
                    importedCount++;
                }
                else
                {
                    failedImports.Add((feedUrl, result.Error ?? "未知错误"));
                    _logger.LogWarning("导入订阅源失败: {FeedUrl}, 原因: {Error}", feedUrl, result.Error);
                }
            }

            _logger.LogInformation("导入 OPML 完成: 成功 {ImportedCount}/{TotalCount}", importedCount, feedUrls.Count);
            
            if (failedImports.Count > 0)
            {
                _logger.LogWarning("导入失败的订阅源: {FailedCount} 个", failedImports.Count);
            }
            
            return Result<int>.Success(importedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导入 OPML 失败");
            return Result<int>.Failure($"导入 OPML 失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 导出 OPML 文件
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>OPML 文件内容</returns>
    public async Task<Result<string>> ExportOpmlAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始导出 OPML 文件");

            var feeds = await _feedRepository.GetAllAsync();
            var folders = await _folderRepository.GetAllAsync();

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<opml version=\"2.0\">");
            sb.AppendLine("  <head>");
            sb.AppendLine("    <title>NetNewsWire Windows Subscriptions</title>");
            sb.AppendLine($"    <dateCreated>{DateTime.UtcNow:R}</dateCreated>");
            sb.AppendLine("  </head>");
            sb.AppendLine("  <body>");

            // 按文件夹分组
            var feedsByFolder = feeds.GroupBy(f => f.FolderId);

            foreach (var group in feedsByFolder)
            {
                if (group.Key.HasValue)
                {
                    var folder = folders.FirstOrDefault(f => f.Id == group.Key.Value);
                    if (folder != null)
                    {
                        sb.AppendLine($"    <outline text=\"{EscapeXml(folder.Name)}\" title=\"{EscapeXml(folder.Name)}\">");
                        foreach (var feed in group)
                        {
                            sb.AppendLine($"      <outline type=\"rss\" text=\"{EscapeXml(feed.Title)}\" title=\"{EscapeXml(feed.Title)}\" xmlUrl=\"{EscapeXml(feed.FeedUrl)}\" htmlUrl=\"{EscapeXml(feed.SiteUrl ?? "")}\" />");
                        }
                        sb.AppendLine("    </outline>");
                    }
                }
                else
                {
                    foreach (var feed in group)
                    {
                        sb.AppendLine($"    <outline type=\"rss\" text=\"{EscapeXml(feed.Title)}\" title=\"{EscapeXml(feed.Title)}\" xmlUrl=\"{EscapeXml(feed.FeedUrl)}\" htmlUrl=\"{EscapeXml(feed.SiteUrl ?? "")}\" />");
                    }
                }
            }

            sb.AppendLine("  </body>");
            sb.AppendLine("</opml>");

            _logger.LogInformation("导出 OPML 完成: {FeedCount} 个订阅源", feeds.Count());
            return Result<string>.Success(sb.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导出 OPML 失败");
            return Result<string>.Failure($"导出 OPML 失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 标记订阅源所有文章为已读
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    public async Task<Result<bool>> MarkAllAsReadAsync(Guid feedId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("标记订阅源所有文章为已读: {FeedId}", feedId);

            await _articleRepository.MarkAllAsReadAsync(feedId);

            // 更新未读计数
            var feed = await _feedRepository.GetByIdAsync(feedId);
            if (feed != null)
            {
                feed.UnreadCount = 0;
                await _feedRepository.UpdateAsync(feed);
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记已读失败: {FeedId}", feedId);
            return Result<bool>.Failure($"标记已读失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 解析 OPML 文件内容
    /// </summary>
    /// <param name="opmlContent">OPML 内容</param>
    /// <returns>订阅源 URL 列表</returns>
    private List<string> ParseOpml(string opmlContent)
    {
        var feedUrls = new List<string>();

        try
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersFromEntities = 1024,
                MaxCharactersInDocument = 1024 * 1024
            };

            using var stringReader = new StringReader(opmlContent);
            using var reader = XmlReader.Create(stringReader, settings);
            
            var doc = new XmlDocument { XmlResolver = null };
            doc.Load(reader);

            var outlines = doc.SelectNodes("//outline[@xmlUrl]");
            if (outlines != null)
            {
                foreach (XmlNode outline in outlines)
                {
                    var xmlUrl = outline.Attributes?["xmlUrl"]?.Value;
                    if (!string.IsNullOrEmpty(xmlUrl))
                    {
                        feedUrls.Add(xmlUrl);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解析 OPML 文件失败");
        }

        return feedUrls;
    }

    /// <summary>
    /// 转义 XML 特殊字符
    /// </summary>
    /// <param name="value">原始字符串</param>
    /// <returns>转义后的字符串</returns>
    private static string EscapeXml(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}
