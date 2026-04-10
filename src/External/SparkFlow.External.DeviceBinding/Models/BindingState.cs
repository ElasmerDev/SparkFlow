// -----------------------------------------------------------------------------
// File: BindingState.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Models/BindingState.cs
// Summary:
//   Defines the BindingState enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by BindingState
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.DeviceBinding.Models;

public enum BindingState
{
    Unbound = 0,
    BoundOnline = 1,
    Missing = 2,
    Conflict = 3
}
