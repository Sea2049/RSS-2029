using System.Text.Json;
using NetNewsWire.Windows.Models.Parsing;

namespace NetNewsWire.Windows.Services.Interfaces;

/// <summary>
/// 翻译服务接口
/// 提供文章内容翻译功能
/// </summary>
public interface ITranslationService
{
    /// <summary>
    /// 翻译文本
    /// </summary>
    /// <param name="text">要翻译的文本</param>
    /// <param name="targetLanguage">目标语言（如 "zh-CN" 表示中文）</param>
    /// <param name="sourceLanguage">源语言（可选，自动检测）</param>
    /// <returns>翻译结果</returns>
    Task<Result<string>> TranslateAsync(string text, string targetLanguage = "zh-CN", string? sourceLanguage = null);
    
    /// <summary>
    /// 检测文本语言
    /// </summary>
    /// <param name="text">要检测的文本</param>
    /// <returns>检测到的语言代码</returns>
    Task<Result<string>> DetectLanguageAsync(string text);
}
