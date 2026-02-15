using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 图片缓存服务接口
/// 提供文章图片缓存功能
/// </summary>
public interface IImageCacheService
{
    /// <summary>
    /// 获取缓存的图片
    /// </summary>
    /// <param name="imageUrl">图片 URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>图片本地路径</returns>
    Task<Result<string?>> GetCachedImageAsync(string imageUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 下载并缓存图片
    /// </summary>
    /// <param name="imageUrl">图片 URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>缓存路径</returns>
    Task<Result<string>> DownloadAndCacheAsync(string imageUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 清除缓存
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清除的字节数</returns>
    Task<Result<long>> ClearCacheAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取缓存大小
    /// </summary>
    /// <returns>缓存大小（字节）</returns>
    Task<long> GetCacheSizeAsync();

    /// <summary>
    /// 预加载文章图片
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task PreloadArticleImagesAsync(Article article, CancellationToken cancellationToken = default);
}
