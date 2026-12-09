namespace EquipmentManager.View.Commands;

public class RelayCommand : CommandBase
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public override bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke() ?? true;
    }

    public override void Execute(object? parameter)
    {
        _execute();
    }

    public void RaiseCanExecuteChanged() => OnCanExecuteChanged();
}
