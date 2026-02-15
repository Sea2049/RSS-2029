using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;
using NetNewsWire.Windows.ViewModels;

namespace NetNewsWire.Windows.Views;

/// <summary>
/// 搜索页面
/// 提供文章搜索功能
/// </summary>
public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SearchPage> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="viewModel">搜索视图模型</param>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="logger">日志记录器</param>
    public SearchPage(SearchViewModel viewModel, IServiceProvider serviceProvider, ILogger<SearchPage> logger)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _serviceProvider = serviceProvider;
        _logger = logger;
        BindingContext = viewModel;
    }

    /// <summary>
    /// 左键点击文章 - 直接打开文章（通过 SelectionChanged）
    /// </summary>
    private void OnArticleSelected(object? sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (e.CurrentSelection.FirstOrDefault() is Article article)
            {
                _logger.LogInformation("左键点击文章: {Title}", article.Title);
                
                // 清除选中状态，以便下次点击同一篇文章也能触发
                if (sender is CollectionView collectionView)
                {
                    collectionView.SelectedItem = null;
                }
                
                // 打开文章
                OpenArticleAsync(article);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "左键点击文章失败");
        }
    }

    /// <summary>
    /// 右键菜单 - 查看文章
    /// </summary>
    private void OnViewArticleClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            _logger.LogInformation("右键菜单查看文章: {Title}", article.Title);
            OpenArticleAsync(article);
        }
    }

    /// <summary>
    /// 右键菜单 - 在浏览器中打开
    /// </summary>
    private void OnOpenInBrowserClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            _logger.LogInformation("右键菜单在浏览器打开: {Title}", article.Title);
            OpenInBrowserAsync(article);
        }
    }

    /// <summary>
    /// 右键菜单 - 分享文章
    /// </summary>
    private void OnShareArticleClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            _logger.LogInformation("右键菜单分享文章: {Title}", article.Title);
            ShareArticleAsync(article);
        }
    }

    /// <summary>
    /// 右键菜单 - 复制链接
    /// </summary>
    private void OnCopyLinkClicked(object? sender, EventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.CommandParameter is Article article)
        {
            _logger.LogInformation("右键菜单复制链接: {Title}", article.Title);
            CopyLinkAsync(article);
        }
    }

    /// <summary>
    /// 打开文章详情
    /// </summary>
    private async Task OpenArticleAsync(Article article)
    {
        try
        {
            // 获取所需服务
            var settingsService = _serviceProvider.GetService<ISettingsService>();
            var translationService = _serviceProvider.GetService<ITranslationService>();
            var articleService = _serviceProvider.GetService<IArticleService>();

            // 创建全屏阅读页面
            var fullScreenPage = new ArticleFullScreenPage(article, null, translationService, settingsService);

            // 订阅收藏和标记未读事件
            fullScreenPage.ArticleStarred += async (s, a) =>
            {
                if (articleService != null)
                {
                    var result = await articleService.ToggleStarAsync(a.Id);
                    if (result.IsSuccess)
                    {
                        a.IsStarred = result.Value;
                    }
                }
            };

            fullScreenPage.ArticleMarkedUnread += async (s, a) =>
            {
                if (articleService != null)
                {
                    var result = await articleService.MarkAsUnreadAsync(a.Id);
                    if (result.IsSuccess)
                    {
                        a.IsRead = false;
                    }
                }
            };

            await Navigation.PushModalAsync(fullScreenPage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "打开文章详情失败");
            await DisplayAlert("错误", "无法打开文章", "确定");
        }
    }

    /// <summary>
    /// 在浏览器中打开
    /// </summary>
    private async Task OpenInBrowserAsync(Article article)
    {
        if (!string.IsNullOrEmpty(article.Link))
        {
            try
            {
                await Browser.OpenAsync(article.Link, BrowserLaunchMode.External);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "打开浏览器失败");
                await DisplayAlert("错误", "无法打开浏览器", "确定");
            }
        }
    }

    /// <summary>
    /// 分享文章
    /// </summary>
    private async Task ShareArticleAsync(Article article)
    {
        try
        {
            var shareService = _serviceProvider.GetService<IShareService>();
            if (shareService != null)
            {
                await shareService.ShareLinkAsync(article);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "分享文章失败");
        }
    }

    /// <summary>
    /// 复制链接
    /// </summary>
    private async Task CopyLinkAsync(Article article)
    {
        try
        {
            var shareService = _serviceProvider.GetService<IShareService>();
            if (shareService != null)
            {
                var result = await shareService.CopyLinkAsync(article);
                if (result.IsSuccess)
                {
                    await DisplayAlert("成功", "链接已复制到剪贴板", "确定");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "复制链接失败");
        }
    }

}
