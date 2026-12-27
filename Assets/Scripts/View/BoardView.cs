using Hex.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine;

namespace Hex.View
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField]
        public PieceView _piecePrefabs;
        public TileView _tilePrefabs;

        public Board BoardModel { get; private set; }

        private void Awake()
        {
            BoardModel = new Board();
            BoardModel.PieceSpawned += BoardModel_PieceSpawned;

            BoardModel.TileSpawned += BoardModel_TileSpawned;

            var childTiles = GetComponentsInChildren<TileView>();

            foreach (var tileView in childTiles)
            {
                GridPosition position = PositionHelper.WorldToGrid(tileView.transform.position);
                Tile tileModel = BoardModel.AddTile(position);

                tileView.SetModel(tileModel);
            }
        }

        private void BoardModel_TileSpawned(object sender, TileEventArgs e)
        {
            Tile tileModel = e.Tile;

            TileView prefab = _tilePrefabs;

            Vector3 worldPos = PositionHelper.GridToWorld(tileModel.GridPosition);
            Quaternion rot = Quaternion.identity;

            GameObject spawnedPieceObject = GameObject.Instantiate(prefab.gameObject,
                                            PositionHelper.GridToWorld(tileModel.GridPosition), rot);

            spawnedPieceObject.GetComponent<TileView>().SetModel(tileModel);
        }

        private void BoardModel_PieceSpawned(object sender, PieceEventArgs e)
        {
            Piece pieceModel = e.Piece;

            PieceView prefab = _piecePrefabs;

            Vector3 worldPos = PositionHelper.GridToWorld(pieceModel.GridPosition);
            Quaternion rot = Quaternion.identity;
            Vector3 pos = PositionHelper.GridToWorld(pieceModel.GridPosition);
            if (pieceModel.PlayerColour != PlayerColour.Black)
            {
                rot = new Quaternion(180, 0, 0, 0);
            }
            pos += new Vector3(0, .181f, 0);

            GameObject spawnedPieceObject = GameObject.Instantiate(prefab.gameObject,
                                            pos, rot);
            
            spawnedPieceObject.GetComponent<PieceView>().SetModel(pieceModel);
        }
    }
}
