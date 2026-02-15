using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 过滤规则服务接口
/// 提供文章过滤和规则管理功能
/// </summary>
public interface IFilterService
{
    /// <summary>
    /// 获取所有过滤规则
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过滤规则列表</returns>
    Task<Result<IEnumerable<FilterRule>>> GetRulesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加过滤规则
    /// </summary>
    /// <param name="rule">过滤规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加结果</returns>
    Task<Result<FilterRule>> AddRuleAsync(FilterRule rule, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新过滤规则
    /// </summary>
    /// <param name="rule">过滤规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    Task<Result<bool>> UpdateRuleAsync(FilterRule rule, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除过滤规则
    /// </summary>
    /// <param name="ruleId">规则 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    Task<Result<bool>> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 应用规则到文章
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>匹配的规则列表</returns>
    Task<IEnumerable<FilterRule>> MatchRulesAsync(Article article, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查文章是否匹配任何排除规则
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否被排除</returns>
    Task<bool> IsExcludedAsync(Article article, CancellationToken cancellationToken = default);
}

/// <summary>
/// 过滤规则
/// </summary>
public class FilterRule
{
    /// <summary>
    /// 规则 ID
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// 规则名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 规则类型
    /// </summary>
    public FilterRuleType Type { get; set; }

    /// <summary>
    /// 匹配字段
    /// </summary>
    public FilterField Field { get; set; }

    /// <summary>
    /// 匹配条件
    /// </summary>
    public FilterCondition Condition { get; set; }

    /// <summary>
    /// 匹配值
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 应用到的订阅源 ID 列表（null 表示所有订阅源）
    /// </summary>
    public List<Guid>? FeedIds { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 过滤规则类型
/// </summary>
public enum FilterRuleType
{
    /// <summary>
    /// 包含规则（标记/高亮匹配的文章）
    /// </summary>
    Include,

    /// <summary>
    /// 排除规则（隐藏匹配的文章）
    /// </summary>
    Exclude,

    /// <summary>
    /// 高亮规则
    /// </summary>
    Highlight
}

/// <summary>
/// 过滤字段
/// </summary>
public enum FilterField
{
    /// <summary>
    /// 标题
    /// </summary>
    Title,

    /// <summary>
    /// 内容
    /// </summary>
    Content,

    /// <summary>
    /// 作者
    /// </summary>
    Author,

    /// <summary>
    /// 订阅源名称
    /// </summary>
    FeedName,

    /// <summary>
    /// URL
    /// </summary>
    Url
}

/// <summary>
/// 过滤条件
/// </summary>
public enum FilterCondition
{
    /// <summary>
    /// 包含
    /// </summary>
    Contains,

    /// <summary>
    /// 不包含
    /// </summary>
    NotContains,

    /// <summary>
    /// 等于
    /// </summary>
    Equals,

    /// <summary>
    /// 开头为
    /// </summary>
    StartsWith,

    /// <summary>
    /// 结尾为
    /// </summary>
    EndsWith,

    /// <summary>
    /// 正则匹配
    /// </summary>
    Regex
}
