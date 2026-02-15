using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 图片缓存服务实现
/// 提供文章图片缓存功能
/// </summary>
public class ImageCacheService : IImageCacheService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ImageCacheService> _logger;
    private readonly string _cacheDirectory;
    private readonly long _maxCacheSize = 100 * 1024 * 1024; // 100 MB

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="httpClient">HTTP 客户端</param>
    /// <param name="logger">日志记录器</param>
    public ImageCacheService(
        HttpClient httpClient,
        ILogger<ImageCacheService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        _cacheDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetNewsWire",
            "ImageCache");
        
        // 确保缓存目录存在
        if (!Directory.Exists(_cacheDirectory))
        {
            Directory.CreateDirectory(_cacheDirectory);
        }
    }

    /// <summary>
    /// 获取缓存的图片
    /// </summary>
    /// <param name="imageUrl">图片 URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>图片本地路径</returns>
    public Task<Result<string?>> GetCachedImageAsync(string imageUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            var cachePath = GetCachePath(imageUrl);
            
            if (File.Exists(cachePath))
            {
                _logger.LogDebug("图片缓存命中: {Url}", imageUrl);
                return Task.FromResult(Result<string?>.Success(cachePath));
            }

            return Task.FromResult(Result<string?>.Success(null));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取缓存图片失败");
            return Task.FromResult(Result<string?>.Failure($"获取缓存失败: {ex.Message}", ex));
        }
    }

    /// <summary>
    /// 下载并缓存图片
    /// </summary>
    /// <param name="imageUrl">图片 URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>缓存路径</returns>
    public async Task<Result<string>> DownloadAndCacheAsync(string imageUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            var cachePath = GetCachePath(imageUrl);
            
            // 如果已缓存，直接返回
            if (File.Exists(cachePath))
            {
                return Result<string>.Success(cachePath);
            }

            _logger.LogInformation("下载图片: {Url}", imageUrl);

            // 下载图片
            using var response = await _httpClient.GetAsync(imageUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            // 检查内容类型
            var contentType = response.Content.Headers.ContentType?.MediaType;
            if (contentType == null || !contentType.StartsWith("image/"))
            {
                return Result<string>.Failure("URL 不是图片");
            }

            // 确定文件扩展名
            var extension = GetExtensionFromContentType(contentType) ?? ".jpg";
            var finalPath = Path.ChangeExtension(cachePath, extension);

            // 保存图片
            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var fileStream = File.Create(finalPath);
            await contentStream.CopyToAsync(fileStream, cancellationToken);

            _logger.LogInformation("图片缓存成功: {Path}", finalPath);
            
            // 检查缓存大小，必要时清理
            await CheckAndCleanCacheAsync();

            return Result<string>.Success(finalPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "下载图片失败: {Url}", imageUrl);
            return Result<string>.Failure($"下载失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 清除缓存
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清除的字节数</returns>
    public Task<Result<long>> ClearCacheAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("清除图片缓存");

            long clearedBytes = 0;
            
            if (Directory.Exists(_cacheDirectory))
            {
                var files = Directory.GetFiles(_cacheDirectory, "*", SearchOption.AllDirectories);
                
                foreach (var file in files)
                {
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        clearedBytes += fileInfo.Length;
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "删除缓存文件失败: {File}", file);
                    }
                }
            }

            _logger.LogInformation("图片缓存清除完成，释放 {Bytes} 字节", clearedBytes);
            return Task.FromResult(Result<long>.Success(clearedBytes));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清除图片缓存失败");
            return Task.FromResult(Result<long>.Failure($"清除失败: {ex.Message}", ex));
        }
    }

    /// <summary>
    /// 获取缓存大小
    /// </summary>
    /// <returns>缓存大小（字节）</returns>
    public Task<long> GetCacheSizeAsync()
    {
        try
        {
            if (!Directory.Exists(_cacheDirectory))
            {
                return Task.FromResult(0L);
            }

            var files = Directory.GetFiles(_cacheDirectory, "*", SearchOption.AllDirectories);
            var totalSize = files.Sum(f => new FileInfo(f).Length);
            
            return Task.FromResult(totalSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取缓存大小失败");
            return Task.FromResult(0L);
        }
    }

    /// <summary>
    /// 预加载文章图片
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task PreloadArticleImagesAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            var content = article.Content ?? article.Summary ?? string.Empty;
            
            // 提取图片 URL
            var imageUrls = ExtractImageUrls(content);
            
            _logger.LogInformation("预加载文章图片: {Count} 张", imageUrls.Count);

            foreach (var imageUrl in imageUrls)
            {
                try
                {
                    // 检查是否已缓存
                    var cachedResult = await GetCachedImageAsync(imageUrl, cancellationToken);
                    if (cachedResult.IsSuccess && cachedResult.Value != null)
                    {
                        continue;
                    }

                    // 下载并缓存
                    await DownloadAndCacheAsync(imageUrl, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "预加载图片失败: {Url}", imageUrl);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "预加载文章图片失败");
        }
    }

    /// <summary>
    /// 获取缓存路径
    /// </summary>
    /// <param name="imageUrl">图片 URL</param>
    /// <returns>缓存路径</returns>
    private string GetCachePath(string imageUrl)
    {
        // 使用 URL 的哈希值作为文件名
        var hash = ComputeHash(imageUrl);
        return Path.Combine(_cacheDirectory, hash);
    }

    /// <summary>
    /// 计算字符串的哈希值
    /// </summary>
    /// <param name="input">输入字符串</param>
    /// <returns>哈希值</returns>
    private static string ComputeHash(string input)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    /// <summary>
    /// 从内容类型获取文件扩展名
    /// </summary>
    /// <param name="contentType">内容类型</param>
    /// <returns>文件扩展名</returns>
    private static string? GetExtensionFromContentType(string contentType)
    {
        return contentType.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            "image/webp" => ".webp",
            "image/bmp" => ".bmp",
            "image/svg+xml" => ".svg",
            _ => null
        };
    }

    /// <summary>
    /// 从 HTML 内容中提取图片 URL
    /// </summary>
    /// <param name="html">HTML 内容</param>
    /// <returns>图片 URL 列表</returns>
    private static List<string> ExtractImageUrls(string html)
    {
        var urls = new List<string>();
        
        // 匹配 <img src="..."> 标签
        var imgRegex = new Regex(@"<img[^>]+src=""([^""]+)""[^>]*>", RegexOptions.IgnoreCase);
        var matches = imgRegex.Matches(html);
        
        foreach (Match match in matches)
        {
            if (match.Groups.Count > 1)
            {
                var url = match.Groups[1].Value;
                if (Uri.TryCreate(url, UriKind.Absolute, out _))
                {
                    urls.Add(url);
                }
            }
        }

        return urls;
    }

    /// <summary>
    /// 检查并清理缓存
    /// </summary>
    private async Task CheckAndCleanCacheAsync()
    {
        try
        {
            var cacheSize = await GetCacheSizeAsync();
            
            if (cacheSize > _maxCacheSize)
            {
                _logger.LogInformation("缓存超过限制，开始清理: {Size} > {Max}", cacheSize, _maxCacheSize);
                
                // 删除最旧的文件，直到缓存大小低于限制的 80%
                var targetSize = (long)(_maxCacheSize * 0.8);
                
                if (Directory.Exists(_cacheDirectory))
                {
                    var files = Directory.GetFiles(_cacheDirectory, "*", SearchOption.AllDirectories)
                        .Select(f => new FileInfo(f))
                        .OrderBy(f => f.LastAccessTime)
                        .ToList();

                    foreach (var file in files)
                    {
                        if (cacheSize <= targetSize)
                        {
                            break;
                        }

                        try
                        {
                            cacheSize -= file.Length;
                            file.Delete();
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "删除缓存文件失败: {File}", file.FullName);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理缓存失败");
        }
    }
}
