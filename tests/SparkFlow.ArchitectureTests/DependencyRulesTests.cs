// -----------------------------------------------------------------------------
// File: DependencyRulesTests.cs
// Path: ./tests/SparkFlow.ArchitectureTests/DependencyRulesTests.cs
// Summary:
//   Contains tests for the DependencyRulesTests component.
//
// Responsibilities:
//   - Provide the implementation for DependencyRulesTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using NetArchTest.Rules;
using Xunit;

namespace SparkFlow.ArchitectureTests;

public sealed class DependencyRulesTests
{
	[Fact]
	public void Server_Domain_Should_Not_Depend_On_Server_Infrastructure()
	{
		TestResult result = Types.InCurrentDomain().That().ResideInNamespace("SparkFlow.Server.Domain")
			.ShouldNot()
			.HaveDependencyOn("SparkFlow.Server.Infrastructure")
			.GetResult();
		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void Shared_Code_Should_Not_Depend_On_Server_Or_Agent_Layers()
	{
		TestResult result = Types.InCurrentDomain().That().ResideInNamespaceStartingWith("SparkFlow.Shared")
			.ShouldNot()
			.HaveDependencyOnAny("SparkFlow.Server.Application", "SparkFlow.Server.Infrastructure", "SparkFlow.Server.Api", "SparkFlow.Agent.Runtime", "SparkFlow.Agent.WorkerService", "SparkFlow.Agent.ServerClient")
			.GetResult();
		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void Server_Application_Should_Not_Depend_On_Server_Api()
	{
		TestResult result = Types.InCurrentDomain().That().ResideInNamespaceStartingWith("SparkFlow.Server.Application")
			.ShouldNot()
			.HaveDependencyOn("SparkFlow.Server.Api")
			.GetResult();
		Assert.True(result.IsSuccessful);
	}
}
