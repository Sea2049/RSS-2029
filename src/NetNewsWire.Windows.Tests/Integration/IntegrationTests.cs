using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Repositories;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services;
using NetNewsWire.Windows.Services.Interfaces;
using System.Xml.Linq;
using Xunit;

namespace NetNewsWire.Windows.Tests.Integration;

/// <summary>
/// 集成测试 - 测试完整的功能流程
/// </summary>
public class IntegrationTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;
    private readonly IFeedRepository _feedRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly IFolderRepository _folderRepository;
    private readonly IRssParser _rssParser;
    private readonly FeedService _feedService;
    private readonly FolderService _folderService;

    public IntegrationTests()
    {
        // 使用内存数据库进行测试
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AppDbContext(options);
        
        // 同步等待数据库创建完成
        _dbContext.Database.EnsureCreatedAsync().GetAwaiter().GetResult();

        _feedRepository = new FeedRepository(_dbContext, NullLogger<FeedRepository>.Instance);
        _articleRepository = new ArticleRepository(_dbContext, NullLogger<ArticleRepository>.Instance);
        _folderRepository = new FolderRepository(_dbContext, NullLogger<FolderRepository>.Instance);
        _rssParser = new MockRssParser();
        
        _feedService = new FeedService(
            _feedRepository,
            _articleRepository,
            _folderRepository,
            _rssParser,
            NullLogger<FeedService>.Instance);

        _folderService = new FolderService(
            _folderRepository, 
            _feedRepository,
            NullLogger<FolderService>.Instance);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    #region 数据库操作测试

    /// <summary>
    /// 测试数据库创建和表结构
    /// </summary>
    [Fact]
    public async Task Database_ShouldCreateTables_WhenInitialized()
    {
        // 验证表是否存在
        var feeds = await _dbContext.Feeds.CountAsync();
        var articles = await _dbContext.Articles.CountAsync();
        var folders = await _dbContext.Folders.CountAsync();
        var memories = await _dbContext.Memories.CountAsync();

        Assert.Equal(0, feeds);
        Assert.Equal(0, articles);
        Assert.Equal(0, folders);
        Assert.Equal(0, memories);
    }

    /// <summary>
    /// 测试添加订阅源到数据库
    /// </summary>
    [Fact]
    public async Task FeedRepository_ShouldAddFeed_WhenValid()
    {
        // 安排
        var feed = new Feed
        {
            Id = Guid.NewGuid(),
            Title = "Test Feed",
            FeedUrl = "https://example.com/feed.xml",
            SiteUrl = "https://example.com",
            Description = "Test Description",
            IsEnabled = true
        };

        // 执行
        await _feedRepository.AddAsync(feed);
        var result = await _feedRepository.GetByIdAsync(feed.Id);

        // 断言
        Assert.NotNull(result);
        Assert.Equal("Test Feed", result.Title);
        Assert.Equal("https://example.com/feed.xml", result.FeedUrl);
    }

    /// <summary>
    /// 测试添加文章到数据库
    /// </summary>
    [Fact]
    public async Task ArticleRepository_ShouldAddArticle_WhenValid()
    {
        // 安排
        var feedId = Guid.NewGuid();
        var feed = new Feed
        {
            Id = feedId,
            Title = "Test Feed",
            FeedUrl = "https://example.com/feed.xml",
            SiteUrl = "https://example.com"
        };
        await _feedRepository.AddAsync(feed);

        var article = new Article
        {
            Id = Guid.NewGuid(),
            FeedId = feedId,
            Title = "Test Article",
            Link = "https://example.com/article/1",
            Content = "Article content",
            IsRead = false,
            IsStarred = false
        };

        // 执行
        await _articleRepository.AddAsync(article);
        var result = await _articleRepository.GetByIdAsync(article.Id);

        // 断言
        Assert.NotNull(result);
        Assert.Equal("Test Article", result.Title);
        Assert.Equal(feedId, result.FeedId);
    }

    /// <summary>
    /// 测试文件夹创建
    /// </summary>
    [Fact]
    public async Task FolderRepository_ShouldAddFolder_WhenValid()
    {
        // 安排
        var folder = new Folder
        {
            Id = Guid.NewGuid(),
            Name = "Technology",
            SortOrder = 0
        };

        // 执行
        await _folderRepository.AddAsync(folder);
        var result = await _folderRepository.GetByIdAsync(folder.Id);

        // 断言
        Assert.NotNull(result);
        Assert.Equal("Technology", result.Name);
    }

    /// <summary>
    /// 测试文件夹与订阅源的关系
    /// </summary>
    [Fact]
    public async Task Folder_ShouldContainFeeds_WhenFeedsAdded()
    {
        // 安排
        var folderId = Guid.NewGuid();
        var folder = new Folder
        {
            Id = folderId,
            Name = "Technology",
            SortOrder = 0
        };
        await _folderRepository.AddAsync(folder);

        var feed = new Feed
        {
            Id = Guid.NewGuid(),
            Title = "Tech Feed",
            FeedUrl = "https://tech.example.com/feed.xml",
            SiteUrl = "https://tech.example.com",
            FolderId = folderId
        };
        await _feedRepository.AddAsync(feed);

        // 执行
        var result = await _folderRepository.GetByIdAsync(folderId);

        // 断言
        Assert.NotNull(result);
        var feeds = await _feedRepository.GetByFolderIdAsync(folderId);
        Assert.Single(feeds);
        Assert.Equal("Tech Feed", feeds.First().Title);
    }

    #endregion

    #region OPML 导入测试

    /// <summary>
    /// 测试 OPML 解析
    /// </summary>
    [Fact]
    public void OpmlParser_ShouldExtractFeedUrls_WhenValidOpml()
    {
        // 安排
        var opmlContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<opml version=""2.0"">
  <head>
    <title>Blog Feeds</title>
  </head>
  <body>
    <outline text=""Blogs"" title=""Blogs"">
      <outline type=""rss"" text=""simonwillison.net"" title=""simonwillison.net"" xmlUrl=""https://simonwillison.net/atom/everything/"" htmlUrl=""https://simonwillison.net""/>
      <outline type=""rss"" text=""daringfireball.net"" title=""daringfireball.net"" xmlUrl=""https://daringfireball.net/feeds/main"" htmlUrl=""https://daringfireball.net""/>
      <outline type=""rss"" text=""overreacted.io"" title=""overreacted.io"" xmlUrl=""https://overreacted.io/rss.xml"" htmlUrl=""https://overreacted.io""/>
    </outline>
  </body>
</opml>";

        // 执行
        var feedUrls = ParseOpml(opmlContent);

        // 断言
        Assert.Equal(3, feedUrls.Count);
        Assert.Contains(("https://simonwillison.net/atom/everything/", "simonwillison.net"), feedUrls);
        Assert.Contains(("https://daringfireball.net/feeds/main", "daringfireball.net"), feedUrls);
        Assert.Contains(("https://overreacted.io/rss.xml", "overreacted.io"), feedUrls);
    }

    /// <summary>
    /// 测试 OPML 导入到数据库
    /// </summary>
    [Fact]
    public async Task FeedService_ShouldImportOpml_WhenValidOpml()
    {
        // 安排
        var opmlContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<opml version=""2.0"">
  <body>
    <outline type=""rss"" xmlUrl=""https://test1.com/feed.xml"" />
    <outline type=""rss"" xmlUrl=""https://test2.com/feed.xml"" />
  </body>
</opml>";

        // 执行
        var result = await _feedService.ImportOpmlAsync(opmlContent);

        // 断言
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value);
    }

    /// <summary>
    /// 解析 OPML 文件提取订阅源 URL
    /// </summary>
    private List<(string Url, string Title)> ParseOpml(string opmlContent)
    {
        var feeds = new List<(string Url, string Title)>();
        
        try
        {
            var doc = XDocument.Parse(opmlContent);
            var outlines = doc.Descendants("outline")
                .Where(o => (string?)o.Attribute("type") == "rss" && o.Attribute("xmlUrl") != null);

            foreach (var outline in outlines)
            {
                var url = (string?)outline.Attribute("xmlUrl");
                var title = (string?)outline.Attribute("title") ?? (string?)outline.Attribute("text") ?? url ?? "";
                if (!string.IsNullOrEmpty(url))
                {
                    feeds.Add((url, title));
                }
            }
        }
        catch
        {
            // 解析失败返回空列表
        }

        return feeds;
    }

    #endregion

    #region RSS 解析测试

    /// <summary>
    /// 测试 RSS 解析器
    /// </summary>
    [Fact]
    public async Task RssParser_ShouldParseFeed_WhenValidRss()
    {
        // 安排
        var feedUrl = "https://example.com/feed.xml";

        // 执行
        var result = await _rssParser.FetchAndParseAsync(feedUrl);

        // 断言
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Mock Feed", result.Value.Title);
        Assert.NotEmpty(result.Value.Articles);
    }

    /// <summary>
    /// 测试添加订阅源并获取文章
    /// </summary>
    [Fact]
    public async Task FeedService_ShouldAddFeedWithArticles_WhenValidUrl()
    {
        // 安排
        var feedUrl = "https://example.com/feed.xml";

        // 执行
        var result = await _feedService.AddFeedAsync(feedUrl);

        // 断言
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Mock Feed", result.Value.Title);

        // 验证文章已添加
        var articles = await _articleRepository.GetByFeedIdAsync(result.Value.Id);
        Assert.NotEmpty(articles);
    }

    #endregion

    #region 文章操作测试

    /// <summary>
    /// 测试标记文章为已读
    /// </summary>
    [Fact]
    public async Task ArticleRepository_ShouldMarkAsRead_WhenArticleExists()
    {
        // 安排
        var feedId = Guid.NewGuid();
        var feed = new Feed
        {
            Id = feedId,
            Title = "Test Feed",
            FeedUrl = "https://example.com/feed.xml",
            SiteUrl = "https://example.com",
            UnreadCount = 1
        };
        await _feedRepository.AddAsync(feed);

        var articleId = Guid.NewGuid();
        var article = new Article
        {
            Id = articleId,
            FeedId = feedId,
            Title = "Test Article",
            Link = "https://example.com/article/1",
            IsRead = false
        };
        await _articleRepository.AddAsync(article);

        // 执行
        await _articleRepository.MarkAsReadAsync(articleId);
        var result = await _articleRepository.GetByIdAsync(articleId);

        // 断言
        Assert.NotNull(result);
        Assert.True(result.IsRead);
    }

    /// <summary>
    /// 测试标记文章为收藏
    /// </summary>
    [Fact]
    public async Task ArticleRepository_ShouldSetStarred_WhenArticleExists()
    {
        // 安排
        var feedId = Guid.NewGuid();
        var feed = new Feed
        {
            Id = feedId,
            Title = "Test Feed",
            FeedUrl = "https://example.com/feed.xml",
            SiteUrl = "https://example.com"
        };
        await _feedRepository.AddAsync(feed);

        var articleId = Guid.NewGuid();
        var article = new Article
        {
            Id = articleId,
            FeedId = feedId,
            Title = "Test Article",
            Link = "https://example.com/article/1",
            IsStarred = false
        };
        await _articleRepository.AddAsync(article);

        // 执行
        await _articleRepository.SetStarredAsync(articleId, true);
        var result = await _articleRepository.GetByIdAsync(articleId);

        // 断言
        Assert.NotNull(result);
        Assert.True(result.IsStarred);
    }

    /// <summary>
    /// 测试获取未读文章
    /// </summary>
    [Fact]
    public async Task ArticleRepository_ShouldGetUnreadArticles_WhenArticlesExist()
    {
        // 安排
        var feedId = Guid.NewGuid();
        var feed = new Feed
        {
            Id = feedId,
            Title = "Test Feed",
            FeedUrl = "https://example.com/feed.xml",
            SiteUrl = "https://example.com"
        };
        await _feedRepository.AddAsync(feed);

        var articles = new[]
        {
            new Article { Id = Guid.NewGuid(), FeedId = feedId, Title = "Article 1", Link = "https://example.com/1", IsRead = false },
            new Article { Id = Guid.NewGuid(), FeedId = feedId, Title = "Article 2", Link = "https://example.com/2", IsRead = true },
            new Article { Id = Guid.NewGuid(), FeedId = feedId, Title = "Article 3", Link = "https://example.com/3", IsRead = false }
        };

        await _articleRepository.AddRangeAsync(articles);

        // 执行
        var result = await _articleRepository.GetUnreadAsync(feedId);

        // 断言
        Assert.Equal(2, result.Count());
    }

    /// <summary>
    /// 测试获取收藏文章
    /// </summary>
    [Fact]
    public async Task ArticleRepository_ShouldGetStarredArticles_WhenArticlesExist()
    {
        // 安排
        var feedId = Guid.NewGuid();
        var feed = new Feed
        {
            Id = feedId,
            Title = "Test Feed",
            FeedUrl = "https://example.com/feed.xml",
            SiteUrl = "https://example.com"
        };
        await _feedRepository.AddAsync(feed);

        var articles = new[]
        {
            new Article { Id = Guid.NewGuid(), FeedId = feedId, Title = "Article 1", Link = "https://example.com/1", IsStarred = true },
            new Article { Id = Guid.NewGuid(), FeedId = feedId, Title = "Article 2", Link = "https://example.com/2", IsStarred = false },
            new Article { Id = Guid.NewGuid(), FeedId = feedId, Title = "Article 3", Link = "https://example.com/3", IsStarred = true }
        };

        await _articleRepository.AddRangeAsync(articles);

        // 执行
        var result = await _articleRepository.GetStarredAsync();

        // 断言
        Assert.Equal(2, result.Count());
    }

    #endregion

    #region 文件夹服务测试

    /// <summary>
    /// 测试创建文件夹
    /// </summary>
    [Fact]
    public async Task FolderService_ShouldCreateFolder_WhenValidName()
    {
        // 执行
        var result = await _folderService.CreateFolderAsync("Technology");

        // 断言
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Technology", result.Value.Name);
    }

    /// <summary>
    /// 测试重命名文件夹
    /// </summary>
    [Fact]
    public async Task FolderService_ShouldRenameFolder_WhenValid()
    {
        // 安排
        var createResult = await _folderService.CreateFolderAsync("Old Name");
        Assert.True(createResult.IsSuccess, $"创建文件夹失败: {createResult.Error}");
        var folderId = createResult.Value!.Id;

        // 执行
        var result = await _folderService.RenameFolderAsync(folderId, "New Name");

        // 断言
        Assert.True(result.IsSuccess, $"重命名失败: {result.Error}");
        Assert.Equal("New Name", result.Value!.Name);
    }

    /// <summary>
    /// 测试删除文件夹
    /// </summary>
    [Fact]
    public async Task FolderService_ShouldDeleteFolder_WhenValid()
    {
        // 安排
        var createResult = await _folderService.CreateFolderAsync("To Delete");
        Assert.True(createResult.IsSuccess, $"创建文件夹失败: {createResult.Error}");
        var folderId = createResult.Value!.Id;

        // 执行
        var result = await _folderService.DeleteFolderAsync(folderId);

        // 断言
        Assert.True(result.IsSuccess, $"删除失败: {result.Error}");
        
        var folder = await _folderRepository.GetByIdAsync(folderId);
        Assert.Null(folder);
    }

    #endregion
}

/// <summary>
/// 模拟 RSS 解析器用于测试
/// </summary>
public class MockRssParser : IRssParser
{
    public Task<Result<ParsedFeed>> FetchAndParseAsync(string url, CancellationToken cancellationToken = default)
    {
        var feed = new ParsedFeed
        {
            Title = "Mock Feed",
            SiteUrl = "https://example.com",
            Description = "Mock feed for testing",
            Articles = new List<ParsedArticle>
            {
                new() { Title = "Article 1", Link = "https://example.com/1", Content = "Content 1", PublishedAt = DateTime.UtcNow },
                new() { Title = "Article 2", Link = "https://example.com/2", Content = "Content 2", PublishedAt = DateTime.UtcNow }
            }
        };

        return Task.FromResult(Result<ParsedFeed>.Success(feed));
    }

    public Result<ParsedFeed> Parse(string content, string? contentType = null)
    {
        var feed = new ParsedFeed
        {
            Title = "Mock Feed",
            Articles = new List<ParsedArticle>()
        };

        return Result<ParsedFeed>.Success(feed);
    }

    public FeedFormat DetectFormat(string content, string? contentType = null)
    {
        return FeedFormat.Rss20;
    }

    public Task<Result<bool>> ValidateFeedUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Result<bool>.Success(true));
    }
}
