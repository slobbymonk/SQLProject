using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace Hex.Model
{
    public class Piece : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public event EventHandler ColourChanged;
        public event EventHandler IsHighlightedChanged;
        public event EventHandler Removed;
        public event EventHandler Flipped;

        public PlayerColour PlayerColour;

        //changeable properties
        public GridPosition GridPosition
        {
            get => _gridPosition;
            set
            {
                if (_gridPosition == value) return;
                _gridPosition = value;
                ColourChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(GridPosition))); //this is obviously all wrong
            }
        }
        public bool IsHighlighted
        {

            get => _isHighlighted;
            set
            {
                if (_isHighlighted == value) return;
                _isHighlighted = value;
                IsHighlightedChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsHighlighted)));
            }

        }

        //fixed fields
        private readonly Board _board;
        private readonly PlayerColour _colour;
        private GridPosition _gridPosition;
        private bool _isHighlighted = false;

        public Piece(Board board, GridPosition position, PlayerColour color)
        {
            _board = board;
            PlayerColour = color;
            _gridPosition = position;
        }

        /*public void Click()
        {
            _board.PieceClicked(this);
        }*/
        public void Remove()
        {
            Removed?.Invoke(this, System.EventArgs.Empty);
        }
        public void Flip()
        {
            Flipped?.Invoke(this, EventArgs.Empty);
        }
    }
}
