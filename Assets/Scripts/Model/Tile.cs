using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace Hex.Model
{
    public class Tile
    {
        public event EventHandler Clicked;
        public event EventHandler Hovered;
        public event EventHandler IsHighlightedChanged;
        public event EventHandler Removed;

        public enum HighlightState
        {
            Normal,
            Direction,
            Bomb
        }
        public HighlightState highlightState;

        public GridPosition GridPosition { get; private set; }
        public bool IsHighlighted
        {
            get
            {
                return _isHighlighted;
            }

            set
            {
                if(_isHighlighted == value) return;
                _isHighlighted = value;
                OnIsHighlightedChanged();
            }
        }

        private bool _isHighlighted;

        public Tile(GridPosition gridPosition)
        {
            GridPosition = gridPosition;
        }
        public void Click()
        {
            OnClick();
        }
        public void Hover()
        {
            Hovered?.Invoke(this, System.EventArgs.Empty);
        }
        public void OnClick()
        {
            Clicked?.Invoke(this, System.EventArgs.Empty);
        }
        protected virtual void OnIsHighlightedChanged()
        {
            IsHighlightedChanged?.Invoke(this, System.EventArgs.Empty);
        }
        public void Remove()
        {
            Removed?.Invoke(this, System.EventArgs.Empty);
        }
    }

}