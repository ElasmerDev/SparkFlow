// -----------------------------------------------------------------------------
// File: NotificationTypeToForegroundConverter.cs
// Path: ./src/Client/SparkFlow.Client.Views/Converters/Notification/NotificationTypeToForegroundConverter.cs
// Summary:
//   Maps legacy notification banners to a readable foreground color.
// -----------------------------------------------------------------------------
using Avalonia.Data.Converters;
using Avalonia.Media;
using System.Globalization;

namespace SparkFlow.Client.Views.Converters.Notification;

public sealed class NotificationTypeToForegroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Brushes.White;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
