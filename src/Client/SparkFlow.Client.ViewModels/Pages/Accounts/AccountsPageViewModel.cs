// -----------------------------------------------------------------------------
// File: AccountsPageViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Accounts/AccountsPageViewModel.cs
// Summary:
//   Implements the AccountsPageViewModel component.
//
// Responsibilities:
//   - Provide the implementation for AccountsPageViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using SettingsStore;
using SettingsStore.Interfaces;
using System.Collections.ObjectModel;
using SparkFlow.Agent.Contracts;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Client.Contracts;
using SparkFlow.Client.ViewModels.Services.Windows;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.Adb.Models;
using SparkFlow.External.Emulator.Abstractions;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;
using SparkFlow.Shared.Core.Notifications;

namespace SparkFlow.Client.ViewModels.Pages.Accounts;

public sealed class AccountsPageViewModel : ViewModelBase, IActivatable
{
    private readonly ISettingsAccessorAsync? _settingsAccessor;
    private readonly bool _runtimeMode;

    private readonly IEmulator? _emulator;
    private readonly IPlatformRequirementGuard? _platformGuard;
    private readonly IAdbClient? _adb;
    private readonly IProfilesStore? _profilesStore;
    private readonly ProfileDeviceBinder? _profileBinder;
    private readonly ProfileDeviceResolver? _profileResolver;
    private readonly IProfilesAutoBinder? _autoBinder;
    private readonly IAccountsSelector? _accountsSelector;
    private readonly IAccountWindowsService? _accountWindows;
    private readonly IDialogService? _dialogs;
    private readonly IAppNotificationService _notifications;

    private readonly SemaphoreSlim _gate = new(1, 1);
    private ProfileItemViewModel? _selectedProfile;
    private bool _suppressSelectionSave;
    private bool _entered;
    private int _profileChangedScheduled;
    private bool _ignoreProfileChanged;
    private bool _showWarning;
    private string _warningText = "No instances found.";
    private int _accountCounter;

    public AccountsPageViewModel()
        : this(SettingsAccessorFactory.CreateInMemory())
    {
    }

    public AccountsPageViewModel(ISettingsAccessorAsync settingsAccessor)
    {
        _notifications = NullAppNotificationService.Instance;
        _settingsAccessor = settingsAccessor;
        RefreshCommand = new AsyncRelayCommand(RefreshSampleAsync);
        AddAccountCommand = new AsyncRelayCommand(AddSampleAccountAsync);

        SeedProfiles();
    }

    public AccountsPageViewModel(
        IEmulator emulator,
        IPlatformRequirementGuard platformGuard,
        IAdbClient adbClient,
        IProfilesStore profilesStore,
        IAccountsSelector accountsSelector,
        ProfileDeviceBinder profileBinder,
        ProfileDeviceResolver profileResolver,
        IProfilesAutoBinder autoBinder,
        IAccountWindowsService accountWindowsService,
        IDialogService dialogs,
        IAppNotificationService notifications)
    {
        _notifications = notifications ?? NullAppNotificationService.Instance;
        _runtimeMode = true;
        _emulator = emulator;
        _platformGuard = platformGuard;
        _adb = adbClient;
        _profilesStore = profilesStore;
        _accountsSelector = accountsSelector;
        _profileBinder = profileBinder;
        _profileResolver = profileResolver;
        _autoBinder = autoBinder;
        _accountWindows = accountWindowsService;
        _dialogs = dialogs;

        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
        AddAccountCommand = new AsyncRelayCommand(AddAccountAsync);
    }

    public ObservableCollection<ProfileItemViewModel> Profiles { get; } = new();

    public ProfileItemViewModel? SelectedProfile
    {
        get => _selectedProfile;
        set
        {
            if (!RaiseAndSetIfChanged(ref _selectedProfile, value))
            {
                return;
            }

            if (_runtimeMode)
            {
                if (_suppressSelectionSave)
                {
                    return;
                }

                try
                {
                    _accountsSelector?.Select(value?.Id);
                }
                catch (Exception ex)
                {
                    MLogger.Instance.Error(LogChannel.UI, $"[Accounts] Failed to set SelectedProfile: {ex.Message}");
                }

                return;
            }

            if (_settingsAccessor is not null)
            {
                _settingsAccessor.Current.SelectedProfile = value?.Id ?? string.Empty;
                _settingsAccessor.Save();
            }
        }
    }

    public bool ShowNoFreeInstancesWarning
    {
        get => _showWarning;
        private set => RaiseAndSetIfChanged(ref _showWarning, value);
    }

    public string WarningText
    {
        get => _warningText;
        private set => RaiseAndSetIfChanged(ref _warningText, value);
    }

    public IAsyncRelayCommand RefreshCommand { get; }

    public IAsyncRelayCommand AddAccountCommand { get; }

    public void OnEnter()
    {
        if (!_runtimeMode)
        {
            RestoreSelectedProfile();
            return;
        }

        if (_entered)
        {
            return;
        }

        _entered = true;

        _profilesStore!.ProfileChanged -= OnProfileChanged;
        _profilesStore.ProfileChanged += OnProfileChanged;

        var req = _platformGuard!.Validate();
        if (!req.IsOk)
        {
            ShowNoFreeInstancesWarning = true;
            var steps = req.FixSteps.Count == 0 ? string.Empty : "\n\n- " + string.Join("\n- ", req.FixSteps);
            WarningText = $"{req.Title}\n{req.Message}{steps}";
            return;
        }

        _ = RefreshFastAsync();
    }

    public void OnExit()
    {
        if (!_runtimeMode)
        {
            return;
        }

        if (!_entered)
        {
            return;
        }

        _entered = false;
        _profilesStore!.ProfileChanged -= OnProfileChanged;

        foreach (var vm in Profiles)
        {
            vm.DeleteRequested -= OnDeleteRequested;
        }
    }

    private void SeedProfiles()
    {
        Profiles.Clear();

        AddSeedProfile("Account 01", "MuMu Player 1", "MuMu", "Online just now", true);
        AddSeedProfile("Account 02", "MuMu Player 2", "MuMu", "Idle for 9 minutes", false);
        AddSeedProfile("Account 03", "MuMu Player 3", "MuMu", "Waiting for manual review", false);
        AddSeedProfile("Account 04", "MuMu Player 4", "MuMu", "Last opened 28 minutes ago", true);

        RestoreSelectedProfile();
        UpdateWarningState();
    }

    private void AddSeedProfile(string name, string instanceName, string emulatorName, string lastActiveText, bool active)
    {
        _accountCounter++;
        Profiles.Add(new ProfileItemViewModel(
            $"profile-{_accountCounter:00}",
            name,
            instanceName,
            emulatorName,
            lastActiveText,
            active,
            RemoveProfile));
    }

    private Task RefreshSampleAsync()
    {
        for (var index = 0; index < Profiles.Count; index++)
        {
            var profile = Profiles[index];
            profile.LastActiveText = index switch
            {
                0 => "Synced with local agent just now",
                1 => "Device check completed 2 minutes ago",
                2 => "Queued for the next routine window",
                _ => "Refreshed from the current client session"
            };
        }

        UpdateWarningState();
        return Task.CompletedTask;
    }

    private Task AddSampleAccountAsync()
    {
        _accountCounter++;

        var profile = new ProfileItemViewModel(
            $"profile-{_accountCounter:00}",
            $"Account {_accountCounter:00}",
            $"MuMu Player {_accountCounter}",
            "MuMu",
            "Freshly created and waiting for first run",
            false,
            RemoveProfile);

        Profiles.Add(profile);
        SelectedProfile = profile;
        UpdateWarningState();
        return Task.CompletedTask;
    }

    private void RemoveProfile(ProfileItemViewModel profile)
    {
        var removedSelected = ReferenceEquals(SelectedProfile, profile);
        Profiles.Remove(profile);

        if (removedSelected)
        {
            SelectedProfile = Profiles.Count > 0 ? Profiles[0] : null;
        }

        UpdateWarningState();
    }

    private void UpdateWarningState()
    {
        if (Profiles.Count == 0)
        {
            ShowNoFreeInstancesWarning = true;
            WarningText = "No account cards are available right now. Add an account to start again.";
            return;
        }

        ShowNoFreeInstancesWarning = false;
        WarningText = "No instances found.";
    }

    private void RestoreSelectedProfile()
    {
        if (Profiles.Count == 0)
        {
            SelectedProfile = null;
            return;
        }

        var selectedId = _settingsAccessor?.Current.SelectedProfile;
        if (!string.IsNullOrWhiteSpace(selectedId))
        {
            foreach (var profile in Profiles)
            {
                if (string.Equals(profile.Id, selectedId, StringComparison.OrdinalIgnoreCase))
                {
                    SelectedProfile = profile;
                    return;
                }
            }
        }

        SelectedProfile = Profiles[0];
    }

    private void OnProfileChanged(string profileId)
    {
        if (!_entered || _ignoreProfileChanged)
        {
            return;
        }

        if (Interlocked.Exchange(ref _profileChangedScheduled, 1) == 1)
        {
            return;
        }

        Dispatcher.UIThread.Post(async () =>
        {
            try
            {
                if (_entered)
                {
                    await RefreshFastAsync().ConfigureAwait(false);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _profileChangedScheduled, 0);
            }
        });
    }

    private async Task RunExclusiveAsync(Func<Task> action)
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            await action().ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private Task RefreshFastAsync()
        => RunExclusiveAsync(RefreshFastCoreAsync);

    private async Task RefreshFastCoreAsync()
    {
        _ignoreProfileChanged = true;
        try
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                await _autoBinder!.AutoBindUnboundProfilesAsync(cts.Token).ConfigureAwait(false);
            }
            catch
            {
            }

            var instances = GetInstancesSafe()
                .OrderBy(i => GetStableInstanceSortKey(i))
                .ToList();

            var allProfiles = await _profilesStore!.LoadAllAsync().ConfigureAwait(false);

            var existingIds = instances
                .Select(i => NormalizeId(i.InstanceId))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var shown = allProfiles
                .Where(p =>
                {
                    var pid = NormalizeId(p.InstanceId);
                    return !string.IsNullOrWhiteSpace(pid) && existingIds.Contains(pid);
                })
                .OrderBy(GetStableProfileSortKey)
                .ToList();

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                Profiles.Clear();

                foreach (var profile in shown)
                {
                    var pid = NormalizeId(profile.InstanceId);
                    var instance = instances.FirstOrDefault(i =>
                        string.Equals(NormalizeId(i.InstanceId), pid, StringComparison.OrdinalIgnoreCase));

                    var baseLabel = instance is null
                        ? $"Instance #{profile.InstanceId ?? "?"}"
                        : instance.Name;
                    var emulatorLabel = GetEmulatorDisplayName(instance);

                    var vm = new ProfileItemViewModel(_profilesStore, _accountWindows!, profile, baseLabel, emulatorLabel);
                    vm.DeleteRequested += OnDeleteRequested;
                    Profiles.Add(vm);
                }

                RestoreRuntimeSelection();
                UpdateWarningFromInstances(instances.Count);
            });

            _ = WarmupBindingAsync();
        }
        catch (Exception ex)
        {
            MLogger.Instance.Error(LogChannel.UI, $"[Accounts] FastRefresh failed: {ex}");
        }
        finally
        {
            _ignoreProfileChanged = false;
        }
    }

    private void UpdateWarningFromInstances(int instancesCount)
    {
        if (instancesCount <= 0)
        {
            ShowNoFreeInstancesWarning = true;
            WarningText = "No emulator instances found.";
        }
        else
        {
            ShowNoFreeInstancesWarning = false;
        }
    }

    private async Task WarmupBindingAsync()
    {
        try
        {
            EnsureAdbServerLight();
            await Task.Delay(250).ConfigureAwait(false);

            foreach (var vm in Profiles)
            {
                var profile = vm.Model!;
                var beforeGuid = profile.Binding?.BoundGuid;

                _profileResolver!.Resolve(profile);

                var afterGuid = profile.Binding?.BoundGuid;
                if (!string.Equals(beforeGuid, afterGuid, StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(afterGuid))
                {
                    await _profilesStore!.SaveAsync(profile, CancellationToken.None).ConfigureAwait(false);
                }

                var readyDevices = GetReadyDevicesSafe();
                var serial = profile.AdbSerial;
                var online = false;

                if (!string.IsNullOrWhiteSpace(serial))
                {
                    serial = serial.Trim();
                    online = readyDevices.Any(d =>
                        string.Equals(d.Serial, serial, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(d.State, "device", StringComparison.OrdinalIgnoreCase));
                }

                await Dispatcher.UIThread.InvokeAsync(() => vm.UpdateConnectionStatus(online, serial));
                await Task.Delay(120).ConfigureAwait(false);
            }
        }
        catch
        {
        }
    }

    private Task RefreshAsync()
        => RefreshFastAsync();

    private Task AddAccountAsync()
        => RunExclusiveAsync(AddAccountCoreAsync);

    private async Task AddAccountCoreAsync()
    {
        try
        {
            var req = _platformGuard!.Validate();
            if (!req.IsOk)
            {
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    ShowNoFreeInstancesWarning = true;
                    var steps = req.FixSteps.Count == 0 ? string.Empty : "\n\n- " + string.Join("\n- ", req.FixSteps);
                    WarningText = $"{req.Title}\n{req.Message}{steps}";
                });

                return;
            }

            var instances = GetInstancesSafe()
                .OrderBy(i => GetStableInstanceSortKey(i))
                .ToList();

            if (instances.Count == 0)
            {
                Notify("Accounts", "No emulator instances found.", AppNotificationSeverity.Warning, 4000);
                return;
            }

            var allProfiles = await _profilesStore!.LoadAllAsync().ConfigureAwait(false);

            var usedInstanceIds = allProfiles
                .Select(p => NormalizeId(p.InstanceId))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var freeInstance = instances.FirstOrDefault(i =>
                !usedInstanceIds.Contains(NormalizeId(i.InstanceId) ?? string.Empty));

            if (freeInstance is null)
            {
                Notify("Accounts", "No free instances available.", AppNotificationSeverity.Warning, 4000);
                return;
            }

            EnsureAdbServerLight();

            var candidateSerial = TryBuildSerialFromPort(freeInstance);
            if (!string.IsNullOrWhiteSpace(candidateSerial))
            {
                TryAdbConnect(candidateSerial);
                await Task.Delay(250).ConfigureAwait(false);
            }

            var devices = GetReadyDevicesSafe();

            var usedSerials = allProfiles
                .Where(p => !string.IsNullOrWhiteSpace(p.AdbSerial))
                .Select(p => p.AdbSerial!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var chosenSerial = devices.FirstOrDefault(d => !usedSerials.Contains(d.Serial))?.Serial;

            var profile = new AccountProfile
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = $"Account {allProfiles.Count + 1}",
                InstanceId = freeInstance.InstanceId,
                Active = false,
                AdbSerial = chosenSerial,
                CreatedAt = DateTimeOffset.Now,
                LastRun = null
            };

            if (!string.IsNullOrWhiteSpace(chosenSerial))
            {
                _profileBinder!.BindBestEffort(profile, chosenSerial);
            }

            await _profilesStore.SaveAsync(profile, CancellationToken.None).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(profile.AdbSerial))
            {
                try
                {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                    await _autoBinder!.AutoBindUnboundProfilesAsync(cts.Token).ConfigureAwait(false);

                    var allReloaded = await _profilesStore.LoadAllAsync().ConfigureAwait(false);
                    var updated = allReloaded.FirstOrDefault(x => x.Id == profile.Id);
                    if (updated is not null)
                    {
                        profile = updated;
                    }
                }
                catch
                {
                }
            }

            Notify(
                "Accounts",
                $"Account added: {profile.Name} (Instance '{profile.InstanceId ?? "?"}')",
                AppNotificationSeverity.Success,
                3500);

            await RefreshFastCoreAsync().ConfigureAwait(false);

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                SelectedProfile = Profiles.FirstOrDefault(x => x.Id == profile.Id);
            });
        }
        catch (Exception ex)
        {
            MLogger.Instance.Error(LogChannel.UI, $"[Accounts] AddAccount failed: {ex}");
        }
    }

    private void OnDeleteRequested(ProfileItemViewModel vm)
        => _ = DeleteProfileAsync(vm);

    private Task DeleteProfileAsync(ProfileItemViewModel vm)
        => RunExclusiveAsync(() => DeleteProfileCoreAsync(vm));

    private async Task DeleteProfileCoreAsync(ProfileItemViewModel vm)
    {
        var result = await _dialogs!.ShowConfirmAsync(
            "Delete Account",
            $"Delete this account?\n\n- {vm.Name}",
            yesText: "Delete",
            noText: "Cancel").ConfigureAwait(false);

        if (!result.IsAccepted)
        {
            return;
        }

        await _profilesStore!.DeleteAsync(vm.Id, CancellationToken.None).ConfigureAwait(false);
        await RefreshFastCoreAsync().ConfigureAwait(false);
    }

    private void Notify(string title, string message, AppNotificationSeverity severity, int durationMs)
        => _notifications.Show(new AppNotificationRequest(title, message, severity, durationMs));

    private void RestoreRuntimeSelection()
    {
        _suppressSelectionSave = true;
        try
        {
            var selectedId = _accountsSelector!.SelectedProfileId;
            if (!string.IsNullOrWhiteSpace(selectedId))
            {
                var match = Profiles.FirstOrDefault(p => p.Id == selectedId);
                if (match is not null)
                {
                    SelectedProfile = match;
                    return;
                }
            }

            if (Profiles.Count > 0)
            {
                SelectedProfile = Profiles[0];
            }
        }
        finally
        {
            _suppressSelectionSave = false;
        }
    }

    private IReadOnlyList<IEmulatorInstance> GetInstancesSafe()
    {
        try
        {
            return _emulator!.ScanInstances();
        }
        catch
        {
            return Array.Empty<IEmulatorInstance>();
        }
    }

    private IReadOnlyList<AdbDevice> GetReadyDevicesSafe()
    {
        try
        {
            return _adb!.Devices()
                .Where(d => d.State == "device")
                .ToList();
        }
        catch
        {
            return Array.Empty<AdbDevice>();
        }
    }

    private void EnsureAdbServerLight()
    {
        try
        {
            _adb!.StartServer();
        }
        catch
        {
        }
    }

    private static string? NormalizeId(string? id)
        => string.IsNullOrWhiteSpace(id) ? null : id.Trim();

    private static int ExtractTrailingNumber(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return int.MaxValue;
        }

        var index = text.Length - 1;
        while (index >= 0 && char.IsDigit(text[index]))
        {
            index--;
        }

        var digits = text[(index + 1)..];
        return int.TryParse(digits, out var number) ? number : int.MaxValue;
    }

    private static (int num, string id) GetStableInstanceSortKey(IEmulatorInstance instance)
    {
        var id = NormalizeId(instance.InstanceId) ?? string.Empty;
        return (ExtractTrailingNumber(id), id);
    }

    private static (int num, string id) GetStableProfileSortKey(AccountProfile profile)
    {
        var id = NormalizeId(profile.InstanceId) ?? string.Empty;
        return (ExtractTrailingNumber(id), id);
    }

    private static string? TryBuildSerialFromPort(IAdbPortProvider instance)
    {
        try
        {
            if (instance.AdbPort is int port && port >= 5555)
            {
                return $"127.0.0.1:{port}";
            }
        }
        catch
        {
        }

        return null;
    }

    private void TryAdbConnect(string serial)
    {
        try
        {
            _adb!.RunRaw($"connect {serial}", timeoutMs: 4000);
        }
        catch
        {
        }
    }

    private string GetEmulatorDisplayName(IEmulatorInstance? instance)
    {
        var typeName = instance?.GetType().Name ?? _emulator?.GetType().Name ?? string.Empty;

        if (typeName.EndsWith("Instance", StringComparison.OrdinalIgnoreCase))
        {
            typeName = typeName[..^"Instance".Length];
        }

        if (typeName.EndsWith("Emulator", StringComparison.OrdinalIgnoreCase))
        {
            typeName = typeName[..^"Emulator".Length];
        }

        return string.IsNullOrWhiteSpace(typeName) ? "Emulator" : typeName;
    }
}
