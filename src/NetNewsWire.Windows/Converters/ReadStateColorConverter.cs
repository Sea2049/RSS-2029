using System.Globalization;

namespace NetNewsWire.Windows.Converters;

/// <summary>
/// 已读状态颜色转换器
/// 已读文章显示灰色，未读文章显示默认颜色
/// </summary>
public class ReadStateColorConverter : IValueConverter
{
    /// <summary>
    /// 转换值
    /// </summary>
    /// <param name="value">源值</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="parameter">参数</param>
    /// <param name="culture">文化信息</param>
    /// <returns>颜色</returns>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isRead)
        {
            return isRead ? Colors.Gray : Colors.Black;
        }
        return Colors.Black;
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
