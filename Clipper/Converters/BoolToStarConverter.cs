using System;
using System.Globalization;
using System.Windows.Data;

namespace Clipper.Converters;

// 핀 여부를 ★ / ☆ 로 표시
public class BoolToStarConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b && b ? "★" : "☆";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
