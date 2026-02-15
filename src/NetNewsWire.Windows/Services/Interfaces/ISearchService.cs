using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 搜索服务接口
/// 提供文章搜索功能
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// 搜索文章
    /// </summary>
    /// <param name="keyword">搜索关键词</param>
    /// <param name="searchInContent">是否搜索内容（默认只搜索标题）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    Task<Result<IEnumerable<Article>>> SearchAsync(string keyword, bool searchInContent = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// 高级搜索
    /// </summary>
    /// <param name="query">搜索查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    Task<Result<IEnumerable<Article>>> AdvancedSearchAsync(SearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取搜索历史
    /// </summary>
    /// <returns>搜索历史列表</returns>
    Task<IEnumerable<string>> GetSearchHistoryAsync();

    /// <summary>
    /// 清除搜索历史
    /// </summary>
    Task ClearSearchHistoryAsync();
}

/// <summary>
/// 搜索查询
/// </summary>
public class SearchQuery
{
    /// <summary>
    /// 搜索关键词
    /// </summary>
    public string Keyword { get; set; } = string.Empty;

    /// <summary>
    /// 是否搜索标题
    /// </summary>
    public bool SearchInTitle { get; set; } = true;

    /// <summary>
    /// 是否搜索内容
    /// </summary>
    public bool SearchInContent { get; set; } = false;

    /// <summary>
    /// 是否搜索作者
    /// </summary>
    public bool SearchInAuthor { get; set; } = false;

    /// <summary>
    /// 订阅源 ID 列表（null 表示所有订阅源）
    /// </summary>
    public List<Guid>? FeedIds { get; set; }

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 是否只搜索未读文章
    /// </summary>
    public bool? UnreadOnly { get; set; }

    /// <summary>
    /// 是否只搜索收藏文章
    /// </summary>
    public bool? StarredOnly { get; set; }

    /// <summary>
    /// 最大结果数
    /// </summary>
    public int MaxResults { get; set; } = 100;
}
