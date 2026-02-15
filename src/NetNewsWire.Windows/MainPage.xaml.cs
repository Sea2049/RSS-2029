using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services;
using NetNewsWire.Windows.Services.Interfaces;
using NetNewsWire.Windows.ViewModels;
using NetNewsWire.Windows.Views.Dialogs;

namespace NetNewsWire.Windows;

/// <summary>
/// 主页面
/// 显示订阅源列表和文章列表
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IFeedService _feedService;
    private readonly IArticleService _articleService;
    private readonly ITranslationService _translationService;
    private readonly IShortcutService _shortcutService;
    private readonly ILogger<MainPage> _logger;
    
    /// <summary>
    /// 是否正在翻译
    /// </summary>
    private bool _isTranslating;
    
    /// <summary>
    /// 原始文章内容（用于切换翻译）
    /// </summary>
    private string? _originalContent;
    
    /// <summary>
    /// 翻译后的文章内容
    /// </summary>
    private string? _translatedContent;

    /// <summary>
    /// 订阅源集合
    /// </summary>
    public ObservableCollection<Feed> Feeds { get; } = new();

    /// <summary>
    /// 文章集合
    /// </summary>
    public ObservableCollection<Article> Articles { get; } = new();

    /// <summary>
    /// 当前选中的订阅源
    /// </summary>
    private Feed? _selectedFeed;

    /// <summary>
    /// 当前选中的文章
    /// </summary>
    private Article? _selectedArticle;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="feedService">订阅源服务</param>
    /// <param name="articleService">文章服务</param>
    /// <param name="translationService">翻译服务</param>
    /// <param name="shortcutService">快捷键服务</param>
    /// <param name="logger">日志记录器</param>
    public MainPage(
        IServiceProvider serviceProvider,
        IFeedService feedService,
        IArticleService articleService,
        ITranslationService translationService,
        IShortcutService shortcutService,
        ILogger<MainPage> logger)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
        _feedService = feedService;
        _articleService = articleService;
        _translationService = translationService;
        _shortcutService = shortcutService;
        _logger = logger;

        // 绑定订阅源列表
        FeedsCollectionView.ItemsSource = Feeds;
        
        // 绑定文章列表
        ArticlesCollectionView.ItemsSource = Articles;
        
        // 初始化快捷键
        InitializeShortcuts();
    }

    /// <summary>
    /// 初始化快捷键
    /// </summary>
    private void InitializeShortcuts()
    {
        _shortcutService.ShortcutTriggered += OnShortcutTriggered;
    }

    /// <summary>
    /// 快捷键触发处理
    /// </summary>
    private async void OnShortcutTriggered(object? sender, ShortcutEventArgs e)
    {
        try
        {
            switch (e.Key)
            {
                case "Refresh":
                    OnRefreshAllClicked(null, EventArgs.Empty);
                    break;
                case "MarkAllRead":
                    OnMarkAllArticlesReadClicked(null, EventArgs.Empty);
                    break;
                case "AddFeed":
                    OnAddFeedClicked(null, EventArgs.Empty);
                    break;
                case "Search":
                    OnSearchClicked(null, EventArgs.Empty);
                    break;
                case "Settings":
                    OnSettingsClicked(null, EventArgs.Empty);
                    break;
                case "NextArticle":
                    NavigateToNextArticle();
                    break;
                case "PrevArticle":
                    NavigateToPrevArticle();
                    break;
                case "ToggleRead":
                    await ToggleCurrentArticleReadAsync();
                    break;
                case "ToggleStar":
                    await ToggleCurrentArticleStarAsync();
                    break;
                case "OpenInBrowser":
                    await OpenCurrentArticleInBrowserAsync();
                    break;
                case "FullScreen":
                    OnFullScreenArticle(null, EventArgs.Empty);
                    break;
                case "Translate":
                    OnTranslateArticle(null, EventArgs.Empty);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "快捷键处理失败: {Key}", e.Key);
        }
    }

    /// <summary>
    /// 导航到下一篇文章
    /// </summary>
    private void NavigateToNextArticle()
    {
        if (Articles.Count == 0) return;
        
        var currentIndex = Articles.IndexOf(_selectedArticle);
        if (currentIndex < Articles.Count - 1)
        {
            ArticlesCollectionView.SelectedItem = Articles[currentIndex + 1];
        }
    }

    /// <summary>
    /// 导航到上一篇文章
    /// </summary>
    private void NavigateToPrevArticle()
    {
        if (Articles.Count == 0) return;
        
        var currentIndex = Articles.IndexOf(_selectedArticle);
        if (currentIndex > 0)
        {
            ArticlesCollectionView.SelectedItem = Articles[currentIndex - 1];
        }
    }

    /// <summary>
    /// 切换当前文章已读状态
    /// </summary>
    private async Task ToggleCurrentArticleReadAsync()
    {
        if (_selectedArticle == null) return;
        
        if (_selectedArticle.IsRead)
        {
            await _articleService.MarkAsUnreadAsync(_selectedArticle.Id);
            _selectedArticle.IsRead = false;
        }
        else
        {
            await _articleService.MarkAsReadAsync(_selectedArticle.Id);
            _selectedArticle.IsRead = true;
        }
    }

    /// <summary>
    /// 切换当前文章收藏状态
    /// </summary>
    private async Task ToggleCurrentArticleStarAsync()
    {
        if (_selectedArticle == null) return;
        
        var result = await _articleService.ToggleStarAsync(_selectedArticle.Id);
        if (result.IsSuccess)
        {
            _selectedArticle.IsStarred = result.Value;
            await UpdateStarredCountAsync();
        }
    }

    /// <summary>
    /// 在浏览器中打开当前文章
    /// </summary>
    private async Task OpenCurrentArticleInBrowserAsync()
    {
        if (_selectedArticle == null || string.IsNullOrEmpty(_selectedArticle.Link)) return;
        
        try
        {
            var uri = new Uri(_selectedArticle.Link);
            await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开浏览器失败");
        }
    }

    /// <summary>
    /// 页面出现时加载订阅源列表
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadFeedsAsync();
        await UpdateStarredCountAsync();
        
        // 初始化快捷键服务
        _shortcutService.Initialize();
    }

    /// <summary>
    /// 处理键盘按键
    /// </summary>
    protected override bool OnBackButtonPressed()
    {
        return base.OnBackButtonPressed();
    }

    /// <summary>
    /// 键盘按下事件处理
    /// </summary>
    public void OnKeyPressed(string key, bool ctrl, bool shift, bool alt)
    {
        if (_shortcutService is ShortcutService shortcutService)
        {
            shortcutService.HandleKeyPress(key, ctrl, shift, alt);
        }
    }

    /// <summary>
    /// 加载订阅源列表
    /// </summary>
    private async Task LoadFeedsAsync()
    {
        try
        {
            _logger.LogInformation("加载订阅源列表");

            var result = await _feedService.GetAllFeedsAsync();

            if (result.IsSuccess)
            {
                Feeds.Clear();
                foreach (var feed in result.Value ?? Enumerable.Empty<Feed>())
                {
                    Feeds.Add(feed);
                }
                _logger.LogInformation("加载订阅源成功: {Count} 个", Feeds.Count);
            }
            else
            {
                _logger.LogWarning("加载订阅源失败: {Error}", result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载订阅源异常");
        }
    }

    /// <summary>
    /// 加载文章列表
    /// </summary>
    /// <param name="feedId">订阅源 ID</param>
    private async Task LoadArticlesAsync(Guid feedId)
    {
        try
        {
            _logger.LogInformation("加载文章列表: FeedId={FeedId}", feedId);

            var result = await _articleService.GetArticlesAsync(feedId, 0, 100);

            if (result.IsSuccess)
            {
                Articles.Clear();
                foreach (var article in result.Value ?? Enumerable.Empty<Article>())
                {
                    Articles.Add(article);
                }
                _logger.LogInformation("加载文章成功: {Count} 篇", Articles.Count);
            }
            else
            {
                _logger.LogWarning("加载文章失败: {Error}", result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载文章异常: FeedId={FeedId}", feedId);
        }
    }

    /// <summary>
    /// 添加订阅按钮点击事件
    /// </summary>
    private async void OnAddFeedClicked(object sender, EventArgs e)
    {
        try
        {
            _logger.LogInformation("打开添加订阅对话框");

            var viewModel = _serviceProvider.GetRequiredService<AddFeedViewModel>();
            await viewModel.InitializeAsync();

            var dialog = new AddFeedDialog(viewModel);
            
            viewModel.DialogClosed += async (s, success) =>
            {
                if (success)
                {
                    await LoadFeedsAsync();
                    _logger.LogInformation("订阅源添加成功，刷新列表");
                }
                
                await Navigation.PopModalAsync();
            };

            await Navigation.PushModalAsync(dialog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开添加订阅对话框失败");
            await DisplayAlert("错误", "无法打开添加订阅对话框", "确定");
        }
    }

    /// <summary>
    /// 新建文件夹按钮点击事件
    /// </summary>
    private async void OnAddFolderClicked(object sender, EventArgs e)
    {
        try
        {
            _logger.LogInformation("打开新建文件夹对话框");

            var viewModel = _serviceProvider.GetRequiredService<AddFolderViewModel>();
            var dialog = new AddFolderDialog(viewModel);

            viewModel.DialogClosed += async (s, success) =>
            {
                if (success)
                {
                    _logger.LogInformation("文件夹创建成功");
                }

                await Navigation.PopModalAsync();
            };

            await Navigation.PushModalAsync(dialog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开新建文件夹对话框失败");
            await DisplayAlert("错误", "无法打开新建文件夹对话框", "确定");
        }
    }

    /// <summary>
    /// 刷新全部按钮点击事件
    /// </summary>
    private async void OnRefreshAllClicked(object sender, EventArgs e)
    {
        try
        {
            _logger.LogInformation("开始刷新所有订阅源");

            var result = await _feedService.RefreshAllFeedsAsync();

            if (result.IsSuccess)
            {
                _logger.LogInformation("刷新所有订阅源成功");
                await LoadFeedsAsync();
                await DisplayAlert("成功", "所有订阅源已刷新", "确定");
            }
            else
            {
                _logger.LogWarning("刷新所有订阅源失败: {Error}", result.Error);
                await DisplayAlert("失败", result.Error ?? "刷新失败", "确定");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新所有订阅源异常");
            await DisplayAlert("错误", $"刷新失败: {ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 导入 OPML 按钮点击事件
    /// </summary>
    private async void OnImportOpmlClicked(object sender, EventArgs e)
    {
        try
        {
            _logger.LogInformation("打开 OPML 导入对话框");

            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".opml", ".xml" } },
                    { DevicePlatform.macOS, new[] { "opml", "xml" } }
                }),
                PickerTitle = "选择 OPML 文件"
            });

            if (result == null)
            {
                _logger.LogInformation("用户取消选择文件");
                return;
            }

            _logger.LogInformation("选择文件: {FileName}", result.FileName);

            using var stream = await result.OpenReadAsync();
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();

            var importResult = await _feedService.ImportOpmlAsync(content);

            if (importResult.IsSuccess)
            {
                await LoadFeedsAsync();
                await DisplayAlert("导入成功", $"成功导入 {importResult.Value} 个订阅源", "确定");
                _logger.LogInformation("OPML 导入成功: {Count} 个订阅源", importResult.Value);
            }
            else
            {
                await DisplayAlert("导入失败", importResult.Error ?? "导入失败", "确定");
                _logger.LogWarning("OPML 导入失败: {Error}", importResult.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导入 OPML 异常");
            await DisplayAlert("错误", $"导入失败: {ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 导出 OPML 按钮点击事件
    /// </summary>
    private async void OnExportOpmlClicked(object sender, EventArgs e)
    {
        try
        {
            _logger.LogInformation("开始导出 OPML");

            var exportResult = await _feedService.ExportOpmlAsync();

            if (exportResult.IsFailure)
            {
                await DisplayAlert("导出失败", exportResult.Error ?? "导出失败", "确定");
                return;
            }

            var fileName = $"subscriptions-{DateTime.Now:yyyyMMdd}.opml";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            await File.WriteAllTextAsync(filePath, exportResult.Value!);

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "导出订阅列表",
                File = new ShareFile(filePath)
            });

            _logger.LogInformation("OPML 导出成功: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导出 OPML 异常");
            await DisplayAlert("错误", $"导出失败: {ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 全部标记已读按钮点击事件
    /// </summary>
    private async void OnMarkAllArticlesReadClicked(object sender, EventArgs e)
    {
        try
        {
            var confirm = await DisplayAlert(
                "确认标记",
                "确定要将所有文章标记为已读吗？",
                "确定",
                "取消");

            if (confirm)
            {
                _logger.LogInformation("标记所有文章已读");

                var result = await _articleService.MarkAllAsReadAsync();

                if (result.IsSuccess)
                {
                    await LoadFeedsAsync();
                    if (_selectedFeed != null)
                    {
                        await LoadArticlesAsync(_selectedFeed.Id);
                    }
                    await DisplayAlert("成功", "所有文章已标记为已读", "确定");
                }
                else
                {
                    await DisplayAlert("失败", result.Error ?? "标记失败", "确定");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记所有文章已读异常");
            await DisplayAlert("错误", $"标记失败: {ex.Message}", "确定");
        }
    }

    /// <summary>
    /// 搜索按钮点击事件
    /// </summary>
    private async void OnSearchClicked(object sender, EventArgs e)
    {
        try
        {
            var searchPage = _serviceProvider.GetRequiredService<Views.SearchPage>();
            await Shell.Current.Navigation.PushAsync(searchPage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开搜索页面失败");
        }
    }

    /// <summary>
    /// 设置按钮点击事件
    /// </summary>
    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        try
        {
            var settingsPage = _serviceProvider.GetRequiredService<Views.SettingsPage>();
            await Shell.Current.Navigation.PushAsync(settingsPage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开设置页面失败");
        }
    }

    /// <summary>
    /// 收藏文章入口点击事件
    /// </summary>
    private async void OnStarredArticlesTapped(object? sender, EventArgs e)
    {
        try
        {
            _logger.LogInformation("查看收藏文章");
            
            // 清除订阅源选择
            FeedsCollectionView.SelectedItem = null;
            _selectedFeed = null;
            
            // 加载收藏文章
            await LoadStarredArticlesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "查看收藏文章失败");
        }
    }

    /// <summary>
    /// 加载收藏文章
    /// </summary>
    private async Task LoadStarredArticlesAsync()
    {
        try
        {
            _logger.LogInformation("加载收藏文章");
            
            var result = await _articleService.GetStarredArticlesAsync();
            
            if (!result.IsSuccess)
            {
                _logger.LogWarning("加载收藏文章失败: {Error}", result.Error);
                return;
            }
            
            var articles = result.Value;
            
            Articles.Clear();
            foreach (var article in articles)
            {
                Articles.Add(article);
            }
            
            _logger.LogInformation("收藏文章加载完成: {Count} 篇", articles.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载收藏文章失败");
        }
    }

    /// <summary>
    /// 更新收藏数量显示
    /// </summary>
    private async Task UpdateStarredCountAsync()
    {
        try
        {
            var result = await _articleService.GetStarredArticlesCountAsync();
            if (result.IsSuccess)
            {
                StarredCountLabel.Text = $"{result.Value} 篇收藏";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新收藏数量失败");
        }
    }

    /// <summary>
    /// 订阅源选择变化事件
    /// </summary>
    private async void OnFeedSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedFeed = e.CurrentSelection.FirstOrDefault() as Feed;
        
        if (_selectedFeed != null)
        {
            _logger.LogInformation("选中订阅源: {Title}", _selectedFeed.Title);
            await LoadArticlesAsync(_selectedFeed.Id);
        }
    }

    /// <summary>
    /// 文章选择变化事件
    /// </summary>
    private async void OnArticleSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedArticle = e.CurrentSelection.FirstOrDefault() as Article;
        
        if (_selectedArticle != null)
        {
            _logger.LogInformation("选中文章: {Title}", _selectedArticle.Title);
            
            // 显示文章内容
            DisplayArticleContent(_selectedArticle);
            
            // 自动标记为已读
            if (!_selectedArticle.IsRead)
            {
                await _articleService.MarkAsReadAsync(_selectedArticle.Id);
                _selectedArticle.IsRead = true;
            }
        }
    }

    /// <summary>
    /// 显示文章内容
    /// </summary>
    /// <param name="article">文章</param>
    private void DisplayArticleContent(Article article)
    {
        // 清除之前保存的翻译原文和翻译结果
        _originalContent = null;
        _translatedContent = null;
        
        ArticleTitleLabel.Text = article.Title;
        ArticleAuthorLabel.Text = article.Author ?? string.Empty;
        ArticleAuthorLabel.IsVisible = !string.IsNullOrEmpty(article.Author);
        ArticleDateLabel.Text = article.PublishedAt?.ToString("yyyy-MM-dd HH:mm") ?? string.Empty;
        ArticleFeedLabel.Text = article.Feed?.Title ?? _selectedFeed?.Title ?? "未知来源";
        
        // 获取文章内容，优先使用 Content，其次 Summary
        var content = article.Content ?? article.Summary ?? "无内容";
        
        // 使用 WebView 显示 HTML 内容
        var htmlContent = GenerateHtmlContent(article.Title, content);
        ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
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
        
        // 处理图片路径 - 将相对路径转换为绝对路径
        content = ProcessImageUrls(content);
        
        return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            font-size: 16px;
            line-height: 1.6;
            color: {textColor};
            background-color: {backgroundColor};
            margin: 0;
            padding: 20px;
            max-width: 100%;
            word-wrap: break-word;
        }}
        img {{
            max-width: 100%;
            height: auto;
            display: block;
            margin: 10px 0;
            border-radius: 8px;
        }}
        img.error {{
            display: none;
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
            padding: 10px;
            border-radius: 4px;
            overflow-x: auto;
        }}
        blockquote {{
            border-left: 4px solid {linkColor};
            margin: 10px 0;
            padding-left: 15px;
            color: {(isDarkTheme ? "#AAAAAA" : "#666666")};
        }}
    </style>
    <script>
        // 图片加载错误处理
        function handleImageError(img) {{
            img.classList.add('error');
            console.log('Image failed to load: ' + img.src);
        }}
    </script>
</head>
<body>
{content}
</body>
</html>";
    }

    /// <summary>
    /// 处理文章内容中的图片 URL
    /// 将相对路径转换为绝对路径
    /// </summary>
    /// <param name="content">文章内容</param>
    /// <returns>处理后的内容</returns>
    private string ProcessImageUrls(string content)
    {
        if (string.IsNullOrEmpty(content) || _selectedArticle == null)
            return content;

        try
        {
            // 获取文章的基础 URL
            var baseUrl = _selectedArticle.Link;
            if (string.IsNullOrEmpty(baseUrl))
                return content;

            var baseUri = new Uri(baseUrl);
            var baseHost = $"{baseUri.Scheme}://{baseUri.Host}";

            // 使用正则表达式查找所有 img 标签的 src 属性
            var imgRegex = new System.Text.RegularExpressions.Regex(
                @"<img[^>]+src=[""']([^""']+)[""'][^>]*/?>",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            content = imgRegex.Replace(content, match =>
            {
                var src = match.Groups[1].Value;
                
                // 如果已经是绝对 URL，保持不变
                if (src.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    src.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    src.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    return match.Value.Replace(src, $"{src}\" onerror=\"handleImageError(this)\"");
                }

                // 处理以 // 开头的协议相对 URL
                if (src.StartsWith("//"))
                {
                    var absoluteUrl = $"{baseUri.Scheme}:{src}";
                    return match.Value.Replace(src, $"{absoluteUrl}\" onerror=\"handleImageError(this)\"");
                }

                // 处理以 / 开头的绝对路径
                if (src.StartsWith("/"))
                {
                    var absoluteUrl = $"{baseHost}{src}";
                    return match.Value.Replace(src, $"{absoluteUrl}\" onerror=\"handleImageError(this)\"");
                }

                // 处理相对路径（如 images/... 或 ./images/...）
                var articlePath = baseUri.AbsolutePath;
                var lastSlashIndex = articlePath.LastIndexOf('/');
                var articleDir = lastSlashIndex > 0 ? articlePath.Substring(0, lastSlashIndex + 1) : "/";
                
                // 移除开头的 ./
                if (src.StartsWith("./"))
                {
                    src = src.Substring(2);
                }

                var absolutePath = articleDir + src;
                var absoluteUrl2 = $"{baseHost}{absolutePath}";
                return match.Value.Replace(match.Groups[1].Value, $"{absoluteUrl2}\" onerror=\"handleImageError(this)\"");
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理图片 URL 失败");
        }

        return content;
    }
    
    /// <summary>
    /// 将 HTML 转换为纯文本
    /// </summary>
    /// <param name="html">HTML 字符串</param>
    /// <returns>纯文本字符串</returns>
    private static string HtmlToPlainText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        var text = html;

        // 1. 移除脚本和样式标签及其内容
        text = System.Text.RegularExpressions.Regex.Replace(text, @"<script[^>]*>.*?</script>", string.Empty, System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        text = System.Text.RegularExpressions.Regex.Replace(text, @"<style[^>]*>.*?</style>", string.Empty, System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // 2. 将常见的块级标签转换为换行符
        text = System.Text.RegularExpressions.Regex.Replace(text, @"</(p|div|h[1-6]|li|tr)>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        text = System.Text.RegularExpressions.Regex.Replace(text, @"<(br|br/|br\s*/?)>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // 3. 将表格单元格标签转换为制表符或空格
        text = System.Text.RegularExpressions.Regex.Replace(text, @"</(td|th)>", " ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // 4. 移除所有 HTML 标签
        text = System.Text.RegularExpressions.Regex.Replace(text, @"<[^>]+>", string.Empty);

        // 5. 解码 HTML 实体
        text = DecodeHtmlEntities(text);

        // 6. 规范化空白字符
        text = System.Text.RegularExpressions.Regex.Replace(text, @"[\t\r\f\v]+", " ");  // 将制表符等替换为空格
        text = System.Text.RegularExpressions.Regex.Replace(text, @" {2,}", " ");         // 多个空格合并为一个
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\n\s*\n\s*\n+", "\n\n"); // 多个换行合并为两个

        // 7. 去除首尾空白
        text = text.Trim();

        return text;
    }
    
    /// <summary>
    /// 解码 HTML 实体
    /// </summary>
    /// <param name="text">包含 HTML 实体的文本</param>
    /// <returns>解码后的文本</returns>
    private static string DecodeHtmlEntities(string text)
    {
        var entities = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["&amp;"] = "&",
            ["&lt;"] = "<",
            ["&gt;"] = ">",
            ["&quot;"] = "\"",
            ["&apos;"] = "'",
            ["&#39;"] = "'",
            ["&#34;"] = "\"",
            ["&nbsp;"] = " ",
            ["&copy;"] = "©",
            ["&reg;"] = "®",
            ["&trade;"] = "™",
            ["&mdash;"] = "—",
            ["&ndash;"] = "–",
            ["&hellip;"] = "…",
            ["&ldquo;"] = "\"",
            ["&rdquo;"] = "\"",
            ["&lsquo;"] = "'",
            ["&rsquo;"] = "'",
            ["&bull;"] = "•",
            ["&middot;"] = "·",
            ["&deg;"] = "°",
            ["&plusmn;"] = "±",
            ["&times;"] = "×",
            ["&divide;"] = "÷",
            ["&euro;"] = "€",
            ["&pound;"] = "£",
            ["&yen;"] = "¥",
        };

        foreach (var entity in entities)
        {
            text = text.Replace(entity.Key, entity.Value);
        }

        // 解码数字实体 (&#123; 或 &#x7B;)
        text = System.Text.RegularExpressions.Regex.Replace(text, @"&#(\d+);", m => 
        {
            if (int.TryParse(m.Groups[1].Value, out var code))
                return ((char)code).ToString();
            return m.Value;
        });

        text = System.Text.RegularExpressions.Regex.Replace(text, @"&#x([0-9a-fA-F]+);", m =>
        {
            if (int.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.HexNumber, null, out var code))
                return ((char)code).ToString();
            return m.Value;
        });

        return text;
    }

    /// <summary>
    /// 刷新单个订阅源菜单项点击事件
    /// </summary>
    private async void OnRefreshFeedClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Feed feed)
        {
            try
            {
                _logger.LogInformation("刷新订阅源: {Title}", feed.Title);

                var result = await _feedService.RefreshFeedAsync(feed.Id);

                if (result.IsSuccess)
                {
                    await LoadFeedsAsync();
                    await DisplayAlert("成功", $"订阅源 \"{feed.Title}\" 已刷新", "确定");
                }
                else
                {
                    await DisplayAlert("失败", result.Error ?? "刷新失败", "确定");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新订阅源异常: {Title}", feed.Title);
                await DisplayAlert("错误", $"刷新失败: {ex.Message}", "确定");
            }
        }
    }

    /// <summary>
    /// 标记全部已读菜单项点击事件
    /// </summary>
    private async void OnMarkAllReadClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Feed feed)
        {
            try
            {
                var confirm = await DisplayAlert(
                    "确认标记",
                    $"确定要将 \"{feed.Title}\" 的所有文章标记为已读吗？",
                    "确定",
                    "取消");

                if (confirm)
                {
                    _logger.LogInformation("标记订阅源所有文章已读: {Title}", feed.Title);

                    var result = await _feedService.MarkAllAsReadAsync(feed.Id);

                    if (result.IsSuccess)
                    {
                        await LoadFeedsAsync();
                        await DisplayAlert("成功", "已标记所有文章为已读", "确定");
                    }
                    else
                    {
                        await DisplayAlert("失败", result.Error ?? "标记失败", "确定");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "标记已读异常: {Title}", feed.Title);
                await DisplayAlert("错误", $"标记失败: {ex.Message}", "确定");
            }
        }
    }

    /// <summary>
    /// 编辑订阅源菜单项点击事件
    /// </summary>
    private async void OnEditFeedClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Feed feed)
        {
            try
            {
                _logger.LogInformation("打开编辑订阅源对话框: {Title}", feed.Title);

                var viewModel = _serviceProvider.GetRequiredService<EditFeedViewModel>();
                await viewModel.InitializeAsync(feed);

                var dialog = new EditFeedDialog(viewModel);

                viewModel.DialogClosed += async (s, success) =>
                {
                    if (success)
                    {
                        await LoadFeedsAsync();
                        _logger.LogInformation("订阅源编辑已保存");
                    }

                    await Navigation.PopModalAsync();
                };

                await Navigation.PushModalAsync(dialog);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "打开编辑订阅源对话框失败: {Title}", feed.Title);
                await DisplayAlert("错误", "无法打开编辑对话框", "确定");
            }
        }
    }

    /// <summary>
    /// 删除订阅源菜单项点击事件
    /// </summary>
    private async void OnDeleteFeedClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Feed feed)
        {
            try
            {
                var confirm = await DisplayAlert(
                    "确认删除",
                    $"确定要删除订阅源 \"{feed.Title}\" 吗？\n\n此操作将同时删除该订阅源下的所有文章，且无法恢复。",
                    "删除",
                    "取消");

                if (confirm)
                {
                    _logger.LogInformation("删除订阅源: {Title}", feed.Title);

                    var result = await _feedService.DeleteFeedAsync(feed.Id);

                    if (result.IsSuccess)
                    {
                        Feeds.Remove(feed);
                        _selectedFeed = null;

                        await DisplayAlert("成功", "订阅源已删除", "确定");
                        _logger.LogInformation("删除订阅源成功: {Title}", feed.Title);
                    }
                    else
                    {
                        await DisplayAlert("失败", result.Error ?? "删除失败", "确定");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除订阅源异常: {Title}", feed.Title);
                await DisplayAlert("错误", $"删除失败: {ex.Message}", "确定");
            }
        }
    }

    #region 文章操作

    /// <summary>
    /// 切换文章已读状态菜单项点击事件
    /// </summary>
    private async void OnToggleArticleReadClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            try
            {
                if (article.IsRead)
                {
                    await _articleService.MarkAsUnreadAsync(article.Id);
                    article.IsRead = false;
                }
                else
                {
                    await _articleService.MarkAsReadAsync(article.Id);
                    article.IsRead = true;
                }

                await LoadFeedsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "切换文章已读状态失败: {ArticleId}", article.Id);
            }
        }
    }

    /// <summary>
    /// 切换文章收藏状态菜单项点击事件
    /// </summary>
    private async void OnToggleArticleStarClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            try
            {
                var result = await _articleService.ToggleStarAsync(article.Id);
                if (result.IsSuccess)
                {
                    article.IsStarred = result.Value;
                    // 刷新收藏数量
                    await UpdateStarredCountAsync();
                    
                    // 如果在收藏列表视图中取消收藏，从列表中移除该文章
                    if (_selectedFeed == null && !article.IsStarred)
                    {
                        Articles.Remove(article);
                        _logger.LogInformation("从收藏列表中移除文章: {Title}", article.Title);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "切换文章收藏状态失败: {ArticleId}", article.Id);
            }
        }
    }

    /// <summary>
    /// 在浏览器中打开文章菜单项点击事件
    /// </summary>
    private async void OnOpenInBrowserClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            try
            {
                if (!string.IsNullOrEmpty(article.Link))
                {
                    await Browser.OpenAsync(article.Link, BrowserLaunchMode.External);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "打开浏览器失败: {Link}", article.Link);
                await DisplayAlert("错误", "无法打开浏览器", "确定");
            }
        }
    }

    /// <summary>
    /// 分享文章链接
    /// </summary>
    private async void OnShareArticleClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            try
            {
                var shareService = _serviceProvider.GetService<IShareService>();
                if (shareService == null)
                {
                    await DisplayAlert("错误", "分享服务未初始化", "确定");
                    return;
                }

                var result = await shareService.ShareLinkAsync(article);
                if (!result.IsSuccess)
                {
                    await DisplayAlert("分享失败", result.Error ?? "未知错误", "确定");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分享文章失败");
                await DisplayAlert("错误", $"分享失败: {ex.Message}", "确定");
            }
        }
    }

    /// <summary>
    /// 复制文章链接
    /// </summary>
    private async void OnCopyArticleLinkClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            try
            {
                var shareService = _serviceProvider.GetService<IShareService>();
                if (shareService == null)
                {
                    await DisplayAlert("错误", "分享服务未初始化", "确定");
                    return;
                }

                var result = await shareService.CopyLinkAsync(article);
                if (result.IsSuccess)
                {
                    await DisplayAlert("成功", "链接已复制到剪贴板", "确定");
                }
                else
                {
                    await DisplayAlert("复制失败", result.Error ?? "未知错误", "确定");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "复制链接失败");
                await DisplayAlert("错误", $"复制失败: {ex.Message}", "确定");
            }
        }
    }

    /// <summary>
    /// 通过邮件分享文章
    /// </summary>
    private async void OnShareViaEmailClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            try
            {
                var shareService = _serviceProvider.GetService<IShareService>();
                if (shareService == null)
                {
                    await DisplayAlert("错误", "分享服务未初始化", "确定");
                    return;
                }

                var result = await shareService.ShareViaEmailAsync(article);
                if (!result.IsSuccess)
                {
                    await DisplayAlert("分享失败", result.Error ?? "未知错误", "确定");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "邮件分享失败");
                await DisplayAlert("错误", $"分享失败: {ex.Message}", "确定");
            }
        }
    }

    /// <summary>
    /// 全屏阅读文章
    /// </summary>
    private async void OnFullScreenArticle(object? sender, EventArgs e)
    {
        if (_selectedArticle == null)
            return;

        try
        {
            // 获取设置服务
            var settingsService = _serviceProvider.GetService<ISettingsService>();
            
            // 传递翻译后的内容（如果有）、翻译服务和设置服务
            var fullScreenPage = new ArticleFullScreenPage(_selectedArticle, _translatedContent, _translationService, settingsService);
            fullScreenPage.ArticleStarred += async (s, article) =>
            {
                var result = await _articleService.ToggleStarAsync(article.Id);
                if (result.IsSuccess)
                {
                    article.IsStarred = result.Value;
                    // 刷新收藏数量
                    await UpdateStarredCountAsync();
                }
            };
            fullScreenPage.ArticleMarkedUnread += async (s, article) =>
            {
                var result = await _articleService.MarkAsUnreadAsync(article.Id);
                if (result.IsSuccess)
                {
                    article.IsRead = false;
                }
            };
            
            await Navigation.PushModalAsync(fullScreenPage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开全屏阅读页面失败");
            await DisplayAlert("错误", "无法打开全屏阅读", "确定");
        }
    }

    /// <summary>
    /// 翻译文章内容
    /// 将文章内容翻译为中文
    /// </summary>
    private async void OnTranslateArticle(object? sender, EventArgs e)
    {
        if (_selectedArticle == null)
        {
            await DisplayAlert("提示", "请先选择一篇文章", "确定");
            return;
        }

        if (_isTranslating)
        {
            return;
        }

        try
        {
            _isTranslating = true;
            
            // 获取文章内容
            var content = _selectedArticle.Content ?? _selectedArticle.Summary ?? "无内容";
            
            // 如果已经翻译过，切换回原文
            if (!string.IsNullOrEmpty(_originalContent))
            {
                var htmlContent = GenerateHtmlContent(_selectedArticle.Title, _originalContent);
                ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
                _originalContent = null;
                _translatedContent = null;
                return;
            }

            // 显示翻译中状态
            var loadingHtml = GenerateLoadingHtml("正在翻译，请稍候...");
            ArticleWebView.Source = new HtmlWebViewSource { Html = loadingHtml };

            // 保存原始内容
            _originalContent = content;

            // 在后台线程执行翻译
            var translateResult = await Task.Run(async () =>
            {
                return await _translationService.TranslateAsync(content, "zh-CN");
            });
            
            if (translateResult.IsSuccess)
            {
                _translatedContent = translateResult.Value;
                var htmlContent = GenerateHtmlContent(_selectedArticle.Title, _translatedContent);
                ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
            }
            else
            {
                // 翻译失败，恢复原文
                _originalContent = null;
                _translatedContent = null;
                var htmlContent = GenerateHtmlContent(_selectedArticle.Title, content);
                ArticleWebView.Source = new HtmlWebViewSource { Html = htmlContent };
                await DisplayAlert("翻译失败", translateResult.Error ?? "未知错误", "确定");
            }
        }
        catch (Exception ex)
        {
            _originalContent = null;
            _logger.LogError(ex, "翻译文章失败");
            await DisplayAlert("错误", $"翻译失败: {ex.Message}", "确定");
        }
        finally
        {
            _isTranslating = false;
        }
    }

    /// <summary>
    /// 生成加载中的 HTML 页面
    /// </summary>
    /// <param name="message">加载消息</param>
    /// <returns>HTML 字符串</returns>
    private string GenerateLoadingHtml(string message)
    {
        var isDarkTheme = Application.Current?.RequestedTheme == AppTheme.Dark;
        var backgroundColor = isDarkTheme ? "#1E1E1E" : "#FFFFFF";
        var textColor = isDarkTheme ? "#E0E0E0" : "#333333";
        
        return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
            background-color: {backgroundColor};
            color: {textColor};
        }}
        .loader {{
            text-align: center;
        }}
        .spinner {{
            border: 4px solid {(isDarkTheme ? "#404040" : "#E0E0E0")};
            border-top: 4px solid #0D6EFD;
            border-radius: 50%;
            width: 40px;
            height: 40px;
            animation: spin 1s linear infinite;
            margin: 0 auto 20px;
        }}
        @keyframes spin {{
            0% {{ transform: rotate(0deg); }}
            100% {{ transform: rotate(360deg); }}
        }}
    </style>
</head>
<body>
    <div class=""loader"">
        <div class=""spinner""></div>
        <p>{message}</p>
    </div>
</body>
</html>";
    }

    /// <summary>
    /// 在浏览器中打开当前文章
    /// </summary>
    private async void OnOpenCurrentArticleInBrowser(object? sender, EventArgs e)
    {
        if (_selectedArticle != null && !string.IsNullOrEmpty(_selectedArticle.Link))
        {
            try
            {
                await Browser.OpenAsync(_selectedArticle.Link, BrowserLaunchMode.External);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "打开浏览器失败: {Link}", _selectedArticle.Link);
                await DisplayAlert("错误", "无法打开浏览器", "确定");
            }
        }
    }

    /// <summary>
    /// 收藏当前文章
    /// </summary>
    private async void OnStarCurrentArticle(object? sender, EventArgs e)
    {
        if (_selectedArticle != null)
        {
            try
            {
                var result = await _articleService.ToggleStarAsync(_selectedArticle.Id);
                if (result.IsSuccess)
                {
                    _selectedArticle.IsStarred = result.Value;
                    // 刷新收藏数量
                    await UpdateStarredCountAsync();
                    await DisplayAlert("成功", result.Value ? "已收藏" : "已取消收藏", "确定");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "收藏文章失败: {ArticleId}", _selectedArticle.Id);
            }
        }
    }

    /// <summary>
    /// 标记当前文章未读
    /// </summary>
    private async void OnMarkCurrentArticleUnread(object? sender, EventArgs e)
    {
        if (_selectedArticle != null)
        {
            try
            {
                await _articleService.MarkAsUnreadAsync(_selectedArticle.Id);
                _selectedArticle.IsRead = false;
                await LoadFeedsAsync();
                await DisplayAlert("成功", "已标记为未读", "确定");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "标记未读失败: {ArticleId}", _selectedArticle.Id);
            }
        }
    }

    #endregion
}
