// -----------------------------------------------------------------------------
// File: ClientUiSmokeTests.cs
// Path: ./tests/SparkFlow.Client.UI.Tests/ClientUiSmokeTests.cs
// Summary:
//   Contains tests for the ClientUiSmokeTests component.
//
// Responsibilities:
//   - Provide the implementation for ClientUiSmokeTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Client.ViewModels;
using Xunit;

namespace SparkFlow.Client.UI.Tests;

public sealed class ClientUiSmokeTests
{
	[Fact]
	public void MainWindowViewModel_StartsWithExpectedShellState()
	{
		MainWindowViewModel mainWindowViewModel = new MainWindowViewModel();
		Assert.Equal("SparkFlow Client", mainWindowViewModel.Title);
		Assert.Equal(4, mainWindowViewModel.Pages.Count);
		Assert.NotNull(mainWindowViewModel.ActivePage);
		Assert.NotNull(mainWindowViewModel.CurrentPage);
		Assert.Equal("Home", mainWindowViewModel.ActivePage.Title);
	}
}
