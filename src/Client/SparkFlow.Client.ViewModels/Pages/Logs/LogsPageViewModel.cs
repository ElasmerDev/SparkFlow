// -----------------------------------------------------------------------------
// File: LogsPageViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Logs/LogsPageViewModel.cs
// Summary:
//   Implements the LogsPageViewModel component.
//
// Responsibilities:
//   - Provide the implementation for LogsPageViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.Shared.Logging.Models;
using SparkFlow.Shared.Logging.Services;

namespace SparkFlow.Client.ViewModels.Pages.Logs;

public sealed class LogsPageViewModel : ViewModelBase, IActivatable
{
    private readonly ISparkFlowLogStore? _logStore;
    private string _selectedLevel = "All";
    private string _selectedChannel = "All";
    private string? _searchText;
    private string? _runIdFilter;
    private string? _profileIdFilter;

    public LogsPageViewModel()
    {
        RefreshLogsCommand = new RelayCommand(RefreshLogs);
        ClearLogsCommand = new RelayCommand(ClearLogs);
        ExportLogsCommand = new RelayCommand(ExportLogs);

        LevelOptions = ["All", "INFO", "WARNING", "ERROR", "DEBUG", "EXCEPTION"];
        ChannelOptions = ["All", "SYSTEM", "NETWORK", "NOTIFICATION", "UI", "SCRIPT", "HINT"];

        SeedLogs();
        ApplyFilters();
    }

    public LogsPageViewModel(ISparkFlowLogStore logStore)
        : this()
    {
        _logStore = logStore ?? throw new ArgumentNullException(nameof(logStore));
        _logStore.EntryAdded += LogStoreEntryAdded;
        _logStore.Cleared += LogStoreCleared;
        RebuildFromLogStore();
    }

    public ObservableCollection<ClientLogEntryViewModel> Logs { get; } = new();

    public ObservableCollection<ClientLogEntryViewModel> FilteredLogs { get; } = new();

    public event EventHandler<ClientLogEntryViewModel>? RequestScrollToEnd;

    public IReadOnlyList<string> LevelOptions { get; }

    public IReadOnlyList<string> ChannelOptions { get; }

    public string SelectedLevel
    {
        get => _selectedLevel;
        set
        {
            if (SetProperty(ref _selectedLevel, value))
            {
                ApplyFilters();
            }
        }
    }

    public string SelectedChannel
    {
        get => _selectedChannel;
        set
        {
            if (SetProperty(ref _selectedChannel, value))
            {
                ApplyFilters();
            }
        }
    }

    public string? SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilters();
            }
        }
    }

    public string? RunIdFilter
    {
        get => _runIdFilter;
        set
        {
            if (SetProperty(ref _runIdFilter, value))
            {
                ApplyFilters();
            }
        }
    }

    public string? ProfileIdFilter
    {
        get => _profileIdFilter;
        set
        {
            if (SetProperty(ref _profileIdFilter, value))
            {
                ApplyFilters();
            }
        }
    }

    public string StatsText => $"Showing {FilteredLogs.Count} / {Logs.Count}";

    public IRelayCommand RefreshLogsCommand { get; }

    public IRelayCommand ClearLogsCommand { get; }

    public IRelayCommand ExportLogsCommand { get; }

    public void OnEnter()
    {
        if (_logStore is not null)
        {
            Dispatcher.UIThread.Post(RebuildFromLogStore);
        }
    }

    public void OnExit()
    {
    }

    private void SeedLogs()
    {
        Logs.Clear();

        Logs.Add(CreateEntry("SYSTEM", ClientLogLevel.Info, "run-210", "profile-01", "Client shell initialized and page registry loaded."));
        Logs.Add(CreateEntry("AGENT", ClientLogLevel.Info, "run-210", "profile-01", "Local agent heartbeat received successfully."));
        Logs.Add(CreateEntry("QUEUE", ClientLogLevel.Warning, "run-211", "profile-03", "Job lease is waiting for the next automation window."));
        Logs.Add(CreateEntry("UI", ClientLogLevel.Debug, "run-211", "profile-02", "Accounts page restored its last selected profile."));
        Logs.Add(CreateEntry("AGENT", ClientLogLevel.Error, "run-212", "profile-04", "Screenshot task was skipped because no device was attached."));
    }

    private static ClientLogEntryViewModel CreateEntry(
        string channel,
        ClientLogLevel level,
        string runId,
        string profileId,
        string text)
    {
        return new ClientLogEntryViewModel
        {
            Channel = channel,
            Level = level,
            RunId = runId,
            ProfileId = profileId,
            Text = text,
            TimestampText = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
        };
    }

    private void RefreshLogs()
    {
        if (_logStore is not null)
        {
            RebuildFromLogStore();
            return;
        }

        var newEntry = CreateEntry(
            "SYSTEM",
            ClientLogLevel.Info,
            $"run-{210 + Logs.Count}",
            $"profile-{(Logs.Count % 4) + 1:00}",
            "Logs page refresh requested from the client shell.");

        Logs.Add(newEntry);
        ApplyFilters();

        if (MatchesFilters(newEntry))
        {
            RequestScrollToEnd?.Invoke(this, newEntry);
        }
    }

    private void ClearLogs()
    {
        if (_logStore is not null)
        {
            _logStore.Clear();
            return;
        }

        Logs.Clear();
        FilteredLogs.Clear();
        OnPropertyChanged(nameof(StatsText));
    }

    private void ExportLogs()
    {
        var exportDirectory = Path.Combine(AppContext.BaseDirectory, "runtime", "logs", "exports");
        Directory.CreateDirectory(exportDirectory);

        var exportPath = Path.Combine(exportDirectory, $"client_logs_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        var builder = new StringBuilder();

        foreach (var entry in FilteredLogs)
        {
            builder.AppendLine(
                $"{entry.TimestampText} | {entry.LevelText} | {entry.Channel} | Run:{entry.RunId} | Profile:{entry.ProfileId} | {entry.Text}");
        }

        File.WriteAllText(exportPath, builder.ToString());
    }

    private void ApplyFilters()
    {
        FilteredLogs.Clear();

        foreach (var entry in Logs)
        {
            if (MatchesFilters(entry))
            {
                FilteredLogs.Add(entry);
            }
        }

        OnPropertyChanged(nameof(StatsText));
    }

    private bool MatchesFilters(ClientLogEntryViewModel entry)
    {
        if (!string.Equals(SelectedLevel, "All", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(entry.LevelText, SelectedLevel, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.Equals(SelectedChannel, "All", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(entry.Channel, SelectedChannel, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(SearchText) &&
            !entry.Text.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(RunIdFilter) &&
            !entry.RunId.Contains(RunIdFilter.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(ProfileIdFilter) &&
            !entry.ProfileId.Contains(ProfileIdFilter.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    private void LogStoreEntryAdded(object? sender, SparkFlowLogEntry entry)
        => Dispatcher.UIThread.Post(RebuildFromLogStore);

    private void LogStoreCleared(object? sender, EventArgs e)
        => Dispatcher.UIThread.Post(() =>
        {
            Logs.Clear();
            FilteredLogs.Clear();
            OnPropertyChanged(nameof(StatsText));
        });

    private void RebuildFromLogStore()
    {
        if (_logStore is null)
        {
            return;
        }

        Logs.Clear();

        foreach (var entry in _logStore.GetSnapshot())
        {
            Logs.Add(MapEntry(entry));
        }

        ApplyFilters();
    }

    private static ClientLogEntryViewModel MapEntry(SparkFlowLogEntry entry)
    {
        return new ClientLogEntryViewModel
        {
            Channel = string.IsNullOrWhiteSpace(entry.Channel) ? "SYSTEM" : entry.Channel,
            RunId = entry.RunId,
            ProfileId = entry.ProfileId,
            Text = string.IsNullOrWhiteSpace(entry.Message) ? entry.Exception : entry.Message,
            TimestampText = entry.Timestamp
                .ToLocalTime()
                .ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            Level = MapLevel(entry.Level)
        };
    }

    private static ClientLogLevel MapLevel(string? level)
    {
        return (level ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "WARNING" or "WARN" => ClientLogLevel.Warning,
            "ERROR" or "EXCEPTION" or "FATAL" => ClientLogLevel.Error,
            "DEBUG" or "TRACE" or "VERBOSE" => ClientLogLevel.Debug,
            _ => ClientLogLevel.Info
        };
    }
}
