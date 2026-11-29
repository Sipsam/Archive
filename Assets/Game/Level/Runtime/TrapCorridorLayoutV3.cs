using System;
using UnityEngine;

namespace TwinEdge.Levels
{
    [DisallowMultipleComponent]
    public sealed class TrapCorridorLayoutV3 : MonoBehaviour
    {
        public const int Rows = 20;
        public const int Columns = 10;
        public const float TileSize = 5f;

        public enum DifficultyZone { Early, Middle, Late, Final }
        public enum ArrowWall { None, West, East }

        [Serializable]
        public struct Tile
        {
            // IDs are one-based in traversal order, west to east within each row.
            public int id;
            public int row;
            public int column;
            public DifficultyZone zone;
            public Vector3 worldCenter;
            public Bounds floorBounds;
            public Renderer floorRenderer;
            public BoxCollider floorSupport;
            public Collider obstacle;

            // World X/Z rectangles partitioning the walkable footprint before capsule inflation.
            public Rect[] walkableAreas;
            public ArrowWall wallAdjacency;
            public Vector3 arrowAnchor;
            public Vector3 arrowAxis;
            public float arrowHalfSpan;

            public bool ArrowEligible => wallAdjacency != ArrowWall.None && arrowHalfSpan > 0f;
            public Bounds ObstacleBounds => obstacle ? obstacle.bounds : default;
        }

        public Tile[] tiles;
        public Bounds interior;
        public Bounds pit;
        public Bounds entrySafeZone;
        public Bounds exitSafeZone;
        public Bounds sewerReservation;
        public Transform entryBoundary;
        public Transform exitBoundary;
        public Transform checkpoint;
        public Transform[] respawnSlots;
        public Transform returnInterface;
        public Transform courtyardInterface;
        public Transform fork;
        public Transform merge;
        public Transform sewerEntry;
        public Transform sewerExit;
        public BoxCollider[] commissioningSeals;
        public BoxCollider[] castlePortals;

        public bool HasCastlePortals => castlePortals is { Length: 3 } &&
            castlePortals[0] && castlePortals[1] && castlePortals[2];

        public void SetCastlePortalsOpen(bool open)
        {
            foreach (var portal in castlePortals)
                if (portal.gameObject.activeSelf == open) portal.gameObject.SetActive(!open);
        }

        public void SetSewerSealsOpen(bool open)
        {
            foreach (var seal in commissioningSeals)
                if (seal.gameObject.activeSelf == open) seal.gameObject.SetActive(!open);
        }

        public static int TileId(int row, int column) => (row - 1) * Columns + column;
    }
}
