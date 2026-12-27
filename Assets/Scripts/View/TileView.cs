using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;
using Hex.Model;
using System;

namespace Hex.View
{
    public class TileView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
    {
        public Tile TileModel { get; private set; }

        [SerializeField] private MeshRenderer _renderer;
        [SerializeField] private Material _highlightMaterial;
        [SerializeField] private Material _directionHighlightMaterial;
        [SerializeField] private Material _bombHighlightMaterial;
        private Material _defaultMaterial;

        void Awake()
        {
            Assert.IsNotNull(_renderer);
            Assert.IsNotNull(_highlightMaterial);

            _defaultMaterial = _renderer.sharedMaterial;
        }

        public void SetModel(Tile tile)
        {
            TileModel = tile;
            tile.IsHighlightedChanged += Tile_IsHighlightedChanged;
            TileModel.Removed += Piece_Removed;
        }

        private void Piece_Removed(object sender, EventArgs e)
        {
            Destroy(this.gameObject);
        }

        private void Tile_IsHighlightedChanged(object sender, System.EventArgs e)
        {
            switch (TileModel.highlightState)
            {
                case Tile.HighlightState.Normal:
                    _renderer.sharedMaterial = TileModel.IsHighlighted ? _highlightMaterial : _defaultMaterial;
                    break;
                case Tile.HighlightState.Direction:
                    _renderer.sharedMaterial = TileModel.IsHighlighted ? _directionHighlightMaterial : _defaultMaterial;
                    break;
                case Tile.HighlightState.Bomb:
                    _renderer.sharedMaterial = TileModel.IsHighlighted ? _bombHighlightMaterial : _defaultMaterial;
                    break;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            //Debug.Log($"Tile {gameObject} is on {TileModel.GridPosition}");

            TileModel.Click();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            //Debug.Log($"Tile {gameObject} is on {TileModel.GridPosition}");

            TileModel.Hover();
        }
    }
}
