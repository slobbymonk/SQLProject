using CommandPattern;

namespace Hex.Model.HexEngine.Command
{
    public class TurnsManager : ICommand
    {
        private readonly HexEngine _engine;

        public TurnsManager(HexEngine engine)
        {
            _engine = engine;
        }

        public void Execute()
        {
            _engine.AdjustTurnsLeft(false);
        }

        public void Undo()
        {
            _engine.AdjustTurnsLeft(true);
        }
    }
}