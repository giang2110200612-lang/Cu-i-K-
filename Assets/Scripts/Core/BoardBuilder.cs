using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class BoardBuilder : MonoBehaviour
    {
        public static BoardBuilder Instance { get; private set; }

        private Sprite spFloor;
        private Sprite spHellFloor;
        private Sprite spShrineStone;
        private Sprite spWall;
        private Sprite spHellPillar;
        private Sprite spShrineWall;
        private Sprite spBrokenFloor;
        private Sprite spShrineLantern;
        private Sprite spSpikesUp;
        private Sprite spSpikesDown;
        private Sprite spWrathSpikesUp;
        private Sprite spWrathSpikesDown;
        private Sprite spBoulder;
        private Sprite spCrackedBoulder;
        private Sprite spShrineTalismanBoulder;
        private Sprite spMossyBoulder;
        private Sprite spGoldBoulder;
        private Sprite spWrathBoulder;
        private Sprite spGoldPillarObstacle;
        private Sprite spGate;
        private Sprite spLockStone;
        private Sprite spLockStoneMossy;
        private Sprite spLockStoneGold;
        private Sprite spLockStoneWrath;
        private Sprite spKey;
        private Sprite spSin;
        private Sprite spHelltaker;
        private Sprite spSinExorcist;
        private Sprite spSkeleton;
        private Sprite spMossySkeletonIdle;
        private Sprite spGoldSkeletonIdle;
        private Sprite spWrathSkeletonIdle;
        private Sprite spWrathGoalArrow;
        private Sprite spDemonGirl;
        private Sprite spYokaiShrineMaiden;
        private Sprite spSamuraiSkeleton;
        private Sprite spMud;
        private Sprite spPit;
        private Sprite spGoal;
        private Sprite spToriiGate;
        private Sprite spFeast;
        private Sprite spBelphegor;
        private Sprite spBeelzebub;
        private Sprite spShrineStageMap;
        private Sprite spWoodenCell;
        private Sprite spFireflyDot;
        private Sprite spGoldSpikesUp;
        private Sprite spGoldSpikesDown;
        private Sprite activeSpikesUp;
        private Sprite activeSpikesDown;

        [Header("Stage Map Calibration")]
        public Vector3 backdropPosition = new Vector3(0f, -0.17f, 1f);
        public Vector3 backdropScale = Vector3.one;
        public bool showGridOverlay = false;

        [Header("Inspector Prefabs (Editor Visual Library)")]
        public GameObject prefabPlayer;
        public GameObject prefabSkeletonCh1;
        public GameObject prefabSkeletonCh2;
        public GameObject prefabSkeletonCh3;
        public GameObject prefabBoulderCh1;
        public GameObject prefabBoulderCh2;
        public GameObject prefabBoulderCh3;
        public GameObject prefabKey;
        public GameObject prefabGate;
        public GameObject prefabBossBelphegor;
        public GameObject prefabBossImper;
        public GameObject prefabBossMammon;
        public GameObject prefabBossImphero;
        public GameObject prefabBossBehemoth;

        [Header("Inspector Sprites (Editor Visual Library)")]
        public Sprite inspectorPlayerSprite;
        public Sprite inspectorSkeletonCh1;
        public Sprite inspectorSkeletonCh2;
        public Sprite inspectorSkeletonCh3;
        public Sprite inspectorBoulderCh1;
        public Sprite inspectorBoulderCh2;
        public Sprite inspectorBoulderCh3;
        public Sprite inspectorKeySprite;
        public Sprite inspectorGateSprite;
        public Sprite inspectorSpikesUp;
        public Sprite inspectorSpikesDown;
        public Sprite[] inspectorStageBackdrops;

        private GameObject backdropObj;
        private bool hasCustomBackdrop = false;

        private void Update()
        {
            if (backdropObj != null)
            {
                backdropObj.transform.position = backdropPosition;
                backdropObj.transform.localScale = backdropScale;
            }
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this && Application.isPlaying) { Destroy(this); return; }

            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            LoadSprites();
        }

        private void LoadSprites()
        {
            spShrineStageMap = null;
            spFireflyDot = LoadSprite("Assets/Sprites/Environment/firefly_dot.png");
            spWoodenCell = LoadSpriteScaled("Assets/Sprites/Tiles/tile_wooden_cell.png", 50f, 50f);
            spFloor = LoadSprite("Assets/Sprites/Tiles/tile_floor_2d.png");
            spHellFloor = LoadSprite("Assets/Sprites/Tiles/tile_hell_floor.png");
            spShrineStone = LoadSprite("Assets/Sprites/Tiles/tile_shrine_stone.png");
            spWall = LoadSprite("Assets/Sprites/Tiles/tile_wall_2d.png");
            spBrokenFloor = LoadSprite("Assets/Sprites/Tiles/tile_broken_floor.png");
            spHellPillar = spBrokenFloor != null ? spBrokenFloor : LoadSprite("Assets/Sprites/Tiles/tile_hell_pillar.png");
            spShrineWall = spBrokenFloor != null ? spBrokenFloor : LoadSprite("Assets/Sprites/Tiles/tile_shrine_wall.png");
            spShrineLantern = spBrokenFloor != null ? spBrokenFloor : LoadSprite("Assets/Sprites/Tiles/tile_shrine_lantern.png");
            spSpikesUp = LoadSpriteScaled("Assets/Sprites/Tiles/obstacle_spikes_up.png", 256f, 256f);
            spSpikesDown = LoadSpriteScaled("Assets/Sprites/Tiles/obstacle_spikes_down.png", 256f, 256f);
            spGoldSpikesUp = LoadSpriteScaled("Assets/Sprites/Tiles/obstacle_spikes_gold_up.png", 256f, 256f);
            spGoldSpikesDown = LoadSpriteScaled("Assets/Sprites/Tiles/obstacle_spikes_gold_down.png", 256f, 256f);
            spWrathSpikesUp = LoadSpriteScaled("Assets/Sprites/Tiles/obstacle_spikes_wrath_up.png", 256f, 256f);
            spWrathSpikesDown = LoadSpriteScaled("Assets/Sprites/Tiles/obstacle_spikes_wrath_down.png", 256f, 256f);
            spWrathGoalArrow = LoadSpriteScaled("Assets/Sprites/Tiles/goal_arrow_wrath_ch3.png", 256f, 256f);
            spBoulder = LoadSprite("Assets/Sprites/Entities/obstacle_boulder_2d.png");
            spCrackedBoulder = LoadSprite("Assets/Sprites/Entities/boulder_cracked_stone.png");
            spShrineTalismanBoulder = LoadSprite("Assets/Sprites/Entities/boulder_shrine_talisman.png");
            spMossyBoulder = LoadSpriteCustomPPU("Assets/Sprites/Entities/boulder_mossy_ch1.png", 220f);
            spGoldBoulder = LoadSpriteScaled("Assets/Sprites/Entities/boulder_gold_ch2.png", 150f, 150f);
            spWrathBoulder = LoadSpriteScaled("Assets/Sprites/Entities/boulder_wrath_ch3.png", 150f, 150f);
            spGoldPillarObstacle = LoadSpriteCustomPPU("Assets/Sprites/Entities/obstacle_pillar_ch2.png", 260f);
            spGate = LoadSprite("Assets/Sprites/Entities/obstacle_gate_2d.png");
            spLockStone = LoadSpriteScaled("Assets/Sprites/Entities/LockStone/lock_stone_idle.png", 160f, 160f);
            spLockStoneMossy = LoadSpriteScaled("Assets/Sprites/Entities/LockStone/lock_stone_mossy_idle.png", 160f, 160f);
            spLockStoneGold = LoadSpriteScaled("Assets/Sprites/Entities/LockStone/lock_stone_gold_idle.png", 160f, 160f);
            spLockStoneWrath = LoadSpriteScaled("Assets/Sprites/Entities/LockStone/lock_stone_wrath_idle.png", 160f, 160f);
            spKey = LoadSpriteScaled("Assets/Sprites/Entities/item_key_2d.png", 256f, 256f);
            spSin = LoadSpriteScaled("Assets/Sprites/Entities/sprite_chibi_sin.png", 200f, 240f)
                 ?? LoadSpriteScaled("Assets/Sprites/Entities/sprite_chibi_kurosaki.png", 200f, 240f);
            spHelltaker = LoadSpriteScaled("Assets/Sprites/Entities/sprite_helltaker_protagonist.png", 200f, 240f);
            spSinExorcist = spSin;
            spSkeleton = LoadSprite("Assets/Sprites/Entities/sprite_chibi_demon.png");
            spMossySkeletonIdle = LoadSpriteScaled("Assets/Sprites/Entities/Skeleton_Ch1/skeleton_idle_0.png", 85f, 92f);
            spGoldSkeletonIdle = LoadSpriteScaled("Assets/Sprites/Entities/Skeleton_Ch2/skeleton_idle_0.png", 85f, 92f);
            spWrathSkeletonIdle = LoadSpriteScaled("Assets/Sprites/Entities/Skeleton_Ch3/skeleton_idle_0.png", 85f, 92f);
            spDemonGirl = LoadSprite("Assets/Sprites/Entities/sprite_demon_girl_pandemonica.png");
            spYokaiShrineMaiden = LoadSprite("Assets/Sprites/Entities/sprite_yokai_shrine_maiden.png");
            spSamuraiSkeleton = LoadSprite("Assets/Sprites/Entities/sprite_samurai_skeleton.png");
            spMud = LoadSprite("Assets/Sprites/Tiles/tile_mud.png");
            spPit = LoadSprite("Assets/Sprites/Tiles/tile_shrine_pit.png");
            spGoal = LoadSprite("Assets/Sprites/Tiles/tile_shrine_goal.png");
            spToriiGate = LoadSprite("Assets/Sprites/Tiles/torii_gate_portal.png");
            spFeast = LoadSprite("Assets/Sprites/Entities/item_shrine_feast.png");
            spBelphegor = LoadSpriteScaled("Assets/Sprites/Entities/sprite_belphegor_sloth.png", 100f, 112f);
            spBeelzebub = LoadSprite("Assets/Sprites/Entities/sprite_beelzebub_gluttony.png");
        }

        private Sprite LoadSpriteCustomPPU(string relPath, float ppu)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 4;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
            }
            return null;
        }

        private Sprite LoadSpriteScaled(string relPath, float origRefWidth, float origRefPPU)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 4;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                float ppu = origRefPPU * (tex.width / Mathf.Max(1f, origRefWidth));
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
            }
            return null;
        }

        private Sprite LoadSprite(string relPath)
        {
            return LoadSpriteCustomPPU(relPath, 256f);
        }

        private void SafeDestroy(Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }

        public void ClearBoardForSinMachine(GridManager gm)
        {
            EnsureInitialized();
            if (backdropObj != null)
            {
                SafeDestroy(backdropObj);
                backdropObj = null;
            }
            if (gm != null)
            {
                gm.ClearBoard();
            }
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = new Color(0.01f, 0.01f, 0.11f, 1f);
                cam.orthographicSize = 5.4f;
                cam.transform.position = new Vector3(0f, 0f, -10f);
            }
        }

        public void BuildLevel(LevelData data, GridManager gm)
        {
            EnsureInitialized();
            gm.ClearBoard();

            if (data.levelCode == "L01_1")
            {
                gm.cellSizeX = 1.0f;
                gm.cellSizeY = 0.84f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0.25f * gm.cellSizeY; // Dịch cụm ô di chuyển ở ảnh 2 lên 0.25 ô vuông (~0.21f) về vị trí cũ
                gm.upperRowMinY = 4;
            }
            else if (data.levelCode == "L01_2")
            {
                gm.cellSizeX = 1.0f;
                gm.cellSizeY = 0.76f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = -0.35f * gm.cellSizeY; // Dịch hàng di chuyển cầu trên xuống 0.35/1 ô theo yêu cầu (Ảnh 2)
                gm.upperRowMinY = 7;
            }
            else if (data.levelCode == "L01_3" || data.levelCode == "L01_4")
            {
                gm.cellSizeX = 0.94f;
                gm.cellSizeY = 0.74f;
                gm.gridXOffset = (data.levelCode == "L01_3") ? 0.15f * gm.cellSizeX : 0f; // Dịch toàn bộ ô di chuyển Map 3 sang phải 0.15/1 ô
                gm.upperRowYOffset = 0f;
            }
            else if (data.levelCode == "L02_2")
            {
                gm.cellSizeX = 0.86f;
                gm.cellSizeY = 0.72f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }
            else if (data.levelCode == "L02_3")
            {
                gm.cellSizeX = 0.862f;
                gm.cellSizeY = 0.680f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }
            else if (data.chapter == 2 || data.levelCode.StartsWith("L02"))
            {
                gm.cellSizeX = 0.84f;
                gm.cellSizeY = 0.69f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }
            else if (data.levelCode == "L03_3")
            {
                gm.cellSizeX = 0.85f;
                gm.cellSizeY = 0.61f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }
            else if (data.levelCode == "L03_2")
            {
                gm.cellSizeX = 0.96f;
                gm.cellSizeY = 0.71f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }
            else if (data.levelCode == "L03_1" || data.chapter == 3 || data.levelCode.StartsWith("L03"))
            {
                gm.cellSizeX = 0.88f;
                gm.cellSizeY = 0.70f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }
            else
            {
                gm.cellSizeX = 1.0f;
                gm.cellSizeY = 0.84f;
                gm.gridXOffset = 0f;
                gm.upperRowYOffset = 0f;
            }

            bool isCh3 = (data.chapter == 3 || data.levelCode.StartsWith("L03"));
            bool isCh2 = (data.chapter == 2 || data.levelCode.StartsWith("L02"));
            if (isCh3 && spWrathSpikesUp != null)
            {
                activeSpikesUp = spWrathSpikesUp;
                activeSpikesDown = spWrathSpikesDown;
            }
            else
            {
                activeSpikesUp = isCh2 && spGoldSpikesUp != null ? spGoldSpikesUp : spSpikesUp;
                activeSpikesDown = isCh2 && spGoldSpikesDown != null ? spGoldSpikesDown : spSpikesDown;
            }

            gm.InitializeGrid(data.width, data.height);

            Transform root = gm.GetBoardRoot();

            // Create Helltaker dark red/charcoal room frame border
            CreateRoomBackdrop(data, gm, root);

            // Tắt toàn bộ ô di chuyển trên sàn theo yêu cầu
            bool shouldShowGrid = false;

            for (int r = 0; r < data.height; r++)
            {
                int y = r; // Row index
                string line = data.layout[data.height - 1 - r];

                for (int x = 0; x < data.width; x++)
                {
                    char c = (x < line.Length) ? line[x] : '.';
                    Vector2Int pos = new Vector2Int(x, y);

                    // Floor underneath (except void pit)
                    if (c == 'V')
                    {
                        CreateVoidPitTile(pos, gm, root);
                        gm.Tiles[x, y] = TileType.Void;
                        continue;
                    }

                    bool isWalkable = (c != '#' && c != 'X');
                    CreateFloorTile(pos, gm, root, shouldShowGrid && isWalkable);

                    switch (c)
                    {
                        case '#':
                            if (x == 0 || x == data.width - 1 || y == 0 || y == data.height - 1)
                            {
                                CreateWall(pos, gm, root);
                            }
                            else
                            {
                                CreateBrokenFloor(pos, gm, root);
                            }
                            gm.Tiles[x, y] = TileType.Wall;
                            break;

                        case 'X': // Trụ đá rêu cổ xưa / Đá trướng ngại vật cố định trong map theo video Helltaker
                            CreateObstacleRock(pos, gm, root, data.chapter);
                            gm.Tiles[x, y] = TileType.Wall;
                            break;

                        case 'P': // Player Spawn (Sin)
                            CreatePlayer(pos, gm, root);
                            gm.Tiles[x, y] = TileType.Floor;
                            break;

                        case 'E': // Enemy (Gaikotsu Ngái Ngủ Ch.1 / Tiểu Yêu Ch.2)
                            CreateEnemy(pos, gm, root, EnemyType.StandardDemon, data.chapter);
                            gm.Tiles[x, y] = TileType.Floor;
                            break;

                        case 'B': // Pushable Block (Khối đá rêu Ch.1 / Đá vàng Helltaker Ch.2)
                            CreateBoulder(pos, gm, root, PushableBlock.BlockType.TalismanStone, data.chapter);
                            gm.Tiles[x, y] = TileType.Floor;
                            break;

                        case '$': // Pushable Block on Spikes (Helltaker Stage 2/4)
                            CreateSpikesTile(pos, gm, root);
                            CreateBoulder(pos, gm, root, PushableBlock.BlockType.TalismanStone, data.chapter);
                            gm.Tiles[x, y] = TileType.Spikes;
                            break;

                        case '@': // Enemy on Spikes
                            CreateSpikesTile(pos, gm, root);
                            CreateEnemy(pos, gm, root, EnemyType.StandardDemon, data.chapter);
                            gm.Tiles[x, y] = TileType.Spikes;
                            break;

                        case 'S': // Spikes
                            CreateSpikesTile(pos, gm, root);
                            gm.Tiles[x, y] = TileType.Spikes;
                            break;

                        case 'K': // Key
                            CreateKey(pos, gm, root);
                            gm.Tiles[x, y] = TileType.Key;
                            break;

                        case 'D': // Locked Barrier / Shimenawa Gate
                            CreateGate(pos, gm, root, 99, data.chapter);
                            gm.Tiles[x, y] = TileType.Floor;
                            break;

                        case 'T': // Ancient Tablet
                            CreateTablet(pos, gm, root);
                            gm.Tiles[x, y] = TileType.Floor;
                            break;

                        case 'O': // Torii Portal (Goal / Cổng Thần Môn)
                        case 'G':
                            CreateGoalTile(pos, gm, root, data);
                            gm.Tiles[x, y] = TileType.Goal;
                            break;

                        case '!': // Boss Stage
                            CreateBoss(pos, gm, root, data.sinType, data.bossId);
                            gm.Tiles[x, y] = TileType.Floor;
                            break;

                        case 'M': // Mud
                            CreateMudTile(pos, gm, root);
                            gm.Tiles[x, y] = TileType.Mud;
                            break;

                        case '.':
                        default:
                            gm.Tiles[x, y] = TileType.Floor;
                            break;
                    }
                }
            }
        }

        private void CreateRoomBackdrop(LevelData data, GridManager gm, Transform parent)
        {
            if (data.levelCode == "L01_1")
            {
                backdropPosition = new Vector3(0f, 0.44f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L01_2")
            {
                backdropPosition = new Vector3(0f, 0.30f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L01_3" || data.levelCode == "L01_4")
            {
                backdropPosition = new Vector3(0.10f, 0.39f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L02_2")
            {
                backdropPosition = new Vector3(0.04f, 0.40f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L02_3")
            {
                backdropPosition = new Vector3(-0.974f, -0.413f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L03_3")
            {
                backdropPosition = new Vector3(-0.02f, 0.34f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L03_2")
            {
                backdropPosition = new Vector3(0.0f, 0.22f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.levelCode == "L03_1" || data.chapter == 3 || data.levelCode.StartsWith("L03"))
            {
                backdropPosition = new Vector3(0.0f, 0.13f, 1f);
                backdropScale = Vector3.one;
            }
            else if (data.chapter == 2 || data.levelCode.StartsWith("L02"))
            {
                backdropPosition = new Vector3(0.28f, 0.58f, 1f);
                backdropScale = Vector3.one;
            }
            else
            {
                backdropPosition = new Vector3(0f, 0f, 1f);
                backdropScale = Vector3.one;
            }

            backdropObj = new GameObject("RoomBackdrop");
            backdropObj.transform.SetParent(parent);
            backdropObj.transform.position = backdropPosition;
            backdropObj.transform.localScale = backdropScale;

            SpriteRenderer sr = backdropObj.AddComponent<SpriteRenderer>();
            Sprite customBackdrop = null;
            if (!string.IsNullOrEmpty(data.backdropPath))
            {
                customBackdrop = LoadSpriteScaled(data.backdropPath, 1024f, 50f);
            }
            hasCustomBackdrop = (customBackdrop != null);

            if (customBackdrop != null)
            {
                sr.sprite = customBackdrop;
                sr.color = Color.white;
                sr.sortingOrder = -10;
            }
            else if (spShrineStageMap != null)
            {
                sr.sprite = spShrineStageMap;
                sr.color = Color.white;
                sr.sortingOrder = -10;
            }
            else
            {
                sr.sprite = spWall;
                sr.color = new Color(0.06f, 0.05f, 0.10f, 1f);
                sr.sortingOrder = -10;
                backdropObj.transform.position = new Vector3(0f, 0f, 1f);
                backdropObj.transform.localScale = new Vector3((data.width + 4) * gm.cellSizeX, (data.height + 4) * gm.cellSizeY, 1f);
            }

            // Ánh sáng cột đèn/đuốc bập bùng dịu nhẹ (không che khuất cột đá hay ô di chuyển)
            FlickeringTorchLight torchFx = backdropObj.AddComponent<FlickeringTorchLight>();
            if (data.levelCode == "L01_1")
            {
                Color outerSwamp = new Color(1.0f, 0.68f, 0.22f, 0.16f);
                Color coreSwamp = new Color(1.0f, 0.85f, 0.42f, 0.24f);
                torchFx.AddTorchAtRefPixel(405f, 90f, 576f, outerSwamp, coreSwamp, 0.72f, 0.0f);
                torchFx.AddTorchAtRefPixel(509f, 115f, 576f, outerSwamp, coreSwamp, 0.70f, 2.3f);
                torchFx.AddTorchAtRefPixel(355f, 172f, 576f, outerSwamp, coreSwamp, 0.74f, 4.7f);
                torchFx.AddTorchAtRefPixel(674f, 309f, 576f, outerSwamp, coreSwamp, 0.78f, 7.1f);
            }
            else if (data.levelCode == "L01_2")
            {
                Color outerSwamp = new Color(1.0f, 0.68f, 0.22f, 0.16f);
                Color coreSwamp = new Color(1.0f, 0.85f, 0.42f, 0.24f);
                torchFx.AddTorchAtRefPixel(403f, 94f, 576f, outerSwamp, coreSwamp, 0.72f, 0.4f);
                torchFx.AddTorchAtRefPixel(510f, 119f, 576f, outerSwamp, coreSwamp, 0.70f, 2.9f);
                torchFx.AddTorchAtRefPixel(620f, 92f, 576f, outerSwamp, coreSwamp, 0.72f, 5.4f);
                torchFx.AddTorchAtRefPixel(296f, 333f, 576f, outerSwamp, coreSwamp, 0.68f, 8.2f);
                torchFx.AddTorchAtRefPixel(509f, 332f, 576f, outerSwamp, coreSwamp, 0.76f, 10.6f);
            }
            else if (data.levelCode == "L01_3" || data.levelCode == "L01_4")
            {
                Color outerGold = new Color(1.0f, 0.68f, 0.22f, 0.18f);
                Color coreGold = new Color(1.0f, 0.86f, 0.44f, 0.26f);
                torchFx.AddTorchAtRefPixel(699f, 146f, 571f, outerGold, coreGold, 0.78f, 1.7f);
            }
            else if (data.levelCode == "L02_2")
            {
                Color outerAmber = new Color(1.0f, 0.68f, 0.22f, 0.18f);
                Color coreAmber = new Color(1.0f, 0.88f, 0.48f, 0.28f);
                torchFx.AddTorchAtRefPixel(322f, 95f, 572f, outerAmber, coreAmber, 0.80f, 0.6f);
                torchFx.AddTorchAtRefPixel(644f, 65f, 572f, outerAmber, coreAmber, 0.80f, 2.8f);
                torchFx.AddTorchAtRefPixel(324f, 325f, 572f, outerAmber, coreAmber, 0.76f, 5.1f);
                torchFx.AddTorchAtRefPixel(690f, 368f, 572f, outerAmber, coreAmber, 0.82f, 7.6f);
            }
            else if (data.levelCode == "L02_3")
            {
                Color outerDesert = new Color(1.0f, 0.72f, 0.24f, 0.24f);
                Color coreDesert = new Color(1.0f, 0.92f, 0.56f, 0.34f);
                torchFx.AddTorchAtRefPixel(391f, 128f, 572f, outerDesert, coreDesert, 0.80f, 0.5f);
                torchFx.AddTorchAtRefPixel(580f, 169f, 572f, outerDesert, coreDesert, 0.76f, 2.7f);
                torchFx.AddTorchAtRefPixel(706f, 137f, 572f, outerDesert, coreDesert, 0.86f, 5.2f);
                torchFx.AddTorchAtRefPixel(816f, 205f, 572f, outerDesert, coreDesert, 0.76f, 7.8f);
            }
            else if (data.levelCode == "L03_3")
            {
                Color outerHell9 = new Color(1.0f, 0.72f, 0.28f, 0.22f);
                Color coreHell9 = new Color(1.0f, 0.92f, 0.56f, 0.30f);
                torchFx.AddTorchAtRefPixel(355.6f, 130.2f, 571f, outerHell9, coreHell9, 0.74f, 2.9f);
                torchFx.AddTorchAtRefPixel(673.6f, 129.8f, 571f, outerHell9, coreHell9, 0.74f, 4.2f);
                torchFx.AddTorchAtRefPixel(407.4f, 234.1f, 571f, outerHell9, coreHell9, 0.78f, 5.5f);
                torchFx.AddTorchAtRefPixel(621.6f, 233.8f, 571f, outerHell9, coreHell9, 0.78f, 6.8f);
                torchFx.AddTorchAtRefPixel(167.6f, 377.7f, 571f, outerHell9, coreHell9, 0.74f, 8.1f);
                torchFx.AddTorchAtRefPixel(841.0f, 378.0f, 571f, outerHell9, coreHell9, 0.74f, 9.4f);
                torchFx.AddTorchAtRefPixel(769.6f, 454.8f, 571f, outerHell9, coreHell9, 0.74f, 10.7f);
            }
            else if (data.levelCode == "L03_2")
            {
                Color outerHell8 = new Color(1.0f, 0.72f, 0.28f, 0.20f);
                Color coreHell8 = new Color(1.0f, 0.92f, 0.56f, 0.28f);
                torchFx.AddTorchAtRefPixel(415.7f, 171.5f, 576f, outerHell8, coreHell8, 0.74f, 0.4f);
                torchFx.AddTorchAtRefPixel(608.7f, 171.7f, 576f, outerHell8, coreHell8, 0.74f, 1.8f);
                torchFx.AddTorchAtRefPixel(416.3f, 238.4f, 576f, outerHell8, coreHell8, 0.74f, 3.2f);
                torchFx.AddTorchAtRefPixel(609.0f, 237.5f, 576f, outerHell8, coreHell8, 0.74f, 4.6f);
                torchFx.AddTorchAtRefPixel(416.1f, 303.2f, 576f, outerHell8, coreHell8, 0.74f, 6.0f);
                torchFx.AddTorchAtRefPixel(608.2f, 304.2f, 576f, outerHell8, coreHell8, 0.74f, 7.4f);
                torchFx.AddTorchAtRefPixel(415.7f, 367.9f, 576f, outerHell8, coreHell8, 0.74f, 8.8f);
                torchFx.AddTorchAtRefPixel(608.9f, 369.4f, 576f, outerHell8, coreHell8, 0.74f, 10.2f);
            }
            else if (data.levelCode == "L03_1" || data.chapter == 3 || data.levelCode.StartsWith("L03"))
            {
                Color outerWrath = new Color(1.0f, 0.70f, 0.28f, 0.22f);
                Color coreWrath = new Color(1.0f, 0.92f, 0.58f, 0.30f);
                torchFx.AddTorchAtRefPixel(381.1f, 134.2f, 572f, outerWrath, coreWrath, 0.78f, 0.8f);
                torchFx.AddTorchAtRefPixel(687.8f, 279.6f, 572f, outerWrath, coreWrath, 0.78f, 4.3f);
            }
            else if (data.chapter == 2 || data.levelCode.StartsWith("L02"))
            {
                Color outerFire = new Color(1.0f, 0.62f, 0.18f, 0.18f);
                Color coreFire = new Color(1.0f, 0.84f, 0.40f, 0.28f);
                torchFx.AddTorchAtRefPixel(376f, 140f, 571f, outerFire, coreFire, 0.85f, 1.2f);
                torchFx.AddTorchAtRefPixel(752f, 221f, 571f, outerFire, coreFire, 0.85f, 4.9f);
            }

            if (data.levelCode == "L01_3" || data.levelCode == "L01_4")
            {
                // Asset cột lửa đã được thay thành cột đèn đá (Lantern Pillars) không dùng lửa cháy theo yêu cầu
                if (spFireflyDot != null)
                {
                    var fa = backdropObj.AddComponent<FireflyAtmosphere>();
                    fa.Initialize(spFireflyDot, 45);
                }
            }
            else if ((data.levelCode == "L01_1" || data.levelCode == "L01_2" || data.levelCode == "L02_2") && spFireflyDot != null)
            {
                var fa = backdropObj.AddComponent<FireflyAtmosphere>();
                fa.Initialize(spFireflyDot, 55);
            }
        }

        private void CreateFloorTile(Vector2Int pos, GridManager gm, Transform parent, bool showCellGrid = false)
        {
            GameObject go = new GameObject($"Floor_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.1f);
            go.transform.localScale = new Vector3(gm.cellSizeX / 1.0f, gm.cellSizeY / 0.84f, 1f);

            if (showCellGrid && spWoodenCell != null)
            {
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spWoodenCell;
                sr.sortingOrder = 0;
            }
            else if (!hasCustomBackdrop && spFloor != null)
            {
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spFloor;
                sr.sortingOrder = 0;
            }
        }

        private void CreateWall(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"Wall_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.05f);
            go.transform.localScale = new Vector3(gm.cellSizeX / 1.0f, gm.cellSizeY / 0.84f, 1f);

            if (!hasCustomBackdrop && spWall != null)
            {
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spWall;
                sr.sortingOrder = 1;
            }
        }

        private void CreateBrokenFloor(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"BrokenFloor_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.05f);
            go.transform.localScale = new Vector3(gm.cellSizeX / 1.0f, gm.cellSizeY / 0.84f, 1f);

            if (!hasCustomBackdrop && (spBrokenFloor != null || spWall != null))
            {
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spBrokenFloor != null ? spBrokenFloor : spWall;
                sr.sortingOrder = 1;
            }
        }

        private void CreateObstacleRock(Vector2Int pos, GridManager gm, Transform parent, int chapter = 1)
        {
            GameObject go = new GameObject($"ObstacleRock_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.02f);
            go.transform.localScale = new Vector3(gm.cellSizeX * 0.95f, gm.cellSizeY * 1.08f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            int currentChapter = chapter > 0 ? chapter : (GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : 1);
            if (currentChapter == 1 && spMossyBoulder != null)
            {
                // Asset trụ đá rêu cố định trong map theo video Helltaker
                sr.sprite = spMossyBoulder;
            }
            else if (currentChapter == 2 && (spGoldPillarObstacle != null || spGoldBoulder != null))
            {
                sr.sprite = spGoldPillarObstacle != null ? spGoldPillarObstacle : spGoldBoulder;
            }
            else if (currentChapter == 3 && spWrathBoulder != null)
            {
                sr.sprite = spWrathBoulder;
                sr.color = new Color(0.58f, 0.46f, 0.52f, 1f);
            }
            else
            {
                sr.sprite = spBrokenFloor != null ? spBrokenFloor : spWall;
            }
            sr.sortingOrder = 4; // Nằm trước sàn và bẫy gai (sortingOrder 0..2) nhưng sau thực thể di động (sortingOrder 5)
        }

        private void CreateMudTile(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"Mud_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.05f);
            go.transform.localScale = new Vector3(gm.cellSizeX * 0.95f, gm.cellSizeY * 0.95f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spMud != null ? spMud : spFloor;
            sr.color = Color.white;
            sr.sortingOrder = 1;
        }

        private void CreateSpikesTile(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"Spikes_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.05f);
            go.transform.localScale = new Vector3(gm.cellSizeX * 0.95f, gm.cellSizeY * 0.95f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = activeSpikesDown != null ? activeSpikesDown : spSpikesDown;
            sr.sortingOrder = 2;

            gm.SpikeObjects.Add(go);
        }

        public void UpdateSpikeVisuals(bool spikesUp)
        {
            foreach (var go in GridManager.Instance.SpikeObjects)
            {
                if (go != null)
                {
                    SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        Sprite upSp = activeSpikesUp != null ? activeSpikesUp : spSpikesUp;
                        Sprite dnSp = activeSpikesDown != null ? activeSpikesDown : spSpikesDown;
                        sr.sprite = spikesUp ? upSp : dnSp;
                    }
                }
            }
        }

        private void CreateVoidPitTile(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"Pit_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.05f);
            go.transform.localScale = Vector3.one * (gm.cellSize * 0.99f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spPit != null ? spPit : spWall;
            sr.sortingOrder = 0;
        }

        private void CreateGoalTile(Vector2Int pos, GridManager gm, Transform parent, LevelData data = null)
        {
            // Trong Map 1 (L01_1), Map 2 (L01_2) và Map 5 (L02_2): bỏ cổng Nhật, vạch đích dùng dấu X đánh dấu trực tiếp trên background map
            if (data != null && (data.levelCode == "L01_1" || data.levelCode == "L01_2" || data.levelCode == "L02_2"))
            {
                return;
            }

            GameObject go = new GameObject($"Goal_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, 0.08f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (data != null && (data.chapter == 3 || data.levelCode.StartsWith("L03")) && spWrathGoalArrow != null)
            {
                go.transform.localScale = new Vector3(gm.cellSizeX * 0.86f, gm.cellSizeY * 0.86f, 1f);
                sr.sprite = spWrathGoalArrow;
                if (data.levelCode == "L03_3") sr.flipY = true;
            }
            else
            {
                go.transform.localScale = new Vector3(gm.cellSizeX * 0.95f, gm.cellSizeY * 1.10f, 1f);
                sr.sprite = spToriiGate != null ? spToriiGate : (spGoal != null ? spGoal : spFloor);
            }
            sr.sortingOrder = 2;
            // Removed HelltakerBouncer here so goal tile stays anchored at grid position (5, 6) instead of jumping to center (0, 0)
        }

        private void CreateBoulder(Vector2Int pos, GridManager gm, Transform parent, PushableBlock.BlockType type, int chapter = 1)
        {
            GameObject go = new GameObject($"Boulder_{type}_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.1f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform);
            visual.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            visual.transform.localScale = new Vector3(gm.cellSizeX * 1.04f, gm.cellSizeY * 1.10f, 1f);

            int currentChapter = chapter > 0 ? chapter : (GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : 1);
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            if (currentChapter == 3 && spWrathBoulder != null)
            {
                sr.sprite = spWrathBoulder;
            }
            else if (currentChapter == 2 && spGoldBoulder != null)
            {
                // Khối đá vàng phong cách Helltaker cho Chương 2 (Map 4+)
                sr.sprite = spGoldBoulder;
            }
            else if (type == PushableBlock.BlockType.FoodPlatter && spFeast != null)
            {
                sr.sprite = spFeast;
            }
            else
            {
                // Khối đá rêu đẩy được của Chương 1: hoàn trả về đúng asset đá rêu cũ (spShrineTalismanBoulder)
                sr.sprite = spShrineTalismanBoulder != null ? spShrineTalismanBoulder : (spCrackedBoulder != null ? spCrackedBoulder : spBoulder);
            }
            sr.sortingOrder = 5;

            // Notice: HelltakerBouncer is omitted here so rocks stand completely still!

            PushableBlock block = go.AddComponent<PushableBlock>();
            block.type = type;
            block.Init(pos, gm);
            gm.Blocks.Add(block);
        }

        private void CreateGate(Vector2Int pos, GridManager gm, Transform parent, int channel, int chapter = 1)
        {
            GameObject go = new GameObject($"Gate_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.05f);
            if (channel == 99 && chapter == 1 && pos == new Vector2Int(8, 8))
            {
                go.transform.position += new Vector3(gm.cellSizeX * 0.18f, 0f, 0f);
            }
            go.transform.localScale = new Vector3(gm.cellSizeX * 1.16f, gm.cellSizeY * 1.22f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Sprite lockSprite = null;
            if (channel == 99)
            {
                if (chapter == 3 && spLockStoneWrath != null) lockSprite = spLockStoneWrath;
                else if (chapter == 2 && spLockStoneGold != null) lockSprite = spLockStoneGold;
                else lockSprite = spLockStoneMossy != null ? spLockStoneMossy : spLockStone;
            }
            sr.sprite = (lockSprite != null) ? lockSprite : spGate;
            sr.sortingOrder = 8;

            Gate g = go.AddComponent<Gate>();
            g.Init(pos, channel, chapter);
            gm.Gates.Add(g);
        }

        private void CreateKey(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"Key_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.05f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * (gm.cellSize * 0.75f);

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = spKey;
            sr.sortingOrder = 4;

            visual.AddComponent<KeyItem>();
            visual.AddComponent<HelltakerBouncer>();
            gm.KeyObjects.Add(go);
        }

        private void CreateTablet(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject($"Tablet_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.05f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * (gm.cellSize * 0.75f);

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = spShrineTalismanBoulder != null ? spShrineTalismanBoulder : spKey;
            sr.color = new Color(0.7f, 0.9f, 1f, 1f);
            sr.sortingOrder = 4;

            visual.AddComponent<HelltakerBouncer>();

            TalismanCollectible tc = go.AddComponent<TalismanCollectible>();
            tc.gridPos = pos;
            gm.Talismans.Add(tc);
        }

        private void CreateEnemy(Vector2Int pos, GridManager gm, Transform parent, EnemyType type, int chapter = 1)
        {
            GameObject go = new GameObject($"Enemy_{type}_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.15f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform);
            visual.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            visual.transform.localScale = new Vector3(gm.cellSizeX * 1.04f, gm.cellSizeY * 1.10f, 1f);

            int currentChapter = chapter > 0 ? chapter : (GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : 1);
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            Sprite initialSkel;
            if (currentChapter == 3 && spWrathSkeletonIdle != null)
            {
                initialSkel = spWrathSkeletonIdle;
            }
            else if (currentChapter == 2 && spGoldSkeletonIdle != null)
            {
                initialSkel = spGoldSkeletonIdle;
            }
            else if (spMossySkeletonIdle != null)
            {
                initialSkel = spMossySkeletonIdle;
            }
            else
            {
                initialSkel = spSamuraiSkeleton != null ? spSamuraiSkeleton : spSkeleton;
            }
            sr.sprite = initialSkel;
            if (type == EnemyType.ArmoredSentinel) sr.color = new Color(1f, 0.85f, 0.4f);
            sr.sortingOrder = 6;

            Enemy enemy = go.AddComponent<Enemy>();
            enemy.enemyType = type;
            enemy.Init(pos, gm);
            gm.Enemies.Add(enemy);
        }

        private void CreateBoss(Vector2Int pos, GridManager gm, Transform parent, SinType sin, string bossId = "")
        {
            bool isMammon = string.Equals(bossId, "mammon", System.StringComparison.OrdinalIgnoreCase);
            bool isImphero = string.Equals(bossId, "imphero", System.StringComparison.OrdinalIgnoreCase);
            bool isImper = !isMammon && !isImphero && sin == SinType.Greed;
            string bossLabel = isMammon ? "Mammon" : (isImphero ? "Imphero" : sin.ToString());
            GameObject go = new GameObject($"Boss_{bossLabel}_{pos.x}_{pos.y}");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.2f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform);
            Vector3 visualOffset = new Vector3(0f, 0.04f, 0f);
            if (isImper)
            {
                visualOffset += new Vector3(gm.cellSizeX * 0.15f, -gm.cellSizeY * 0.15f, 0f);
            }
            else if (isMammon)
            {
                visualOffset += new Vector3(0f, -gm.cellSizeY * 0.51f, 0f);
            }
            visual.transform.localPosition = visualOffset;
            float bossScale = gm.cellSizeX * 0.94f;
            visual.transform.localScale = new Vector3(bossScale, bossScale, 1f);

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.color = Color.white;
            sr.sortingOrder = 7;

            BossEntity boss = go.AddComponent<BossEntity>();
            boss.sinType = sin;
            boss.bossId = bossId ?? "";
            boss.bossName = isMammon ? "Mammon" : (isImphero ? "Imphero" : ((sin == SinType.Greed) ? "Imper" : sin.ToString()));
            boss.Init(pos, gm);
            gm.Boss = boss;
        }

        private void CreatePlayer(Vector2Int pos, GridManager gm, Transform parent)
        {
            GameObject go = new GameObject("Player_Sin");
            go.transform.SetParent(parent);
            go.transform.position = gm.GridToWorldPos(pos, -0.2f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform);
            visual.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            float playerScale = gm.cellSizeX * 1.00f;
            visual.transform.localScale = new Vector3(playerScale, playerScale, 1f);

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 7;

            // PlayerController manages the authentic sprite-sheet animation!
            PlayerController pc = go.AddComponent<PlayerController>();
            pc.Init(pos, gm);
            gm.Player = pc;
        }
    }
}
