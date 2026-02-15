using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Data;
using NetNewsWire.Windows.Models.Entities;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;
using System.Text.RegularExpressions;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 过滤规则服务实现
/// 提供文章过滤和规则管理功能
/// </summary>
public class FilterService : IFilterService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<FilterService> _logger;
    
    // 内存中的规则缓存（简化实现，实际应该存储到数据库）
    private static readonly List<FilterRule> _rules = new();

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="logger">日志记录器</param>
    public FilterService(
        AppDbContext dbContext,
        ILogger<FilterService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有过滤规则
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过滤规则列表</returns>
    public Task<Result<IEnumerable<FilterRule>>> GetRulesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("获取过滤规则");
            return Task.FromResult(Result<IEnumerable<FilterRule>>.Success(_rules.AsEnumerable()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取过滤规则失败");
            return Task.FromResult(Result<IEnumerable<FilterRule>>.Failure($"获取失败: {ex.Message}", ex));
        }
    }

    /// <summary>
    /// 添加过滤规则
    /// </summary>
    /// <param name="rule">过滤规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加结果</returns>
    public Task<Result<FilterRule>> AddRuleAsync(FilterRule rule, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("添加过滤规则: {Name}", rule.Name);
            
            rule.Id = Guid.NewGuid();
            rule.CreatedAt = DateTime.UtcNow;
            
            _rules.Add(rule);
            
            _logger.LogInformation("过滤规则添加成功");
            return Task.FromResult(Result<FilterRule>.Success(rule));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加过滤规则失败");
            return Task.FromResult(Result<FilterRule>.Failure($"添加失败: {ex.Message}", ex));
        }
    }

    /// <summary>
    /// 更新过滤规则
    /// </summary>
    /// <param name="rule">过滤规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    public Task<Result<bool>> UpdateRuleAsync(FilterRule rule, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("更新过滤规则: {Id}", rule.Id);
            
            var existingRule = _rules.FirstOrDefault(r => r.Id == rule.Id);
            if (existingRule == null)
            {
                return Task.FromResult(Result<bool>.Failure("规则不存在"));
            }

            existingRule.Name = rule.Name;
            existingRule.Type = rule.Type;
            existingRule.Field = rule.Field;
            existingRule.Condition = rule.Condition;
            existingRule.Value = rule.Value;
            existingRule.IsEnabled = rule.IsEnabled;
            existingRule.FeedIds = rule.FeedIds;

            _logger.LogInformation("过滤规则更新成功");
            return Task.FromResult(Result<bool>.Success(true));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新过滤规则失败");
            return Task.FromResult(Result<bool>.Failure($"更新失败: {ex.Message}", ex));
        }
    }

    /// <summary>
    /// 删除过滤规则
    /// </summary>
    /// <param name="ruleId">规则 ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    public Task<Result<bool>> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("删除过滤规则: {Id}", ruleId);
            
            var rule = _rules.FirstOrDefault(r => r.Id == ruleId);
            if (rule == null)
            {
                return Task.FromResult(Result<bool>.Failure("规则不存在"));
            }

            _rules.Remove(rule);
            
            _logger.LogInformation("过滤规则删除成功");
            return Task.FromResult(Result<bool>.Success(true));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除过滤规则失败");
            return Task.FromResult(Result<bool>.Failure($"删除失败: {ex.Message}", ex));
        }
    }

    /// <summary>
    /// 应用规则到文章
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>匹配的规则列表</returns>
    public Task<IEnumerable<FilterRule>> MatchRulesAsync(Article article, CancellationToken cancellationToken = default)
    {
        try
        {
            var matchedRules = new List<FilterRule>();

            foreach (var rule in _rules.Where(r => r.IsEnabled))
            {
                if (MatchesRule(article, rule))
                {
                    matchedRules.Add(rule);
                }
            }

            return Task.FromResult<IEnumerable<FilterRule>>(matchedRules);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "匹配过滤规则失败");
            return Task.FromResult<IEnumerable<FilterRule>>(Enumerable.Empty<FilterRule>());
        }
    }

    /// <summary>
    /// 检查文章是否匹配任何排除规则
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否被排除</returns>
    public async Task<bool> IsExcludedAsync(Article article, CancellationToken cancellationToken = default)
    {
        var matchedRules = await MatchRulesAsync(article, cancellationToken);
        return matchedRules.Any(r => r.Type == FilterRuleType.Exclude);
    }

    /// <summary>
    /// 检查文章是否匹配规则
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="rule">过滤规则</param>
    /// <returns>是否匹配</returns>
    private bool MatchesRule(Article article, FilterRule rule)
    {
        // 检查订阅源限制
        if (rule.FeedIds != null && rule.FeedIds.Any())
        {
            if (!rule.FeedIds.Contains(article.FeedId))
            {
                return false;
            }
        }

        // 获取要匹配的字段值
        var fieldValue = GetFieldValue(article, rule.Field);
        if (string.IsNullOrEmpty(fieldValue))
        {
            return false;
        }

        // 根据条件进行匹配
        return rule.Condition switch
        {
            FilterCondition.Contains => fieldValue.Contains(rule.Value, StringComparison.OrdinalIgnoreCase),
            FilterCondition.NotContains => !fieldValue.Contains(rule.Value, StringComparison.OrdinalIgnoreCase),
            FilterCondition.Equals => fieldValue.Equals(rule.Value, StringComparison.OrdinalIgnoreCase),
            FilterCondition.StartsWith => fieldValue.StartsWith(rule.Value, StringComparison.OrdinalIgnoreCase),
            FilterCondition.EndsWith => fieldValue.EndsWith(rule.Value, StringComparison.OrdinalIgnoreCase),
            FilterCondition.Regex => Regex.IsMatch(fieldValue, rule.Value, RegexOptions.IgnoreCase),
            _ => false
        };
    }

    /// <summary>
    /// 获取文章字段值
    /// </summary>
    /// <param name="article">文章</param>
    /// <param name="field">字段</param>
    /// <returns>字段值</returns>
    private string GetFieldValue(Article article, FilterField field)
    {
        return field switch
        {
            FilterField.Title => article.Title ?? string.Empty,
            FilterField.Content => article.Content ?? string.Empty,
            FilterField.Author => article.Author ?? string.Empty,
            FilterField.FeedName => article.Feed?.Title ?? string.Empty,
            FilterField.Url => article.Link ?? string.Empty,
            _ => string.Empty
        };
    }
}
