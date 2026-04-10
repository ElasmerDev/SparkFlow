// -----------------------------------------------------------------------------
// File: AdminUiSmokeTests.cs
// Path: ./tests/SparkFlow.Admin.UI.Tests/AdminUiSmokeTests.cs
// Summary:
//   Contains tests for the AdminUiSmokeTests component.
//
// Responsibilities:
//   - Provide the implementation for AdminUiSmokeTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Admin.ViewModels;
using Xunit;

namespace SparkFlow.Admin.UI.Tests;

public sealed class AdminUiSmokeTests
{
	[Fact]
	public void MainWindowViewModel_StartsWithExpectedTitle()
	{
		MainWindowViewModel mainWindowViewModel = new MainWindowViewModel();
		Assert.Equal("SparkFlow Admin", mainWindowViewModel.Title);
	}
}
