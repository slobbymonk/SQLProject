using Hex.Model;
using System.Collections;
using System.Collections.Generic;

namespace Hex.Model
{
    public class PositionEventArgs
    {
        public GridPosition GridPosition { get; set; }
        public PositionEventArgs(GridPosition gridPosition)
        {
            GridPosition = gridPosition;
        }
    }
    public class PieceEventArgs : System.EventArgs
    {
        public Piece Piece { get; set; }
        public PieceEventArgs(Piece piece)
        {
            Piece = piece;
        }
    }
    public class TileEventArgs : System.EventArgs
    {
        public Tile Tile { get; set; }
        public TileEventArgs(Tile tile)
        {
            Tile = tile;
        }
    }
}