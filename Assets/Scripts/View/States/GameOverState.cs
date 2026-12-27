using Hex.View.UI;
using StatePattern;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hex.View.States
{
    public class GameOverState : IState
    {
        private readonly GameStateSystem _stateSystem;
        private GameOverUI _gameOverUI;
        public GameOverState(GameStateSystem stateSystem)
        {
            _stateSystem = stateSystem;
        }
        public void OnEnter()
        {
            _gameOverUI = GameObject.FindObjectOfType<GameOverUI>();
            _gameOverUI.menuClicked += _pauseUI_menuClicked;
            _gameOverUI.newGameClicked += _pauseUI_newGameClicked;
            _gameOverUI.Show();
        }

        private void _pauseUI_newGameClicked()
        {
            _stateSystem.StateMachine.MoveToState(_stateSystem.NewGameState);
        }

        private void _pauseUI_menuClicked()
        {
            _stateSystem.StateMachine.MoveToState(_stateSystem.MenuState);
        }

        public void OnExit()
        {
            _gameOverUI.Hide();
            _gameOverUI.menuClicked -= _pauseUI_menuClicked;
            _gameOverUI.newGameClicked -= _pauseUI_newGameClicked;
        }

        public void Update()
        {
            
        }
    }

}
