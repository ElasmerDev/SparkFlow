// -----------------------------------------------------------------------------
// File: LicenseSecurityOptions.cs
// Path: ./src/External/SparkFlow.External.Licensing/Models/LicenseSecurityOptions.cs
// Summary:
//   Implements the LicenseSecurityOptions component.
//
// Responsibilities:
//   - Provide the implementation for LicenseSecurityOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace LicenseLib.Models;

public sealed class LicenseSecurityOptions
{
    /// <summary>
    /// PEM public key used to verify signatures. If null/empty, signature verification is skipped.
    /// </summary>
    public string? PublicKeyPem { get; init; }

    /// <summary>
    /// If true, an entry must include a signature and it must verify successfully.
    /// Only enforced when PublicKeyPem is provided.
    /// </summary>
    public bool RequireSignature { get; init; } = true;

    /// <summary>
    /// When true, validation uses UTC time (recommended).
    /// </summary>
    public bool UseUtcNow { get; init; } = true;
}