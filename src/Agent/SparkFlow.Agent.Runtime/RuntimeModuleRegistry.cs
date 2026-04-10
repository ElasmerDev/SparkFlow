// -----------------------------------------------------------------------------
// File: RuntimeModuleRegistry.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeModuleRegistry.cs
// Summary:
//   Resolves runtime module names and aliases to registered automation modules.
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SparkFlow.GameContracts;

namespace SparkFlow.Agent.Runtime;

internal sealed class RuntimeModuleRegistry
{
	private readonly IReadOnlyDictionary<string, IGameAutomationModule> _modules;

	public RuntimeModuleRegistry(IEnumerable<IGameAutomationModule>? modules)
	{
		Dictionary<string, IGameAutomationModule> moduleDictionary = new Dictionary<string, IGameAutomationModule>(StringComparer.OrdinalIgnoreCase);

		foreach (IGameAutomationModule module in modules ?? Array.Empty<IGameAutomationModule>())
		{
			if (module is null)
			{
				continue;
			}

			foreach (string alias in GetModuleAliases(module))
			{
				moduleDictionary.TryAdd(alias, module);
			}
		}

		_modules = moduleDictionary;
	}

	public bool TryResolve(string moduleName, [NotNullWhen(true)] out IGameAutomationModule? module)
	{
		return _modules.TryGetValue(moduleName, out module);
	}

	private static IEnumerable<string> GetModuleAliases(IGameAutomationModule module)
	{
		if (!string.IsNullOrWhiteSpace(module.GameId))
		{
			yield return module.GameId.Trim();
		}

		string typeName = module.GetType().Name.Trim();
		if (typeName.EndsWith("Module", StringComparison.OrdinalIgnoreCase))
		{
			typeName = typeName[..^"Module".Length];
		}

		if (!string.IsNullOrWhiteSpace(typeName))
		{
			yield return typeName;
		}
	}
}
