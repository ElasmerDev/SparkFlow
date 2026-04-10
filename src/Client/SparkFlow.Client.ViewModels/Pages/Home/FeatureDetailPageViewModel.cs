// -----------------------------------------------------------------------------
// File: FeatureDetailPageViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Home/FeatureDetailPageViewModel.cs
// Summary:
//   Represents the detail page opened from a Home feature card.
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Client.ViewModels.Shell;

namespace SparkFlow.Client.ViewModels.Pages.Home;

public sealed class FeatureDetailPageViewModel : ViewModelBase, IActivatable
{
    public FeatureDetailPageViewModel(
        string title,
        string subtitle,
        string summary,
        string operatorNote,
        string badgeText,
        IBrush badgeBackground,
        IBrush badgeForeground,
        IEnumerable<FeatureDetailSectionViewModel> sections,
        IRelayCommand backCommand)
    {
        Title = title;
        Subtitle = subtitle;
        Summary = summary;
        OperatorNote = operatorNote;
        BadgeText = badgeText;
        BadgeBackground = badgeBackground;
        BadgeForeground = badgeForeground;
        Sections = new ObservableCollection<FeatureDetailSectionViewModel>(sections);
        BackCommand = backCommand;
    }

    public string Title { get; }

    public string Subtitle { get; }

    public string Summary { get; }

    public string OperatorNote { get; }

    public string BadgeText { get; }

    public IBrush BadgeBackground { get; }

    public IBrush BadgeForeground { get; }

    public ObservableCollection<FeatureDetailSectionViewModel> Sections { get; }

    public IRelayCommand BackCommand { get; }

    public void OnEnter()
    {
    }

    public void OnExit()
    {
    }
}
