// -----------------------------------------------------------------------------
// File: FeatureItem.cs
// Path: ./src/Client/SparkFlow.Client.Contracts/FeatureItem.cs
// Summary:
//   Implements the FeatureItem component.
//
// Responsibilities:
//   - Provide the implementation for FeatureItem
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Client.Contracts;

public sealed record FeatureItem(string Key, string DisplayName, bool Enabled);
