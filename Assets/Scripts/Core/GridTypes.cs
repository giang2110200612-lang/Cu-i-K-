using System;
using UnityEngine;

namespace SoulOfTheRelic
{
    public enum TileType
    {
        Empty = 0,
        Floor = 1,
        Wall = 2,
        Void = 3,           // Vực sâu (Abyss)
        Mud = 4,            // Bùn lầy (Sloth)
        FireTrap = 5,       // Bẫy lửa (Wrath)
        WindDraft = 6,      // Bão gió (Greed)
        CharmZone = 7,      // Bùa mê (Lust)
        PressurePlate = 8,  // Bệ áp lực
        Gate = 9,           // Cổng sắt
        Spikes = 10,        // Bẫy gai nhọn Helltaker
        Key = 11,           // Chìa khóa vàng Helltaker
        Goal = 12           // Đích đến / Bệ tế phong ấn Helltaker
    }

    public enum Direction
    {
        None = 0,
        Up = 1,     // +Y
        Down = 2,   // -Y
        Left = 3,   // -X
        Right = 4   // +X
    }

    public enum SinType
    {
        Sloth = 0,
        Gluttony = 1,
        Envy = 2,
        Wrath = 3,
        Lust = 4,
        Greed = 5,
        Pride = 6
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Dialogue,
        Cutscene,
        GameOver,
        Victory
    }

    public static class GridUtils
    {
        public static Vector2Int ToVector2Int(this Direction dir)
        {
            switch (dir)
            {
                case Direction.Up: return new Vector2Int(0, 1);
                case Direction.Down: return new Vector2Int(0, -1);
                case Direction.Left: return new Vector2Int(-1, 0);
                case Direction.Right: return new Vector2Int(1, 0);
                default: return Vector2Int.zero;
            }
        }

        public static Direction Opposite(this Direction dir)
        {
            switch (dir)
            {
                case Direction.Up: return Direction.Down;
                case Direction.Down: return Direction.Up;
                case Direction.Left: return Direction.Right;
                case Direction.Right: return Direction.Left;
                default: return Direction.None;
            }
        }
    }
}
