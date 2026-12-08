using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class StoryCutsceneController : MonoBehaviour
    {
        public static StoryCutsceneController Instance { get; private set; }

        private enum SequenceMode
        {
            None,
            LoadingScreen,
            MainMenu,
            IntroStory,
            ChapterIntro,
            Ch1ToCh2,
            Ch2ToCh3
        }

        private struct CutsceneBeat
        {
            public string speaker;
            public Color accentColor;
            public string text;
            public int sceneKind;
            public float duration;
            public bool applyShake;
            public bool fadeInFromDark;
            public bool flashGoldOnStart;
            public bool isIntroBeat;
        }

        // ==================================================================
        // CUTSCENE MỞ ĐẦU (SIN: ÔNG CHỦ TIỆM BÁNH KẾP -> RƯỢU & BÁNH TRÊN SOFA -> VÒNG DỊCH CHUYỂN -> VÙNG ĐẤT MỚI)
        // ==================================================================
        private static readonly CutsceneBeat[] IntroBeats = new CutsceneBeat[]
        {
            new CutsceneBeat
            {
                speaker = "• CHƯƠNG MỞ ĐẦU — ÔNG CHỦ TIỆM BÁNH KẾP •",
                accentColor = new Color(0.95f, 0.38f, 0.36f),
                text = "\"Sin là ông chủ của một tiệm bánh kếp nhỏ. Sau cả ngày dài bận rộn phục vụ thực khách, anh trở về căn bếp quen thuộc và tự tay rán một đĩa bánh kếp nóng hổi tự thưởng cho bản thân.\"",
                sceneKind = 0,
                duration = 6.0f,
                fadeInFromDark = true,
                isIntroBeat = true
            },
            new CutsceneBeat
            {
                speaker = "• TỰ THƯỞNG SAU NGÀY DÀI •",
                accentColor = new Color(0.92f, 0.28f, 0.44f),
                text = "\"Mẻ bánh kếp socola vừa chín vàng thơm lừng. Sin khẽ mỉm cười, lấy ra chai rượu vang đỏ cất kỹ và bật nắp để tận hưởng một buổi tối yên bình đúng nghĩa.\"",
                sceneKind = 1,
                duration = 6.0f,
                isIntroBeat = true
            },
            new CutsceneBeat
            {
                speaker = "• PHÚT GIÂY THƯ GIÃN TRÊN SOFA •",
                accentColor = new Color(0.96f, 0.62f, 0.36f),
                text = "\"Mang đĩa bánh kếp cùng ly rượu vang ra chiếc sofa quen thuộc dưới ánh đèn vàng ấm áp, Sin thong thả nhâm nhi từng miếng bánh ngọt mềm và nhấp một ngụm vang đỏ...\"",
                sceneKind = 2,
                duration = 6.0f,
                isIntroBeat = true
            },
            new CutsceneBeat
            {
                speaker = "• VÒNG SÁNG DỊCH CHUYỂN KỲ LẠ •",
                accentColor = new Color(1.0f, 0.72f, 0.28f),
                text = "\"Chợt—khi anh vẫn còn đang thưởng thức bữa tối, một vòng sáng ma thuật kỳ lạ bỗng bùng lên ngay dưới chân sofa! Ánh sáng đỏ vàng xoáy mạnh kéo tuột Sin sang một không gian hoàn toàn khác!\"",
                sceneKind = 3,
                duration = 6.0f,
                applyShake = true,
                flashGoldOnStart = true,
                isIntroBeat = true
            },
            new CutsceneBeat
            {
                speaker = "• VÙNG ĐẤT MỚI XA LẠ •",
                accentColor = new Color(0.56f, 0.90f, 0.56f),
                text = "\"Ánh sáng vừa tan, căn nhà quen thuộc đã biến mất... Trước mắt Sin hiện ra một vùng đất cổ xưa đầy sương mù, rêu phong và luồng ma lực kỳ bí chưa từng thấy bao giờ.\"",
                sceneKind = 4,
                duration = 6.0f,
                fadeInFromDark = true,
                isIntroBeat = true
            },
            new CutsceneBeat
            {
                speaker = "• HÀNH TRÌNH CHINH PHỤC BẮT ĐẦU •",
                accentColor = new Color(1.0f, 0.78f, 0.36f),
                text = "\"Không hề nao núng trước thế giới lạ lẫm, ông chủ tiệm bánh kếp chỉnh lại cà vạt cùng cặp kính đỏ rồi sải bước tiến về phía cánh cổng cổ—bắt đầu hành trình chinh phục vùng đất mới!\"",
                sceneKind = 5,
                duration = 6.5f,
                isIntroBeat = true
            }
        };

        // ==================================================================
        // CUTSCENE CHUYỂN CHƯƠNG 1 -> CHƯƠNG 2 (SAU KHI BELPHEGOR AN ỦI & GIẢI THÍCH)
        // ==================================================================
        private static readonly CutsceneBeat[] Ch1ToCh2Beats = new CutsceneBeat[]
        {
            new CutsceneBeat
            {
                speaker = "• SHARP-DRESSED TAMER — ĐẦM LẦY RÊU PHONG •",
                accentColor = new Color(1f, 0.62f, 0.44f),
                text = "\"Vòng cổ ngữ bừng sáng mãnh liệt quá...! Belphegor vẫn đang mỉm cười vẫy tay kìa—khoan, lực hút gì thế này?!\"",
                sceneKind = 0,
                duration = 5.5f,
                isIntroBeat = false
            },
            new CutsceneBeat
            {
                speaker = "• XOÁY DỊCH CHUYỂN KHÔNG GIAN •",
                accentColor = new Color(1f, 0.82f, 0.38f),
                text = "\"Á—! Dù nàng bảo không sao đâu nhưng vòng xoáy này cuốn mạnh quá mức rồi!! Ối trời ơi... AAAAAAAA!!\"",
                sceneKind = 1,
                duration = 5.5f,
                applyShake = true,
                flashGoldOnStart = true,
                isIntroBeat = false
            },
            new CutsceneBeat
            {
                speaker = "• SHARP-DRESSED TAMER •",
                accentColor = new Color(1f, 0.73f, 0.32f),
                text = "\"Ư... Đầu đau như búa bổ... Đúng như lời Belphegor nói, vòng dịch chuyển đã ném thẳng mình tới vùng đất tiếp theo thật rồi...\"",
                sceneKind = 2,
                duration = 5.5f,
                fadeInFromDark = true,
                isIntroBeat = false
            },
            new CutsceneBeat
            {
                speaker = "• CHƯƠNG 2 — HOANG MẠC VÀNG •",
                accentColor = new Color(1f, 0.80f, 0.40f),
                text = "\"Toàn cát vàng, xiềng xích và bẫy rập dày đặc... Chậc, thú vị đấy. Ta đi chinh phục vùng đất này thôi!\"",
                sceneKind = 3,
                duration = 5.5f,
                isIntroBeat = false
            }
        };

        // ==================================================================
        // CUTSCENE CHUYỂN CHƯƠNG 2 -> CHƯƠNG 3 (BÌNH TĨNH DỊCH CHUYỂN XUỐNG ĐỊA NGỤC)
        // ==================================================================
        private static readonly CutsceneBeat[] Ch2ToCh3Beats = new CutsceneBeat[]
        {
            new CutsceneBeat
            {
                speaker = "• SHARP-DRESSED TAMER — HOANG MẠC VÀNG •",
                accentColor = new Color(1f, 0.78f, 0.36f),
                text = "\"Lại là vòng triệu hồi cổ ngữ ấy... Lần này ta đã quen rồi. Hít sâu một hơi, chỉnh lại cà vạt và chuẩn bị dịch chuyển thôi.\"",
                sceneKind = 20,
                duration = 5.5f,
                isIntroBeat = false
            },
            new CutsceneBeat
            {
                speaker = "• XOÁY DỊCH CHUYỂN — SÂU XUỐNG ĐỊA NGỤC •",
                accentColor = new Color(1f, 0.48f, 0.24f),
                text = "\"Lực hút lần này dữ dội và nóng rực hơn trước nhiều... Khoan đã, luồng khí hừng hực bốc lên từ phía dưới này là gì thế?!\"",
                sceneKind = 21,
                duration = 5.2f,
                applyShake = true,
                flashGoldOnStart = true,
                isIntroBeat = false
            },
            new CutsceneBeat
            {
                speaker = "• SHARP-DRESSED TAMER — ĐỊA NGỤC •",
                accentColor = new Color(1f, 0.36f, 0.22f),
                text = "\"Khụ...! Vừa đặt chân tới mà luồng không khí đã nóng rát khủng khiếp thế này... Dung nham, tro bụi và vực thẳm đỏ rực—từ lúc này, mình đã bị dịch chuyển thẳng xuống Địa Ngục rồi!\"",
                sceneKind = 22,
                duration = 5.8f,
                fadeInFromDark = true,
                isIntroBeat = false
            },
            new CutsceneBeat
            {
                speaker = "• CHƯƠNG III — VÙNG ĐẤT ĐỊA NGỤC •",
                accentColor = new Color(1f, 0.32f, 0.20f),
                text = "\"Hừ... Địa Ngục nóng bỏng thì đã sao? Đã xuống tận đây rồi thì cứ mỉm cười mà tiến bước thôi. Cuộc hành trình chinh phục Địa Ngục chính thức bắt đầu!\"",
                sceneKind = 23,
                duration = 5.8f,
                isIntroBeat = false
            }
        };

        private static readonly string[] LoadingTips = new string[]
        {
            "Đang đánh thức bảy ấn ký cổ đại...",
            "Đang nạp âm thanh & bản đồ Thất Đại Tội...",
            "Sẵn sàng bước vào giấc mộng của Sin!"
        };

        public bool IsPlaying { get; private set; } = false;

        private SequenceMode activeMode = SequenceMode.None;
        private CutsceneBeat[] activeBeats;
        private int currentBeatIndex = 0;
        private float beatElapsed = 0f;
        private float totalElapsed = 0f;
        private float loadingTimer = 0f;
        private float loadingProgress = 0f;
        private float beatInputCooldown = 0f;
        private float charAccumulator = 0f;
        private int visibleCharCount = 0;
        private bool isLineComplete = false;
        private bool isFinishing = false;
        private bool returnToMenuAfterLoading = true;
        private Action onSequenceFinished;

        [Header("Inspector Menu & Cutscene Textures (Assigned in Editor)")]
        public Texture2D inspectorMainMenuArt;
        public Texture2D inspectorLoadingSplash;
        public Texture2D inspectorMenuBtnIdle;
        public Texture2D inspectorMenuBtnActive;
        public Texture2D inspectorAppLogo;
        public Texture2D inspectorMenuTitleLogo;
        public Texture2D[] inspectorIntroScenes;
        public Texture2D[] inspectorCh1ToCh2Scenes;
        public Texture2D[] inspectorCh2ToCh3Scenes;

        // Main Menu & Chapter Cutscene state/assets
        private int menuSelectedIndex = 0;
        private int menuHoveredIndex = -1;
        private bool showLevelSelect = false;
        private int levelSelectIndex = 0;
        private int levelSelectHovered = -1;
        private Texture2D texMainMenuArt;
        private Texture2D texMenuTitleLogo;
        private Texture2D texMenuBtnIdle;
        private Texture2D texMenuBtnActive;
        private Texture2D texBossSkullCrown;
        private Texture2D texMiniBossSkull;
        private Texture2D texLevelLock;
        private Texture2D texChapter1Bg;
        private Texture2D texChapter2Bg;
        private Texture2D texChapter3Bg;
        private GUIStyle menuSubStyle;
        private GUIStyle menuBtnStyle;
        private GUIStyle levelNumStyle;

        private static readonly CutsceneBeat[] Chapter1IntroBeats = new CutsceneBeat[]
        {
            new CutsceneBeat
            {
                speaker = "• CHƯƠNG I — ĐẦM LẦY RÊU PHONG •",
                accentColor = new Color(0.54f, 0.94f, 0.62f),
                text = "\"Nơi phế tích ẩm ướt vang vọng tiếng xích sắt, đại diện cho Lười Biếng — Belphegor đang say giấc nồng giữa màn sương độc. Hãy tính toán từng bước chân thật chuẩn xác!\"",
                sceneKind = 10,
                duration = 5.0f,
                fadeInFromDark = true,
                isIntroBeat = false
            }
        };

        private static readonly CutsceneBeat[] Chapter2IntroBeats = new CutsceneBeat[]
        {
            new CutsceneBeat
            {
                speaker = "• CHƯƠNG II — HOANG MẠC VÀNG •",
                accentColor = new Color(1.0f, 0.78f, 0.34f),
                text = "\"Cát nóng bỏng rát và những trụ đá cổ đại bị giam cầm... Giữa biển cồn cát khắc nghiệt này ẩn giấu mỹ nhân thứ hai của Thất Đại Tội. Tiến lên chinh phục nào!\"",
                sceneKind = 11,
                duration = 5.0f,
                fadeInFromDark = true,
                isIntroBeat = false
            }
        };

        private static readonly CutsceneBeat[] Chapter3IntroBeats = new CutsceneBeat[]
        {
            new CutsceneBeat
            {
                speaker = "• CHƯƠNG III — ĐỊA NGỤC: BÌNH NGUYÊN TRO BỤI •",
                accentColor = new Color(1.0f, 0.42f, 0.18f),
                text = "\"Luồng khí Địa Ngục nóng bỏng bủa vây quanh những rặng đá đỏ rực. Tro bụi mịt mù cùng lũ Quái Xương Cuồng Nộ đang chờ sẵn—bước qua bình nguyên lửa này để tiến gần hơn tới Behemoth!\"",
                sceneKind = 12,
                duration = 5.2f,
                fadeInFromDark = true,
                isIntroBeat = false
            }
        };

        private bool assetsLoaded = false;
        private Texture2D texSolidWhite;
        // Ch1 -> Ch2 textures
        private Texture2D texPortalErupt;
        private Texture2D texVortex;
        private Texture2D texWakeup;
        private Texture2D texDesert;
        // Ch2 -> Ch3 textures
        private Texture2D texCh2ToCh3PortalCalm;
        private Texture2D texCh2ToCh3Vortex;
        private Texture2D texCh2ToCh3Heatwave;
        private Texture2D texCh2ToCh3Smirk;
        // Startup Loading + Intro textures
        private Texture2D texLoadingSplash;
        private Texture2D[] texIntroScenes;

        private Font cutsceneFont;
        private GUIStyle speakerStyle;
        private GUIStyle dialogueStyle;
        private GUIStyle hintStyle;
        private GUIStyle skipBtnStyle;
        private GUIStyle loadingTitleStyle;
        private GUIStyle loadingSubStyle;
        private Rect lastSkipRect;

        private const float LOADING_DURATION = 2.6f;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(this);
        }

        private Texture2D LoadPng(string relPath)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.LoadImage(data);
            return tex;
        }

        private void EnsureAssetsLoaded()
        {
            if (assetsLoaded) return;
            assetsLoaded = true;

            texSolidWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texSolidWhite.SetPixel(0, 0, Color.white);
            texSolidWhite.Apply();

            const string dirCh = "Assets/Sprites/Cutscenes/Ch1ToCh2/";
            texPortalErupt = (inspectorCh1ToCh2Scenes != null && inspectorCh1ToCh2Scenes.Length > 0 && inspectorCh1ToCh2Scenes[0] != null)
                ? inspectorCh1ToCh2Scenes[0]
                : (LoadPng(dirCh + "scene_1_portal_erupt.png") ?? LoadPng(dirCh + "scene_swamp_teleport_base.png"));
            texVortex = (inspectorCh1ToCh2Scenes != null && inspectorCh1ToCh2Scenes.Length > 1 && inspectorCh1ToCh2Scenes[1] != null)
                ? inspectorCh1ToCh2Scenes[1]
                : LoadPng(dirCh + "scene_3_vortex.png");
            texWakeup = (inspectorCh1ToCh2Scenes != null && inspectorCh1ToCh2Scenes.Length > 2 && inspectorCh1ToCh2Scenes[2] != null)
                ? inspectorCh1ToCh2Scenes[2]
                : LoadPng(dirCh + "scene_4_wakeup.png");
            texDesert = (inspectorCh1ToCh2Scenes != null && inspectorCh1ToCh2Scenes.Length > 3 && inspectorCh1ToCh2Scenes[3] != null)
                ? inspectorCh1ToCh2Scenes[3]
                : LoadPng(dirCh + "scene_5_desert.png");

            const string dirCh23 = "Assets/Sprites/Cutscenes/Ch2ToCh3/";
            texCh2ToCh3PortalCalm = (inspectorCh2ToCh3Scenes != null && inspectorCh2ToCh3Scenes.Length > 0 && inspectorCh2ToCh3Scenes[0] != null)
                ? inspectorCh2ToCh3Scenes[0]
                : (LoadPng(dirCh23 + "scene_1_desert_portal_calm.png") ?? texDesert);
            texCh2ToCh3Vortex = (inspectorCh2ToCh3Scenes != null && inspectorCh2ToCh3Scenes.Length > 1 && inspectorCh2ToCh3Scenes[1] != null)
                ? inspectorCh2ToCh3Scenes[1]
                : (LoadPng(dirCh23 + "scene_2_hell_vortex.png") ?? texVortex);
            texCh2ToCh3Heatwave = (inspectorCh2ToCh3Scenes != null && inspectorCh2ToCh3Scenes.Length > 2 && inspectorCh2ToCh3Scenes[2] != null)
                ? inspectorCh2ToCh3Scenes[2]
                : (LoadPng(dirCh23 + "scene_3_hell_heatwave.png") ?? LoadPng("Assets/Sprites/Environment/map7_stage.png"));
            texCh2ToCh3Smirk = (inspectorCh2ToCh3Scenes != null && inspectorCh2ToCh3Scenes.Length > 3 && inspectorCh2ToCh3Scenes[3] != null)
                ? inspectorCh2ToCh3Scenes[3]
                : (LoadPng(dirCh23 + "scene_4_hell_smirk_begin.png") ?? LoadPng("Assets/Sprites/Environment/map7_stage.png"));

            const string dirIn = "Assets/Sprites/Cutscenes/Intro/";
            texLoadingSplash = inspectorLoadingSplash != null ? inspectorLoadingSplash : LoadPng(dirIn + "loading_splash.png");
            texIntroScenes = new Texture2D[]
            {
                (inspectorIntroScenes != null && inspectorIntroScenes.Length > 0 && inspectorIntroScenes[0] != null) ? inspectorIntroScenes[0] : LoadPng(dirIn + "intro_01_sofa.png"),
                (inspectorIntroScenes != null && inspectorIntroScenes.Length > 1 && inspectorIntroScenes[1] != null) ? inspectorIntroScenes[1] : LoadPng(dirIn + "intro_02_dream.png"),
                (inspectorIntroScenes != null && inspectorIntroScenes.Length > 2 && inspectorIntroScenes[2] != null) ? inspectorIntroScenes[2] : LoadPng(dirIn + "intro_03_crash.png"),
                (inspectorIntroScenes != null && inspectorIntroScenes.Length > 3 && inspectorIntroScenes[3] != null) ? inspectorIntroScenes[3] : LoadPng(dirIn + "intro_04_forest.png"),
                (inspectorIntroScenes != null && inspectorIntroScenes.Length > 4 && inspectorIntroScenes[4] != null) ? inspectorIntroScenes[4] : LoadPng(dirIn + "intro_05_guide.png"),
                (inspectorIntroScenes != null && inspectorIntroScenes.Length > 5 && inspectorIntroScenes[5] != null) ? inspectorIntroScenes[5] : LoadPng(dirIn + "intro_06_ruins.png")
            };

            const string dirUi = "Assets/Sprites/UI/";
            texMainMenuArt    = inspectorMainMenuArt != null ? inspectorMainMenuArt : LoadPng(dirUi + "main_menu_7_sins.png");
            texMenuTitleLogo  = inspectorMenuTitleLogo != null ? inspectorMenuTitleLogo : LoadPng(dirUi + "sin_tamer_title_logo.png");
            texMenuBtnIdle    = inspectorMenuBtnIdle != null ? inspectorMenuBtnIdle : LoadPng(dirUi + "helltaker_menu_btn_idle.png");
            texMenuBtnActive  = inspectorMenuBtnActive != null ? inspectorMenuBtnActive : LoadPng(dirUi + "helltaker_menu_btn_active.png");
            texBossSkullCrown = LoadPng(dirUi + "level_select_boss_skull_crown.png");
            texMiniBossSkull  = LoadPng(dirUi + "level_select_miniboss_skull.png");
            texLevelLock      = LoadPng(dirUi + "level_select_lock.png");
            texChapter1Bg     = LoadPng(dirUi + "dialogueBG_swamp.png") ?? texIntroScenes[5];
            texChapter2Bg     = texDesert ?? LoadPng(dirUi + "dialogueBG_desert.png");
            texChapter3Bg     = texCh2ToCh3Smirk ?? LoadPng("Assets/Sprites/Environment/map7_stage.png") ?? texPortalErupt;
        }

        private void InitStyles()
        {
            if (speakerStyle != null) return;

            // Prioritize Helltaker's iconic Crimson Pro editorial Serif font (supports full Vietnamese cleanly)
            cutsceneFont = Resources.Load<Font>("Fonts/CrimsonPro-Medium");
            if (cutsceneFont == null)
            {
                cutsceneFont = Font.CreateDynamicFontFromOSFont(
                    new string[] { "Crimson Pro", "Constantia", "Times New Roman", "Segoe UI" }, 26);
            }

            speakerStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) speakerStyle.font = cutsceneFont;
            speakerStyle.fontStyle = FontStyle.Normal;
            speakerStyle.alignment = TextAnchor.MiddleCenter;

            dialogueStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) dialogueStyle.font = cutsceneFont;
            dialogueStyle.fontStyle = FontStyle.Normal;
            dialogueStyle.wordWrap = true;
            dialogueStyle.alignment = TextAnchor.UpperCenter;
            dialogueStyle.normal.textColor = new Color(0.97f, 0.97f, 0.99f);

            hintStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) hintStyle.font = cutsceneFont;
            hintStyle.fontStyle = FontStyle.Normal;
            hintStyle.alignment = TextAnchor.MiddleCenter;
            hintStyle.normal.textColor = new Color(0.68f, 0.68f, 0.76f);

            skipBtnStyle = new GUIStyle(GUI.skin.button);
            if (cutsceneFont != null) skipBtnStyle.font = cutsceneFont;
            skipBtnStyle.fontStyle = FontStyle.Normal;
            skipBtnStyle.alignment = TextAnchor.MiddleCenter;
            skipBtnStyle.normal.textColor = new Color(0.98f, 0.90f, 0.72f);
            skipBtnStyle.hover.textColor = Color.white;

            loadingTitleStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) loadingTitleStyle.font = cutsceneFont;
            loadingTitleStyle.fontStyle = FontStyle.Normal;
            loadingTitleStyle.alignment = TextAnchor.MiddleCenter;

            loadingSubStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) loadingSubStyle.font = cutsceneFont;
            loadingSubStyle.fontStyle = FontStyle.Normal;
            loadingSubStyle.alignment = TextAnchor.MiddleCenter;

            menuSubStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) menuSubStyle.font = cutsceneFont;
            menuSubStyle.fontStyle = FontStyle.Normal;
            menuSubStyle.alignment = TextAnchor.MiddleCenter;

            menuBtnStyle = new GUIStyle(GUI.skin.label);
            if (cutsceneFont != null) menuBtnStyle.font = cutsceneFont;
            menuBtnStyle.fontStyle = FontStyle.Normal;
            menuBtnStyle.alignment = TextAnchor.MiddleCenter;
        }

        public void PlayStartupLoadingThenMenu()
        {
            OpenMainMenu();
        }

        public void OpenMainMenu()
        {
            EnsureAssetsLoaded();
            activeMode = SequenceMode.MainMenu;
            activeBeats = null;
            onSequenceFinished = null;
            menuSelectedIndex = 0;
            menuHoveredIndex = -1;
            totalElapsed = 0f;
            isFinishing = false;
            IsPlaying = true;

            GameManager.Instance?.SetState(GameState.MainMenu);
            AudioManager.Instance?.PlayMenuBGM();
        }

        public void PlayNewGameSequence(Action onComplete)
        {
            EnsureAssetsLoaded();
            returnToMenuAfterLoading = false;
            onSequenceFinished = onComplete;
            activeMode = SequenceMode.IntroStory;
            activeBeats = IntroBeats;
            currentBeatIndex = 0;
            totalElapsed = 0f;
            isFinishing = false;
            IsPlaying = true;

            GameManager.Instance?.SetState(GameState.Cutscene);
            AudioManager.Instance?.PlayIntroBGM();
            EnterBeat(0);
        }

        public void PlayChapterCutscene(int chapter, Action onComplete)
        {
            EnsureAssetsLoaded();
            activeMode = SequenceMode.ChapterIntro;
            if (chapter >= 3) activeBeats = Chapter3IntroBeats;
            else if (chapter == 2) activeBeats = Chapter2IntroBeats;
            else activeBeats = Chapter1IntroBeats;
            onSequenceFinished = onComplete;
            currentBeatIndex = 0;
            totalElapsed = 0f;
            isFinishing = false;
            IsPlaying = true;

            GameManager.Instance?.SetState(GameState.Cutscene);
            AudioManager.Instance?.PlayIntroBGM();
            EnterBeat(0);
        }

        public void PlayStartupLoadingAndIntro(Action onComplete)
        {
            PlayNewGameSequence(onComplete);
        }

        public void PlayCh1ToCh2Cutscene(Action onComplete)
        {
            EnsureAssetsLoaded();
            activeMode = SequenceMode.Ch1ToCh2;
            activeBeats = Ch1ToCh2Beats;
            onSequenceFinished = onComplete;
            currentBeatIndex = 0;
            totalElapsed = 0f;
            isFinishing = false;
            IsPlaying = true;

            GameManager.Instance?.SetState(GameState.Cutscene);
            EnterBeat(0);
        }

        public void PlayCh2ToCh3Cutscene(Action onComplete)
        {
            EnsureAssetsLoaded();
            activeMode = SequenceMode.Ch2ToCh3;
            activeBeats = Ch2ToCh3Beats;
            onSequenceFinished = onComplete;
            currentBeatIndex = 0;
            totalElapsed = 0f;
            isFinishing = false;
            IsPlaying = true;

            GameManager.Instance?.SetState(GameState.Cutscene);
            EnterBeat(0);
        }

        private void EnterBeat(int index)
        {
            currentBeatIndex = index;
            beatElapsed = 0f;
            beatInputCooldown = 0.16f;
            charAccumulator = 0f;
            visibleCharCount = 0;
            isLineComplete = false;

            if (activeMode == SequenceMode.IntroStory)
            {
                if (index == 2) AudioManager.Instance?.PlayIntroCrashSFX();
                else if (index == 5) AudioManager.Instance?.PlayIntroPortalRevealSFX();
            }
            else if (activeMode == SequenceMode.Ch1ToCh2)
            {
                if (index == 1) AudioManager.Instance?.PlayScreenChangerPart1();
                else if (index == 3) AudioManager.Instance?.PlayDialogueStart();
            }
            else if (activeMode == SequenceMode.Ch2ToCh3)
            {
                if (index == 0) AudioManager.Instance?.PlayIntroPortalRevealSFX();
                else if (index == 1) AudioManager.Instance?.PlayScreenChangerPart1();
                else if (index == 2) AudioManager.Instance?.PlayIntroCrashSFX();
                else if (index == 3) AudioManager.Instance?.PlayDialogueSuccess();
            }
        }

        private void Update()
        {
            if (isFinishing)
            {
                if (GameManager.Instance == null || (GameManager.Instance.CurrentState != GameState.Cutscene && GameManager.Instance.CurrentState != GameState.MainMenu))
                {
                    IsPlaying = false;
                    isFinishing = false;
                    activeMode = SequenceMode.None;
                }
                return;
            }
            if (!IsPlaying) return;

            float dt = Time.deltaTime;
            totalElapsed += dt;

            // --- MÀN HÌNH LOADING ĐẦU GAME ---
            if (activeMode == SequenceMode.LoadingScreen)
            {
                loadingTimer += dt;
                float rawT = Mathf.Clamp01(loadingTimer / (LOADING_DURATION - 0.35f));
                loadingProgress = Mathf.SmoothStep(0f, 1f, rawT);

                bool canSkipLoading = loadingTimer >= 0.7f;
                if (canSkipLoading && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)))
                {
                    AudioManager.Instance?.PlayDialogueConfirm();
                    if (returnToMenuAfterLoading) OpenMainMenu();
                    else BeginIntroStory();
                    return;
                }
                if (loadingTimer >= LOADING_DURATION)
                {
                    if (returnToMenuAfterLoading) OpenMainMenu();
                    else BeginIntroStory();
                }
                return;
            }

            // --- MÀN HÌNH CHỜ CHÍNH (7 NỮ QUỶ) ---
            if (activeMode == SequenceMode.MainMenu)
            {
                UpdateMainMenuInput();
                return;
            }

            if (activeBeats == null) return;

            beatElapsed += dt;
            if (beatInputCooldown > 0f) beatInputCooldown -= dt;

            CutsceneBeat beat = activeBeats[currentBeatIndex];

            if (!isLineComplete)
            {
                int prevCount = visibleCharCount;
                charAccumulator += dt * 50f;
                visibleCharCount = Mathf.Min(beat.text.Length, Mathf.FloorToInt(charAccumulator));
                if (visibleCharCount > prevCount && (visibleCharCount % 4 == 0))
                {
                    AudioManager.Instance?.PlayDialogueBlip();
                }
                if (visibleCharCount >= beat.text.Length)
                {
                    isLineComplete = true;
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
            {
                AudioManager.Instance?.PlayUIClick();
                FinishSequence();
                return;
            }

            bool leftClick = Input.GetMouseButtonDown(0);
            if (leftClick)
            {
                Vector2 guiMouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
                if (lastSkipRect.Contains(guiMouse))
                {
                    AudioManager.Instance?.PlayUIClick();
                    FinishSequence();
                    return;
                }
            }

            if (beatInputCooldown <= 0f && (leftClick || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
            {
                if (!isLineComplete)
                {
                    visibleCharCount = beat.text.Length;
                    isLineComplete = true;
                    beatInputCooldown = 0.15f;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }
                else
                {
                    AudioManager.Instance?.PlayDialogueConfirm();
                    AdvanceOrFinish();
                }
                return;
            }

            if (beatElapsed >= beat.duration)
            {
                AdvanceOrFinish();
            }
        }

        private void BeginIntroStory()
        {
            activeMode = SequenceMode.IntroStory;
            activeBeats = IntroBeats;
            EnterBeat(0);
        }

        private void AdvanceOrFinish()
        {
            if (currentBeatIndex + 1 < activeBeats.Length)
            {
                EnterBeat(currentBeatIndex + 1);
            }
            else
            {
                FinishSequence();
            }
        }

        public void CloseMenuImmediate()
        {
            showLevelSelect = false;
            IsPlaying = false;
            isFinishing = false;
            activeMode = SequenceMode.None;
            onSequenceFinished = null;
        }

        private void UpdateMainMenuInput()
        {
            if (AchievementUI.Instance != null && (AchievementUI.Instance.IsGalleryOpen || AchievementUI.Instance.LastClosedFrame == Time.frameCount)) return;

            if (showLevelSelect)
            {
                var allLvls = LevelDatabase.GetAllLevels();
                int count = allLvls != null ? allLvls.Count : 0;
                if (count > 0)
                {
                    if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                    {
                        levelSelectIndex = (levelSelectIndex - 1 + count) % count;
                        AudioManager.Instance?.PlayDialogueHighlight();
                    }
                    else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                    {
                        levelSelectIndex = (levelSelectIndex + 1) % count;
                        AudioManager.Instance?.PlayDialogueHighlight();
                    }
                    else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                    {
                        bool unlocked = GameManager.Instance == null || GameManager.Instance.IsLevelUnlocked(levelSelectIndex);
                        if (!unlocked)
                        {
                            AudioManager.Instance?.PlayBump();
                            return;
                        }
                        AudioManager.Instance?.PlayDialogueConfirm();
                        GameManager.Instance?.PlaySelectedLevel(levelSelectIndex);
                        return;
                    }
                }

                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
                {
                    showLevelSelect = false;
                    AudioManager.Instance?.PlayUIClick();
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                menuSelectedIndex = (menuSelectedIndex + 3) % 4;
                AudioManager.Instance?.PlayDialogueHighlight();
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                menuSelectedIndex = (menuSelectedIndex + 1) % 4;
                AudioManager.Instance?.PlayDialogueHighlight();
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                TriggerMainMenuOption(menuSelectedIndex);
            }
        }

        private void TriggerMainMenuOption(int idx)
        {
            if (idx == 0)
            {
                showLevelSelect = false;
                AudioManager.Instance?.PlayDialogueConfirm();
                GameManager.Instance?.StartNewGame();
            }
            else if (idx == 1)
            {
                showLevelSelect = true;
                var allLvls = LevelDatabase.GetAllLevels();
                int savedIdx = (GameManager.Instance != null && GameManager.Instance.HasSavedGame())
                    ? GameManager.Instance.GetSavedLevelIndex()
                    : 0;
                levelSelectIndex = Mathf.Clamp(savedIdx, 0, Mathf.Max(0, (allLvls != null ? allLvls.Count : 1) - 1));
                levelSelectHovered = -1;
                AudioManager.Instance?.PlayDialogueConfirm();
            }
            else if (idx == 2)
            {
                AudioManager.Instance?.PlayDialogueConfirm();
                AchievementUI.Instance?.OpenGallery();
            }
            else if (idx == 3)
            {
                AudioManager.Instance?.PlayUIClick();
                GameManager.Instance?.QuitGame();
            }
        }

        private void FinishSequence()
        {
            if (isFinishing) return;
            Action cb = onSequenceFinished;
            onSequenceFinished = null;
            IsPlaying = false;
            isFinishing = false;
            activeMode = SequenceMode.None;
            cb?.Invoke();
        }

        private void OnGUI()
        {
            if (!IsPlaying) return;
            InitStyles();

            int oldDepth = GUI.depth;
            GUI.depth = -500;
            Color oldColor = GUI.color;

            float sw = Screen.width;
            float sh = Screen.height;
            float uiScale = sh / 720f;

            // Nền đen tuyền điện ảnh
            GUI.color = new Color(0.024f, 0.016f, 0.043f, 1f);
            if (texSolidWhite != null) GUI.DrawTexture(new Rect(0f, 0f, sw, sh), texSolidWhite);
            GUI.color = Color.white;

            if (activeMode == SequenceMode.LoadingScreen)
            {
                DrawLoadingScreenGUI(sw, sh, uiScale);
                GUI.color = oldColor;
                GUI.depth = oldDepth;
                return;
            }

            if (activeMode == SequenceMode.MainMenu)
            {
                DrawMainMenuGUI(sw, sh, uiScale);
                GUI.color = oldColor;
                GUI.depth = oldDepth;
                return;
            }

            if (activeBeats == null)
            {
                GUI.color = oldColor;
                GUI.depth = oldDepth;
                return;
            }

            CutsceneBeat beat = activeBeats[currentBeatIndex];

            // Khung tranh 16:9 trọn vẹn bên trên hộp thoại (tuyệt đối không đè chữ lên hình ảnh)
            float bandY = sh * 0.03f;
            float bandH = sh * 0.65f;
            float artW = Mathf.Min(sw * 0.94f, bandH * (1376f / 768f));
            float artH = artW * (768f / 1376f);
            float artX = (sw - artW) * 0.5f;
            float artY = bandY + (bandH - artH) * 0.5f;
            Rect artRect = new Rect(artX, artY, artW, artH);

            if (texSolidWhite != null)
            {
                GUI.color = new Color(beat.accentColor.r, beat.accentColor.g, beat.accentColor.b, 0.72f);
                GUI.DrawTexture(new Rect(artX - 2f, artY - 2f, artW + 4f, artH + 4f), texSolidWhite);
                GUI.color = Color.black;
                GUI.DrawTexture(artRect, texSolidWhite);
                GUI.color = Color.white;
            }

            GUI.BeginGroup(artRect);
            DrawSceneArtwork(beat, artW, artH);
            GUI.EndGroup();

            float deckY = bandY + bandH + 8f * uiScale;
            float deckH = sh - deckY;
            if (texSolidWhite != null)
            {
                GUI.color = new Color(0.03f, 0.025f, 0.045f, 1f);
                GUI.DrawTexture(new Rect(0f, deckY, sw, deckH), texSolidWhite);
                GUI.color = Color.white;
            }

            float skipW = Mathf.Clamp(168f * uiScale, 130f, 230f);
            float skipH = Mathf.Clamp(34f * uiScale, 26f, 46f);
            lastSkipRect = new Rect(sw - skipW - 18f * uiScale, 12f * uiScale, skipW, skipH);
            skipBtnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14f * uiScale), 11, 20);
            GUI.color = new Color(0.12f, 0.10f, 0.16f, 0.90f);
            if (texSolidWhite != null) GUI.DrawTexture(lastSkipRect, texSolidWhite);
            GUI.color = Color.white;
            GUI.Label(lastSkipRect, "BỎ QUA >> [ESC]", skipBtnStyle);

            speakerStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(22f * uiScale), 16, 32);
            dialogueStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(20.5f * uiScale), 15, 29);
            hintStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(14f * uiScale), 11, 20);

            DrawShadowedText(new Rect(0f, deckY + 12f * uiScale, sw, 32f * uiScale), beat.speaker, speakerStyle, beat.accentColor);

            float msgW = Mathf.Min(sw * 0.85f, 1050f * uiScale);
            float msgX = (sw - msgW) * 0.5f;
            float msgTop = deckY + 48f * uiScale;
            float msgMaxH = Mathf.Max(40f, (sh - 54f * uiScale) - msgTop);
            string fullLine = beat.text + (isLineComplete ? "  »" : "");
            int maxChars = isLineComplete ? fullLine.Length : Mathf.Clamp(visibleCharCount, 0, beat.text.Length);
            DrawWrappedShadowedText(new Rect(msgX, msgTop, msgW, msgMaxH), fullLine, maxChars, dialogueStyle, new Color(0.97f, 0.97f, 0.99f));

            float barTotalW = Mathf.Min(sw * 0.44f, 460f * uiScale);
            float segGap = 6f * uiScale;
            float segW = (barTotalW - segGap * (activeBeats.Length - 1)) / activeBeats.Length;
            float barX = (sw - barTotalW) * 0.5f;
            float barY = sh - 44f * uiScale;
            float barH = Mathf.Max(4f, 5f * uiScale);

            for (int i = 0; i < activeBeats.Length; i++)
            {
                Rect segBg = new Rect(barX + i * (segW + segGap), barY, segW, barH);
                GUI.color = new Color(0.24f, 0.24f, 0.30f, 0.9f);
                if (texSolidWhite != null) GUI.DrawTexture(segBg, texSolidWhite);

                float fill = (i < currentBeatIndex) ? 1f : (i == currentBeatIndex ? Mathf.Clamp01(beatElapsed / beat.duration) : 0f);
                if (fill > 0.001f && texSolidWhite != null)
                {
                    GUI.color = beat.accentColor;
                    GUI.DrawTexture(new Rect(segBg.x, segBg.y, segBg.width * fill, segBg.height), texSolidWhite);
                }
            }
            GUI.color = Color.white;
            GUI.color = oldColor;
            GUI.depth = oldDepth;
        }

        private void DrawLoadingScreenGUI(float sw, float sh, float uiScale)
        {
            float fade = Mathf.Clamp01(loadingTimer / 0.45f);
            float zoom = 1.0f + 0.025f * Mathf.Clamp01(loadingTimer / LOADING_DURATION);
            float imgW = Mathf.Min(sw, sh * (1376f / 768f)) * zoom;
            float imgH = imgW * (768f / 1376f);
            float ix = (sw - imgW) * 0.5f;
            float iy = (sh - imgH) * 0.44f;

            GUI.color = new Color(1f, 1f, 1f, fade);
            if (texLoadingSplash != null)
            {
                GUI.DrawTexture(new Rect(ix, iy, imgW, imgH), texLoadingSplash, ScaleMode.ScaleToFit);
            }

            // Tiêu đề & Thanh tiến trình phong cách Helltaker ở vùng tối phía dưới
            loadingTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(28f * uiScale), 18, 42);
            loadingSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(16f * uiScale), 12, 24);
            hintStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13.5f * uiScale), 11, 20);

            DrawShadowedText(new Rect(0f, sh * 0.74f, sw, 40f * uiScale), "SIN TAMER  •  THẤT ĐẠI TỘI", loadingTitleStyle, new Color(0.98f, 0.80f, 0.40f, fade));

            float barW = Mathf.Min(sw * 0.56f, 640f * uiScale);
            float barH = Mathf.Max(8f, 10f * uiScale);
            float barX = (sw - barW) * 0.5f;
            float barY = sh * 0.825f;

            if (texSolidWhite != null)
            {
                // Khung viền ngoài vàng đồng
                GUI.color = new Color(0.55f, 0.40f, 0.22f, 0.85f * fade);
                GUI.DrawTexture(new Rect(barX - 2f, barY - 2f, barW + 4f, barH + 4f), texSolidWhite);
                GUI.color = new Color(0.08f, 0.06f, 0.10f, 0.96f * fade);
                GUI.DrawTexture(new Rect(barX, barY, barW, barH), texSolidWhite);

                // Lõi đỏ ruby chuyển vàng rực
                float fillW = barW * Mathf.Clamp01(loadingProgress);
                GUI.color = new Color(0.88f, 0.18f, 0.24f, fade);
                GUI.DrawTexture(new Rect(barX, barY, fillW, barH), texSolidWhite);
                if (fillW > 8f)
                {
                    GUI.color = new Color(1.0f, 0.84f, 0.42f, 0.9f * fade);
                    GUI.DrawTexture(new Rect(barX + fillW - 6f, barY - 2f, 6f, barH + 4f), texSolidWhite);
                }
            }
            GUI.color = Color.white;

            int tipIdx = Mathf.Min(LoadingTips.Length - 1, Mathf.FloorToInt(loadingProgress * LoadingTips.Length));
            int pct = Mathf.RoundToInt(loadingProgress * 100f);
            DrawShadowedText(new Rect(0f, barY + barH + 10f * uiScale, sw, 28f * uiScale), $"{LoadingTips[tipIdx]}   {pct}%", loadingSubStyle, new Color(0.92f, 0.90f, 0.95f, fade));

            if (loadingTimer >= 0.7f)
            {
                string skipHint = returnToMenuAfterLoading
                    ? "Click chuột hoặc nhấn [SPACE] để vào màn hình chính ngay"
                    : "Click chuột hoặc nhấn [SPACE] để tiếp tục ngay  •  [ESC]: Bỏ qua giới thiệu";
                DrawShadowedText(new Rect(0f, sh - 36f * uiScale, sw, 26f * uiScale), skipHint, hintStyle, new Color(0.70f, 0.68f, 0.75f, fade));
            }
        }

        private void DrawMainMenuGUI(float sw, float sh, float uiScale)
        {
            // Upper hero art showcase: static positioning, anchor top edge so crown & horns of center queen are never cropped
            float panelH = sh * 0.56f;
            float texAspect = (texMainMenuArt != null && texMainMenuArt.height > 0)
                ? (float)texMainMenuArt.width / texMainMenuArt.height
                : (2048f / 1152f);
            float topPad = 6f * uiScale;
            float availH = Mathf.Max(120f, panelH - topPad);
            const float minVisibleV = 0.70f;
            float maxArtW = availH * (texAspect / minVisibleV);
            float artW = Mathf.Min(sw * 0.92f, maxArtW);
            float fullH = artW / texAspect;
            float artH = Mathf.Min(availH, fullH);
            float visibleV = Mathf.Clamp(artH / Mathf.Max(1f, fullH), minVisibleV, 1f);
            float artX = (sw - artW) * 0.5f;
            float artY = topPad + Mathf.Max(0f, (availH - artH) * 0.35f);

            if (texMainMenuArt != null)
            {
                GUI.color = Color.white;
                GUI.DrawTextureWithTexCoords(
                    new Rect(artX, artY, artW, artH),
                    texMainMenuArt,
                    new Rect(0f, 1f - visibleV, 1f, visibleV),
                    true);
            }

            // Crimson horizon vignette bar gently framing the bottom transition between art & menu
            if (texSolidWhite != null)
            {
                GUI.color = new Color(0.024f, 0.016f, 0.043f, 0.98f);
                GUI.DrawTexture(new Rect(0f, panelH - 8f * uiScale, sw, sh - panelH + 8f * uiScale), texSolidWhite);
                GUI.color = new Color(0.78f, 0.16f, 0.22f, 0.26f);
                GUI.DrawTexture(new Rect(sw * 0.14f, panelH - 8f * uiScale, sw * 0.72f, 2f), texSolidWhite);
            }
            GUI.color = Color.white;

            // Static clean title & divider styling matching Cutscene typography
            menuSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(27f * uiScale), 18, 38);
            Color menuAccentCrimson = new Color(0.92f, 0.24f, 0.26f);

            if (showLevelSelect)
            {
                DrawLevelSelectDeck(sw, sh, uiScale, menuAccentCrimson);
                return;
            }

            float btnW = Mathf.Clamp(sw * 0.56f, 440f, 820f);
            float btnH = Mathf.Clamp(42f * uiScale, 32f, 52f);
            float gap = 7f * uiScale;
            float startY = sh * 0.652f;
            float btnX = (sw - btnW) * 0.5f;

            if (texMenuTitleLogo != null)
            {
                float logoAspect = (float)texMenuTitleLogo.width / Mathf.Max(1, texMenuTitleLogo.height);
                float logoH = Mathf.Clamp(58f * uiScale, 42f, 78f);
                float logoW = Mathf.Min(sw * 0.62f, logoH * logoAspect);
                logoH = logoW / logoAspect;

                float dividerY = panelH - 6f * uiScale;
                float logoCenterY = (dividerY + startY) * 0.5f;

                GUI.color = Color.white;
                GUI.DrawTexture(new Rect((sw - logoW) * 0.5f, logoCenterY - logoH * 0.5f, logoW, logoH), texMenuTitleLogo, ScaleMode.ScaleToFit);
            }
            else
            {
                DrawShadowedText(new Rect(0f, sh * 0.578f, sw, 36f * uiScale), "•  SIN TAMER  •", menuSubStyle, new Color(0.95f, 0.92f, 0.89f));
            }

            int achUnlocked = AchievementManager.Instance != null ? AchievementManager.Instance.GetUnlockedCount() : 0;
            int achTotal = AchievementManager.Instance != null ? AchievementManager.Instance.GetTotalCount() : 12;

            string[] labels = new string[]
            {
                "CHƠI MỚI",
                "CHỌN MÀN CHƠI",
                $"THÀNH TỰU  ({achUnlocked}/{achTotal})",
                "THOÁT"
            };

            menuBtnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(20.5f * uiScale), 15, 28);
            bool blockMenuInput = AchievementUI.Instance != null && AchievementUI.Instance.IsGalleryOpen;
            Vector2 mouseGui = new Vector2(Input.mousePosition.x, sh - Input.mousePosition.y);

            if (!blockMenuInput)
            {
                int hoveredNow = -1;
                for (int i = 0; i < labels.Length; i++)
                {
                    Rect r = new Rect(btnX, startY + i * (btnH + gap), btnW, btnH);
                    if (r.Contains(mouseGui))
                    {
                        hoveredNow = i;
                    }
                }
                if (hoveredNow != -1 && hoveredNow != menuHoveredIndex)
                {
                    menuSelectedIndex = hoveredNow;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }
                menuHoveredIndex = hoveredNow;
            }

            for (int i = 0; i < labels.Length; i++)
            {
                Rect r = new Rect(btnX, startY + i * (btnH + gap), btnW, btnH);
                bool isActive = (menuSelectedIndex == i);

                Texture2D bgTex = isActive ? texMenuBtnActive : texMenuBtnIdle;
                GUI.color = Color.white;
                if (bgTex != null)
                {
                    GUI.DrawTexture(r, bgTex, ScaleMode.StretchToFill);
                }

                Color txtCol = isActive ? new Color(1.0f, 0.96f, 0.78f) : new Color(0.84f, 0.80f, 0.86f);
                DrawShadowedText(r, labels[i], menuBtnStyle, txtCol);

                if (!blockMenuInput && Event.current.type == EventType.MouseDown && Event.current.button == 0 && r.Contains(Event.current.mousePosition))
                {
                    Event.current.Use();
                    TriggerMainMenuOption(i);
                }
            }
            GUI.color = Color.white;
        }

        private int GetLevelBossTier(LevelData lvl)
        {
            if (lvl == null) return 0;
            if (lvl.isSinMachineBoss || string.Equals(lvl.bossId, "behemoth", StringComparison.OrdinalIgnoreCase))
            {
                return 2;
            }
            bool hasBossTile = false;
            if (lvl.layout != null)
            {
                for (int r = 0; r < lvl.layout.Length; r++)
                {
                    if (lvl.layout[r] != null && lvl.layout[r].Contains("!"))
                    {
                        hasBossTile = true;
                        break;
                    }
                }
            }
            if (!hasBossTile) return 0; // Normal level -> only number
            // Main Boss (Phase 3 / Belphegor / Mammon): tier 2 (largest skull + crown)
            if (lvl.phase >= 3 || string.Equals(lvl.bossId, "mammon", StringComparison.OrdinalIgnoreCase))
            {
                return 2;
            }
            // Mini-Boss (e.g. L02_1 Imper): tier 1 (smaller skull, no crown)
            return 1;
        }

        private void DrawLevelSelectDeck(float sw, float sh, float uiScale, Color pulseCrimson)
        {
            if (levelNumStyle == null)
            {
                levelNumStyle = new GUIStyle(GUI.skin.label);
                if (cutsceneFont != null) levelNumStyle.font = cutsceneFont;
                levelNumStyle.fontStyle = FontStyle.Bold;
                levelNumStyle.alignment = TextAnchor.MiddleCenter;
                levelNumStyle.wordWrap = false;
                levelNumStyle.padding = new RectOffset(0, 0, 0, 0);
            }

            var allLvls = LevelDatabase.GetAllLevels();
            int count = allLvls != null ? allLvls.Count : 0;
            if (count == 0) return;

            levelSelectIndex = Mathf.Clamp(levelSelectIndex, 0, count - 1);

            DrawShadowedText(new Rect(0f, sh * 0.575f, sw, 32f * uiScale), "•  CHỌN MÀN CHƠI  •", menuSubStyle, pulseCrimson);

            float rowCenterY = sh * 0.725f;
            float slotSpacing = Mathf.Clamp((sw * 0.82f) / Mathf.Max(1, count), 92f * uiScale, 154f * uiScale);
            float totalRowW = slotSpacing * (count - 1);
            float startX = (sw - totalRowW) * 0.5f;
            Vector2 mouseGui = new Vector2(Input.mousePosition.x, sh - Input.mousePosition.y);

            int hovered = -1;
            for (int i = 0; i < count; i++)
            {
                int tier = GetLevelBossTier(allLvls[i]);
                float baseSz = (tier == 2) ? 116f * uiScale : ((tier == 1) ? 88f * uiScale : 62f * uiScale);
                float cx = startX + i * slotSpacing;
                Rect hitRect = new Rect(cx - baseSz * 0.55f, rowCenterY - baseSz * 0.55f, baseSz * 1.1f, baseSz * 1.1f);
                if (hitRect.Contains(mouseGui))
                {
                    hovered = i;
                }
            }
            if (hovered != -1 && hovered != levelSelectHovered)
            {
                levelSelectIndex = hovered;
                AudioManager.Instance?.PlayDialogueHighlight();
            }
            levelSelectHovered = hovered;

            int maxUnlocked = GameManager.Instance != null ? GameManager.Instance.GetMaxUnlockedLevelIndex() : 0;

            for (int i = 0; i < count; i++)
            {
                LevelData lvl = allLvls[i];
                int tier = GetLevelBossTier(lvl);
                bool isUnlocked = (i <= maxUnlocked);
                bool isSel = (i == levelSelectIndex);
                float pulse = (isSel && isUnlocked) ? (1.07f + 0.03f * Mathf.Sin(totalElapsed * 5.2f)) : (isSel ? 1.03f : 1.0f);
                float cx = startX + i * slotSpacing;

                if (tier == 2)
                {
                    // Main Boss: Largest skull with golden crown outside, level number inside
                    float sz = 118f * uiScale * pulse;
                    Rect iconRect = new Rect(cx - sz * 0.5f, rowCenterY - sz * 0.54f, sz, sz);
                    GUI.color = !isUnlocked
                        ? new Color(0.28f, 0.25f, 0.34f, 0.62f)
                        : (isSel ? new Color(1f, 0.98f, 0.88f, 1f) : new Color(0.76f, 0.72f, 0.78f, 0.90f));
                    if (texBossSkullCrown != null)
                    {
                        GUI.DrawTexture(iconRect, texBossSkullCrown, ScaleMode.ScaleToFit);
                    }
                    GUI.color = Color.white;

                    if (isUnlocked)
                    {
                        levelNumStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(30f * uiScale * pulse), 18, 44);
                        float numW = sz * 0.52f;
                        float numH = sz * 0.44f;
                        Rect numRect = new Rect(iconRect.x + sz * 0.507f - numW * 0.5f, iconRect.y + sz * 0.553f - numH * 0.5f, numW, numH);
                        Color numCol = isSel ? new Color(1.0f, 0.90f, 0.42f) : new Color(0.95f, 0.88f, 0.72f);
                        DrawShadowedText(numRect, (i + 1).ToString(), levelNumStyle, numCol);
                    }
                    else if (texLevelLock != null)
                    {
                        float lsz = sz * 0.36f;
                        Rect lRect = new Rect(iconRect.x + sz * 0.507f - lsz * 0.5f, iconRect.y + sz * 0.553f - lsz * 0.5f, lsz, lsz);
                        GUI.color = new Color(0.86f, 0.82f, 0.92f, 0.90f);
                        GUI.DrawTexture(lRect, texLevelLock, ScaleMode.ScaleToFit);
                        GUI.color = Color.white;
                    }

                    if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && iconRect.Contains(Event.current.mousePosition))
                    {
                        Event.current.Use();
                        if (isUnlocked)
                        {
                            AudioManager.Instance?.PlayDialogueConfirm();
                            GameManager.Instance?.PlaySelectedLevel(i);
                        }
                        else
                        {
                            levelSelectIndex = i;
                            AudioManager.Instance?.PlayBump();
                        }
                        return;
                    }
                }
                else if (tier == 1)
                {
                    // Mini-Boss: Medium skull WITHOUT crown outside, level number inside
                    float sz = 88f * uiScale * pulse;
                    Rect iconRect = new Rect(cx - sz * 0.5f, rowCenterY - sz * 0.48f, sz, sz);
                    GUI.color = !isUnlocked
                        ? new Color(0.28f, 0.25f, 0.34f, 0.62f)
                        : (isSel ? new Color(1f, 0.96f, 0.86f, 1f) : new Color(0.74f, 0.70f, 0.76f, 0.90f));
                    if (texMiniBossSkull != null)
                    {
                        GUI.DrawTexture(iconRect, texMiniBossSkull, ScaleMode.ScaleToFit);
                    }
                    GUI.color = Color.white;

                    if (isUnlocked)
                    {
                        levelNumStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(25f * uiScale * pulse), 16, 36);
                        float numW = sz * 0.52f;
                        float numH = sz * 0.44f;
                        Rect numRect = new Rect(iconRect.x + sz * 0.498f - numW * 0.5f, iconRect.y + sz * 0.469f - numH * 0.5f, numW, numH);
                        Color numCol = isSel ? new Color(1.0f, 0.82f, 0.48f) : new Color(0.92f, 0.88f, 0.92f);
                        DrawShadowedText(numRect, (i + 1).ToString(), levelNumStyle, numCol);
                    }
                    else if (texLevelLock != null)
                    {
                        float lsz = sz * 0.40f;
                        Rect lRect = new Rect(iconRect.x + sz * 0.498f - lsz * 0.5f, iconRect.y + sz * 0.469f - lsz * 0.5f, lsz, lsz);
                        GUI.color = new Color(0.86f, 0.82f, 0.92f, 0.90f);
                        GUI.DrawTexture(lRect, texLevelLock, ScaleMode.ScaleToFit);
                        GUI.color = Color.white;
                    }

                    if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && iconRect.Contains(Event.current.mousePosition))
                    {
                        Event.current.Use();
                        if (isUnlocked)
                        {
                            AudioManager.Instance?.PlayDialogueConfirm();
                            GameManager.Instance?.PlaySelectedLevel(i);
                        }
                        else
                        {
                            levelSelectIndex = i;
                            AudioManager.Instance?.PlayBump();
                        }
                        return;
                    }
                }
                else
                {
                    // Normal level: clean subtle badge showing ONLY the level number (or padlock when locked)
                    float sz = 58f * uiScale * pulse;
                    Rect boxRect = new Rect(cx - sz * 0.5f, rowCenterY - sz * 0.42f, sz, sz);
                    if (texSolidWhite != null)
                    {
                        GUI.color = !isUnlocked
                            ? new Color(0.28f, 0.24f, 0.34f, 0.48f)
                            : (isSel ? new Color(0.95f, 0.72f, 0.32f, 0.92f) : new Color(0.45f, 0.36f, 0.48f, 0.55f));
                        GUI.DrawTexture(new Rect(boxRect.x - 2f, boxRect.y - 2f, boxRect.width + 4f, boxRect.height + 4f), texSolidWhite);
                        GUI.color = !isUnlocked
                            ? new Color(0.05f, 0.04f, 0.08f, 0.85f)
                            : (isSel ? new Color(0.14f, 0.09f, 0.16f, 0.96f) : new Color(0.07f, 0.05f, 0.10f, 0.90f));
                        GUI.DrawTexture(boxRect, texSolidWhite);
                        GUI.color = Color.white;
                    }

                    if (isUnlocked)
                    {
                        levelNumStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(26f * uiScale * pulse), 16, 36);
                        Color numCol = isSel ? new Color(1.0f, 0.96f, 0.76f) : new Color(0.80f, 0.78f, 0.85f);
                        DrawShadowedText(boxRect, (i + 1).ToString(), levelNumStyle, numCol);
                    }
                    else if (texLevelLock != null)
                    {
                        float lsz = sz * 0.56f;
                        Rect lRect = new Rect(boxRect.x + (sz - lsz) * 0.5f, boxRect.y + (sz - lsz) * 0.5f, lsz, lsz);
                        GUI.color = new Color(0.72f, 0.68f, 0.78f, 0.85f);
                        GUI.DrawTexture(lRect, texLevelLock, ScaleMode.ScaleToFit);
                        GUI.color = Color.white;
                    }

                    if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && boxRect.Contains(Event.current.mousePosition))
                    {
                        Event.current.Use();
                        if (isUnlocked)
                        {
                            AudioManager.Instance?.PlayDialogueConfirm();
                            GameManager.Instance?.PlaySelectedLevel(i);
                        }
                        else
                        {
                            levelSelectIndex = i;
                            AudioManager.Instance?.PlayBump();
                        }
                        return;
                    }
                }
            }

            // Selected level caption + Back button
            LevelData selLvl = allLvls[levelSelectIndex];
            bool selUnlocked = (levelSelectIndex <= maxUnlocked);
            int selTier = GetLevelBossTier(selLvl);
            string infoLine = selUnlocked
                ? $"Chương {selLvl.chapter}"
                : $"Chương {selLvl.chapter}  •  [CHƯA MỞ KHÓA]";
            menuBtnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17.5f * uiScale), 13, 24);
            Color infoCol = !selUnlocked
                ? new Color(0.68f, 0.58f, 0.72f)
                : ((selTier == 2) ? new Color(1.0f, 0.84f, 0.36f) : ((selTier == 1) ? new Color(1.0f, 0.68f, 0.34f) : new Color(0.90f, 0.88f, 0.95f)));
            DrawShadowedText(new Rect(sw * 0.06f, sh * 0.845f, sw * 0.88f, 30f * uiScale), infoLine, menuBtnStyle, infoCol);

            // Back pill button
            float backW = 148f * uiScale;
            float backH = 34f * uiScale;
            Rect backRect = new Rect(22f * uiScale, sh - backH - 14f * uiScale, backW, backH);
            bool backHov = backRect.Contains(mouseGui);
            if (texSolidWhite != null)
            {
                GUI.color = backHov ? new Color(0.45f, 0.16f, 0.22f, 0.95f) : new Color(0.14f, 0.10f, 0.18f, 0.90f);
                GUI.DrawTexture(backRect, texSolidWhite);
                GUI.color = Color.white;
            }
            hintStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13.5f * uiScale), 11, 19);
            DrawShadowedText(backRect, "« QUAY LẠI [ESC]", hintStyle, backHov ? new Color(1f, 0.94f, 0.72f) : new Color(0.84f, 0.80f, 0.88f));
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && backRect.Contains(Event.current.mousePosition))
            {
                Event.current.Use();
                showLevelSelect = false;
                AudioManager.Instance?.PlayUIClick();
                return;
            }
        }

        private void DrawSceneArtwork(CutsceneBeat beat, float artW, float artH)
        {
            float tNorm = Mathf.Clamp01(beatElapsed / beat.duration);
            float zoom = Mathf.Lerp(1.00f, 1.045f, tNorm);
            float shakeX = 0f;
            float shakeY = 0f;

            if (beat.applyShake)
            {
                zoom = Mathf.Lerp(1.02f, 1.11f, tNorm);
                float shakeMag = Mathf.Lerp(12f, 4f, tNorm) * (artH / 480f);
                shakeX = Mathf.Sin(totalElapsed * 34f) * shakeMag;
                shakeY = Mathf.Cos(totalElapsed * 28f) * (shakeMag * 0.72f);
            }

            Texture2D baseTex = null;
            if (beat.isIntroBeat)
            {
                if (texIntroScenes != null && beat.sceneKind >= 0 && beat.sceneKind < texIntroScenes.Length)
                {
                    baseTex = texIntroScenes[beat.sceneKind];
                }
            }
            else
            {
                switch (beat.sceneKind)
                {
                    case 0: baseTex = texPortalErupt; break;
                    case 1: baseTex = texVortex; break;
                    case 2: baseTex = texWakeup; break;
                    case 3: baseTex = texDesert; break;
                    case 10: baseTex = texChapter1Bg; break;
                    case 11: baseTex = texChapter2Bg; break;
                    case 12: baseTex = texChapter3Bg; break;
                    case 20: baseTex = texCh2ToCh3PortalCalm; break;
                    case 21: baseTex = texCh2ToCh3Vortex; break;
                    case 22: baseTex = texCh2ToCh3Heatwave; break;
                    case 23: baseTex = texCh2ToCh3Smirk; break;
                }
            }

            float drawW = artW * zoom;
            float drawH = artH * zoom;
            float drawX = (artW - drawW) * 0.5f + shakeX;
            float drawY = (artH - drawH) * 0.5f + shakeY;

            float entryAlpha = beat.fadeInFromDark
                ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(beatElapsed / 0.75f))
                : Mathf.Clamp01(beatElapsed / 0.35f);

            GUI.color = new Color(1f, 1f, 1f, entryAlpha);
            if (baseTex != null)
            {
                GUI.DrawTexture(new Rect(drawX, drawY, drawW, drawH), baseTex, ScaleMode.ScaleToFit);
            }

            if (beat.flashGoldOnStart && beatElapsed < 0.45f && texSolidWhite != null)
            {
                float flashAlpha = (1f - beatElapsed / 0.45f) * 0.65f;
                GUI.color = new Color(1f, 0.88f, 0.62f, flashAlpha);
                GUI.DrawTexture(new Rect(0f, 0f, artW, artH), texSolidWhite);
            }

            GUI.color = Color.white;
        }

        private static void SetAllTextColors(GUIStyle style, Color c)
        {
            style.normal.textColor = c;
            style.hover.textColor = c;
            style.active.textColor = c;
            style.focused.textColor = c;
        }

        private void DrawShadowedText(Rect rect, string text, GUIStyle style, Color color)
        {
            Color oldNormal = style.normal.textColor;
            Color oldHover = style.hover.textColor;
            Color oldActive = style.active.textColor;
            Color oldFocused = style.focused.textColor;
            Color oldContent = GUI.contentColor;

            GUI.contentColor = Color.white;
            Color shadowCol = new Color(0f, 0f, 0f, 0.92f * color.a);
            SetAllTextColors(style, shadowCol);
            GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style);

            SetAllTextColors(style, color);
            GUI.Label(rect, text, style);

            style.normal.textColor = oldNormal;
            style.hover.textColor = oldHover;
            style.active.textColor = oldActive;
            style.focused.textColor = oldFocused;
            GUI.contentColor = oldContent;
        }

        private void DrawWrappedShadowedText(Rect rect, string fullText, int maxVisibleChars, GUIStyle style, Color color)
        {
            if (string.IsNullOrEmpty(fullText) || style == null) return;
            List<WrappedTextLine> lines = UIWrappedTextUtility.WrapText(fullText, style, rect.width);
            float lineStep = Mathf.CeilToInt(style.fontSize * 1.36f);
            UIWrappedTextUtility.DrawWrappedLines(
                rect,
                lines,
                lineStep,
                style,
                color,
                new Color(0f, 0f, 0f, 0.92f * color.a),
                new Vector2(2f, 2f),
                verticalCenter: false,
                maxVisibleChars: maxVisibleChars == int.MaxValue ? -1 : maxVisibleChars);
        }
    }
}
