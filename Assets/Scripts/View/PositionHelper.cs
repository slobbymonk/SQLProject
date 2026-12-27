using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hex.Model;
using System;

namespace Hex.View
{
    public class PositionHelper
    {
        private float verticalDistance = 1.5f;

        public static GridPosition WorldToGrid(Vector3 worldPosition)
        {
            int q = Mathf.RoundToInt((worldPosition.x/ 1.73205f) + (worldPosition.z / 3)); // Sqrt(3) is the horizontal distance
            int r = Mathf.RoundToInt(worldPosition.z/ -1.5f); // 1.5 is the vertical distance between hexagons

            return new GridPosition(q, r);
        }
        public static Vector3 GridToWorld(GridPosition gridPosition)
        {
            float worldX = (gridPosition.Q  * Mathf.Sqrt(3)) + gridPosition.R * (Mathf.Sqrt(3)/2);
            float worldZ = (gridPosition.R) *-1.5f;
            float worldY = 0;

            return new Vector3(worldX, worldY, worldZ);
        }
    }

}