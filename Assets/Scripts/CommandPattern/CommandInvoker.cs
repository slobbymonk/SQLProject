using System.Collections.Generic;

namespace CommandPattern
{
    public class CommandInvoker
    {
        Stack<ICommand> _undoStack = new Stack<ICommand>();
        Stack<ICommand> _redoStack = new Stack<ICommand>();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();

            _undoStack.Push(command);
            _redoStack.Clear();
        }
        public void Undo()
        {
            if (_undoStack.Count == 0)
                return;

            ICommand commandToUndo = _undoStack.Pop();
            commandToUndo.Undo();

            _redoStack.Push(commandToUndo);
        }
        public void Redo()
        {
            if (_redoStack.Count == 0)
                return;

            ICommand commandToRedo = _redoStack.Pop();
            commandToRedo.Execute();

            _undoStack.Push(commandToRedo);
        }
    }
}

