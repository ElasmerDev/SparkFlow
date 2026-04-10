// -----------------------------------------------------------------------------
// File: HealthStateToIconConverter.cs
// Path: ./src/Client/SparkFlow.Client.Views/Converters/Health/HealthStateToIconConverter.cs
// Summary:
//   Maps health row states to Material icons.
// -----------------------------------------------------------------------------
using Avalonia.Data.Converters;
using Material.Icons;
using SparkFlow.Abstractions.Models;
using System.Globalization;

namespace SparkFlow.Client.Views.Converters.Health;

public sealed class HealthStateToIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not HealthCheckItemState state)
        {
            return MaterialIconKind.HelpCircleOutline;
        }

        return state switch
        {
            HealthCheckItemState.Pending => MaterialIconKind.ClockOutline,
            HealthCheckItemState.Running => MaterialIconKind.ProgressClock,
            HealthCheckItemState.Ok => MaterialIconKind.CheckCircle,
            HealthCheckItemState.Warning => MaterialIconKind.AlertCircle,
            HealthCheckItemState.Error => MaterialIconKind.CloseCircle,
            _ => MaterialIconKind.HelpCircleOutline
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
