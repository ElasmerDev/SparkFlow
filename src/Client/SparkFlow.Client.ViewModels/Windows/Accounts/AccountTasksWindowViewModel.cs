// -----------------------------------------------------------------------------
// File: AccountTasksWindowViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Windows/Accounts/AccountTasksWindowViewModel.cs
// Summary:
//   Implements the AccountTasksWindowViewModel component.
//
// Responsibilities:
//   - Provide the implementation for AccountTasksWindowViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Client.ViewModels.Services.Windows;
using SparkFlow.Client.ViewModels.Shell;

namespace SparkFlow.Client.ViewModels.Windows.Accounts;

public sealed class AccountTasksWindowViewModel : ViewModelBase, IProfileBoundWindowViewModel
{
    public string ProfileId { get; set; } = string.Empty;
}
