using Microsoft.Extensions.Logging;
using Moq;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Repositories.Interfaces;
using NetNewsWire.Windows.Services;
using NetNewsWire.Windows.Services.Interfaces;
using Xunit;

namespace NetNewsWire.Windows.Tests.Services;

/// <summary>
/// FeedService 单元测试
/// </summary>
public class FeedServiceTests
{
    private readonly Mock<IFeedRepository> _mockFeedRepository;
    private readonly Mock<IArticleRepository> _mockArticleRepository;
    private readonly Mock<IFolderRepository> _mockFolderRepository;
    private readonly Mock<IRssParser> _mockRssParser;
    private readonly Mock<ILogger<FeedService>> _mockLogger;
    private readonly FeedService _service;

    public FeedServiceTests()
    {
        _mockFeedRepository = new Mock<IFeedRepository>();
        _mockArticleRepository = new Mock<IArticleRepository>();
        _mockFolderRepository = new Mock<IFolderRepository>();
        _mockRssParser = new Mock<IRssParser>();
        _mockLogger = new Mock<ILogger<FeedService>>();

        _service = new FeedService(
            _mockFeedRepository.Object,
            _mockArticleRepository.Object,
            _mockFolderRepository.Object,
            _mockRssParser.Object,
            _mockLogger.Object);
    }

    #region AddFeedAsync Tests

    [Fact]
    public async Task AddFeedAsync_WithValidUrl_ReturnsSuccess()
    {
        // Arrange
        var feedUrl = "https://example.com/feed.xml";
        var parsedFeed = new ParsedFeed
        {
            Title = "Test Feed",
            SiteUrl = "https://example.com",
            Description = "Test Description",
            Articles = new List<ParsedArticle>
            {
                new() { Title = "Article 1", Link = "https://example.com/1" }
            }
        };

        _mockFeedRepository.Setup(r => r.ExistsByUrlAsync(feedUrl)).ReturnsAsync(false);
        _mockRssParser.Setup(p => p.FetchAndParseAsync(feedUrl, default))
            .ReturnsAsync(Result<ParsedFeed>.Success(parsedFeed));

        // Act
        var result = await _service.AddFeedAsync(feedUrl);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Test Feed", result.Value.Title);
        Assert.Equal(feedUrl, result.Value.FeedUrl);
        
        _mockFeedRepository.Verify(r => r.AddAsync(It.IsAny<Feed>()), Times.Once);
        _mockArticleRepository.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<Article>>()), Times.Once);
    }

    [Fact]
    public async Task AddFeedAsync_WithEmptyUrl_ReturnsFailure()
    {
        // Act
        var result = await _service.AddFeedAsync("");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("订阅源 URL 不能为空", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WithNullUrl_ReturnsFailure()
    {
        // Act
        var result = await _service.AddFeedAsync(null!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("订阅源 URL 不能为空", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WithInvalidUrlFormat_ReturnsFailure()
    {
        // Act
        var result = await _service.AddFeedAsync("not-a-valid-url");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("无效的 URL 格式", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WithFileProtocol_ReturnsFailure()
    {
        // Act
        var result = await _service.AddFeedAsync("file:///etc/passwd");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("仅支持 HTTP/HTTPS 协议的订阅源", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WithJavascriptProtocol_ReturnsFailure()
    {
        // Act
        var result = await _service.AddFeedAsync("javascript:alert(1)");

        // Assert
        Assert.True(result.IsFailure);
        // javascript: is a valid URL format but not HTTP/HTTPS
        Assert.Equal("仅支持 HTTP/HTTPS 协议的订阅源", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WithExistingUrl_ReturnsFailure()
    {
        // Arrange
        var feedUrl = "https://example.com/feed.xml";
        _mockFeedRepository.Setup(r => r.ExistsByUrlAsync(feedUrl)).ReturnsAsync(true);

        // Act
        var result = await _service.AddFeedAsync(feedUrl);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("该订阅源已存在", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WithNonExistentFolder_ReturnsFailure()
    {
        // Arrange
        var feedUrl = "https://example.com/feed.xml";
        var folderId = Guid.NewGuid();

        _mockFeedRepository.Setup(r => r.ExistsByUrlAsync(feedUrl)).ReturnsAsync(false);
        _mockFolderRepository.Setup(r => r.GetByIdAsync(folderId)).ReturnsAsync((Folder?)null);

        // Act
        var result = await _service.AddFeedAsync(feedUrl, folderId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("指定的文件夹不存在", result.Error);
    }

    [Fact]
    public async Task AddFeedAsync_WhenParserFails_ReturnsFailure()
    {
        // Arrange
        var feedUrl = "https://example.com/feed.xml";
        _mockFeedRepository.Setup(r => r.ExistsByUrlAsync(feedUrl)).ReturnsAsync(false);
        _mockRssParser.Setup(p => p.FetchAndParseAsync(feedUrl, default))
            .ReturnsAsync(Result<ParsedFeed>.Failure("无法访问订阅源"));

        // Act
        var result = await _service.AddFeedAsync(feedUrl);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains("解析订阅源失败", result.Error);
    }

    #endregion

    #region DeleteFeedAsync Tests

    [Fact]
    public async Task DeleteFeedAsync_WithExistingFeed_ReturnsSuccess()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test Feed" };

        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(feed);

        // Act
        var result = await _service.DeleteFeedAsync(feedId);

        // Assert
        Assert.True(result.IsSuccess);
        _mockArticleRepository.Verify(r => r.DeleteByFeedIdAsync(feedId), Times.Once);
        _mockFeedRepository.Verify(r => r.DeleteAsync(feedId), Times.Once);
    }

    [Fact]
    public async Task DeleteFeedAsync_WithNonExistentFeed_ReturnsFailure()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync((Feed?)null);

        // Act
        var result = await _service.DeleteFeedAsync(feedId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("订阅源不存在", result.Error);
    }

    #endregion

    #region UpdateFeedAsync Tests

    [Fact]
    public async Task UpdateFeedAsync_WithValidFeed_ReturnsSuccess()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var existingFeed = new Feed { Id = feedId, Title = "Old Title" };
        var updatedFeed = new Feed { Id = feedId, Title = "New Title", Description = "New Description", IsEnabled = true };

        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(existingFeed);

        // Act
        var result = await _service.UpdateFeedAsync(updatedFeed);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("New Title", existingFeed.Title);
        _mockFeedRepository.Verify(r => r.UpdateAsync(existingFeed), Times.Once);
    }

    [Fact]
    public async Task UpdateFeedAsync_WithNullFeed_ReturnsFailure()
    {
        // Act
        var result = await _service.UpdateFeedAsync(null!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("订阅源不能为空", result.Error);
    }

    [Fact]
    public async Task UpdateFeedAsync_WithNonExistentFeed_ReturnsFailure()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test" };
        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync((Feed?)null);

        // Act
        var result = await _service.UpdateFeedAsync(feed);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("订阅源不存在", result.Error);
    }

    #endregion

    #region RefreshFeedAsync Tests

    [Fact]
    public async Task RefreshFeedAsync_WithNewArticles_ReturnsSuccess()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test Feed", FeedUrl = "https://example.com/feed.xml" };
        var parsedFeed = new ParsedFeed
        {
            Title = "Updated Feed",
            Articles = new List<ParsedArticle>
            {
                new() { Title = "New Article", Link = "https://example.com/new", PublishedAt = DateTime.UtcNow }
            }
        };

        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(feed);
        _mockRssParser.Setup(p => p.FetchAndParseAsync(feed.FeedUrl, default))
            .ReturnsAsync(Result<ParsedFeed>.Success(parsedFeed));
        _mockArticleRepository.Setup(r => r.GetUniqueIdsByFeedIdAsync(feedId))
            .ReturnsAsync(new HashSet<string>());
        _mockArticleRepository.Setup(r => r.GetUnreadCountAsync(feedId)).ReturnsAsync(1);

        // Act
        var result = await _service.RefreshFeedAsync(feedId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Updated Feed", result.Value.Title);
        _mockArticleRepository.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<Article>>()), Times.Once);
    }

    [Fact]
    public async Task RefreshFeedAsync_WithNonExistentFeed_ReturnsFailure()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync((Feed?)null);

        // Act
        var result = await _service.RefreshFeedAsync(feedId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("订阅源不存在", result.Error);
    }

    [Fact]
    public async Task RefreshFeedAsync_WhenParserFails_UpdatesLastError()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test Feed", FeedUrl = "https://example.com/feed.xml" };

        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(feed);
        _mockRssParser.Setup(p => p.FetchAndParseAsync(feed.FeedUrl, default))
            .ReturnsAsync(Result<ParsedFeed>.Failure("Network error"));

        // Act
        var result = await _service.RefreshFeedAsync(feedId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains("刷新失败", result.Error);
        _mockFeedRepository.Verify(r => r.UpdateAsync(It.Is<Feed>(f => f.LastError == "Network error")), Times.Once);
    }

    [Fact]
    public async Task RefreshFeedAsync_WithExistingArticles_DoesNotAddDuplicates()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test Feed", FeedUrl = "https://example.com/feed.xml" };
        var existingLink = "https://example.com/existing";
        var parsedFeed = new ParsedFeed
        {
            Title = "Test Feed",
            Articles = new List<ParsedArticle>
            {
                new() { Title = "Existing Article", Link = existingLink }
            }
        };

        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(feed);
        _mockRssParser.Setup(p => p.FetchAndParseAsync(feed.FeedUrl, default))
            .ReturnsAsync(Result<ParsedFeed>.Success(parsedFeed));
        // GetUniqueId() returns Link if UniqueId is not set
        _mockArticleRepository.Setup(r => r.GetUniqueIdsByFeedIdAsync(feedId))
            .ReturnsAsync(new HashSet<string> { existingLink });
        _mockArticleRepository.Setup(r => r.GetUnreadCountAsync(feedId)).ReturnsAsync(0);

        // Act
        var result = await _service.RefreshFeedAsync(feedId);

        // Assert
        Assert.True(result.IsSuccess);
        _mockArticleRepository.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<Article>>()), Times.Never);
    }

    #endregion

    #region GetAllFeedsAsync Tests

    [Fact]
    public async Task GetAllFeedsAsync_ReturnsAllFeeds()
    {
        // Arrange
        var feeds = new List<Feed>
        {
            new() { Id = Guid.NewGuid(), Title = "Feed 1" },
            new() { Id = Guid.NewGuid(), Title = "Feed 2" }
        };
        _mockFeedRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(feeds);

        // Act
        var result = await _service.GetAllFeedsAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Count());
    }

    #endregion

    #region GetFeedByIdAsync Tests

    [Fact]
    public async Task GetFeedByIdAsync_WithExistingId_ReturnsFeed()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test Feed" };
        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(feed);

        // Act
        var result = await _service.GetFeedByIdAsync(feedId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(feedId, result.Value.Id);
    }

    [Fact]
    public async Task GetFeedByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync((Feed?)null);

        // Act
        var result = await _service.GetFeedByIdAsync(feedId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    #endregion

    #region MarkAllAsReadAsync Tests

    [Fact]
    public async Task MarkAllAsReadAsync_WithExistingFeed_ReturnsSuccess()
    {
        // Arrange
        var feedId = Guid.NewGuid();
        var feed = new Feed { Id = feedId, Title = "Test Feed", UnreadCount = 5 };

        _mockArticleRepository.Setup(r => r.MarkAllAsReadAsync(feedId)).Returns(Task.CompletedTask);
        _mockFeedRepository.Setup(r => r.GetByIdAsync(feedId)).ReturnsAsync(feed);

        // Act
        var result = await _service.MarkAllAsReadAsync(feedId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, feed.UnreadCount);
        _mockFeedRepository.Verify(r => r.UpdateAsync(feed), Times.Once);
    }

    #endregion

    #region ImportOpmlAsync Tests

    [Fact]
    public async Task ImportOpmlAsync_WithValidOpml_ReturnsSuccess()
    {
        // Arrange
        var opmlContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<opml version=""2.0"">
  <body>
    <outline type=""rss"" xmlUrl=""https://example.com/feed1.xml"" />
    <outline type=""rss"" xmlUrl=""https://example.com/feed2.xml"" />
  </body>
</opml>";

        var parsedFeed = new ParsedFeed
        {
            Title = "Test Feed",
            Articles = new List<ParsedArticle>()
        };

        _mockFeedRepository.Setup(r => r.ExistsByUrlAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockRssParser.Setup(p => p.FetchAndParseAsync(It.IsAny<string>(), default))
            .ReturnsAsync(Result<ParsedFeed>.Success(parsedFeed));

        // Act
        var result = await _service.ImportOpmlAsync(opmlContent);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value);
    }

    [Fact]
    public async Task ImportOpmlAsync_WithInvalidXml_ReturnsEmptyList()
    {
        // Arrange
        var invalidOpml = "not valid xml";

        // Act
        var result = await _service.ImportOpmlAsync(invalidOpml);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    #endregion
}
