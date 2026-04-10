// -----------------------------------------------------------------------------
// File: ViewModelBase.cs
// Path: ./src/Client/SparkFlow.Client.ViewModels/Shell/ViewModelBase.cs
// Summary:
//   Implements the ViewModelBase component.
//
// Responsibilities:
//   - Provide the implementation for ViewModelBase
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using CommunityToolkit.Mvvm.ComponentModel;
using System.Runtime.CompilerServices;

namespace SparkFlow.Client.ViewModels.Shell;

public abstract class ViewModelBase : ObservableObject
{
    protected bool RaiseAndSetIfChanged<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
        => SetProperty(ref field, value, propertyName);

    protected void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        => OnPropertyChanged(propertyName);
}
