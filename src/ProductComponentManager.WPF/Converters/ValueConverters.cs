using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ProductComponentManager.Core.Events;
using ProductComponentManager.WPF.Infrastructure;

namespace ProductComponentManager.WPF.Converters;

public class BoolToStatusTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isActive = value is bool b && b;
        return isActive
            ? LocalizationManager.Instance["StatusActive"]
            : LocalizationManager.Instance["StatusInactive"];
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool flag = value is bool b && b;
        if (parameter?.ToString() == "Inverse")
            flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isNotNull = value != null;
        if (parameter?.ToString() == "Inverse")
            isNotNull = !isNotNull;
        return isNotNull ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class SeverityToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is NotificationSeverity severity)
        {
            return severity switch
            {
                NotificationSeverity.Success => new SolidColorBrush(Color.FromRgb(22, 163, 74)),
                NotificationSeverity.Warning => new SolidColorBrush(Color.FromRgb(217, 119, 6)),
                NotificationSeverity.Error => new SolidColorBrush(Color.FromRgb(220, 38, 38)),
                _ => new SolidColorBrush(Color.FromRgb(37, 99, 235))
            };
        }
        return new SolidColorBrush(Color.FromRgb(71, 85, 105));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
