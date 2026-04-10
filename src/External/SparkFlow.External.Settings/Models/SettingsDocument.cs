// -----------------------------------------------------------------------------
// File: SettingsDocument.cs
// Path: ./src/External/SparkFlow.External.Settings/Models/SettingsDocument.cs
// Summary:
//   Implements the SettingsDocument component.
//
// Responsibilities:
//   - Provide the implementation for SettingsDocument
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Newtonsoft.Json;

namespace SettingsStore.Models;

public sealed class SettingsDocument
{
    [JsonProperty("schemaVersion")]
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;

    [JsonProperty("settings")]
    public AppSettings Settings { get; set; } = new();

    public const int CurrentSchemaVersion = 1;
}