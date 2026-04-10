// -----------------------------------------------------------------------------
// File: MainWindowViewModel.cs
// Path: ./src/Admin/SparkFlow.Admin.ViewModels/MainWindowViewModel.cs
// Summary:
//   Implements the MainWindowViewModel component.
//
// Responsibilities:
//   - Provide the implementation for MainWindowViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using CommunityToolkit.Mvvm.ComponentModel;

namespace SparkFlow.Admin.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "SparkFlow Admin";
}
