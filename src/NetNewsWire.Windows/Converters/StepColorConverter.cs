using System.Globalization;

namespace NetNewsWire.Windows.Converters;

/// <summary>
/// 步骤颜色转换器
/// 当前步骤显示蓝色，其他步骤显示灰色
/// </summary>
public class StepColorConverter : IValueConverter
{
    /// <summary>
    /// 转换值
    /// </summary>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isActive)
        {
            return isActive ? Color.FromArgb("#0D6EFD") : Color.FromArgb("#6C757D");
        }
        return Color.FromArgb("#6C757D");
    }

    /// <summary>
    /// 反向转换值
    /// </summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
