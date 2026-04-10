// -----------------------------------------------------------------------------
// File: LicenseLimits.cs
// Path: ./src/External/SparkFlow.External.Licensing/Models/LicenseLimits.cs
// Summary:
//   Implements the LicenseLimits component.
//
// Responsibilities:
//   - Provide the implementation for LicenseLimits
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace LicenseLib.Models
{
    public class LicenseLimits
    {
        public int MaxAccounts { get; set; } = 1;
        public DateTime ExpiryDate { get; set; } = DateTime.MaxValue;
        public bool MultiAccountEnabled { get; set; } = false;
        public bool MultiGameEnabled { get; set; } = false;
    }
}