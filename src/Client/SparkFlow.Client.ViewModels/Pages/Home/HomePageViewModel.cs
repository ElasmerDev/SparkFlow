// -----------------------------------------------------------------------------
// File: HomePageViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Home/HomePageViewModel.cs
// Summary:
//   Implements the HomePageViewModel component.
//
// Responsibilities:
//   - Provide the implementation for HomePageViewModel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using SparkFlow.Client.ViewModels.Shell;

namespace SparkFlow.Client.ViewModels.Pages.Home;

public sealed class HomePageViewModel : ViewModelBase, IActivatable
{
    private FeatureDetailPageViewModel? _activeFeaturePage;

    public HomePageViewModel(AppInfoViewModel appInfo)
    {
        AppInfo = appInfo;
        BackToOverviewCommand = new RelayCommand(CloseFeaturePage);
        Features = new ObservableCollection<FeatureCardViewModel>(CreateFeatures());
    }

    public AppInfoViewModel AppInfo { get; }

    public ObservableCollection<FeatureCardViewModel> Features { get; }

    public IRelayCommand BackToOverviewCommand { get; }

    public FeatureDetailPageViewModel? ActiveFeaturePage
    {
        get => _activeFeaturePage;
        private set
        {
            if (!SetProperty(ref _activeFeaturePage, value))
            {
                return;
            }

            RaisePropertyChanged(nameof(IsOverviewVisible));
            RaisePropertyChanged(nameof(IsFeaturePageOpen));
        }
    }

    public bool IsOverviewVisible => ActiveFeaturePage is null;

    public bool IsFeaturePageOpen => ActiveFeaturePage is not null;

    public void OnEnter()
    {
    }

    public void OnExit()
    {
        CloseFeaturePage();
    }

    private IReadOnlyList<FeatureCardViewModel> CreateFeatures()
    {
        FeatureDetailPageViewModel buildCastlePage = CreateFeaturePage(
            title: "Build Castle to Level 15",
            subtitle: "The default production path for early and mid-game account progression.",
            summary: "This flow keeps the castle path moving while checking upgrade prerequisites, resource availability, and the current city state before every major step.",
            operatorNote: "Best used as the baseline automation path when a new farm is prepared and the operator wants stable, predictable growth.",
            badgeText: "NEW",
            badgeBackground: CreateBrush("#22C55E"),
            badgeForeground: Brushes.White,
            sections:
            [
                new FeatureDetailSectionViewModel(
                    "Upgrade Path",
                    "Prioritizes castle dependencies first, then advances the castle only when every required building is already ready."),
                new FeatureDetailSectionViewModel(
                    "Resource Guardrails",
                    "Stops risky upgrades when food, wood, stone, or gold would drop below the minimum safety window configured for the route."),
                new FeatureDetailSectionViewModel(
                    "Automation Surface",
                    "Designed to be the clean MVP surface for the end-to-end farm loop: snapshot, plan, execute, report.")
            ]);

        FeatureDetailPageViewModel monsterHuntingPage = CreateFeaturePage(
            title: "Monster Hunting",
            subtitle: "A controlled combat flow for farming rewards without destabilizing the account.",
            summary: "This route prepares a hunting pass that focuses on safe target selection, sensible march usage, and reward collection after each attack window.",
            operatorNote: "The page is ready for expansion and is positioned as the next tactical feature after the castle route becomes fully stable.",
            badgeText: "UPDATED",
            badgeBackground: CreateBrush("#F59E0B"),
            badgeForeground: Brushes.Black,
            sections:
            [
                new FeatureDetailSectionViewModel(
                    "Targeting Strategy",
                    "Keeps the flow focused on monsters that match the active account state instead of overextending into expensive or slow fights."),
                new FeatureDetailSectionViewModel(
                    "Safety Windows",
                    "Prevents the route from consuming key marches or interrupting critical city actions while another priority flow is running."),
                new FeatureDetailSectionViewModel(
                    "Reward Loop",
                    "Collects hunting gains in a predictable loop so the operator can review whether the path is paying off before scaling it.")
            ]);

        FeatureDetailPageViewModel kingsRoadPage = CreateFeaturePage(
            title: "King's Road",
            subtitle: "A guided quest path kept behind an operator gate until the route rules are approved.",
            summary: "This page is prepared for the future questing flow and describes the structure that will be used once the operator enables King's Road automation.",
            operatorNote: "Marked as soon on purpose. The page exists now so the feature can be reviewed, documented, and promoted when the route is ready.",
            badgeText: "SOON",
            badgeBackground: CreateBrush("#6366F1"),
            badgeForeground: Brushes.White,
            sections:
            [
                new FeatureDetailSectionViewModel(
                    "Operator Gate",
                    "The flow is intentionally paused until the user explicitly allows quest automation inside the production profile."),
                new FeatureDetailSectionViewModel(
                    "Quest Sequencing",
                    "Future work here will respect story order, city prerequisites, and any conflict with the current farming objective."),
                new FeatureDetailSectionViewModel(
                    "Readiness State",
                    "The page is live so the product surface is complete even before the route is enabled in the worker.")
            ]);

        FeatureDetailPageViewModel trainTroopsPage = CreateFeaturePage(
            title: "Train Troops",
            subtitle: "A troop queue page prepared for managed recruitment without cluttering the main dashboard.",
            summary: "This route is reserved for the troop-management flow, where recruitment should follow capacity, healing pressure, and city priorities instead of blindly filling queues.",
            operatorNote: "Also marked as soon. The page is in place now so the feature has a clear destination in the client when the runtime path is implemented.",
            badgeText: "SOON",
            badgeBackground: CreateBrush("#6366F1"),
            badgeForeground: Brushes.White,
            sections:
            [
                new FeatureDetailSectionViewModel(
                    "Queue Discipline",
                    "Will keep barracks activity aligned with available resources and the account's current objective rather than chasing raw unit count."),
                new FeatureDetailSectionViewModel(
                    "Capacity Checks",
                    "Will account for hospital load, march pressure, and storage guardrails before committing to another batch."),
                new FeatureDetailSectionViewModel(
                    "Client Surface",
                    "This page gives troop training a dedicated destination instead of overloading the Home dashboard with too many controls.")
            ]);

        return
        [
            CreateFeatureCard(
                "Build Castle to Level 15",
                "Automate building upgrades until level 15 with strict resource checks.",
                "NEW",
                CreateBrush("#22C55E"),
                Brushes.White,
                "Open castle automation page",
                buildCastlePage),
            CreateFeatureCard(
                "Monster Hunting",
                "Attack monsters strategically to gain resources and experience safely.",
                "UPDATED",
                CreateBrush("#F59E0B"),
                Brushes.Black,
                "Open hunting workflow page",
                monsterHuntingPage),
            CreateFeatureCard(
                "King's Road",
                "Continue quests only when the operator enables the flow.",
                "SOON",
                CreateBrush("#6366F1"),
                Brushes.White,
                "Open quest route page",
                kingsRoadPage),
            CreateFeatureCard(
                "Train Troops",
                "Recruit and manage troops efficiently without crowding the surface.",
                "SOON",
                CreateBrush("#6366F1"),
                Brushes.White,
                "Open troop training page",
                trainTroopsPage)
        ];
    }

    private FeatureCardViewModel CreateFeatureCard(
        string name,
        string description,
        string badgeText,
        IBrush badgeBackground,
        IBrush badgeForeground,
        string openHint,
        FeatureDetailPageViewModel page)
    {
        return new FeatureCardViewModel(
            name,
            description,
            badgeText,
            badgeBackground,
            badgeForeground,
            openHint,
            new RelayCommand(() => OpenFeature(page)));
    }

    private FeatureDetailPageViewModel CreateFeaturePage(
        string title,
        string subtitle,
        string summary,
        string operatorNote,
        string badgeText,
        IBrush badgeBackground,
        IBrush badgeForeground,
        IReadOnlyList<FeatureDetailSectionViewModel> sections)
    {
        return new FeatureDetailPageViewModel(
            title,
            subtitle,
            summary,
            operatorNote,
            badgeText,
            badgeBackground,
            badgeForeground,
            sections,
            BackToOverviewCommand);
    }

    private void OpenFeature(FeatureDetailPageViewModel page)
    {
        if (ReferenceEquals(ActiveFeaturePage, page))
        {
            return;
        }

        if (ActiveFeaturePage is IActivatable previous)
        {
            previous.OnExit();
        }

        ActiveFeaturePage = page;

        if (ActiveFeaturePage is IActivatable current)
        {
            current.OnEnter();
        }
    }

    private void CloseFeaturePage()
    {
        if (ActiveFeaturePage is IActivatable current)
        {
            current.OnExit();
        }

        ActiveFeaturePage = null;
    }

    private static IBrush CreateBrush(string hex)
    {
        return new SolidColorBrush(Color.Parse(hex));
    }
}
