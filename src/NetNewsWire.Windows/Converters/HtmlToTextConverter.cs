using System.Globalization;
using System.Text.RegularExpressions;

namespace NetNewsWire.Windows.Converters;

/// <summary>
/// HTML 转换为纯文本的转换器
/// 用于将 RSS 文章中的 HTML 内容转换为可读的纯文本
/// </summary>
public class HtmlToTextConverter : IValueConverter
{
    /// <summary>
    /// 将 HTML 转换为纯文本
    /// </summary>
    /// <param name="value">HTML 字符串</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="parameter">参数</param>
    /// <param name="culture">文化信息</param>
    /// <returns>纯文本字符串</returns>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string html)
            return value;

        return ConvertHtmlToText(html);
    }

    /// <summary>
    /// 不支持反向转换
    /// </summary>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException("HTML 到文本的转换不支持反向转换");
    }

    /// <summary>
    /// 将 HTML 转换为纯文本
    /// </summary>
    /// <param name="html">HTML 字符串</param>
    /// <returns>纯文本字符串</returns>
    private static string ConvertHtmlToText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        var text = html;

        // 1. 移除脚本和样式标签及其内容
        text = Regex.Replace(text, @"<script[^>]*>.*?</script>", string.Empty, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<style[^>]*>.*?</style>", string.Empty, RegexOptions.Singleline | RegexOptions.IgnoreCase);

        // 2. 将常见的块级标签转换为换行符
        text = Regex.Replace(text, @"</(p|div|h[1-6]|li|tr)>", "\n", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<(br|br/|br\s*/?)>", "\n", RegexOptions.IgnoreCase);

        // 3. 将表格单元格标签转换为制表符或空格
        text = Regex.Replace(text, @"</(td|th)>", " ", RegexOptions.IgnoreCase);

        // 4. 移除所有 HTML 标签
        text = Regex.Replace(text, @"<[^>]+>", string.Empty);

        // 5. 解码 HTML 实体
        text = DecodeHtmlEntities(text);

        // 6. 规范化空白字符
        text = Regex.Replace(text, @"[\t\r\f\v]+", " ");  // 将制表符等替换为空格
        text = Regex.Replace(text, @" {2,}", " ");         // 多个空格合并为一个
        text = Regex.Replace(text, @"\n\s*\n\s*\n+", "\n\n"); // 多个换行合并为两个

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
        // 使用 System.Web.HttpUtility 如果可用，否则手动解码常见实体
        try
        {
            // 尝试使用 System.Web.HttpUtility.HtmlDecode
            return System.Web.HttpUtility.HtmlDecode(text);
        }
        catch
        {
            // 如果不可用，手动解码常见实体
            return DecodeCommonHtmlEntities(text);
        }
    }

    /// <summary>
    /// 手动解码常见的 HTML 实体
    /// </summary>
    /// <param name="text">包含 HTML 实体的文本</param>
    /// <returns>解码后的文本</returns>
    private static string DecodeCommonHtmlEntities(string text)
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
        text = Regex.Replace(text, @"&#(\d+);", m => 
        {
            if (int.TryParse(m.Groups[1].Value, out var code))
                return ((char)code).ToString();
            return m.Value;
        });

        text = Regex.Replace(text, @"&#x([0-9a-fA-F]+);", m =>
        {
            if (int.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.HexNumber, null, out var code))
                return ((char)code).ToString();
            return m.Value;
        });

        return text;
    }
}
