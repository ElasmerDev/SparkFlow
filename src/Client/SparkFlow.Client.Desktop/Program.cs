// -----------------------------------------------------------------------------
// File: Program.cs
// Path: ./src/Client/SparkFlow.Client.Desktop/Program.cs
// Summary:
//   Implements the Program component.
//
// Responsibilities:
//   - Provide the implementation for Program
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Avalonia;
using Avalonia.Logging;

namespace SparkFlow.Client.Desktop;

internal static class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
	}

	public static AppBuilder BuildAvaloniaApp()
	{
		return AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace(LogEventLevel.Warning);
	}
}
