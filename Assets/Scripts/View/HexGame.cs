using Hex.Model.HexEngine;
using Hex.Model;
using Hex.View;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hex.View
{
    public class HexGame : MonoBehaviour
    {
        [HideInInspector] public HexEngine _engine;
        void Start()
        {
            BoardView board = FindObjectOfType<BoardView>();
            BombView bomb= FindObjectOfType<BombView>();

            _engine = new HexEngine(board.BoardModel, PlayerColour.White, bomb.BombModel);
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                _engine.Undo();
            }
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                _engine.Redo();
            }
        }
    }
}