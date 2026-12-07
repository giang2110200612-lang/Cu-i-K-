using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class GridManager : MonoBehaviour
    {
        public static GridManager Instance { get; private set; }

        public float cellSizeX = 1.0f;
        public float cellSizeY = 0.84f;
        public float cellSize => cellSizeX;
        public float gridXOffset = 0f;
        public float upperRowYOffset = 0f;
        public int upperRowMinY = 4;
        public int Width { get; private set; }
        public int Height { get; private set; }

        public TileType[,] Tiles { get; private set; }
        public Direction[,] WindDirections { get; private set; }

        public PlayerController Player { get; set; }
        public BossEntity Boss { get; set; }
        public List<Enemy> Enemies { get; private set; } = new List<Enemy>();
        public List<PushableBlock> Blocks { get; private set; } = new List<PushableBlock>();
        public List<PressurePlate> PressurePlates { get; private set; } = new List<PressurePlate>();
        public List<Gate> Gates { get; private set; } = new List<Gate>();
        public List<FireTrap> FireTraps { get; private set; } = new List<FireTrap>();
        public List<TalismanCollectible> Talismans { get; private set; } = new List<TalismanCollectible>();
        public List<GameObject> SpikeObjects { get; private set; } = new List<GameObject>();
        public List<GameObject> KeyObjects { get; private set; } = new List<GameObject>();

        public bool HasKey { get; set; } = false;
        public bool SpikesAreUp { get; private set; } = false;

        private Transform boardRoot;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this && Application.isPlaying) Destroy(gameObject);
        }

        public void ClearBoard()
        {
            if (boardRoot != null)
            {
                if (Application.isPlaying) Destroy(boardRoot.gameObject);
                else DestroyImmediate(boardRoot.gameObject);
            }

            Transform existing = transform.Find("BoardRoot");
            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing.gameObject);
                else DestroyImmediate(existing.gameObject);
            }

            boardRoot = new GameObject("BoardRoot").transform;
            boardRoot.SetParent(transform);

            Enemies.Clear();
            Blocks.Clear();
            PressurePlates.Clear();
            Gates.Clear();
            FireTraps.Clear();
            Talismans.Clear();
            SpikeObjects.Clear();
            KeyObjects.Clear();
            Player = null;
            Boss = null;
            HasKey = false;
        }

        public void InitializeGrid(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new TileType[width, height];
            WindDirections = new Direction[width, height];
        }

        public Vector3 GridToWorldPos(Vector2Int gridPos, float zOffset = 0f)
        {
            // Pure 2D Orthographic coordinate mapping on XY plane
            float xOffset = -(Width - 1) * 0.5f * cellSizeX;
            float yOffset = -(Height - 1) * 0.5f * cellSizeY;
            float extraY = (upperRowYOffset != 0f && gridPos.y >= upperRowMinY) ? upperRowYOffset : 0f;
            return new Vector3(gridPos.x * cellSizeX + xOffset + gridXOffset, gridPos.y * cellSizeY + yOffset + extraY, zOffset);
        }

        public Vector3 GetDirectionWorldVector(Direction dir)
        {
            Vector2Int v = dir.ToVector2Int();
            return new Vector3(v.x * cellSizeX, v.y * cellSizeY, 0f);
        }

        public bool IsInsideBounds(Vector2Int pos)
        {
            return pos.x >= 0 && pos.x < Width && pos.y >= 0 && pos.y < Height;
        }

        public TileType GetTile(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return TileType.Wall;
            return Tiles[pos.x, pos.y];
        }

        public bool IsWall(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return true;
            return Tiles[pos.x, pos.y] == TileType.Wall;
        }

        public bool IsVoid(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            return Tiles[pos.x, pos.y] == TileType.Void;
        }

        public bool IsGoal(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            return Tiles[pos.x, pos.y] == TileType.Goal;
        }

        public bool IsMud(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            return Tiles[pos.x, pos.y] == TileType.Mud;
        }

        public bool IsSpikes(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            return Tiles[pos.x, pos.y] == TileType.Spikes;
        }

        public bool IsCharmZone(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            return Tiles[pos.x, pos.y] == TileType.CharmZone;
        }

        public bool IsWindDraft(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            return Tiles[pos.x, pos.y] == TileType.WindDraft;
        }

        public Direction GetWindDirection(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return Direction.None;
            return WindDirections[pos.x, pos.y];
        }

        public bool IsFireTrapActive(Vector2Int pos)
        {
            foreach (var trap in FireTraps)
            {
                if (trap.gridPos == pos && trap.isActive) return true;
            }
            return false;
        }

        public bool IsGateClosed(Vector2Int pos)
        {
            foreach (var gate in Gates)
            {
                if (gate.gridPos == pos && !gate.isOpen) return true;
            }
            return false;
        }

        public Gate GetGateAt(Vector2Int pos)
        {
            foreach (var gate in Gates)
            {
                if (gate.gridPos == pos) return gate;
            }
            return null;
        }

        public bool IsWalkable(Vector2Int pos)
        {
            if (!IsInsideBounds(pos)) return false;
            TileType t = Tiles[pos.x, pos.y];
            if (t == TileType.Wall) return false;
            if (IsGateClosed(pos)) return false;
            return true;
        }

        public GridEntity GetEntityAt(Vector2Int pos)
        {
            if (Boss != null && Boss.GridPos == pos) return Boss;
            foreach (var b in Blocks)
            {
                if (!b.isDestroyed && b.GridPos == pos) return b;
            }
            foreach (var e in Enemies)
            {
                if (!e.isDead && e.GridPos == pos) return e;
            }
            return null;
        }

        public void UnregisterEntity(GridEntity entity)
        {
            if (entity is Enemy enemy) Enemies.Remove(enemy);
            if (entity is PushableBlock block) Blocks.Remove(block);
        }

        public void OnEntityMoved()
        {
            CheckPressurePlates();
        }

        public void CheckPressurePlates()
        {
            foreach (var plate in PressurePlates)
            {
                plate.CheckPressure(this);
            }
        }

        public void OnPressurePlateStateChanged(int channel, bool isPressed)
        {
            foreach (var gate in Gates)
            {
                if (gate.channel == channel)
                {
                    gate.SetOpen(isPressed);
                }
            }

            foreach (var trap in FireTraps)
            {
                if (channel == 1)
                {
                    trap.SetExtinguished(isPressed);
                }
            }
        }

        public void UpdateCycleTraps(int stepCount)
        {
            // Toggle spikes every 2 steps
            SpikesAreUp = (stepCount % 2 != 0);
            BoardBuilder.Instance?.UpdateSpikeVisuals(SpikesAreUp);

            foreach (var trap in FireTraps)
            {
                trap.UpdateState(stepCount);
            }
        }

        public void CollectKey()
        {
            HasKey = true;
            Debug.Log("<color=yellow>[Helltaker]</color> Sin đã nhặt được Chìa Khóa Vàng!");
            CameraShake.Instance?.Shake(0.08f, 0.05f);
            AudioManager.Instance?.PlayKeyPickup();

            // Play Helltaker key pickup burst animation before destroying visual object
            for (int i = KeyObjects.Count - 1; i >= 0; i--)
            {
                if (KeyObjects[i] != null)
                {
                    var keyItem = KeyObjects[i].GetComponentInChildren<KeyItem>();
                    if (Application.isPlaying && keyItem != null)
                    {
                        keyItem.PlayPickupAndDestroy();
                    }
                    else if (Application.isPlaying)
                    {
                        Destroy(KeyObjects[i]);
                    }
                    else
                    {
                        DestroyImmediate(KeyObjects[i]);
                    }
                }
            }
            KeyObjects.Clear();

            // Note: In Helltaker, the locked stone remains in place until the player moves to unlock it!
        }

        public void CheckCollectibles(Vector2Int playerPos)
        {
            if (Tiles[playerPos.x, playerPos.y] == TileType.Key)
            {
                CollectKey();
                Tiles[playerPos.x, playerPos.y] = TileType.Floor;
            }

            for (int i = Talismans.Count - 1; i >= 0; i--)
            {
                if (Talismans[i].gridPos == playerPos)
                {
                    Talismans[i].Collect();
                    Talismans.RemoveAt(i);
                }
            }
        }

        public Transform GetBoardRoot() => boardRoot;
    }
}
