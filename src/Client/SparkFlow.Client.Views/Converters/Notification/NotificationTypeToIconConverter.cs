// -----------------------------------------------------------------------------
// File: NotificationTypeToIconConverter.cs
// Path: ./src/Client/SparkFlow.Client.Views/Converters/Notification/NotificationTypeToIconConverter.cs
// Summary:
//   Maps notification banners to compact ASCII-friendly status glyphs.
// -----------------------------------------------------------------------------
using Avalonia.Data.Converters;
using SparkFlow.External.Utilities.Notifications;
using System.Globalization;

namespace SparkFlow.Client.Views.Converters.Notification;

public sealed class NotificationTypeToIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var type = value is NotificationType t ? t : NotificationType.Info;

        return type switch
        {
            NotificationType.Success => "+",
            NotificationType.Warning => "!",
            NotificationType.Error => "x",
            _ => "i"
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
