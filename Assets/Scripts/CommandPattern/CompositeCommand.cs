using CommandPattern;
using System.Collections.Generic;

public class CompositeCommand : ICommand
{
    private readonly List<ICommand> _childCommand;

    public CompositeCommand(List<ICommand> childCommand)
    {
        _childCommand = childCommand;
    }

    public void Execute()
    {
        foreach (var command in _childCommand)
            command.Execute();
    }

    public void Undo()
    {
        for (int i = _childCommand.Count - 1; i >= 0; i--)
        {
            ICommand command = _childCommand[i];
            command.Undo();
        }
    }
    public void Redo()
    {
        foreach (var command in _childCommand)
            command.Execute();
    }
}