using System.Collections;
using System.Collections.Generic;

namespace StatePattern
{
    public interface IState
    {
        void OnEnter();     // Happens once
        void Update();      // Every Frame
        void OnExit();      // Happens once
    }
}