using CommandPattern;

namespace Hex.Model.HexEngine.Command
{
    public class SpawnPieceCommand : ICommand
    {
        private readonly Board _board;

        private readonly GridPosition _spawnPosition;
        private readonly PlayerColour _playerColour;

        public SpawnPieceCommand(Board board, GridPosition spawnPosition, PlayerColour playerColour)
        {
            _board = board;
            _spawnPosition = spawnPosition;
            _playerColour = playerColour;
        }

        public void Execute()
        {
            _board.SpawnPiece(_spawnPosition, _playerColour);
        }

        public void Undo()
        {
            _board.RemovePiece(_spawnPosition);
        }
    }
}