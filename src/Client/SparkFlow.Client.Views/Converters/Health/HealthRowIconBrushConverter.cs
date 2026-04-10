// -----------------------------------------------------------------------------
// File: HealthRowIconBrushConverter.cs
// Path: ./src/Client/SparkFlow.Client.Views/Converters/Health/HealthRowIconBrushConverter.cs
// Summary:
//   Resolves state-aware brushes for the legacy health-check row icons.
// -----------------------------------------------------------------------------
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using SparkFlow.Abstractions.Models;
using System.Globalization;

namespace SparkFlow.Client.Views.Converters.Health;

public sealed class HealthRowIconBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not HealthCheckItemState state)
        {
            return GetBrushOrColor("SukiLowText", "SukiText", "SystemControlForegroundBaseHighBrush") ?? Brushes.White;
        }

        return state switch
        {
            HealthCheckItemState.Ok =>
                GetBrushOrColor(
                    "SukiSuccessColor",
                    "SystemFillColorSuccessBrush",
                    "SystemAccentColorBrush",
                    "SystemControlForegroundAccentBrush") ?? Brushes.LimeGreen,

            HealthCheckItemState.Warning =>
                GetBrushOrColor(
                    "SukiWarningColor",
                    "SystemFillColorCautionBrush",
                    "SystemFillColorAttentionBrush",
                    "SystemControlForegroundBaseMediumBrush") ?? Brushes.Gold,

            HealthCheckItemState.Error =>
                GetBrushOrColor(
                    "SukiDangerColor",
                    "SystemFillColorCriticalBrush",
                    "SystemFillColorDangerBrush",
                    "SystemControlForegroundBaseHighBrush") ?? Brushes.Red,

            HealthCheckItemState.Running =>
                GetBrushOrColor(
                    "SukiInformationColor",
                    "SystemAccentColorBrush",
                    "SystemControlForegroundAccentBrush",
                    "SystemControlForegroundBaseHighBrush") ?? Brushes.White,

            _ => GetBrushOrColor("SukiLowText", "SukiText", "SystemControlForegroundBaseHighBrush") ?? Brushes.White
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();

    private static IBrush? GetBrushOrColor(params string[] keys)
    {
        foreach (var key in keys)
        {
            var result = TryGetResource(key);
            if (result is IBrush brush)
            {
                return brush;
            }

            if (result is Color color)
            {
                return new SolidColorBrush(color);
            }
        }

        return null;
    }

    private static object? TryGetResource(string key)
    {
        try
        {
            return Application.Current is not null
                && Application.Current.TryGetResource(key, Application.Current.ActualThemeVariant, out var resource)
                ? resource
                : null;
        }
        catch
        {
            return null;
        }
    }
}
