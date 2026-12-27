using Hex.Model;
using Hex.Model.HexEngine;
using Hex.View;
using UnityEngine;
using UnityEngine.UIElements;
using static Codice.Client.BaseCommands.Import.Commit;

namespace Hex.View.UI
{
    public class HexUI : MonoBehaviour
    {
        private PlayerView _player1, _player2;

        public HexEngine hexEngine;

        private Label _turnWhite, _turnBlack;
        private Label _scoreWhite, _scoreBlack;

        private void Start()
        {
            hexEngine = GameObject.Find("HexGame").GetComponent<HexGame>()._engine;
            VisualElement rootElement = GetComponent<UIDocument>().rootVisualElement;
            VisualElement player1Element = rootElement.Q("player1");
            VisualElement player2Element = rootElement.Q("player2");
            _player1 = new PlayerView("White", player1Element);
            _player2 = new PlayerView("Black", player2Element);
            _scoreWhite = rootElement.Q<Label>("scoreWhiteText");
            _scoreBlack = rootElement.Q<Label>("scoreBlackText");
            _turnWhite = rootElement.Q<Label>("turnWhiteText");
            _turnBlack = rootElement.Q<Label>("turnBlackText");
        }
        private void Update()
        {
            _player1.SetHighlighted(hexEngine._currentPlayer == PlayerColour.White);
            _player2.SetHighlighted(hexEngine._currentPlayer == PlayerColour.Black);
            _scoreWhite.text = hexEngine.whiteScore.ToString();
            _scoreBlack.text = hexEngine.blackScore.ToString();
            _turnWhite.text = hexEngine.turns.white.ToString();
            _turnBlack.text = hexEngine.turns.black.ToString();
        }

    }
}
