using System.Text;
using System.Web;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 分享服务实现
/// 提供文章分享功能
/// </summary>
public class ShareService : IShareService
{
    private readonly ILogger<ShareService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="logger">日志记录器</param>
    public ShareService(ILogger<ShareService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 分享文章链接
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    public async Task<Result<bool>> ShareLinkAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(article.Link))
            {
                return Result<bool>.Failure("文章没有链接");
            }

            var title = article.Title ?? "分享文章";
            var text = $"{title}\n{article.Link}";
            
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Text = text,
                Title = "分享文章"
            });

            _logger.LogInformation("分享文章链接成功: {Title}", article.Title);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "分享文章链接失败");
            return Result<bool>.Failure($"分享失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 分享文章内容
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    public async Task<Result<bool>> ShareContentAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine(article.Title ?? "无标题");
            sb.AppendLine();
            
            if (!string.IsNullOrEmpty(article.Author))
            {
                sb.AppendLine($"作者: {article.Author}");
            }
            
            if (article.PublishedAt.HasValue)
            {
                sb.AppendLine($"发布时间: {article.PublishedAt.Value:yyyy-MM-dd HH:mm}");
            }
            
            sb.AppendLine();
            
            // 移除 HTML 标签，获取纯文本
            var content = StripHtml(article.Content ?? article.Summary ?? "");
            sb.AppendLine(content);
            
            if (!string.IsNullOrEmpty(article.Link))
            {
                sb.AppendLine();
                sb.AppendLine($"原文链接: {article.Link}");
            }

            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Text = sb.ToString(),
                Title = "分享文章内容"
            });

            _logger.LogInformation("分享文章内容成功: {Title}", article.Title);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "分享文章内容失败");
            return Result<bool>.Failure($"分享失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 复制文章链接到剪贴板
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>复制结果</returns>
    public async Task<Result<bool>> CopyLinkAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(article.Link))
            {
                return Result<bool>.Failure("文章没有链接");
            }

            await Clipboard.Default.SetTextAsync(article.Link);
            
            _logger.LogInformation("复制文章链接成功: {Link}", article.Link);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "复制文章链接失败");
            return Result<bool>.Failure($"复制失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 通过邮件分享
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    public async Task<Result<bool>> ShareViaEmailAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            var subject = HttpUtility.UrlEncode(article.Title ?? "分享文章");
            var body = HttpUtility.UrlEncode(BuildEmailBody(article));
            var mailtoUri = $"mailto:?subject={subject}&body={body}";

            var uri = new Uri(mailtoUri);
            await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);

            _logger.LogInformation("通过邮件分享文章成功: {Title}", article.Title);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "通过邮件分享文章失败");
            return Result<bool>.Failure($"分享失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 分享到 Twitter
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分享结果</returns>
    public async Task<Result<bool>> ShareToTwitterAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(article.Link))
            {
                return Result<bool>.Failure("文章没有链接");
            }

            var text = HttpUtility.UrlEncode($"{article.Title} {article.Link}");
            var twitterUri = $"https://twitter.com/intent/tweet?text={text}";

            var uri = new Uri(twitterUri);
            await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);

            _logger.LogInformation("分享到 Twitter 成功: {Title}", article.Title);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "分享到 Twitter 失败");
            return Result<bool>.Failure($"分享失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 构建邮件正文
    /// </summary>
    /// <param name="article">文章</param>
    /// <returns>邮件正文</returns>
    private string BuildEmailBody(Article article)
    {
        var sb = new StringBuilder();
        sb.AppendLine(article.Title ?? "无标题");
        sb.AppendLine();

        if (!string.IsNullOrEmpty(article.Author))
        {
            sb.AppendLine($"作者: {article.Author}");
        }

        if (article.PublishedAt.HasValue)
        {
            sb.AppendLine($"发布时间: {article.PublishedAt.Value:yyyy-MM-dd HH:mm}");
        }

        sb.AppendLine();

        if (!string.IsNullOrEmpty(article.Link))
        {
            sb.AppendLine($"阅读原文: {article.Link}");
        }

        return sb.ToString();
    }

    /// <summary>
    /// 移除 HTML 标签
    /// </summary>
    /// <param name="html">HTML 内容</param>
    /// <returns>纯文本</returns>
    private string StripHtml(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        // 移除 HTML 标签
        var result = System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", " ");
        
        // 解码 HTML 实体
        result = HttpUtility.HtmlDecode(result);
        
        // 移除多余空白
        result = System.Text.RegularExpressions.Regex.Replace(result, @"\s+", " ").Trim();
        
        // 限制长度
        if (result.Length > 1000)
        {
            result = result.Substring(0, 1000) + "...";
        }

        return result;
    }
}
