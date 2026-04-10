// -----------------------------------------------------------------------------
// File: LicenseValidationFailureReason.cs
// Path: ./src/External/SparkFlow.External.Licensing/Models/LicenseValidationFailureReason.cs
// Summary:
//   Defines the LicenseValidationFailureReason enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by LicenseValidationFailureReason
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace LicenseLib.Models;

public enum LicenseValidationFailureReason
{
    None = 0,
    Missing = 1,
    Expired = 2,
    SignatureMissing = 3,
    SignatureInvalid = 4,
    CorruptStore = 5
}