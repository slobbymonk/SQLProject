using UnityEngine.SceneManagement;
using StatePattern;
using UnityEngine;
using Hex.Model.HexEngine;
using System.Collections;

namespace Hex.View.States
{
    public class GameState : IState
    {
        private readonly GameStateSystem _stateSystem;
        private HexEngine _engine;

        public GameState(GameStateSystem stateSystem)
        {
            _stateSystem = stateSystem;
        }

        public void OnEnter()
        {
            if (SceneManager.GetActiveScene().name != "Gameplay")
                SceneManager.LoadScene("Gameplay");
        }

        public void OnExit()
        {
            
        }
        void FindEngine()
        {
            _engine = GameObject.Find("HexGame").GetComponent<HexGame>()._engine;
        }
        public void Update()
        {
            FindEngine();

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _stateSystem.StateMachine.MoveToState(_stateSystem.PauseState);
            }
            if(_engine.isGameOver)
            {
                _stateSystem.StateMachine.MoveToState(_stateSystem.GameOverState);
            }
        }
        public void GameOver()
        {

        }
    }
}