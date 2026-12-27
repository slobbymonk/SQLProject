using UnityEngine;
using StatePattern;
using Hex.View.UI;

namespace Hex.View.States
{

    public class PauseState : IState
    {
        private readonly GameStateSystem _stateSystem;

        private PauseUI _pauseUI;

        public PauseState(GameStateSystem stateSystem)
        {
            _stateSystem = stateSystem;
        }

        public void OnEnter()
        {
            _pauseUI = GameObject.FindObjectOfType<PauseUI>();
            _pauseUI.menuClicked += _pauseUI_menuClicked;
            _pauseUI.newGameClicked += _pauseUI_newGameClicked;
            _pauseUI.Show();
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
            _pauseUI.Hide();
            _pauseUI.menuClicked -= _pauseUI_menuClicked;
            _pauseUI.newGameClicked -= _pauseUI_newGameClicked;
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _stateSystem.StateMachine.MoveToState(_stateSystem.GameState);
            }
        }
    }
}
