// -----------------------------------------------------------------------------
// File: LicenseEnvelope.cs
// Path: ./src/External/SparkFlow.External.Licensing/Models/LicenseEnvelope.cs
// Summary:
//   Implements the LicenseEnvelope component.
//
// Responsibilities:
//   - Provide the implementation for LicenseEnvelope
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Newtonsoft.Json;

namespace LicenseLib.Models;

public sealed class LicenseEnvelope
{
    [JsonProperty("payload")]
    public LicenseLimits Payload { get; set; } = new();

    /// <summary>
    /// Base64-encoded signature over the canonical JSON of Payload.
    /// </summary>
    [JsonProperty("signature")]
    public string? Signature { get; set; }

    /// <summary>
    /// Optional: key id / issuer marker.
    /// </summary>
    [JsonProperty("kid")]
    public string? KeyId { get; set; }
}