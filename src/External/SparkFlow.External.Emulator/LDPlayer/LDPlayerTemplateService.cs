// -----------------------------------------------------------------------------
// File: LDPlayerTemplateService.cs
// Path: ./src/External/SparkFlow.External.Emulator/LDPlayer/LDPlayerTemplateService.cs
// Summary:
//   Implements the LDPlayerTemplateService component.
//
// Responsibilities:
//   - Provide the implementation for LDPlayerTemplateService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using System.Runtime.Versioning;

namespace SparkFlow.External.Emulator.LDPlayer;

[SupportedOSPlatform("windows")]
public sealed class LDPlayerTemplateService
{
    private readonly LDPlayerCli _cli;

    public LDPlayerTemplateService(LDPlayerCli cli)
    {
        _cli = cli ?? throw new ArgumentNullException(nameof(cli));
    }

    public void EnsureTemplateStopped(string id)
    {
        var running = _cli.RunningList();
        if (!string.IsNullOrWhiteSpace(running) && running.Contains(id, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Template must be stopped before cloning.");
    }

    public void CloneFromTemplate(string templateId, string newName)
    {
        EnsureTemplateStopped(templateId);
        _cli.Copy(templateId, newName);
    }
}
