using Hex.Model;
using System.Collections;
using System.Collections.Generic;
using CommandPattern;

public class FlipPieceCommand : ICommand
{
    private readonly Board _board;

    private readonly GridPosition _position;
    private readonly PlayerColour _playerColour;

    public FlipPieceCommand(Board board, GridPosition position, PlayerColour playerColour)
    {
        _board = board;
        _position = position;
        _playerColour = playerColour;
    }

    public void Execute()
    {
        _board.FlipPiece(_position, _playerColour);
    }

    public void Undo()
    {
        if(_board.GetPieceOnPosition(_position).PlayerColour == PlayerColour.White)
        {
            _board.FlipPiece(_position, PlayerColour.Black);
        }
        else
        {
            _board.FlipPiece(_position, PlayerColour.White);
        }
    }
}
