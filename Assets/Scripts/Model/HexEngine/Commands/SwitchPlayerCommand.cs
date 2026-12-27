using CommandPattern;

namespace Hex.Model.HexEngine.Command
{
    public class SwitchPlayerCommand : ICommand
    {
        private readonly HexEngine _engine;

        public SwitchPlayerCommand(HexEngine engine)
        {
            _engine = engine;
        }

        public void Execute()
        {
            _engine.SwitchPlayers();
        }

        public void Undo()
        {
            _engine.SwitchPlayers();
        }
    }
}