using System.Collections.Generic;

namespace Hex.Model.HexEngine
{
    public class MoveSet : IMoveSet
    {
        public Dictionary<GridPosition, List<GridPosition>> GetMovePositions(Board board, GridPosition position)
        {
            return new MoveBuilder(board, position)
                .AddMove(1, 0)
                .AddMove(-1, 0)
                .AddMove(1, -1)
                .AddMove(-1, 1)
                .AddMove(0, 1)
                .AddMove(0, -1)
                .GetPositions();
        }
    }
}