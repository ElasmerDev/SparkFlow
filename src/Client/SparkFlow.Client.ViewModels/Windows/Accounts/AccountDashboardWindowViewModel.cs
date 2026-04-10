// -----------------------------------------------------------------------------
// File: AccountDashboardWindowViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Windows/Accounts/AccountDashboardWindowViewModel.cs
// Summary:
//   Implements the AccountDashboardWindowViewModel component.
//
// Responsibilities:
//   - Provide the implementation for AccountDashboardWindowViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Client.ViewModels.Services.Windows;
using SparkFlow.Client.ViewModels.Shell;

namespace SparkFlow.Client.ViewModels.Windows.Accounts;

public sealed class AccountDashboardWindowViewModel : ViewModelBase, IProfileBoundWindowViewModel
{
    public string ProfileId { get; set; } = string.Empty;
}
