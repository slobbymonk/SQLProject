using System.Collections.Generic;

namespace Hex.Model.HexEngine
{
    public class MoveBuilder
    {
        const int MAX_LINEAR_STEPS = 7;
        private readonly Board _board;
        private readonly GridPosition _position;
        private List<GridPosition> _positions;
        private List<GridPosition> _directions;
        private Dictionary<GridPosition, List<GridPosition>> _validPosition;
        public MoveBuilder(Board board, GridPosition position)
        {
            _board = board;
            _position = position;
            _positions = new List<GridPosition>();
            _directions = new List<GridPosition>();
            _validPosition = new Dictionary<GridPosition, List<GridPosition>>();
        }

        public MoveBuilder AddMove(int offsetX, int offsetY, int maxSteps = MAX_LINEAR_STEPS)
        {
            GridPosition nextPos = _position;
            GridPosition previousPos = _position;
            GridPosition firstPos = _position;

            var _tempPositions = new List<GridPosition>
            {
                firstPos
            };
            for (int stepCount = 1; stepCount <= maxSteps; ++stepCount)
            {
                nextPos.Q += offsetX;
                nextPos.R += offsetY;

                //Invalid position
                if (_board.GetTileOnPosition(nextPos) == null) return this;

                if (stepCount == 1)
                {
                    if (_board.GetPieceOnPosition(nextPos) == null) { return this; }
                        
                    if (_board.GetPieceOnPosition(nextPos).PlayerColour == _board.GetPieceOnPosition(firstPos).PlayerColour)
                    {
                        return this;
                    }

                }
                if (stepCount > 1)
                {
                    //return if passing by tile that's same colour as first tile
                    if (_board.GetPieceOnPosition(nextPos) != null && _board.GetPieceOnPosition(nextPos).PlayerColour == _board.GetPieceOnPosition(firstPos).PlayerColour)
                    {
                        return this;
                    }
                    if (_board.GetPieceOnPosition(nextPos) == null && _board.GetPieceOnPosition(previousPos) != null)
                    {
                        _tempPositions.Add(nextPos);
                        _validPosition.Add(nextPos, _tempPositions);
                        break;
                       /* _directions.Add(nextPos);
                        for (int i = 1; i < stepCount; i++)
                        {
                            _directions.Add(new GridPosition(nextPos.Q -= offsetX * i, nextPos.R -= offsetY * i));
                        }*/ //I forgot what this was supposed to do, but I'm too scared to delete it
                    }
                    
                }
                _tempPositions.Add(nextPos);
                previousPos = nextPos;
            }
            return this;
        }

        public Dictionary<GridPosition, List<GridPosition>> GetPositions()
        {
            return _validPosition;
        }
    }
}
