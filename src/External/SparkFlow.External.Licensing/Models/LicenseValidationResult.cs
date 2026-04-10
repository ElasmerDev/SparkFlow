// -----------------------------------------------------------------------------
// File: LicenseValidationResult.cs
// Path: ./src/External/SparkFlow.External.Licensing/Models/LicenseValidationResult.cs
// Summary:
//   Defines the LicenseValidationResult data model.
//
// Responsibilities:
//   - Provide the implementation for LicenseValidationResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace LicenseLib.Models;

public sealed record LicenseValidationResult(
    bool IsValid,
    LicenseValidationFailureReason Reason,
    string Message
)
{
    public static LicenseValidationResult Ok() =>
        new(true, LicenseValidationFailureReason.None, "OK");

    public static LicenseValidationResult Fail(LicenseValidationFailureReason reason, string message) =>
        new(false, reason, message);
}