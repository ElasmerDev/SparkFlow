// -----------------------------------------------------------------------------
// File: AccountQuota.cs
// Path: ./src/External/SparkFlow.External.Licensing/Models/AccountQuota.cs
// Summary:
//   Implements the AccountQuota component.
//
// Responsibilities:
//   - Provide the implementation for AccountQuota
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace LicenseLib.Models;

public class AccountQuota
{
    public int CurrentAccountsUsed { get; set; } = 0;
    public int MaxAccountsAllowed { get; set; } = 1;
}