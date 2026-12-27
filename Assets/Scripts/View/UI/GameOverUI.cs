using Hex.Model.HexEngine;
using Hex.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


namespace Hex.View.UI
{
    public class GameOverUI : MonoBehaviour
    {
        public event Action newGameClicked;
        public event Action menuClicked;

        UIDocument _document;

        private TextElement _whoWon;

        private HexEngine hexEngine;

        float delay;

        private void Awake()
        {
            UIDocument document = GetComponent<UIDocument>();

            _whoWon = document.rootVisualElement.Q<TextElement>("WhoWon");

            Button newGameButton = document.rootVisualElement.Q<Button>("NewGameButton");
            Button menuButton = document.rootVisualElement.Q<Button>("ToMenuButton");
            newGameButton.clicked += NewGameButton_clicked;
            menuButton.clicked += MenuButton_clicked;

            
            _document = document;

            Hide();
        }
        private void MenuButton_clicked()
        {
            menuClicked?.Invoke();
        }

        private void NewGameButton_clicked()
        {
            newGameClicked?.Invoke();
        }
        public void Show()
        {
            hexEngine = GameObject.Find("HexGame").GetComponent<HexGame>()._engine;

            if (hexEngine.whiteScore > hexEngine.blackScore)
                _whoWon.text = "White Won!!!";
            else if (hexEngine.whiteScore < hexEngine.blackScore)
                _whoWon.text = "Black Won!!!";
            else
                _whoWon.text = "Everyone's a winner!!";

            _document.rootVisualElement.visible = true;
        }
        public void Hide()
        {
            _document.rootVisualElement.visible = false;
        }
    }
}

