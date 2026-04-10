// -----------------------------------------------------------------------------
// File: NotificationHostViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Notifications/NotificationHostViewModel.cs
// Summary:
//   Implements the NotificationHostViewModel component.
//
// Responsibilities:
//   - Provide the implementation for NotificationHostViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.External.Utilities.Notifications;

namespace SparkFlow.Client.ViewModels.Notifications;

public sealed class NotificationHostViewModel : ViewModelBase
{
    public ObservableCollection<NotificationItem> Items { get; } = new();

    public int MaxVisible { get; set; } = 5;

    public IRelayCommand CloseCommand { get; }

    public NotificationHostViewModel()
    {
        CloseCommand = new RelayCommand<NotificationItem?>(item =>
        {
            if (item is not null)
            {
                Close(item);
            }
        });
    }

    public void Add(NotificationItem item)
    {
        while (Items.Count >= MaxVisible)
        {
            Items.RemoveAt(0);
        }

        Items.Add(item);
    }

    public void Close(NotificationItem item)
    {
        if (Items.Contains(item))
        {
            Items.Remove(item);
        }
    }
}
