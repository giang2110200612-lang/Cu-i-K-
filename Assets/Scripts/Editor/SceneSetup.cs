using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

namespace SoulOfTheRelic.Editor
{
    [InitializeOnLoad]
    public static class SceneSetup
    {
        static SceneSetup()
        {
            EditorApplication.delayCall += AutoSetupScene;
        }

        [MenuItem("SIN TAMER/⛩️ Thiết Lập Đền Cổ Nhật Bản (Japanese Shrine - Helltaker View)", false, 1)]
        public static void ManualSetupScene()
        {
            SetupSceneInternal(true, 0);
        }

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 1 • Khởi Đầu Băng Giá (Ch1)", false, 20)]
        public static void PreviewL01() => SetupSceneInternal(true, 0);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 2 • Vùng Băng Phế Tích (Ch1)", false, 21)]
        public static void PreviewL02() => SetupSceneInternal(true, 1);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 3 • Mật Đạo Đầm Lầy — Belphegor (Boss Ch1)", false, 22)]
        public static void PreviewL03() => SetupSceneInternal(true, 2);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 4 • Hoang Mạc Vàng — Imper (Miniboss Ch2)", false, 23)]
        public static void PreviewL04() => SetupSceneInternal(true, 3);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 5 • Hoang Mạc Đá Quý (Ch2)", false, 24)]
        public static void PreviewL05() => SetupSceneInternal(true, 4);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 6 • Hẻm Núi Cát Vàng — Mammon (Boss Ch2)", false, 25)]
        public static void PreviewL06() => SetupSceneInternal(true, 5);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 7 • Bình Nguyên Tro Bụi (Ch3)", false, 26)]
        public static void PreviewL07() => SetupSceneInternal(true, 6);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 8 • Đại Sảnh Pháo Đài — Imphero (Miniboss Ch3)", false, 27)]
        public static void PreviewL08() => SetupSceneInternal(true, 7);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 9 • Cổng Pháo Đài Địa Ngục (Ch3)", false, 28)]
        public static void PreviewL09() => SetupSceneInternal(true, 8);

        [MenuItem("SIN TAMER/🎮 Xem Trước Màn Chơi (Preview)/Màn 10 • Cỗ Máy Phẫn Nộ — Behemoth (Boss Ch3)", false, 29)]
        public static void PreviewL10() => SetupSceneInternal(true, 9);

        private static void AutoSetupScene()
        {
            if (Application.isPlaying) return;
            bool hasController = GameObject.Find("GameController") != null;
            bool hasPreview = GameObject.Find("LevelBoard") != null || GameObject.Find("SinMachineArenaPreview") != null;
            if (hasController && hasPreview) return;
            SetupSceneInternal(false, 0);
        }

        private static void SetupSceneInternal(bool force, int levelIndex)
        {
            if (Application.isPlaying) return;

            GameObject controller = GameObject.Find("GameController");
            if (controller == null)
            {
                controller = new GameObject("GameController");
            }

            var grid = controller.GetComponent<GridManager>() ?? controller.AddComponent<GridManager>();
            var builder = controller.GetComponent<BoardBuilder>() ?? controller.AddComponent<BoardBuilder>();
            builder.showGridOverlay = true;
            var markMgr = controller.GetComponent<SinMarkManager>() ?? controller.AddComponent<SinMarkManager>();
            var judgeMgr = controller.GetComponent<SinJudgmentManager>() ?? controller.AddComponent<SinJudgmentManager>();
            var bossMgr = controller.GetComponent<SinMachineBossManager>() ?? controller.AddComponent<SinMachineBossManager>();
            var hud = controller.GetComponent<HUDManager>() ?? controller.AddComponent<HUDManager>();
            var gameMgr = controller.GetComponent<GameManager>() ?? controller.AddComponent<GameManager>();

            // Configure Camera for 2D Orthographic Helltaker view
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
            }
            cam.orthographic = true;
            cam.transform.rotation = Quaternion.identity;
            cam.clearFlags = CameraClearFlags.SolidColor;

            var shake = cam.GetComponent<CameraShake>() ?? cam.gameObject.AddComponent<CameraShake>();

            LevelDatabase.GetAllLevels(true);
            var level = LevelDatabase.GetLevel(levelIndex);

            if (level != null && level.isSinMachineBoss)
            {
                builder.ClearBoardForSinMachine(grid);
                bossMgr.BuildEditorPreviewArena();
                shake.SetInitialPos(new Vector3(0f, 0f, -10f));
            }
            else
            {
                bossMgr.ClearEditorPreviewArena();
                cam.orthographicSize = 5.76f;
                cam.transform.position = new Vector3(0.34f, 0.60f, -10f);
                cam.backgroundColor = new Color(0.04f, 0.03f, 0.08f); // Deep shrine night indigo
                shake.SetInitialPos(new Vector3(0.34f, 0.60f, -10f));
                builder.BuildLevel(level, grid);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"<color=green>[SIN TAMER]</color> Sân đấu 2D Helltaker {level.levelCode} ({level.levelName}) đã được thiết lập thành công!");
        }
    }
}
