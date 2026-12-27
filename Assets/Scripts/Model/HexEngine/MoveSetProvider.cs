using Hex.Model.HexEngine;
using System.Collections;
using System.Collections.Generic;

namespace Hex.Model.HexEngine
{
    internal class MoveSetProvider
    {
        private readonly Dictionary<PlayerColour, IMoveSet> _moveSetsDictionary;
        public MoveSetProvider()
        {
            _moveSetsDictionary = new Dictionary<PlayerColour, IMoveSet>();

            //TODO: Add all the movesets
            _moveSetsDictionary.Add(PlayerColour.White, new MoveSet());
            _moveSetsDictionary.Add(PlayerColour.Black, new MoveSet());
        }
        public IMoveSet GetMoveSet(PlayerColour playerColour)
        {
            return _moveSetsDictionary.GetValueOrDefault(playerColour);
        }
    }
}
