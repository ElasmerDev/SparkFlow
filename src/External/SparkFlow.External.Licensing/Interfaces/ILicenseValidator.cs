// -----------------------------------------------------------------------------
// File: ILicenseValidator.cs
// Path: ./src/External/SparkFlow.External.Licensing/Interfaces/ILicenseValidator.cs
// Summary:
//   Defines the ILicenseValidator contract.
//
// Responsibilities:
//   - Describe the contract exposed by ILicenseValidator
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using LicenseLib.Models;

namespace LicenseLib.Interfaces;

public interface ILicenseValidator
{
    /// <summary>
    /// Legacy validation API (kept for backward compatibility).
    /// Returns true if the license exists, is not expired, and passes security rules (if configured).
    /// </summary>
    bool ValidateLicense(string licenseKey);

    /// <summary>
    /// Returns limits (payload) for a given license key. If missing, returns an empty LicenseLimits instance.
    /// </summary>
    LicenseLimits GetLicenseLimits(string licenseKey);

    /// <summary>
    /// Rich validation result that includes failure reason and message.
    /// </summary>
    LicenseValidationResult Validate(string licenseKey);
}