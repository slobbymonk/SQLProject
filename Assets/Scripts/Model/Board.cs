using System;
using System.Collections;
using System.Collections.Generic;

namespace Hex.Model
{
    public class Board
    {
        public event EventHandler<PieceEventArgs> PieceSpawned;
        public event EventHandler<TileEventArgs> TileSpawned;
        public event EventHandler<PositionEventArgs> PositionClicked;
        public event EventHandler<PositionEventArgs> PositionHovered;

        public Dictionary<GridPosition, Tile> _tiles = new Dictionary<GridPosition, Tile>();
        public Dictionary<GridPosition, Piece> _pieces = new Dictionary<GridPosition, Piece>();

        public Tile AddTile(GridPosition position)
        {
            Tile tile = new Tile(position);
            tile.Clicked += Tile_Clicked;
            tile.Hovered += Tile_Hover;

            _tiles.Add(position, tile);

            TileSpawned?.Invoke(this, new TileEventArgs(tile));

            return tile;
        }

        private void Tile_Hover(object sender, EventArgs e)
        {
            if (sender is Tile tileModel)
            {
                PositionHovered?.Invoke(this, new PositionEventArgs(tileModel.GridPosition));
            }
        }
        public Tile GetTileOnPosition(GridPosition position)
        {
            return _tiles.GetValueOrDefault(position);
        }
        private void Tile_Clicked(object sender, System.EventArgs e)
        {
            if (sender is Tile tileModel)
            {
                PositionClicked?.Invoke(this, new PositionEventArgs(tileModel.GridPosition));

                /*if(GetPieceOnPosition(tileModel.GridPosition) == null)
                {
                    SpawnPiece(tileModel.GridPosition, PlayerColour.White); not necessary anymore with command pattern
                }*/
            }
        }
        public Piece SpawnPiece(GridPosition position, PlayerColour colour)
        {
            Piece piece = new Piece(this, position, colour);
            _pieces.Add(position, piece);

            PieceSpawned?.Invoke(this, new PieceEventArgs(piece));

            return piece;
        }
        
        public Piece GetPieceOnPosition(GridPosition gridPosition)
        {
            return _pieces.GetValueOrDefault(gridPosition);
        }
        public void FlipPiece(GridPosition position, PlayerColour currentPlayer)
        {
            GetPieceOnPosition(position).PlayerColour = currentPlayer;
            GetPieceOnPosition(position).Flip();
        }
        public void RemovePiece(GridPosition position)
        {
            if (_pieces.ContainsKey(position))
            {
                _pieces[position].Remove(); //Tell piece to destroy itself
                _pieces.Remove(position);   //Remove piece from dictionary
            }
        }
        public void RemoveTile(GridPosition position)
        {
            if (_tiles.ContainsKey(position))
            {
                _tiles[position].Remove(); //Tell piece to destroy itself
                _tiles.Remove(position);   //Remove piece from dictionary
            }
        }
        public void HighlightTiles(List<GridPosition> positions, Tile.HighlightState state)
        {
            foreach (Tile tile in _tiles.Values)
            {
                tile.IsHighlighted = false;
            }
            foreach (GridPosition position in positions)
            {
                Tile tile = GetTileOnPosition(position);
                if (tile == null) continue;

                SetTileHighlightState(tile, state);

                tile.IsHighlighted = true;
            }
        }
        void SetTileHighlightState(Tile tile, Tile.HighlightState state)
        {
            tile.highlightState = state;
        }
    }
}
