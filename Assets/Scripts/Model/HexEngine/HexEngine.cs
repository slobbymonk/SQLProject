using CommandPattern;
using Hex.Model;
using Hex.Model.HexEngine;
using Hex.Model.HexEngine.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using static Codice.CM.Common.Purge.PurgeReport;

namespace Hex.Model.HexEngine
{
    public class HexEngine
    {
        private readonly Board _board;
        private readonly Bomb _bomb;
        public PlayerColour _currentPlayer;

        public float whiteScore, blackScore;

        private Piece _selectedPiece = null;

        private readonly MoveSetProvider _moveSetProvider;

        private CommandInvoker _commandInvoker;

        private List<GridPosition> _validPositions = new List<GridPosition>();
        private Dictionary<GridPosition, List<GridPosition>> _currentDirection = new Dictionary<GridPosition, List<GridPosition>>();

        public bool isGameOver;

        public (int white, int black) turns;

        public HexEngine(Board board, PlayerColour startingPlayer, Bomb bomb)
        {
            _board = board;
            _bomb = bomb;
            _board.PositionClicked += Board_PositionClicked;
            _board.PositionHovered += Board_PositionHover;
            _moveSetProvider = new MoveSetProvider();

            SetStartingTurns(10);

            InitializeBoard();

            _commandInvoker = new CommandInvoker();

            ReCalculateValidMoves();

            if(!_bomb._isActive)
            {
                _board.HighlightTiles(_validPositions, Tile.HighlightState.Normal);
            }else
            {
                _board.HighlightTiles(_bomb._bombHoveringPosition, Tile.HighlightState.Bomb);
            }
            
        }
        void SetStartingTurns(int turnsValue)
        {
            turns.white = turnsValue;
            turns.black = turns.white;
        }

        /*private static void FindDirectionOffsetInGridPosition(Piece piece, GridPosition item, out int directionOffsetQ
         * , out int directionOffsetR, out float amountOfTilesToBeCrossed
         * , out GridPosition startPos)
        {
            directionOffsetQ = (piece.GridPosition.Q - item.Q);
            directionOffsetR = (piece.GridPosition.R - item.R);
            if (directionOffsetQ != 0)
                amountOfTilesToBeCrossed = MathF.Abs(directionOffsetQ);
            else if (directionOffsetR != 0)
                amountOfTilesToBeCrossed = MathF.Abs(directionOffsetR);
            else amountOfTilesToBeCrossed = 0;

            startPos = piece.GridPosition;
            if (directionOffsetQ != 0)
            {
                if (directionOffsetQ > 0)
                    startPos = item;
                if (directionOffsetQ < 0)
                    startPos = piece.GridPosition;

                directionOffsetQ = directionOffsetQ / directionOffsetQ;
                if (directionOffsetQ < 0)
                    directionOffsetQ *= -1;
            }
            if (directionOffsetR != 0)
            {
                if (directionOffsetR < 0)
                    startPos = item;
                if (directionOffsetR > 0)
                    startPos = piece.GridPosition;

                directionOffsetR = directionOffsetR / directionOffsetR;
                if (directionOffsetR > 0)
                    directionOffsetR *= -1;
            }
        }*/ 
        //Don't need to find the offset between 2 pieces anymore cuz I implemented simpler logic, I'm very proud of myself for fixing this thing that I had circumvented

        /*void SetSelectedPiece(Piece p)
{
   if (_selectedPiece != null)
   {
       _selectedPiece.IsHighlighted = false;
   }
   _selectedPiece = p;
   if (_selectedPiece != null)
   {
       p.IsHighlighted = true;
       FindValidPositions(p);
   }
}*/
        void FindValidPositions(Piece piece)
        {
            IMoveSet moveSet = _moveSetProvider.GetMoveSet(piece.PlayerColour);
            var tempAddingList = moveSet.GetMovePositions(_board, piece.GridPosition);
            foreach (var item in tempAddingList)
            {
                _validPositions.Add(item.Key);
                if(!_currentDirection.ContainsKey(item.Key))
                {
                    _currentDirection.Add(item.Key, item.Value);
                }
                else
                {
                    var tempList = new List<GridPosition>();
                    foreach (var value in _currentDirection[item.Key].ToList())
                    {
                        tempList.Add(value);
                    }
                    foreach (var value in tempAddingList[item.Key].ToList())
                    {
                        tempList.Add(value);
                    }
                    _currentDirection[item.Key] = tempList;
                }
            }
        }
        public void SwitchPlayers()
        {
            _bomb.DisableBomb();
            _currentPlayer = _currentPlayer == PlayerColour.White ? PlayerColour.Black : PlayerColour.White;
            ResetHighlight();
            ReCalculateValidMoves();
        }

        private void ResetHighlight()
        {
            _board.HighlightTiles(new List<GridPosition> { }, Tile.HighlightState.Normal);
        }

        private void Board_PositionClicked(object sender, PositionEventArgs e)
        {
            if(!_bomb._isActive)
            {
                if (_validPositions.Contains(e.GridPosition))
                {
                    SpawnPiece(e.GridPosition);
                }
            }
            else
            {
                ExplodeTile(e.GridPosition);
            }
            
        }
        public void AdjustTurnsLeft(bool isUndoing)
        {
            if(!isUndoing)
            {
                if (_currentPlayer == PlayerColour.White)
                    turns.white--;
                else
                    turns.black--;
            }
            else
            {
                if (_currentPlayer == PlayerColour.White)
                    turns.white++;
                else
                    turns.black++;
            }
        }
        private void Board_PositionHover(object sender, PositionEventArgs e)
        {
            if (!_bomb._isActive)
            {
                //check if the hovered position is a valid position
                if (_validPositions.Contains(e.GridPosition))
                {
                    /*var tempList = new List<GridPosition>();
                    foreach (var item in _currentDirection[e.GridPosition])
                    {
                        tempList.Add(item);
                    }
                    tempList.Add(e.GridPosition);*/
                    _board.HighlightTiles(_currentDirection[e.GridPosition], Tile.HighlightState.Direction);
                }
                else
                {
                    _board.HighlightTiles(_validPositions, Tile.HighlightState.Normal);
                }
            }
            else
            {
                if (CheckIfBombCanSpawn(e.GridPosition))
                {
                    _bomb.ChangeHoveringPosition(e.GridPosition);
                    _board.HighlightTiles(_bomb._bombHoveringPosition, Tile.HighlightState.Bomb);
                }
                else
                {
                    ResetHighlight();
                }
            }

        }
        bool CheckIfBombCanSpawn(GridPosition position)
        {
            bool isAPiecePosition = false;
            foreach (var piecePosition in _board._pieces)
            {
                if (position == piecePosition.Key) isAPiecePosition = true;
            }
            if (!isAPiecePosition)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        void ExplodeTile(GridPosition position)
        {
            _bomb.ToggleBombState();
            _bomb.MakeBombExplode();

            List<ICommand> commands = new List<ICommand>();
            commands.Add(
                new BombExplodeTile(_board, position)
                );
            commands.Add(
                new TurnsManager(this)
                );
            commands.Add(
                new SwitchPlayerCommand(this)
                );


            //Execute
            _commandInvoker.ExecuteCommand(
                new CompositeCommand(commands)
                );
        }
        void SpawnPiece(GridPosition spawnPosition)
        {
            List<ICommand> commands = new List<ICommand>();
            foreach (var piece in _currentDirection[spawnPosition])
            {
                if (_board.GetPieceOnPosition(piece) != null)
                {
                    if (_board.GetPieceOnPosition(piece).PlayerColour != _currentPlayer)
                    {
                        commands.Add(
                        new FlipPieceCommand(_board, piece, _currentPlayer)
                        );
                    }
                }
            }
            commands.Add(
                new SpawnPieceCommand(_board, spawnPosition, _currentPlayer)
                );
            commands.Add(
                new TurnsManager(this)
                );
            commands.Add(
                new SwitchPlayerCommand(this)
                );


            //Execute
            _commandInvoker.ExecuteCommand(
                new CompositeCommand(commands)
                );
        }

        private void ReCalculateValidMoves()
        {
            _validPositions.Clear();
            _currentDirection.Clear();
            whiteScore = 0; blackScore = 0;
            foreach (var piece in _board._pieces)
            {
                if (_board._pieces[piece.Key].PlayerColour == PlayerColour.White) whiteScore++;
                else blackScore++;
                if (_board._pieces[piece.Key].PlayerColour == _currentPlayer)
                {
                    FindValidPositions(piece.Value);
                    //SetSelectedPiece(_board._pieces[piece.Key]);
                }
            }
            if (CheckIfGameOver()) isGameOver = true;
            _board.HighlightTiles(_validPositions, Tile.HighlightState.Normal);
        }

        private bool CheckIfGameOver()
        {
            if (_validPositions?.Any() != true) return true;
            else if (blackScore + whiteScore >= _board._tiles.Count) return true;
            if(turns.white <= 0 && turns.black <= 0) return true;
            else return false;
        }

        private void InitializeBoard()
        {
            _board.SpawnPiece(new GridPosition(0, 0), PlayerColour.Black);
            _board.SpawnPiece(new GridPosition(0, 1), PlayerColour.Black);
            _board.SpawnPiece(new GridPosition(0, -1), PlayerColour.White);
            _board.SpawnPiece(new GridPosition(-1, 1), PlayerColour.White);
            _board.SpawnPiece(new GridPosition(1, 0), PlayerColour.White);
            _board.SpawnPiece(new GridPosition(1, -1), PlayerColour.Black);
            _board.SpawnPiece(new GridPosition(-1, 0), PlayerColour.Black);

            /*_board.SpawnPiece(new GridPosition(0, -2), PlayerColour.Black);
            _board.SpawnPiece(new GridPosition(1, -1), PlayerColour.White);
            _board.SpawnPiece(new GridPosition(0, -1), PlayerColour.Black);
            _board.SpawnPiece(new GridPosition(1, -2), PlayerColour.Black);*/
        }
        public void Undo()
        {
            _commandInvoker.Undo();
            ReCalculateValidMoves();
        }
        public void Redo()
        {
            _commandInvoker.Redo();
            ReCalculateValidMoves();
        }
    }
}
