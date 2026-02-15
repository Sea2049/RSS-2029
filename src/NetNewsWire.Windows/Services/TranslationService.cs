using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 翻译服务实现
/// 使用多种翻译 API，自动选择可用的服务
/// </summary>
public class TranslationService : ITranslationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TranslationService> _logger;
    
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="httpClient">HTTP 客户端</param>
    /// <param name="logger">日志记录器</param>
    public TranslationService(HttpClient httpClient, ILogger<TranslationService> logger)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        _logger = logger;
    }

    /// <summary>
    /// 翻译文本
    /// </summary>
    /// <param name="text">要翻译的文本</param>
    /// <param name="targetLanguage">目标语言</param>
    /// <param name="sourceLanguage">源语言（可选）</param>
    /// <returns>翻译结果</returns>
    public async Task<Result<string>> TranslateAsync(string text, string targetLanguage = "zh-CN", string? sourceLanguage = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Result<string>.Failure("翻译文本不能为空");
        }

        // 检测源语言
        if (string.IsNullOrEmpty(sourceLanguage))
        {
            var detectResult = await DetectLanguageAsync(text);
            sourceLanguage = detectResult.IsSuccess ? detectResult.Value : "en";
        }

        // 如果源语言和目标语言相同，直接返回
        if (IsSameLanguage(sourceLanguage, targetLanguage))
        {
            return Result<string>.Success(text);
        }

        // 如果文本较长，使用分段翻译
        const int maxChunkSize = 2000;
        if (text.Length > maxChunkSize)
        {
            return await TranslateLongTextAsync(text, sourceLanguage, targetLanguage, maxChunkSize);
        }

        // 尝试多种翻译 API
        var apis = new List<Func<string, string, string, Task<Result<string>>>>
        {
            TranslateWithGoogleTranslateAsync,
            TranslateWithMyMemoryAsync,
        };

        var errors = new List<string>();
        
        foreach (var api in apis)
        {
            try
            {
                var result = await api(text, sourceLanguage, targetLanguage);
                if (result.IsSuccess && !string.IsNullOrWhiteSpace(result.Value))
                {
                    _logger.LogInformation("翻译成功，使用 API: {ApiName}", api.Method.Name);
                    return result;
                }
                else if (!result.IsSuccess)
                {
                    errors.Add(result.Error ?? "未知错误");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "翻译 API 调用失败: {ApiName}", api.Method.Name);
                errors.Add(ex.Message);
            }
        }

        var errorMessage = errors.Count > 0 ? string.Join("; ", errors) : "所有翻译服务均不可用";
        return Result<string>.Failure($"翻译失败: {errorMessage}");
    }

    /// <summary>
    /// 翻译长文本（分段翻译）
    /// </summary>
    /// <param name="text">要翻译的长文本</param>
    /// <param name="sourceLanguage">源语言</param>
    /// <param name="targetLanguage">目标语言</param>
    /// <param name="chunkSize">每段最大长度</param>
    /// <returns>翻译结果</returns>
    private async Task<Result<string>> TranslateLongTextAsync(string text, string sourceLanguage, string targetLanguage, int chunkSize)
    {
        try
        {
            _logger.LogInformation("开始分段翻译，文本长度: {Length}", text.Length);
            
            var chunks = SplitTextIntoChunks(text, chunkSize);
            var translatedChunks = new List<string>();
            
            for (int i = 0; i < chunks.Count; i++)
            {
                _logger.LogInformation("翻译第 {Index}/{Total} 段", i + 1, chunks.Count);
                
                var chunk = chunks[i];
                var result = await TranslateChunkAsync(chunk, sourceLanguage, targetLanguage);
                
                if (result.IsSuccess)
                {
                    translatedChunks.Add(result.Value);
                }
                else
                {
                    // 如果某一段翻译失败，保留原文
                    _logger.LogWarning("第 {Index} 段翻译失败，保留原文: {Error}", i + 1, result.Error);
                    translatedChunks.Add(chunk);
                }
                
                // 添加小延迟，避免请求过快
                if (i < chunks.Count - 1)
                {
                    await Task.Delay(100);
                }
            }
            
            var finalResult = string.Join("", translatedChunks);
            _logger.LogInformation("分段翻译完成，共 {Count} 段", chunks.Count);
            
            return Result<string>.Success(finalResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "分段翻译失败");
            return Result<string>.Failure($"分段翻译失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 将文本分割成适当大小的块
    /// </summary>
    /// <param name="text">原文本</param>
    /// <param name="maxChunkSize">最大块大小</param>
    /// <returns>文本块列表</returns>
    private List<string> SplitTextIntoChunks(string text, int maxChunkSize)
    {
        var chunks = new List<string>();
        
        // 按段落分割
        var paragraphs = text.Split(new[] { "\n\n", "\r\n\r\n" }, StringSplitOptions.None);
        var currentChunk = new StringBuilder();
        
        foreach (var paragraph in paragraphs)
        {
            // 如果当前段落加上当前块超过限制，先保存当前块
            if (currentChunk.Length + paragraph.Length > maxChunkSize && currentChunk.Length > 0)
            {
                chunks.Add(currentChunk.ToString());
                currentChunk.Clear();
            }
            
            // 如果单个段落就超过限制，需要进一步分割
            if (paragraph.Length > maxChunkSize)
            {
                // 按句子分割
                var sentences = paragraph.Split(new[] { ". ", "! ", "? " }, StringSplitOptions.None);
                foreach (var sentence in sentences)
                {
                    if (currentChunk.Length + sentence.Length > maxChunkSize && currentChunk.Length > 0)
                    {
                        chunks.Add(currentChunk.ToString());
                        currentChunk.Clear();
                    }
                    currentChunk.Append(sentence);
                    if (!sentence.EndsWith(".") && !sentence.EndsWith("!") && !sentence.EndsWith("?"))
                    {
                        currentChunk.Append(". ");
                    }
                }
            }
            else
            {
                currentChunk.Append(paragraph);
                currentChunk.Append("\n\n");
            }
        }
        
        // 添加最后一块
        if (currentChunk.Length > 0)
        {
            chunks.Add(currentChunk.ToString().TrimEnd());
        }
        
        return chunks;
    }

    /// <summary>
    /// 翻译单个文本块
    /// </summary>
    /// <param name="text">文本块</param>
    /// <param name="sourceLanguage">源语言</param>
    /// <param name="targetLanguage">目标语言</param>
    /// <returns>翻译结果</returns>
    private async Task<Result<string>> TranslateChunkAsync(string text, string sourceLanguage, string targetLanguage)
    {
        var apis = new List<Func<string, string, string, Task<Result<string>>>>
        {
            TranslateWithGoogleTranslateAsync,
            TranslateWithMyMemoryAsync,
        };

        var errors = new List<string>();
        
        foreach (var api in apis)
        {
            try
            {
                var result = await api(text, sourceLanguage, targetLanguage);
                if (result.IsSuccess && !string.IsNullOrWhiteSpace(result.Value))
                {
                    return result;
                }
                else if (!result.IsSuccess)
                {
                    errors.Add(result.Error ?? "未知错误");
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        var errorMessage = errors.Count > 0 ? string.Join("; ", errors) : "所有翻译服务均不可用";
        return Result<string>.Failure($"翻译失败: {errorMessage}");
    }

    /// <summary>
    /// 使用 Google Translate (非官方接口) 翻译
    /// </summary>
    private async Task<Result<string>> TranslateWithGoogleTranslateAsync(string text, string sourceLanguage, string targetLanguage)
    {
        try
        {
            var sourceCode = ConvertToGoogleLangCode(sourceLanguage);
            var targetCode = ConvertToGoogleLangCode(targetLanguage);
            
            // 使用 Google Translate 的非官方 API
            var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={sourceCode}&tl={targetCode}&dt=t&q={Uri.EscapeDataString(text)}";
            
            var response = await _httpClient.GetStringAsync(url);
            
            // 解析 Google Translate 的响应格式
            // 格式: [[["翻译后的文本","原文",null,null,10],...],null,"en",...]
            var jsonDoc = JsonDocument.Parse(response);
            var root = jsonDoc.RootElement;
            
            if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
            {
                var firstElement = root[0];
                if (firstElement.ValueKind == JsonValueKind.Array)
                {
                    var translatedParts = new List<string>();
                    foreach (var part in firstElement.EnumerateArray())
                    {
                        if (part.ValueKind == JsonValueKind.Array && part.GetArrayLength() > 0)
                        {
                            var translatedText = part[0].GetString();
                            if (!string.IsNullOrEmpty(translatedText))
                            {
                                translatedParts.Add(translatedText);
                            }
                        }
                    }
                    
                    if (translatedParts.Count > 0)
                    {
                        return Result<string>.Success(string.Join("", translatedParts));
                    }
                }
            }
            
            return Result<string>.Failure("Google Translate 解析失败");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Google Translate 翻译失败");
            return Result<string>.Failure($"Google Translate 失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 使用 MyMemory API 翻译
    /// </summary>
    private async Task<Result<string>> TranslateWithMyMemoryAsync(string text, string sourceLanguage, string targetLanguage)
    {
        try
        {
            var sourceCode = ConvertLanguageCode(sourceLanguage);
            var targetCode = ConvertLanguageCode(targetLanguage);
            
            var url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={sourceCode}|{targetCode}";
            
            var response = await _httpClient.GetStringAsync(url);
            var jsonDoc = JsonDocument.Parse(response);
            var root = jsonDoc.RootElement;
            
            // 检查配额限制
            if (root.TryGetProperty("responseStatus", out var statusElement))
            {
                var status = statusElement.GetInt32();
                if (status == 429)
                {
                    return Result<string>.Failure("MyMemory 配额已用完");
                }
                
                if (status == 200)
                {
                    if (root.TryGetProperty("responseData", out var dataElement)
                        && dataElement.TryGetProperty("translatedText", out var translatedElement))
                    {
                        var translated = translatedElement.GetString();
                        if (!string.IsNullOrWhiteSpace(translated) && !translated.Contains("MYMEMORY WARNING"))
                        {
                            return Result<string>.Success(translated);
                        }
                    }
                }
            }
            
            return Result<string>.Failure("MyMemory 翻译失败");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MyMemory 翻译失败");
            return Result<string>.Failure($"MyMemory 失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 检测文本语言
    /// </summary>
    /// <param name="text">要检测的文本</param>
    /// <returns>检测到的语言代码</returns>
    public async Task<Result<string>> DetectLanguageAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Result<string>.Failure("检测文本不能为空");
        }

        try
        {
            // 使用简单的字符检测方法
            var chineseCharCount = Regex.Matches(text, @"[\u4e00-\u9fa5]").Count;
            var totalCharCount = text.Length;
            
            if (totalCharCount > 0 && (double)chineseCharCount / totalCharCount > 0.1)
            {
                return Result<string>.Success("zh-CN");
            }

            var japaneseCharCount = Regex.Matches(text, @"[\u3040-\u309f\u30a0-\u30ff]").Count;
            if (totalCharCount > 0 && (double)japaneseCharCount / totalCharCount > 0.1)
            {
                return Result<string>.Success("ja");
            }

            var koreanCharCount = Regex.Matches(text, @"[\uac00-\ud7af]").Count;
            if (totalCharCount > 0 && (double)koreanCharCount / totalCharCount > 0.1)
            {
                return Result<string>.Success("ko");
            }

            return Result<string>.Success("en");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "语言检测失败");
            return Result<string>.Failure($"语言检测失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 检查是否为相同语言
    /// </summary>
    private static bool IsSameLanguage(string lang1, string lang2)
    {
        var code1 = ConvertLanguageCode(lang1).ToLower();
        var code2 = ConvertLanguageCode(lang2).ToLower();
        return code1 == code2 || (code1.StartsWith("zh") && code2.StartsWith("zh"));
    }

    /// <summary>
    /// 转换语言代码格式
    /// </summary>
    private static string ConvertLanguageCode(string languageCode)
    {
        return languageCode.ToLower() switch
        {
            "zh-cn" or "zh" or "zh-hans" => "zh-CN",
            "zh-tw" or "zh-hant" => "zh-TW",
            "en" or "en-us" or "en-gb" => "en",
            "ja" => "ja",
            "ko" => "ko",
            "fr" => "fr",
            "de" => "de",
            "es" => "es",
            "ru" => "ru",
            "pt" => "pt",
            "it" => "it",
            _ => languageCode
        };
    }

    /// <summary>
    /// 转换为 Google Translate 语言代码
    /// </summary>
    private static string ConvertToGoogleLangCode(string languageCode)
    {
        return languageCode.ToLower() switch
        {
            "zh-cn" or "zh" or "zh-hans" => "zh-CN",
            "zh-tw" or "zh-hant" => "zh-TW",
            "en" or "en-us" or "en-gb" => "en",
            "ja" => "ja",
            "ko" => "ko",
            "fr" => "fr",
            "de" => "de",
            "es" => "es",
            "ru" => "ru",
            "pt" => "pt",
            "it" => "it",
            _ => "auto"
        };
    }
}
