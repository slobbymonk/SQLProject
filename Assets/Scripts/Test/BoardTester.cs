using Hex.Model;
using Hex.View;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardTester : MonoBehaviour
{
    private Board _boardModel;

    void Start()
    {
        BoardView boardView = FindObjectOfType<BoardView>();
        _boardModel = boardView.BoardModel;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _boardModel.RemovePiece(new GridPosition(0, 0));
        }
    }

}
