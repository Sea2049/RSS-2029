using System.Globalization;

namespace NetNewsWire.Windows.Converters;

/// <summary>
/// 大于零转换器
/// 将数值转换为布尔值（大于零返回 true）
/// </summary>
public class GreaterThanZeroConverter : IValueConverter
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
        if (value is int intValue)
        {
            return intValue > 0;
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
