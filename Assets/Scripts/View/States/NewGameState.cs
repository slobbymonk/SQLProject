using UnityEngine.SceneManagement;
using StatePattern;

namespace Hex.View.States
{
    public class NewGameState : IState
    {
        private readonly GameStateSystem _stateSystem;

        public NewGameState(GameStateSystem stateSystem)
        {
            _stateSystem = stateSystem;
        }

        public void OnEnter()
        {
            var loadOperation = SceneManager.LoadSceneAsync("Gameplay");
            loadOperation.completed += (op) => {
                _stateSystem.StateMachine.MoveToState(_stateSystem.GameState);
            };
        }

        public void OnExit()
        {

        }

        public void Update()
        {

        }
    }
}