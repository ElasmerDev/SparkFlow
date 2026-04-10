// -----------------------------------------------------------------------------
// File: NotificationTypeToBackgroundConverter.cs
// Path: ./src/Client/SparkFlow.Client.Views/Converters/Notification/NotificationTypeToBackgroundConverter.cs
// Summary:
//   Maps notification severities to the legacy status banner background.
// -----------------------------------------------------------------------------
using Avalonia.Data.Converters;
using Avalonia.Media;
using SparkFlow.External.Utilities.Notifications;
using System.Globalization;

namespace SparkFlow.Client.Views.Converters.Notification;

public sealed class NotificationTypeToBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var type = value is NotificationType t ? t : NotificationType.Info;

        return type switch
        {
            NotificationType.Success => new SolidColorBrush(Color.Parse("#1E6F43")),
            NotificationType.Warning => new SolidColorBrush(Color.Parse("#8A5A00")),
            NotificationType.Error => new SolidColorBrush(Color.Parse("#7A1B1B")),
            _ => new SolidColorBrush(Color.Parse("#1C4E80"))
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
