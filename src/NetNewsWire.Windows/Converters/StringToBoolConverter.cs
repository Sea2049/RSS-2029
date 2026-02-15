using System.Globalization;

namespace NetNewsWire.Windows.Converters;

/// <summary>
/// 字符串转布尔值转换器
/// 非空字符串返回 true，空字符串返回 false
/// </summary>
public class StringToBoolConverter : IValueConverter
{
    /// <summary>
    /// 转换值
    /// </summary>
    /// <param name="value">源值</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="parameter">参数</param>
    /// <param name="culture">文化信息</param>
    /// <returns>布尔值</returns>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string stringValue)
        {
            return !string.IsNullOrEmpty(stringValue);
        }
        return false;
    }

    /// <summary>
    /// 反向转换值
    /// </summary>
    /// <param name="value">源值</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="parameter">参数</param>
    /// <param name="culture">文化信息</param>
    /// <returns>不支持</returns>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
