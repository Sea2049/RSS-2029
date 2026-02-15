using System.Globalization;

namespace NetNewsWire.Windows.Converters;

/// <summary>
/// 反转布尔值转换器
/// 将 true 转换为 false，false 转换为 true
/// </summary>
public class InvertedBoolConverter : IValueConverter
{
    /// <summary>
    /// 转换值
    /// </summary>
    /// <param name="value">源值</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="parameter">参数</param>
    /// <param name="culture">文化信息</param>
    /// <returns>反转后的布尔值</returns>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return !boolValue;
        }
        return true;
    }

    /// <summary>
    /// 反向转换值
    /// </summary>
    /// <param name="value">源值</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="parameter">参数</param>
    /// <param name="culture">文化信息</param>
    /// <returns>反转后的布尔值</returns>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return !boolValue;
        }
        return false;
    }
}
