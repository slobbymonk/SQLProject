using Hex.Model;
using System.Collections;
using System.Collections.Generic;
using CommandPattern;

namespace Hex.Model.HexEngine.Command
{
    public class BombExplodeTile : ICommand
    {
        private readonly Board _board;

        private readonly GridPosition _position;
        public BombExplodeTile(Board board, GridPosition position)
        {
            _board = board;
            _position = position;
        }

        public void Execute()
        {
            _board.RemoveTile(_position);
        }

        public void Undo()
        {
            _board.AddTile(_position);
        }

    }
}