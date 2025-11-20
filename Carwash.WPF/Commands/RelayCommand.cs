using System.Windows.Input;

namespace Carwash.WPF.Commands;

public sealed class RelayCommand : ICommand
{
    private readonly Func<bool>? _canExecute;
    private readonly Action? _execute;
    private readonly Func<Task>? _executeAsync;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public RelayCommand(Func<Task> executeAsync, Func<bool>? canExecute = null)
    {
        _executeAsync = executeAsync;
        _canExecute = canExecute;
    }

    // Hook into WPF's CommandManager so CanExecute re-evaluates on input changes
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public async void Execute(object? parameter)
    {
        if (_execute is not null) _execute();
        else if (_executeAsync is not null) await _executeAsync();
    }

    // Force requery when needed
    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}