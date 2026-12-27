using Hex.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Bomb
{
    public bool _isActive { get; private set; }

    public List<GridPosition> _bombHoveringPosition = new List<GridPosition>();

    public event EventHandler ChangedActiveState;
    public event EventHandler ExplodeBomb;


    public void ToggleBombState()
    {
        if(_isActive) _isActive = false;
        else if (!_isActive) _isActive = true;

        ToggleBombViewEvent();
    }
    public void ChangeHoveringPosition(GridPosition position)
    {
        _bombHoveringPosition.Clear();
        _bombHoveringPosition.Add(position);
    }
    public void DisableBomb()
    {
        ToggleBombViewEvent();
        _isActive = false;
    }
    void ToggleBombViewEvent()
    {
        ChangedActiveState?.Invoke(this, EventArgs.Empty);
    }
    public void MakeBombExplode()
    {
        ExplodeBomb?.Invoke(this, EventArgs.Empty);
    }
}
