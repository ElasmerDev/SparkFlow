// -----------------------------------------------------------------------------
// File: FeatureDetailSectionViewModel.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Pages/Home/FeatureDetailSectionViewModel.cs
// Summary:
//   Represents one section inside a feature detail page.
// -----------------------------------------------------------------------------
namespace SparkFlow.Client.ViewModels.Pages.Home;

public sealed class FeatureDetailSectionViewModel
{
    public FeatureDetailSectionViewModel(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public string Title { get; }

    public string Description { get; }
}
