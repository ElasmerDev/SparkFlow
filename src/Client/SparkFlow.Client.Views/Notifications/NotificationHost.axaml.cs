// -----------------------------------------------------------------------------
// File: NotificationHost.axaml.cs
// Path: ./src/Client/SparkFlow.Client.Views/Notifications/NotificationHost.axaml.cs
// Summary:
//   Implements the NotificationHost component.
//
// Responsibilities:
//   - Provide the implementation for NotificationHost
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using SparkFlow.Client.ViewModels.Notifications;
using System.Windows.Input;
using SparkFlow.External.Utilities.Notifications;

namespace SparkFlow.Client.Views.Notifications;

public partial class NotificationHost : UserControl
{
    private readonly NotificationHostViewModel _vm;

    public ICommand CloseCommand => _vm.CloseCommand;

    public NotificationHost()
    {
        InitializeComponent();

        _vm = (NotificationHostViewModel)DataContext!;

        ApplyPosition(NotificationHub.Instance.Position);
        NotificationHub.Instance.PositionChanged += OnPositionChanged;
        NotificationHub.Instance.Notified += OnNotified;
    }

    private void OnNotified(NotificationItem item, int durationMs)
    {
        Dispatcher.UIThread.Post(() =>
        {
            _vm.Add(item);

            DispatcherTimer.RunOnce(() =>
            {
                _vm.Close(item);
            }, TimeSpan.FromMilliseconds(Math.Max(500, durationMs)));
        });
    }

    private void OnPositionChanged(NotifyPosition position)
        => Dispatcher.UIThread.Post(() => ApplyPosition(position));

    private void ApplyPosition(NotifyPosition position)
    {
        (HorizontalAlignment, VerticalAlignment) = position switch
        {
            NotifyPosition.TopLeft => (HorizontalAlignment.Left, VerticalAlignment.Top),
            NotifyPosition.TopRight => (HorizontalAlignment.Right, VerticalAlignment.Top),
            NotifyPosition.BottomLeft => (HorizontalAlignment.Left, VerticalAlignment.Bottom),
            NotifyPosition.BottomRight => (HorizontalAlignment.Right, VerticalAlignment.Bottom),
            NotifyPosition.TopCenter => (HorizontalAlignment.Center, VerticalAlignment.Top),
            _ => (HorizontalAlignment.Center, VerticalAlignment.Bottom)
        };

        Margin = new Thickness(12);
    }

    protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        NotificationHub.Instance.PositionChanged -= OnPositionChanged;
        NotificationHub.Instance.Notified -= OnNotified;
    }
}
