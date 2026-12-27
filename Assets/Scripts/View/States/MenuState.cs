using UnityEngine;
using StatePattern;
using UnityEngine.SceneManagement;
using Hex.View.UI;

namespace Hex.View.States
{
    public class MenuState : IState
    {
        private readonly GameStateSystem _stateSystem;

        public MenuState(GameStateSystem stateSystem)
        {
            _stateSystem = stateSystem;
        }

        public void OnEnter()
        {
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync("Menu");
            loadOperation.completed += LoadOperation_completed;
        }

        private void LoadOperation_completed(AsyncOperation obj)
        {
            MenuUI menuUI = GameObject.FindObjectOfType<MenuUI>();
            menuUI.newGameClicked += MenuUI_newGameClicked;
        }

        private void MenuUI_newGameClicked()
        {
            //Go to game state
            _stateSystem.StateMachine.MoveToState(_stateSystem.GameState);
        }

        public void OnExit()
        {
            MenuUI menuUI = GameObject.FindObjectOfType<MenuUI>();
            menuUI.newGameClicked -= MenuUI_newGameClicked;
        }

        public void Update()
        {

        }
    }
}
