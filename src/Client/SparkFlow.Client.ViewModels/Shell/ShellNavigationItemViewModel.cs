// -----------------------------------------------------------------------------
// File: ShellNavigationItemViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Shell/ShellNavigationItemViewModel.cs
// Summary:
//   Implements the ShellNavigationItemViewModel component.
//
// Responsibilities:
//   - Provide the implementation for ShellNavigationItemViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Material.Icons;

namespace SparkFlow.Client.ViewModels.Shell;

public sealed class ShellNavigationItemViewModel
{
    public ShellNavigationItemViewModel(string title, string subtitle, MaterialIconKind icon, ViewModelBase page)
    {
        Title = title;
        Subtitle = subtitle;
        Icon = icon;
        Page = page;
    }

    public string Title { get; }

    public string Subtitle { get; }

    public MaterialIconKind Icon { get; }

    public ViewModelBase Page { get; }
}
