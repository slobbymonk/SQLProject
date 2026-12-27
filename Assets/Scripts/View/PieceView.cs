using Chess.View.Animations;
using Hex.Model;
using System;
using System.Collections;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Assertions;

namespace Hex.View
{
    public class PieceView : MonoBehaviour/*, IPointerClickHandler*/
    {
        public Piece Piecemodel { get; private set; }

        [SerializeField] private MeshRenderer _renderer;
        [SerializeField] private Material _highlightMaterial;
        private Material _defaultMaterial;

        public EventHandler FlipPiece;

        void Awake()
        {
            Assert.IsNotNull(_renderer);
            Assert.IsNotNull(_highlightMaterial);

            _defaultMaterial = _renderer.sharedMaterial;
        }

        public void SetModel(Piece piece)
        {
            Piecemodel = piece;
            piece.ColourChanged += Piece_ColourChanged;
            piece.Removed += Piece_Removed;
        }

        private void Piece_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(Piecemodel.GridPosition):
                    break;
                case nameof(Piecemodel.IsHighlighted):
                    break;
            }
        }

        private void Piece_Removed(object sender, EventArgs e)
        {
            Destroy(this.gameObject);
        }

        private void OnDestroy()
        {
            /*PieceModel.IsHighlightedChanged -= Piece_IsHighlightedChanged;
            PieceModel.PositionChanged -= Piece_PositionChanged;
            PieceModel.Removed -= Piece_Removed;*/
        }

        private void Piece_ColourChanged(object sender, EventArgs e)
        {
            //Piecemodel.PlayerColour change
        }


        /*public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log($"Piece {gameObject} is on {Piecemodel.GridPosition}");

            Piecemodel.Click();
        }*/
    }
}
