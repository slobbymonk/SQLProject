using System.Collections;
using System.Collections.Generic;

namespace Hex.Model.HexEngine
{
    public class Direction
    {
        public enum Directions
        {
            NorthEast,
            NorthWest,
            SouthEast,
            SouthWest,
            East,
            West
        }
        public GridPosition DirectionToOffset(Directions direction)
        {
            GridPosition offset= new GridPosition();

            switch (direction)
            {
                case Directions.NorthEast:
                    offset = new GridPosition(1, -1);
                    break;
                case Directions.NorthWest:
                    offset = new GridPosition(0, -1);
                    break;

                case Directions.SouthEast:
                    offset = new GridPosition(0, 1);
                    break;
                case Directions.SouthWest:
                    offset = new GridPosition(-1 ,1);
                    break;

                case Directions.West:
                    offset = new GridPosition(-1, 0);
                    break;
                case Directions.East:
                    offset = new GridPosition(1, 0);
                    break;
            }
            return offset;
        }
    }
}