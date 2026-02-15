using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.ViewModels;

/// <summary>
/// 搜索页面 ViewModel
/// 处理文章搜索的用户交互
/// </summary>
public partial class SearchViewModel : ObservableObject
{
    private readonly ISearchService _searchService;
    private readonly ILogger<SearchViewModel> _logger;

    /// <summary>
    /// 搜索关键词
    /// </summary>
    [ObservableProperty]
    private string _searchKeyword = string.Empty;

    /// <summary>
    /// 是否正在搜索
    /// </summary>
    [ObservableProperty]
    private bool _isSearching;

    /// <summary>
    /// 搜索结果
    /// </summary>
    public ObservableCollection<Article> SearchResults { get; } = new();

    /// <summary>
    /// 选中的文章
    /// </summary>
    [ObservableProperty]
    private Article? _selectedArticle;

    /// <summary>
    /// 文章选中事件
    /// </summary>
    public event EventHandler<Article>? ArticleSelected;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="searchService">搜索服务</param>
    /// <param name="logger">日志记录器</param>
    public SearchViewModel(
        ISearchService searchService,
        ILogger<SearchViewModel> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    /// <summary>
    /// 搜索命令
    /// </summary>
    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchKeyword))
        {
            return;
        }

        try
        {
            IsSearching = true;
            _logger.LogInformation("搜索文章: {Keyword}", SearchKeyword);

            var result = await _searchService.SearchAsync(SearchKeyword, searchInContent: true);

            if (result.IsSuccess)
            {
                SearchResults.Clear();
                foreach (var article in result.Value)
                {
                    SearchResults.Add(article);
                }

                _logger.LogInformation("搜索完成，找到 {Count} 篇文章", SearchResults.Count);
            }
            else
            {
                _logger.LogWarning("搜索失败: {Error}", result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索异常");
        }
        finally
        {
            IsSearching = false;
        }
    }

    /// <summary>
    /// 文章选中命令
    /// </summary>
    [RelayCommand]
    private void OnArticleSelected()
    {
        if (SelectedArticle != null)
        {
            ArticleSelected?.Invoke(this, SelectedArticle);
            SelectedArticle = null;
        }
    }

    /// <summary>
    /// 清除搜索
    /// </summary>
    public void ClearSearch()
    {
        SearchKeyword = string.Empty;
        SearchResults.Clear();
    }
}
