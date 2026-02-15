using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows;

/// <summary>
/// 全屏文章阅读页面
/// 提供沉浸式阅读体验
/// </summary>
public partial class ArticleFullScreenPage : ContentPage
{
    private readonly Article _article;
    private readonly string? _translatedContent;
    private readonly ITranslationService? _translationService;
    private string? _originalContent;
    private bool _isShowingTranslation;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="article">要显示的文章</param>
    /// <param name="translatedContent">翻译后的内容（可选）</param>
    /// <param name="translationService">翻译服务（可选）</param>
    public ArticleFullScreenPage(Article article, string? translatedContent = null, ITranslationService? translationService = null)
    {
        InitializeComponent();
        _article = article;
        _translatedContent = translatedContent;
        _translationService = translationService;
        
        // 保存原始内容
        _originalContent = article.Content ?? article.Summary ?? "无内容";
        
        // 设置页面标题
        Title = article.Title;
        
        // 显示文章内容
        DisplayArticle();
    }

    /// <summary>
    /// 显示文章内容
    /// </summary>
    private void DisplayArticle()
    {
        // 优先使用翻译后的内容，否则使用原始内容
        var content = _translatedContent ?? _originalContent ?? "无内容";
        var htmlContent = GenerateHtmlContent(_article.Title, content);
        ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
    }

    /// <summary>
    /// 翻译按钮点击事件
    /// </summary>
    private async void OnTranslateClicked(object sender, EventArgs e)
    {
        try
        {
            // 如果正在显示翻译，则切换回原文
            if (_isShowingTranslation && _originalContent != null)
            {
                var htmlContent = GenerateHtmlContent(_article.Title, _originalContent);
                ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
                _isShowingTranslation = false;
                await DisplayAlert("提示", "已切换回原文", "确定");
                return;
            }

            // 检查是否有翻译服务
            if (_translationService == null)
            {
                await DisplayAlert("错误", "翻译服务未初始化", "确定");
                return;
            }

            // 显示加载提示
            await DisplayAlert("翻译", "正在翻译文章，请稍候...", "确定");

            // 执行翻译
            var contentToTranslate = _article.Content ?? _article.Summary ?? "";
            if (string.IsNullOrWhiteSpace(contentToTranslate))
            {
                await DisplayAlert("错误", "文章内容为空", "确定");
                return;
            }

            var result = await _translationService.TranslateAsync(contentToTranslate, "zh-CN");
            
            if (result.IsSuccess && !string.IsNullOrEmpty(result.Value))
            {
                var htmlContent = GenerateHtmlContent(_article.Title, result.Value);
                ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
                _isShowingTranslation = true;
                await DisplayAlert("成功", "文章翻译完成", "确定");
            }
            else
            {
                await DisplayAlert("错误", $"翻译失败: {result.Error}", "确定");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("错误", $"翻译异常: {ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 生成完整的 HTML 内容
    /// </summary>
    /// <param name="title">文章标题</param>
    /// <param name="content">文章内容</param>
    /// <returns>完整的 HTML 字符串</returns>
    private string GenerateHtmlContent(string title, string content)
    {
        // 检测当前主题（深色/浅色）
        var isDarkTheme = Application.Current?.RequestedTheme == AppTheme.Dark;
        
        var backgroundColor = isDarkTheme ? "#1E1E1E" : "#FFFFFF";
        var textColor = isDarkTheme ? "#E0E0E0" : "#333333";
        var linkColor = isDarkTheme ? "#6CB4EE" : "#0D6EFD";
        
        return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            font-size: 18px;
            line-height: 1.8;
            color: {textColor};
            background-color: {backgroundColor};
            margin: 0;
            padding: 30px 40px;
            max-width: 900px;
            margin: 0 auto;
        }}
        h1 {{
            font-size: 28px;
            margin-bottom: 20px;
            line-height: 1.3;
        }}
        .meta {{
            color: {(isDarkTheme ? "#AAAAAA" : "#666666")};
            font-size: 14px;
            margin-bottom: 30px;
            padding-bottom: 20px;
            border-bottom: 1px solid {(isDarkTheme ? "#404040" : "#E0E0E0")};
        }}
        img {{
            max-width: 100%;
            height: auto;
            display: block;
            margin: 20px 0;
            border-radius: 8px;
        }}
        a {{
            color: {linkColor};
            text-decoration: none;
        }}
        a:hover {{
            text-decoration: underline;
        }}
        pre, code {{
            background-color: {(isDarkTheme ? "#2D2D2D" : "#F5F5F5")};
            padding: 15px;
            border-radius: 6px;
            overflow-x: auto;
            font-size: 14px;
        }}
        blockquote {{
            border-left: 4px solid {linkColor};
            margin: 20px 0;
            padding: 10px 20px;
            color: {(isDarkTheme ? "#AAAAAA" : "#666666")};
            background-color: {(isDarkTheme ? "#252525" : "#F9F9F9")};
            border-radius: 0 6px 6px 0;
        }}
        p {{
            margin: 15px 0;
        }}
    </style>
</head>
<body>
    <h1>{System.Web.HttpUtility.HtmlEncode(title)}</h1>
    <div class=""meta"">
        {(_article.Author != null ? $"作者: {_article.Author} | " : "")}
        发布时间: {_article.PublishedAt?.ToString("yyyy-MM-dd HH:mm") ?? "未知"}
    </div>
    {content}
</body>
</html>";
    }

    /// <summary>
    /// 关闭按钮点击事件
    /// </summary>
    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    /// <summary>
    /// 在浏览器中打开
    /// </summary>
    private async void OnOpenInBrowserClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_article.Link))
        {
            try
            {
                var uri = new Uri(_article.Link);
                await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                await DisplayAlert("错误", $"无法打开链接: {ex.Message}", "确定");
            }
        }
        else
        {
            await DisplayAlert("提示", "此文章没有外部链接", "确定");
        }
    }

    /// <summary>
    /// 收藏按钮点击事件
    /// </summary>
    public event EventHandler<Article>? ArticleStarred;

    private async void OnStarClicked(object sender, EventArgs e)
    {
        ArticleStarred?.Invoke(this, _article);
        await DisplayAlert("成功", "文章已收藏", "确定");
    }

    /// <summary>
    /// 标记未读按钮点击事件
    /// </summary>
    public event EventHandler<Article>? ArticleMarkedUnread;

    private async void OnMarkUnreadClicked(object sender, EventArgs e)
    {
        ArticleMarkedUnread?.Invoke(this, _article);
        await DisplayAlert("成功", "文章已标记为未读", "确定");
    }
}
