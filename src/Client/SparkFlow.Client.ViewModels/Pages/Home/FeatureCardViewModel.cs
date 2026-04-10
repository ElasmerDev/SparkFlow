// -----------------------------------------------------------------------------
// File: FeatureCardViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Home/FeatureCardViewModel.cs
// Summary:
//   Represents a clickable feature card shown on the Home page.
// -----------------------------------------------------------------------------
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;

namespace SparkFlow.Client.ViewModels.Pages.Home;

public sealed class FeatureCardViewModel
{
    public FeatureCardViewModel(
        string name,
        string description,
        string badgeText,
        IBrush badgeBackground,
        IBrush badgeForeground,
        string openHint,
        IRelayCommand openCommand)
    {
        Name = name;
        Description = description;
        BadgeText = badgeText;
        BadgeBackground = badgeBackground;
        BadgeForeground = badgeForeground;
        OpenHint = openHint;
        OpenCommand = openCommand;
    }

    public string Name { get; }

    public string Description { get; }

    public string BadgeText { get; }

    public IBrush BadgeBackground { get; }

    public IBrush BadgeForeground { get; }

    public string OpenHint { get; }

    public IRelayCommand OpenCommand { get; }

    public bool HasBadge => !string.IsNullOrWhiteSpace(BadgeText);
}
