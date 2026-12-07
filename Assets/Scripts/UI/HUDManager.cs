using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class HUDManager : MonoBehaviour
    {
        public static HUDManager Instance { get; private set; }

        private bool showDialogue = false;
        private SinJudgmentScenario activeScenario;
        private DialogueStage activeStage;
        private List<DialogueChoice> activeChoices = new List<DialogueChoice>();
        private string dialogueOutcomeMsg = "";

        private bool showVictory = false;
        private int earnedStars = 1;
        private string victorySummary = "";

        private bool showGameOver = false;
        private string gameOverReason = "";

        private Queue<string> achievementQueue = new Queue<string>();
        private string currentToast = null;
        private float toastTimer = 0f;

        [Header("Inspector UI Textures (Assigned in Editor)")]
        public Texture2D inspectorSkull;
        public Texture2D inspectorFrameLeft;
        public Texture2D inspectorFrameRight;
        public Texture2D inspectorDialogueBG;
        public Texture2D inspectorDialogueBGSwamp;
        public Texture2D inspectorDialogueBGDesert;
        public Texture2D inspectorDialogueBGWrath;
        public Texture2D inspectorDialogueBtn;
        public Texture2D inspectorDialogueBtnActive;
        public Texture2D inspectorDialogueSuccessBanner;
        public Texture2D inspectorPausePanel;
        public Texture2D inspectorMarkPanel;
        public Texture2D inspectorPortraitSin;
        public Texture2D inspectorPortraitBelphegor;
        public Texture2D inspectorPortraitImper;
        public Texture2D inspectorPortraitMammon;
        public Texture2D inspectorPortraitImphero;
        public Texture2D inspectorPortraitBehemoth;
        public Texture2D[] inspectorAchievementIcons;

        // Textures
        private Texture2D texSkull;
        private Texture2D texPortraitSin;
        private Texture2D texPortraitBelphegor;
        private Texture2D texPortraitBelphegorSad;
        private Texture2D texPortraitBelphegorHappy;
        private Texture2D texPortraitBelphegorDisappointed;
        private Texture2D texPortraitBelphegorAngry;
        private BossEmotion currentBossEmotion = BossEmotion.Normal;
        private Texture2D texPortraitBeelzebub;
        private Texture2D texPortraitLucifer;
        private Texture2D texPortraitImper;
        private Texture2D texPortraitImperHappy;
        private Texture2D texPortraitImperDisappointed;
        private Texture2D texPortraitImperAngry;
        private Texture2D texPortraitMammon;
        private Texture2D texPortraitMammonHappy;
        private Texture2D texPortraitMammonDisappointed;
        private Texture2D texPortraitMammonAngry;
        private Texture2D texPortraitImphero;
        private Texture2D texPortraitImpheroHappy;
        private Texture2D texPortraitImpheroDisappointed;
        private Texture2D texPortraitImpheroAngry;
        private Texture2D texPortraitBehemoth;
        private Texture2D texPortraitBehemothHappy;
        private Texture2D texPortraitBehemothDisappointed;
        private Texture2D texPortraitBehemothAngry;
        private Texture2D texFrameLeft;
        private Texture2D texFrameRight;
        private Texture2D texDialogueBG;
        private Texture2D texDialogueBGSwamp;
        private Texture2D texDialogueBGDesert;
        private Texture2D texDialogueBGWrath;
        private Texture2D texDialogueBtn;
        private Texture2D texDialogueBtnActive;
        private Texture2D texDialogueBooper;
        private Texture2D texDialogueSuccessBanner;
        private Texture2D texDialogueSuccessRays;
        private Texture2D texDimOverlay;
        private Texture2D texPausePanel;
        private Texture2D texMarkPanel;
        private Texture2D texMarkHalo;
        private Texture2D texPauseBtnIdle;
        private Texture2D texPauseBtnActive;
        private Texture2D texIconMusic;
        private Texture2D texIconSpeaker;
        private Texture2D texIconSpeakerMuted;
        private Texture2D texPauseWhite;
        private Texture2D texMarkSlothBear;
        private Texture2D texMarkGreedFox;
        private Texture2D texMarkWrathDragon;
        private Texture2D texMarkSloth3D;
        private Texture2D texMarkGreed3D;
        private Texture2D texMarkWrath3D;
        private Texture2D texPopupSwamp;
        private Texture2D texPopupDesert;
        private Texture2D texPopupCrimson;

        private bool isCutsceneDialogueActive = false;
        private List<CutsceneDialogueLine> cutsceneLines;
        private int cutsceneLineIndex = 0;
        private float cutsceneLineShownTime = 0f;
        private System.Action onCutsceneDialogueComplete;
        public bool IsCutsceneDialogueActive => isCutsceneDialogueActive;

        private bool showMarkReveal = false;
        private SinType markRevealSin = SinType.Sloth;
        private string markRevealTitle = "";
        private string markRevealSubtitle = "";
        private float markRevealStartTime = 0f;
        private GUIStyle slothMarkLabelStyle;
        private GUIStyle markRevealTitleStyle;
        private GUIStyle markRevealSubStyle;

        private Font crestBrushFont;
        private Font helltakerFont;
        private Font helltakerTitleFont;
        private int lastHoveredChoiceIndex = -1;
        private int selectedChoiceIndex = 0;
        private float choiceRevealTime = 0f;
        private float choicePunchTime = 0f;
        private float portraitPopTime = 0f;
        private float outcomeStartTime = 0f;
        private bool dialogueOutcomeIsSuccess = false;
        private int lastHoveredPauseBtn = -1;
        private int pauseSelectedIndex = 0;
        private float pauseOpenTime = 0f;
        private float pausePunchTime = 0f;
        private bool showLifeAdvice = false;
        private bool showPauseMenu = false;
        public bool IsPaused => showPauseMenu;
        private GUIStyle pauseEmptySliderStyle;
        private string fullDialogueText = "";
        private string typedDialogueText = "";
        private Coroutine typewriterRoutine = null;
        private bool isTypewriterDone = false;
        private string chapterBannerTitle = "";
        private string chapterBannerSubtitle = "";
        private float chapterBannerTimer = 0f;

        private GUIStyle headerStyle;
        private GUIStyle staminaStyle;
        private GUIStyle staminaRedStyle;
        private GUIStyle dialogBoxStyle;
        private GUIStyle bossTitleStyle;
        private GUIStyle bossSpeechStyle;
        private GUIStyle choiceButtonStyle;
        private GUIStyle winBoxStyle;
        private GUIStyle gameOverBoxStyle;
        private GUIStyle sinMarkStyle;
        private GUIStyle activeSinMarkStyle;
        private GUIStyle toastStyle;
        private GUIStyle subHeaderStyle;
        private GUIStyle crestNumberStyle;
        private GUIStyle crestRomanStyle;
        private GUIStyle helltakerHintStyle;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(this); return; }

            LoadHUDTextures();
        }

        private void LoadHUDTextures()
        {
            texSkull = inspectorSkull != null ? inspectorSkull : LoadTexture("Assets/Sprites/UI/ui_turn_skull.png");
            texPortraitSin = inspectorPortraitSin != null
                          ? inspectorPortraitSin
                          : (LoadTexture("Assets/Sprites/Portraits/portrait_sin.png")
                          ?? LoadTexture("Assets/Sprites/Portraits/portrait_kurosaki.jpg"));
            texPortraitBelphegorSad = LoadTexture("Assets/Sprites/Portraits/portrait_belphegor_sad.png");
            texPortraitBelphegorHappy = LoadTexture("Assets/Sprites/Portraits/portrait_belphegor_happy.png");
            texPortraitBelphegorDisappointed = LoadTexture("Assets/Sprites/Portraits/portrait_belphegor_disappointed.png");
            texPortraitBelphegorAngry = LoadTexture("Assets/Sprites/Portraits/portrait_belphegor_angry.png");
            texPortraitBelphegor = inspectorPortraitBelphegor != null
                ? inspectorPortraitBelphegor
                : (texPortraitBelphegorSad ?? LoadTexture("Assets/Sprites/Portraits/portrait_belphegor.png"));
            texPortraitBeelzebub = LoadTexture("Assets/Sprites/Portraits/portrait_beelzebub.jpg");
            texPortraitLucifer = LoadTexture("Assets/Sprites/Portraits/portrait_lucifer.jpg");
            texPortraitImper = inspectorPortraitImper != null ? inspectorPortraitImper : LoadTexture("Assets/Sprites/Portraits/portrait_imper.png");
            texPortraitImperHappy = LoadTexture("Assets/Sprites/Portraits/portrait_imper_happy.png");
            texPortraitImperDisappointed = LoadTexture("Assets/Sprites/Portraits/portrait_imper_disappointed.png");
            texPortraitImperAngry = LoadTexture("Assets/Sprites/Portraits/portrait_imper_angry.png");
            texPortraitMammon = inspectorPortraitMammon != null ? inspectorPortraitMammon : LoadTexture("Assets/Sprites/Portraits/portrait_mammon.png");
            texPortraitMammonHappy = LoadTexture("Assets/Sprites/Portraits/portrait_mammon_happy.png");
            texPortraitMammonDisappointed = LoadTexture("Assets/Sprites/Portraits/portrait_mammon_disappointed.png");
            texPortraitMammonAngry = LoadTexture("Assets/Sprites/Portraits/portrait_mammon_angry.png");
            texPortraitImphero = inspectorPortraitImphero != null ? inspectorPortraitImphero : LoadTexture("Assets/Sprites/Portraits/portrait_imphero.png");
            texPortraitImpheroHappy = LoadTexture("Assets/Sprites/Portraits/portrait_imphero_happy.png");
            texPortraitImpheroDisappointed = LoadTexture("Assets/Sprites/Portraits/portrait_imphero_disappointed.png");
            texPortraitImpheroAngry = LoadTexture("Assets/Sprites/Portraits/portrait_imphero_angry.png");
            texPortraitBehemoth = inspectorPortraitBehemoth != null ? inspectorPortraitBehemoth : LoadTexture("Assets/Sprites/Portraits/portrait_behemoth.png");
            texPortraitBehemothHappy = LoadTexture("Assets/Sprites/Portraits/portrait_behemoth_happy.png");
            texPortraitBehemothDisappointed = LoadTexture("Assets/Sprites/Portraits/portrait_behemoth_disappointed.png");
            texPortraitBehemothAngry = LoadTexture("Assets/Sprites/Portraits/portrait_behemoth_angry.png");
            texFrameLeft = inspectorFrameLeft != null ? inspectorFrameLeft : LoadTexture("Assets/Sprites/UI/frame_tamer_left.png");
            texFrameRight = inspectorFrameRight != null ? inspectorFrameRight : LoadTexture("Assets/Sprites/UI/frame_tamer_right.png");
            texDialogueBG = inspectorDialogueBG != null ? inspectorDialogueBG : LoadTexture("Assets/Sprites/UI/dialogueBG_hell.png");
            texDialogueBGSwamp = inspectorDialogueBGSwamp != null ? inspectorDialogueBGSwamp : LoadTexture("Assets/Sprites/UI/dialogueBG_swamp.png");
            texDialogueBGDesert = inspectorDialogueBGDesert != null ? inspectorDialogueBGDesert : LoadTexture("Assets/Sprites/UI/dialogueBG_desert.png");
            texDialogueBGWrath = inspectorDialogueBGWrath != null ? inspectorDialogueBGWrath : LoadTexture("Assets/Sprites/Environment/SinMachine/sm_dialogue_bg_wrath.png");
            texDialogueBtn = inspectorDialogueBtn != null ? inspectorDialogueBtn : LoadTexture("Assets/Sprites/UI/dialogue_button.png");
            texDialogueBtnActive = inspectorDialogueBtnActive != null ? inspectorDialogueBtnActive : LoadTexture("Assets/Sprites/UI/dialogue_button_active.png");
            texDialogueBooper = LoadTexture("Assets/Sprites/UI/dialogue_booper.png");
            texDialogueSuccessBanner = inspectorDialogueSuccessBanner != null ? inspectorDialogueSuccessBanner : LoadTexture("Assets/Sprites/UI/dialogue_success_banner.png");
            texDialogueSuccessRays = LoadTexture("Assets/Sprites/UI/dialogue_success_rays.png");
            texPausePanel = inspectorPausePanel != null ? inspectorPausePanel : LoadTexture("Assets/Sprites/UI/helltaker_pause_panel.png");
            texMarkPanel = inspectorMarkPanel != null ? inspectorMarkPanel : LoadTexture("Assets/Sprites/UI/helltaker_mark_panel.png");
            texMarkHalo = LoadTexture("Assets/Sprites/UI/helltaker_mark_halo.png");
            texPauseBtnIdle = LoadTexture("Assets/Sprites/UI/helltaker_menu_btn_idle.png");
            texPauseBtnActive = LoadTexture("Assets/Sprites/UI/helltaker_menu_btn_active.png");
            texIconMusic = LoadTexture("Assets/Sprites/UI/icon_music_note.png");
            texIconSpeaker = LoadTexture("Assets/Sprites/UI/icon_speaker_sfx.png");
            texIconSpeakerMuted = LoadTexture("Assets/Sprites/UI/icon_speaker_muted.png");

            texPauseWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texPauseWhite.SetPixel(0, 0, Color.white);
            texPauseWhite.Apply();

            texMarkSlothBear = LoadTexture("Assets/Sprites/UI/mark_sloth_bear.png");
            texMarkGreedFox = LoadTexture("Assets/Sprites/UI/mark_greed_fox.png");
            texMarkWrathDragon = LoadTexture("Assets/Sprites/UI/mark_wrath_dragon.png");
            texMarkSloth3D = LoadTexture("Assets/Sprites/UI/mark_sloth_bear_3d.png");
            texMarkGreed3D = LoadTexture("Assets/Sprites/UI/mark_greed_fox_3d.png");
            texMarkWrath3D = LoadTexture("Assets/Sprites/UI/mark_wrath_dragon_3d.png");
            texPopupSwamp = LoadTexture("Assets/Sprites/UI/popup_panel_swamp.png");
            texPopupDesert = LoadTexture("Assets/Sprites/UI/popup_panel_desert.png");
            texPopupCrimson = LoadTexture("Assets/Sprites/UI/popup_panel_crimson.png");
        }

        private Texture2D LoadTexture(string relPath)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                return tex;
            }
            return null;
        }

        private void Start()
        {
            if (SinMarkManager.Instance != null)
            {
                SinMarkManager.Instance.OnAchievementUnlocked += HandleAchievementUnlocked;
            }
        }

        private void OnDestroy()
        {
            if (SinMarkManager.Instance != null)
            {
                SinMarkManager.Instance.OnAchievementUnlocked -= HandleAchievementUnlocked;
            }
        }

        private void HandleAchievementUnlocked(string id, string title)
        {
            // Bỏ toàn bộ thông báo thành tựu Steam theo yêu cầu
        }

        private void Update()
        {
            if (GameManager.Instance != null && (GameManager.Instance.CurrentState == GameState.Cutscene || GameManager.Instance.CurrentState == GameState.MainMenu))
            {
                showPauseMenu = false;
                return;
            }

            if (currentToast == null && achievementQueue.Count > 0)
            {
                currentToast = achievementQueue.Dequeue();
                toastTimer = 3.5f;
            }
            else if (currentToast != null)
            {
                toastTimer -= Time.deltaTime;
                if (toastTimer <= 0f) currentToast = null;
            }

            if (chapterBannerTimer > 0f)
            {
                chapterBannerTimer -= Time.deltaTime;
            }

            if (AchievementUI.Instance != null && (AchievementUI.Instance.IsGalleryOpen || AchievementUI.Instance.LastClosedFrame == Time.frameCount))
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isCutsceneDialogueActive || showDialogue)
                {
                    if (!isTypewriterDone)
                    {
                        SkipTypewriter();
                    }
                }
                else if (showLifeAdvice)
                {
                    showLifeAdvice = false;
                }
                else if (!showVictory && !showGameOver)
                {
                    showPauseMenu = !showPauseMenu;
                    lastHoveredPauseBtn = -1;
                    if (showPauseMenu)
                    {
                        pauseSelectedIndex = 0;
                        pauseOpenTime = Time.unscaledTime;
                        pausePunchTime = Time.unscaledTime;
                    }
                    AudioManager.Instance?.PlayUIClick();
                }
            }

            if (showPauseMenu)
            {
                if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                {
                    pauseSelectedIndex = (pauseSelectedIndex + 4) % 5;
                    pausePunchTime = Time.unscaledTime;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }
                else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                {
                    pauseSelectedIndex = (pauseSelectedIndex + 1) % 5;
                    pausePunchTime = Time.unscaledTime;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }
                else if (pauseSelectedIndex == 1 && (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)))
                {
                    float delta = (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) ? 0.08f : -0.08f;
                    float cur = AudioManager.Instance != null ? AudioManager.Instance.BgmMasterVolume : 0.75f;
                    AudioManager.Instance?.SetBgmMasterVolume(Mathf.Clamp01(cur + delta));
                    AudioManager.Instance?.PlayUIClick();
                }
                else if (pauseSelectedIndex == 2 && (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)))
                {
                    float delta = (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) ? 0.08f : -0.08f;
                    float cur = AudioManager.Instance != null ? AudioManager.Instance.SfxMasterVolume : 0.85f;
                    AudioManager.Instance?.SetSfxMasterVolume(Mathf.Clamp01(cur + delta));
                    AudioManager.Instance?.PlayUIClick();
                }
                else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    if (pauseSelectedIndex == 0)
                    {
                        showPauseMenu = false;
                        AudioManager.Instance?.PlayUIClick();
                    }
                    else if (pauseSelectedIndex == 1)
                    {
                        float bgm = AudioManager.Instance != null ? AudioManager.Instance.BgmMasterVolume : 0.75f;
                        AudioManager.Instance?.SetBgmMasterVolume(bgm > 0.01f ? 0f : 0.75f);
                        AudioManager.Instance?.PlayUIClick();
                    }
                    else if (pauseSelectedIndex == 2)
                    {
                        float sfx = AudioManager.Instance != null ? AudioManager.Instance.SfxMasterVolume : 0.85f;
                        float toggled = sfx > 0.01f ? 0f : 0.85f;
                        AudioManager.Instance?.SetSfxMasterVolume(toggled);
                        if (toggled > 0.01f) AudioManager.Instance?.PlayUIClick();
                    }
                    else if (pauseSelectedIndex == 3)
                    {
                        AudioManager.Instance?.PlayUIClick();
                        AchievementUI.Instance?.OpenGallery();
                    }
                    else if (pauseSelectedIndex == 4)
                    {
                        showPauseMenu = false;
                        AudioManager.Instance?.PlayUIClick();
                        GameManager.Instance?.ReturnToMainMenu();
                    }
                }
            }

            if (isCutsceneDialogueActive && !showPauseMenu)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
                {
                    if (!isTypewriterDone)
                    {
                        SkipTypewriter();
                    }
                    else if (Time.unscaledTime - cutsceneLineShownTime > 0.14f)
                    {
                        AudioManager.Instance?.PlayDialogueConfirm();
                        AdvanceCutsceneDialogue();
                    }
                }
                return;
            }

            if (showDialogue && string.IsNullOrEmpty(dialogueOutcomeMsg) && !isTypewriterDone && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
            {
                SkipTypewriter();
            }

            if (Input.GetKeyDown(KeyCode.L))
            {
                if (!showDialogue && !isCutsceneDialogueActive && !showPauseMenu)
                {
                    showLifeAdvice = !showLifeAdvice;
                    AudioManager.Instance?.PlayUIClick();
                }
            }
            else if (showLifeAdvice && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
            {
                showLifeAdvice = false;
            }

            if (Input.GetKeyDown(KeyCode.R) && !showDialogue && !showPauseMenu)
            {
                GameManager.Instance?.InstantReset();
            }
        }

        private void InitStyles()
        {
            if (helltakerHintStyle != null) return;

            Font nativeCrimson = Resources.Load<Font>("Fonts/CrimsonPro-Medium");
            if (nativeCrimson == null)
            {
                nativeCrimson = Font.CreateDynamicFontFromOSFont(
                    new string[] { "Crimson Pro", "Constantia", "Times New Roman", "Segoe UI" }, 24);
            }
            helltakerFont = nativeCrimson;
            helltakerTitleFont = nativeCrimson;

            headerStyle = new GUIStyle(GUI.skin.box);
            if (helltakerTitleFont != null) headerStyle.font = helltakerTitleFont;
            headerStyle.fontSize = 22;
            headerStyle.fontStyle = FontStyle.Normal;
            headerStyle.normal.textColor = new Color(1f, 0.85f, 0.4f);
            headerStyle.alignment = TextAnchor.MiddleCenter;

            subHeaderStyle = new GUIStyle(GUI.skin.label);
            if (helltakerFont != null) subHeaderStyle.font = helltakerFont;
            subHeaderStyle.fontSize = 16;
            subHeaderStyle.fontStyle = FontStyle.Normal;
            subHeaderStyle.normal.textColor = Color.white;
            subHeaderStyle.alignment = TextAnchor.MiddleCenter;

            staminaStyle = new GUIStyle(GUI.skin.box);
            if (helltakerTitleFont != null) staminaStyle.font = helltakerTitleFont;
            staminaStyle.fontSize = 24;
            staminaStyle.fontStyle = FontStyle.Normal;
            staminaStyle.normal.textColor = Color.white;
            staminaStyle.alignment = TextAnchor.MiddleCenter;

            staminaRedStyle = new GUIStyle(staminaStyle);
            staminaRedStyle.normal.textColor = new Color(1f, 0.25f, 0.25f);

            dialogBoxStyle = new GUIStyle(GUI.skin.box);
            if (helltakerFont != null) dialogBoxStyle.font = helltakerFont;
            dialogBoxStyle.fontSize = 17;
            dialogBoxStyle.fontStyle = FontStyle.Normal;
            dialogBoxStyle.normal.textColor = Color.white;
            dialogBoxStyle.padding = new RectOffset(20, 20, 20, 20);

            bossTitleStyle = new GUIStyle(GUI.skin.label);
            if (helltakerTitleFont != null) bossTitleStyle.font = helltakerTitleFont;
            bossTitleStyle.fontSize = 26;
            bossTitleStyle.fontStyle = FontStyle.Normal;
            bossTitleStyle.normal.textColor = new Color(1f, 0.38f, 0.38f);

            bossSpeechStyle = new GUIStyle(GUI.skin.label);
            if (helltakerFont != null) bossSpeechStyle.font = helltakerFont;
            bossSpeechStyle.fontSize = 22;
            bossSpeechStyle.fontStyle = FontStyle.Normal;
            bossSpeechStyle.wordWrap = true;
            bossSpeechStyle.normal.textColor = new Color(0.98f, 0.98f, 1f);

            choiceButtonStyle = new GUIStyle(GUI.skin.label);
            if (helltakerFont != null) choiceButtonStyle.font = helltakerFont;
            choiceButtonStyle.fontSize = 20;
            choiceButtonStyle.fontStyle = FontStyle.Normal;
            choiceButtonStyle.alignment = TextAnchor.MiddleLeft;
            choiceButtonStyle.wordWrap = true;
            choiceButtonStyle.normal.textColor = Color.white;
            choiceButtonStyle.padding = new RectOffset(48, 48, 8, 8);

            winBoxStyle = new GUIStyle(GUI.skin.box);
            if (helltakerTitleFont != null) winBoxStyle.font = helltakerTitleFont;
            winBoxStyle.fontSize = 26;
            winBoxStyle.fontStyle = FontStyle.Normal;
            winBoxStyle.normal.textColor = new Color(1f, 0.85f, 0.3f);
            winBoxStyle.alignment = TextAnchor.MiddleCenter;

            gameOverBoxStyle = new GUIStyle(GUI.skin.box);
            if (helltakerTitleFont != null) gameOverBoxStyle.font = helltakerTitleFont;
            gameOverBoxStyle.fontSize = 26;
            gameOverBoxStyle.fontStyle = FontStyle.Normal;
            gameOverBoxStyle.normal.textColor = new Color(1f, 0.25f, 0.25f);
            gameOverBoxStyle.alignment = TextAnchor.MiddleCenter;

            sinMarkStyle = new GUIStyle(GUI.skin.box);
            if (helltakerFont != null) sinMarkStyle.font = helltakerFont;
            sinMarkStyle.fontSize = 15;
            sinMarkStyle.fontStyle = FontStyle.Normal;
            sinMarkStyle.normal.textColor = new Color(0.5f, 0.5f, 0.5f);
            sinMarkStyle.alignment = TextAnchor.MiddleCenter;

            activeSinMarkStyle = new GUIStyle(GUI.skin.box);
            if (helltakerFont != null) activeSinMarkStyle.font = helltakerFont;
            activeSinMarkStyle.fontSize = 15;
            activeSinMarkStyle.fontStyle = FontStyle.Normal;
            activeSinMarkStyle.normal.textColor = new Color(1f, 0.85f, 0.2f);
            activeSinMarkStyle.alignment = TextAnchor.MiddleCenter;

            toastStyle = new GUIStyle(GUI.skin.box);
            if (helltakerFont != null) toastStyle.font = helltakerFont;
            toastStyle.fontSize = 17;
            toastStyle.fontStyle = FontStyle.Normal;
            toastStyle.normal.textColor = new Color(1f, 0.9f, 0.3f);
            toastStyle.alignment = TextAnchor.MiddleCenter;

            crestBrushFont = helltakerTitleFont;

            crestNumberStyle = new GUIStyle(GUI.skin.label);
            if (crestBrushFont != null) crestNumberStyle.font = crestBrushFont;
            crestNumberStyle.fontSize = 74;
            crestNumberStyle.fontStyle = FontStyle.Normal;
            crestNumberStyle.normal.textColor = new Color(0.95f, 0.78f, 0.42f); // Warm golden editorial serif color
            crestNumberStyle.alignment = TextAnchor.MiddleCenter;

            staminaRedStyle = new GUIStyle(crestNumberStyle);
            staminaRedStyle.normal.textColor = new Color(1f, 0.25f, 0.2f);

            crestRomanStyle = new GUIStyle(crestNumberStyle);
            crestRomanStyle.fontSize = 78;
            crestRomanStyle.normal.textColor = new Color(0.98f, 0.92f, 0.78f); // Crisp ivory serif Roman numerals

            helltakerHintStyle = new GUIStyle(GUI.skin.label);
            if (helltakerFont != null) helltakerHintStyle.font = helltakerFont;
            helltakerHintStyle.fontSize = 19;
            helltakerHintStyle.fontStyle = FontStyle.Normal;
            helltakerHintStyle.normal.textColor = new Color(0.96f, 0.94f, 0.98f);
            helltakerHintStyle.alignment = TextAnchor.MiddleCenter;

            slothMarkLabelStyle = new GUIStyle(GUI.skin.label);
            if (helltakerFont != null) slothMarkLabelStyle.font = helltakerFont;
            slothMarkLabelStyle.fontSize = 14;
            slothMarkLabelStyle.fontStyle = FontStyle.Bold;
            slothMarkLabelStyle.normal.textColor = new Color(0.58f, 0.98f, 0.64f);
            slothMarkLabelStyle.alignment = TextAnchor.MiddleCenter;

            markRevealTitleStyle = new GUIStyle(GUI.skin.label);
            if (helltakerTitleFont != null) markRevealTitleStyle.font = helltakerTitleFont;
            else if (helltakerFont != null) markRevealTitleStyle.font = helltakerFont;
            markRevealTitleStyle.fontSize = 30;
            markRevealTitleStyle.fontStyle = FontStyle.Bold;
            markRevealTitleStyle.normal.textColor = new Color(0.55f, 0.98f, 0.62f);
            markRevealTitleStyle.alignment = TextAnchor.MiddleCenter;
            markRevealTitleStyle.wordWrap = true;

            markRevealSubStyle = new GUIStyle(GUI.skin.label);
            if (helltakerFont != null) markRevealSubStyle.font = helltakerFont;
            markRevealSubStyle.fontSize = 18;
            markRevealSubStyle.fontStyle = FontStyle.Normal;
            markRevealSubStyle.normal.textColor = new Color(0.92f, 0.95f, 0.90f);
            markRevealSubStyle.alignment = TextAnchor.MiddleCenter;
            markRevealSubStyle.wordWrap = true;
        }

        private void OnGUI()
        {
            InitStyles();

            if (showMarkReveal)
            {
                DrawMarkUnlockReveal(Screen.width, Screen.height);
                return;
            }

            // Hide entire normal gameplay HUD during dark death fade, Main Menu, or full-screen story cutscenes
            if (PlayerDeathEffect.IsActive
                || (GridManager.Instance != null && GridManager.Instance.Player != null && GridManager.Instance.Player.isDead)
                || (GameManager.Instance != null && (GameManager.Instance.CurrentState == GameState.Cutscene || GameManager.Instance.CurrentState == GameState.MainMenu)))
            {
                return;
            }

            float screenW = Screen.width;
            float screenH = Screen.height;

            bool isSinMachine = SinMachineBossManager.Instance != null && SinMachineBossManager.Instance.IsActive;
            if (!isSinMachine)
            {
                DrawHelltakerBorders(screenW, screenH);
            }
            // Bỏ toàn bộ DrawChapterBanner theo yêu cầu

            if (showLifeAdvice)
            {
                DrawLifeAdviceBox(screenW, screenH);
            }

            if (isCutsceneDialogueActive || (showDialogue && activeScenario != null))
            {
                DrawDialogueBox(screenW, screenH);
            }

            if (showPauseMenu)
            {
                DrawPauseMenu(screenW, screenH);
            }

            if (showGameOver)
            {
                DrawGameOverWindow(screenW, screenH);
            }

            if (showVictory)
            {
                DrawVictoryWindow(screenW, screenH);
            }

            // Bỏ toàn bộ hiển thị toast thành tựu Steam theo yêu cầu
            /*
            if (currentToast != null)
            {
                GUI.Box(new Rect(screenW - 420, 70, 400, 50), currentToast, toastStyle);
            }
            */
        }

        private void DrawHelltakerBorders(float screenW, float screenH)
        {
            var gm = GameManager.Instance;
            int currentTurns = gm != null ? gm.CurrentTurnsLeft : 23;
            bool isLow = currentTurns <= 3;

            // Khung HUD phong cách Sharp-Dressed Tamer (600x1142) sắc nét, xóa hoàn toàn khung clone cũ
            float frameH = screenH;
            float frameW = frameH * (600f / 1142f);

            GUIStyle numStyle = (isLow ? staminaRedStyle : crestNumberStyle) ?? GUI.skin.label;
            GUIStyle romStyle = crestRomanStyle ?? GUI.skin.label;
            GUIStyle hintStyle = helltakerHintStyle ?? GUI.skin.label;
            GUIStyle tagStyle = subHeaderStyle ?? GUI.skin.label;

            int scaledNumFontSize = Mathf.RoundToInt(68f * (frameH / 571f));
            int scaledRomFontSize = Mathf.RoundToInt(70f * (frameH / 571f));
            numStyle.fontSize = Mathf.Clamp(scaledNumFontSize, 26, 120);
            romStyle.fontSize = Mathf.Clamp(scaledRomFontSize, 28, 124);
            hintStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17f * (screenH / 720f)), 13, 28);

            int oldTagSize = tagStyle.fontSize;
            TextAnchor oldTagAlign = tagStyle.alignment;
            tagStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13f * (screenH / 720f)), 10, 22);
            tagStyle.alignment = TextAnchor.MiddleCenter;

            // 1. Left Tamer Crest with Turns remaining
            if (texFrameLeft != null)
            {
                Rect rectL = new Rect(0f, 0f, frameW, frameH);
                GUI.DrawTexture(rectL, texFrameLeft, ScaleMode.StretchToFill);

                float cx = rectL.x + (170f / 600f) * frameW;
                float cy = rectL.y + (920f / 1142f) * frameH;
                string turnsStr = currentTurns.ToString();
                Rect numRect = new Rect(cx - 110f, cy - 65f, 220f, 130f);

                DrawOutlinedLabel(numRect, turnsStr, numStyle, numStyle.normal.textColor, new Color(0.04f, 0.02f, 0.04f, 0.95f), 2.0f);

                float tagY = rectL.y + (1034f / 1142f) * frameH;
                DrawShadowedLabel(new Rect(cx - 90f, tagY - 14f, 180f, 28f), "LƯỢT ĐI", tagStyle, new Color(1f, 0.92f, 0.72f), Color.black, new Vector2(1, 1));
            }

            // 2. Right Tamer Crest with Level Roman Numeral
            if (texFrameRight != null)
            {
                Rect rectR = new Rect(screenW - frameW, 0f, frameW, frameH);
                GUI.DrawTexture(rectR, texFrameRight, ScaleMode.StretchToFill);

                float cx = rectR.x + (430f / 600f) * frameW;
                float cy = rectR.y + (920f / 1142f) * frameH;
                int currentLevelNum = (GameManager.Instance != null ? GameManager.Instance.CurrentLevelIndex : 0) + 1;
                string roman = GetLevelNumeral(currentLevelNum);
                Rect romRect = new Rect(cx - 110f, cy - 65f, 220f, 130f);

                DrawOutlinedLabel(romRect, roman, romStyle, romStyle.normal.textColor, new Color(0.04f, 0.02f, 0.04f, 0.95f), 2.0f);

                float tagY = rectR.y + (1034f / 1142f) * frameH;
                DrawShadowedLabel(new Rect(cx - 90f, tagY - 14f, 180f, 28f), "CẤP ĐỘ", tagStyle, new Color(1f, 0.92f, 0.72f), Color.black, new Vector2(1, 1));
            }

            tagStyle.fontSize = oldTagSize;
            tagStyle.alignment = oldTagAlign;

            // 3. Crisp Bottom Keybind Hints
            DrawShadowedLabel(new Rect(0, screenH - 38f, screenW, 30f), "• LIFE ADVICE [L or LB] •          • RESTART [R or RB] •", hintStyle, new Color(0.96f, 0.94f, 0.98f), Color.black, new Vector2(1.5f, 1.5f));
        }

        private string GetChapterNumeral(int chap) => GetLevelNumeral(chap);

        private string GetLevelNumeral(int lvl)
        {
            switch (lvl)
            {
                case 1: return "I";
                case 2: return "II";
                case 3: return "III";
                case 4: return "IV";
                case 5: return "V";
                case 6: return "VI";
                case 7: return "VII";
                case 8: return "VIII";
                case 9: return "IX";
                case 10: return "X";
                default: return lvl.ToString();
            }
        }

        private Texture2D GetThemedPopupPanel(int chapter)
        {
            if (chapter >= 3 && texPopupCrimson != null) return texPopupCrimson;
            if (chapter == 2 && texPopupDesert != null) return texPopupDesert;
            if (chapter == 1 && texPopupSwamp != null) return texPopupSwamp;
            return texPopupCrimson ?? texPausePanel;
        }

        private bool DrawThemedPopupButton(Rect rect, string label, Color textColor)
        {
            Vector2 mousePos = Event.current.mousePosition;
            bool hov = rect.Contains(mousePos);
            Texture2D btnTex = hov ? (texDialogueBtnActive ?? texDialogueBtn) : texDialogueBtn;
            Color prev = GUI.color;
            if (btnTex != null)
            {
                GUI.color = hov ? Color.white : new Color(0.86f, 0.84f, 0.90f, 0.90f);
                GUI.DrawTexture(rect, btnTex, ScaleMode.StretchToFill);
            }
            else if (texPauseWhite != null)
            {
                GUI.color = hov ? new Color(0.32f, 0.16f, 0.22f, 0.96f) : new Color(0.12f, 0.09f, 0.16f, 0.94f);
                GUI.DrawTexture(rect, texPauseWhite);
            }
            GUI.color = prev;

            int oldSz = choiceButtonStyle.fontSize;
            TextAnchor oldAl = choiceButtonStyle.alignment;
            RectOffset oldPad = choiceButtonStyle.padding;
            choiceButtonStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(rect.height * 0.42f), 14, 22);
            choiceButtonStyle.alignment = TextAnchor.MiddleCenter;
            choiceButtonStyle.padding = new RectOffset(8, 8, 0, 0);
            try
            {
                DrawShadowedLabel(rect, label, choiceButtonStyle, hov ? new Color(1f, 0.96f, 0.78f) : textColor, new Color(0f, 0f, 0f, 0.95f), new Vector2(1.5f, 1.5f));
            }
            finally
            {
                choiceButtonStyle.fontSize = oldSz;
                choiceButtonStyle.alignment = oldAl;
                choiceButtonStyle.padding = oldPad;
            }

            return GUI.Button(rect, "", GUIStyle.none);
        }

        private void DrawLifeAdviceBox(float screenW, float screenH)
        {
            float uiScale = Mathf.Clamp(screenH / 720f, 0.78f, 1.4f);
            float w = Mathf.Min(780f * uiScale, screenW - 36f);
            float h = Mathf.Min(370f * uiScale, screenH - 48f);
            float x = (screenW - w) * 0.5f;
            float y = (screenH - h) * 0.5f;

            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.015f, 0.012f, 0.028f, 0.78f);
                GUI.DrawTexture(new Rect(0f, 0f, screenW, screenH), texPauseWhite);
                GUI.color = Color.white;
            }

            int lvl = GameManager.Instance != null ? GameManager.Instance.CurrentLevelIndex : 0;
            int chapter = GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : ((lvl / 3) + 1);
            Texture2D panelTex = GetThemedPopupPanel(chapter);
            if (panelTex != null)
            {
                GUI.DrawTexture(new Rect(x, y, w, h), panelTex, ScaleMode.StretchToFill);
            }
            else
            {
                GUI.Box(new Rect(x, y, w, h), "", dialogBoxStyle);
            }

            Color titleCol = (chapter >= 2) ? new Color(1.0f, 0.78f, 0.34f) : new Color(0.68f, 0.94f, 0.56f);
            string title = $"• LỜI KHUYÊN SINH TỒN (LIFE ADVICE) — CHƯƠNG {GetChapterNumeral(chapter)} •";
            int oldTitleSz = bossTitleStyle.fontSize;
            TextAnchor oldTitleAl = bossTitleStyle.alignment;
            bossTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(20f * uiScale), 15, 28);
            bossTitleStyle.alignment = TextAnchor.MiddleCenter;
            DrawShadowedLabel(new Rect(x + 28f, y + 20f * uiScale, w - 56f, 34f * uiScale), title, bossTitleStyle, titleCol, Color.black, new Vector2(1.5f, 1.5f));
            bossTitleStyle.fontSize = oldTitleSz;
            bossTitleStyle.alignment = oldTitleAl;

            Texture2D port;
            if (lvl >= 9) port = texPortraitBehemothDisappointed ?? texPortraitBehemoth ?? texPortraitImphero;
            else if (lvl >= 7) port = texPortraitImphero ?? texPortraitMammon;
            else if (lvl >= 5) port = texPortraitMammon ?? texPortraitImper;
            else if (lvl >= 3) port = texPortraitImper ?? texPortraitBelphegor;
            else port = texPortraitBelphegorDisappointed ?? texPortraitBelphegorSad ?? texPortraitBelphegor;

            float textX = x + 36f * uiScale;
            float textW = w - 72f * uiScale;
            if (port != null)
            {
                float pw = 132f * uiScale;
                float ph = 186f * uiScale;
                GUI.DrawTexture(new Rect(x + 32f * uiScale, y + 72f * uiScale, pw, ph), port, ScaleMode.ScaleToFit);
                textX = x + 32f * uiScale + pw + 18f * uiScale;
                textW = (x + w - 36f * uiScale) - textX;
            }

            string advice = "";
            switch (lvl)
            {
                case 0:
                    advice = "Belphegor ngáp dài:\n\"Ngươi cứ đâm đầu vào vách đá làm gì thế hả? Đá tảng đá sang phải để mở lối đi, và sút bay quái xương vào vách tường để dọn đường nhanh nhất. Nhớ để ý số bước chân ở góc trái đấy!\"";
                    break;
                case 1:
                    advice = "Belphegor thở dài:\n\"Coi chừng bẫy gai dưới chân ngươi kìa! Cứ mỗi 2 bước chân của ngươi là bẫy gai sẽ chu kỳ bật lên hoặc thụt xuống. Canh bước đi sao cho lúc bước qua gai là lúc chúng đang thụt xuống, kẻo bị trừ tận 2 lượt đi!\"";
                    break;
                case 2:
                    advice = "Belphegor ngái ngủ nhắc nhở:\n\"Cổng đá phía trước khóa chặt rồi. Muốn gặp ta thì phải đi men qua bên trái nhặt chiếc Chìa Khóa Vàng trước! Có chìa khóa rồi thì chạm nhẹ vào cổng đá là nó vỡ tung ra thôi... Mau lên ta buồn ngủ lắm rồi.\"";
                    break;
                case 3:
                    advice = "Imper cười khẩy:\n\"Vàng bạc không tự mở cửa đâu anh bạn! Canh nhịp gai vàng mà nhặt Chìa Khóa ở rìa cát dưới trước, đẩy đá dọn lối lên cửa khóa — và đừng hòng phí một bước chân nào trước mặt ta!\"";
                    break;
                case 4:
                    advice = "Imper khoanh tay:\n\"Không có ta canh nữa đâu, nhưng mê cung gai phía trước không dễ xơi! Đẩy đá xuống đúng rãnh, vòng qua cánh trái đoạt Chìa Khóa Vàng rồi quay lại mở cổng cổ để sang chặng kế tiếp.\"";
                    break;
                case 5:
                    advice = "Mammon khẽ xoay đồng tiền cổ:\n\"Hẻm núi này thử thách đúng bản lĩnh kẻ săn kho báu! Đẩy hàng đá trên để đoạt Chìa Khóa Vàng, canh nhịp bẫy gai bên trái và dọn quái xương mở lối tới Đá Khóa trước khi diện kiến ta nhé.\"";
                    break;
                case 6:
                    advice = "Bình Nguyên Tro Bụi:\n\"Cẩn thận lũ Quái Xương Cuồng Nộ và bẫy chông lưu huỳnh tự cháy! Vòng qua cánh trái đoạt Chìa Khóa rồi mở Đá Khóa dung nham dẫn xuống mũi tên núi lửa cuối bình nguyên.\"";
                    break;
                case 7:
                    advice = "Imphero gõ nhẹ cây bút máy:\n\"Đúng chuẩn 12 bước trước ngai vàng thôi! Đừng dại đấm thẳng xuyên qua cả 9 tên quái xương—hãy rẽ sang hành lang bên, tiến thẳng 9 bước lên đầu hàng rồi đá văng tên dẫn đầu để bước tới trước mặt tôi.\"";
                    break;
                case 8:
                    advice = "Imphero nhắc nhanh trước Cánh Cổng Phẫn Nộ:\n\"Vòng từ cánh trái xuyên qua sảnh dưới để sang hốc bên phải đoạt Chìa Khóa Vàng, rồi quay lại hành lang giữa dọn đá, canh nhịp gai lửa để mở Đá Khóa ngay trước Cổng Sừng!\"";
                    break;
                case 9:
                    advice = "Cỗ Máy Phẫn Nộ (Behemoth):\n\"Dùng WASD / Mũi tên di chuyển tự do trên cầu sắt để né tia báo trước khi xích đập xuống và đừng để gai đầu/cuối cầu kẹp phải. Bạn có 4 ngọn lửa sinh mạng phía dưới—khi cặp Xích Neo xuất hiện ở cuối mỗi Phase, hãy tiến sát và đá nát chúng để sang màn kế tiếp!\"";
                    break;
                default:
                    advice = "Belphegor: \"Hãy kiên nhẫn tính toán từng bước đi, đẩy đá dọn đường và không lãng phí lượt bước nào!\"";
                    break;
            }

            int oldAdviceSize = bossSpeechStyle.fontSize;
            TextAnchor oldAdviceAlign = bossSpeechStyle.alignment;
            bossSpeechStyle.fontSize = 18;
            bossSpeechStyle.alignment = TextAnchor.UpperLeft;
            try
            {
                float adviceAvailH = h - 135f;
                List<WrappedTextLine> adviceLines = UIWrappedTextUtility.WrapText(advice, bossSpeechStyle, textW);
                float adviceLineStep = Mathf.CeilToInt(bossSpeechStyle.fontSize * 1.36f);
                if (UIWrappedTextUtility.MeasureBlockHeight(adviceLines, adviceLineStep) > adviceAvailH)
                {
                    bossSpeechStyle.fontSize = 16;
                    adviceLines = UIWrappedTextUtility.WrapText(advice, bossSpeechStyle, textW);
                    adviceLineStep = Mathf.CeilToInt(bossSpeechStyle.fontSize * 1.34f);
                }
                UIWrappedTextUtility.DrawWrappedLines(
                    new Rect(textX, y + 64f, textW, adviceAvailH),
                    adviceLines,
                    adviceLineStep,
                    bossSpeechStyle,
                    new Color(0.98f, 0.98f, 1f),
                    new Color(0f, 0f, 0f, 0.90f),
                    new Vector2(1.5f, 1.5f));
            }
            finally
            {
                bossSpeechStyle.fontSize = oldAdviceSize;
                bossSpeechStyle.alignment = oldAdviceAlign;
            }

            float btnGap = 16f * uiScale;
            float leftBtnW = Mathf.Clamp(235f * uiScale, 170f, w * 0.42f);
            float rightBtnW = Mathf.Clamp(250f * uiScale, 180f, w * 0.44f);
            float totalBtnW = leftBtnW + rightBtnW + btnGap;
            float btnLeftX = x + (w - totalBtnW) * 0.5f;
            float btnRowY = y + h - 68f * uiScale;
            float btnRowH = 44f * uiScale;

            if (DrawThemedPopupButton(new Rect(btnLeftX, btnRowY, leftBtnW, btnRowH), "ĐÃ HIỂU [L / SPACE]", Color.white))
            {
                showLifeAdvice = false;
                AudioManager.Instance?.PlayUIClick();
            }

            if (DrawThemedPopupButton(new Rect(btnLeftX + leftBtnW + btnGap, btnRowY, rightBtnW, btnRowH), "TÌM CHÚT BÌNH YÊN", new Color(1.0f, 0.72f, 0.72f)))
            {
                showLifeAdvice = false;
                AchievementManager.Instance?.RecordLifeAdvicePeace();
                AudioManager.Instance?.PlayDialogueBadEnd();
                if (SinMachineBossManager.Instance != null && SinMachineBossManager.Instance.IsActive)
                {
                    SinMachineBossManager.Instance.RestartCurrentPhase();
                }
                else if (GridManager.Instance != null && GridManager.Instance.Player != null && !GridManager.Instance.Player.isDead)
                {
                    GridManager.Instance.Player.Die(PlayerController.DeathType.SmittenByBoss);
                }
                else
                {
                    GameManager.Instance?.InstantReset();
                }
            }
        }

        private void DrawTopHUD(float screenW)
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentLevelData != null && gm.CurrentLevelData.levelCode == "CH01")
            {
                return;
            }

            int currentTurns = gm != null ? gm.CurrentTurnsLeft : 24;
            int maxTurns = (gm != null && gm.CurrentLevelData != null) ? gm.CurrentLevelData.maxTurns : 24;
            string levelTitle = (gm != null && gm.CurrentLevelData != null) ? $"{gm.CurrentLevelData.levelCode} • {gm.CurrentLevelData.levelName}" : "L01 • Bậc Cửa Hoang Tàn";

            bool isLow = currentTurns <= 3;
            string staminaText = (currentTurns <= 0) ? $"HẾT LƯỢT: 0 / {maxTurns}" : $"THỂ LỰC: {currentTurns} / {maxTurns}";
            GUI.Box(new Rect(20, 15, 230, 52), staminaText, isLow ? staminaRedStyle : staminaStyle);

            if (texSkull != null)
            {
                GUI.DrawTexture(new Rect(28, 20, 42, 42), texSkull, ScaleMode.ScaleToFit);
            }

            int par = (gm != null && gm.CurrentLevelData != null) ? gm.CurrentLevelData.parMoves : 8;
            GUI.Box(new Rect((screenW - 420) * 0.5f, 15, 420, 40), levelTitle, headerStyle);
            GUI.Label(new Rect((screenW - 420) * 0.5f, 55, 420, 20), $"Mục tiêu Par: {par} bước", subHeaderStyle);

            if (GUI.Button(new Rect(screenW - 220, 15, 200, 52), "[PHÍM 'R'] HỒI ĐẦY THỂ LỰC"))
            {
                GameManager.Instance?.InstantReset();
            }
        }

        /// <summary>
        /// Shows a centered celebratory overlay when a Sin Mark is earned from a Boss.
        /// </summary>
        public void ShowMarkUnlockReveal(SinType sin, string title, string subtitle)
        {
            markRevealSin = sin;
            markRevealTitle = title;
            markRevealSubtitle = subtitle;
            markRevealStartTime = Time.unscaledTime;
            showMarkReveal = true;
        }

        /// <summary>
        /// Dismisses the Sin Mark unlock overlay.
        /// </summary>
        public void HideMarkUnlockReveal()
        {
            showMarkReveal = false;
        }

        private Texture2D GetMarkTexture(SinType sin)
        {
            if (sin == SinType.Sloth) return texMarkSlothBear;
            if (sin == SinType.Greed) return texMarkGreedFox;
            if (sin == SinType.Wrath) return texMarkWrathDragon;
            return null;
        }

        private Texture2D GetMark3DTexture(SinType sin)
        {
            if (sin == SinType.Sloth) return texMarkSloth3D ?? texMarkSlothBear;
            if (sin == SinType.Greed) return texMarkGreed3D ?? texMarkGreedFox;
            if (sin == SinType.Wrath) return texMarkWrath3D ?? texMarkWrathDragon;
            return GetMarkTexture(sin);
        }

        private Texture2D GetChapterBackdropForSin(SinType sin)
        {
            if (sin == SinType.Sloth) return texDialogueBGSwamp ?? texDialogueBG;
            if (sin == SinType.Greed) return texDialogueBGDesert ?? texDialogueBG;
            if (sin == SinType.Wrath) return texDialogueBGWrath ?? texDialogueBG;
            return texDialogueBG;
        }

        private void DrawMarkUnlockReveal(float screenW, float screenH)
        {
            Color prevColor = GUI.color;
            float elapsed = Mathf.Max(0f, Time.unscaledTime - markRevealStartTime);
            float pop = Mathf.Clamp01(elapsed / 0.28f);
            float easeOut = 1f - Mathf.Pow(1f - pop, 3f);
            float slabScale = Mathf.Lerp(0.86f, 1.00f, easeOut);
            float uiScale = Mathf.Clamp(screenH / 720f, 0.85f, 1.45f);

            float stageH = Mathf.Round(screenH * 0.675f);
            float bandY = stageH;
            float bandH = screenH - stageH;
            float cx = screenW * 0.5f;

            // 1. Deep Helltaker obsidian-navy full-screen backing (#02021B)
            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.010f, 0.010f, 0.070f, 0.98f);
                GUI.DrawTexture(new Rect(0f, 0f, screenW, screenH), texPauseWhite);
            }

            // 2. Top stage with chapter-themed backdrop (matches Helltaker Ancient Inscription view)
            Texture2D chapBg = GetChapterBackdropForSin(markRevealSin);
            if (chapBg != null)
            {
                GUI.color = new Color(0.96f, 0.94f, 0.96f, easeOut);
                GUI.DrawTexture(new Rect(0f, 0f, screenW, stageH), chapBg, ScaleMode.ScaleAndCrop);
            }

            // 3. Bold floating 3D embossed stone relic slab centered in the stage (no popup box)
            Texture2D slabTex = GetMark3DTexture(markRevealSin);
            if (slabTex != null)
            {
                float floatBob = Mathf.Sin(elapsed * 2.4f) * 5.0f * uiScale;
                float aspect = slabTex.width / Mathf.Max(1f, (float)slabTex.height);
                float maxH = stageH * 0.80f * slabScale;
                float maxW = screenW * 0.80f * slabScale;
                float drawH = maxH;
                float drawW = drawH * aspect;
                if (drawW > maxW)
                {
                    drawW = maxW;
                    drawH = drawW / Mathf.Max(0.1f, aspect);
                }
                Rect slabRect = new Rect(cx - drawW * 0.5f, stageH * 0.50f - drawH * 0.5f + floatBob, drawW, drawH);
                GUI.color = new Color(1f, 1f, 1f, easeOut);
                GUI.DrawTexture(slabRect, slabTex, ScaleMode.ScaleToFit);
            }

            // 4. Bottom full-width deep obsidian-navy dialogue band
            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.010f, 0.010f, 0.070f, 1f);
                GUI.DrawTexture(new Rect(0f, bandY, screenW, bandH), texPauseWhite);
            }

            // Subtle celebratory light ray behind title right on reveal
            float titleCenterY = bandY + bandH * 0.16f;
            if (texDialogueSuccessRays != null && elapsed < 0.75f)
            {
                float rayFade = 1f - Mathf.Clamp01((elapsed - 0.10f) / 0.65f);
                float rayW = Mathf.Min(720f * uiScale, screenW * 0.85f);
                float rayH = 42f * uiScale;
                GUI.color = new Color(1f, 0.88f, 0.68f, rayFade);
                GUI.DrawTexture(new Rect(cx - rayW * 0.5f, titleCenterY - rayH * 0.5f, rayW, rayH), texDialogueSuccessRays, ScaleMode.ScaleToFit);
            }

            GUI.color = new Color(1f, 1f, 1f, easeOut);
            markRevealTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(25f * uiScale), 18, 36);
            markRevealSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(19f * uiScale), 14, 28);
            DrawOutlinedLabel(
                new Rect(screenW * 0.08f, titleCenterY - 22f * uiScale, screenW * 0.84f, 44f * uiScale),
                $"• {markRevealTitle} •",
                markRevealTitleStyle,
                new Color(0.92f, 0.36f, 0.36f, easeOut),
                Color.black,
                1.6f);

            DrawOutlinedLabel(
                new Rect(screenW * 0.10f, bandY + bandH * 0.36f, screenW * 0.80f, bandH * 0.30f),
                markRevealSubtitle,
                markRevealSubStyle,
                new Color(0.97f, 0.96f, 0.99f, easeOut),
                Color.black,
                1.3f);

            // Animated red < • > booper centered at bottom
            if (texDialogueBooper != null)
            {
                float bob = 3.0f * uiScale * Mathf.Sin(elapsed * 6f);
                float bw = 54f * uiScale;
                float bh = 28f * uiScale;
                GUI.color = new Color(1f, 1f, 1f, (0.65f + 0.35f * Mathf.Sin(elapsed * 5f)) * easeOut);
                GUI.DrawTexture(new Rect(cx - bw * 0.5f, bandY + bandH * 0.76f + bob, bw, bh), texDialogueBooper, ScaleMode.ScaleToFit);
            }
            GUI.color = prevColor;
        }

        private void DrawBottomBar(float screenW, float screenH)
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentLevelData != null && gm.CurrentLevelData.levelCode == "CH01")
            {
                return;
            }

            string[] markNames = { "[LƯỜI]", "[ĂN]", "[KỴ]", "[NỘ]", "[DỤC]", "[LAM]", "[NGẠO]" };
            float slotW = 78f;
            float gap = 6f;
            float barW = 7 * (slotW + gap) - gap;
            float startX = (screenW - barW) * 0.5f;
            float barY = screenH - 76f;

            for (int i = 0; i < 7; i++)
            {
                bool unlocked = SinMarkManager.Instance != null && SinMarkManager.Instance.HasMark((SinType)i);
                Rect slotRect = new Rect(startX + i * (slotW + gap), barY, slotW, 34f);

                Texture2D markIcon = unlocked ? GetMarkTexture((SinType)i) : null;
                if (unlocked && markIcon != null)
                {
                    Color prevColor = GUI.color;
                    if (texPauseWhite != null)
                    {
                        GUI.color = (i == 5) ? new Color(0.96f, 0.72f, 0.24f, 0.95f) : new Color(0.86f, 0.68f, 0.30f, 0.95f);
                        GUI.DrawTexture(slotRect, texPauseWhite);
                        GUI.color = new Color(0.05f, 0.04f, 0.08f, 0.96f);
                        GUI.DrawTexture(new Rect(slotRect.x + 1.5f, slotRect.y + 1.5f, slotRect.width - 3f, slotRect.height - 3f), texPauseWhite);
                        GUI.color = Color.white;
                    }
                    else
                    {
                        GUI.Box(slotRect, "", activeSinMarkStyle);
                    }

                    GUI.DrawTexture(new Rect(slotRect.x + 4f, slotRect.y + 3f, 28f, 28f), markIcon, ScaleMode.ScaleToFit);
                    string shortLbl = (i == 5) ? "THAM" : (i == 3 ? "NỘ" : "LƯỜI");
                    GUI.Label(new Rect(slotRect.x + 30f, slotRect.y, slotRect.width - 32f, slotRect.height), shortLbl, slothMarkLabelStyle);
                    GUI.color = prevColor;
                }
                else
                {
                    GUI.Box(slotRect, markNames[i], unlocked ? activeSinMarkStyle : sinMarkStyle);
                }
            }

            string hint = "[WASD / Mũi tên]: Di chuyển & Đá    [R]: Reset    [L]: Lời khuyên    [ESC]: Tạm dừng / Skip    [1, 2, 3]: Chọn thoại";
            GUI.Label(new Rect(0, screenH - 35f, screenW, 25f), hint, subHeaderStyle);
        }

        private static void SetAllTextColors(GUIStyle style, Color c)
        {
            style.normal.textColor = c;
            style.hover.textColor = c;
            style.active.textColor = c;
            style.focused.textColor = c;
        }

        private void DrawShadowedLabel(Rect rect, string text, GUIStyle style, Color textColor, Color shadowColor, Vector2 offset)
        {
            Color oldN = style.normal.textColor;
            Color oldH = style.hover.textColor;
            Color oldA = style.active.textColor;
            Color oldF = style.focused.textColor;

            SetAllTextColors(style, shadowColor);
            GUI.Label(new Rect(rect.x + offset.x, rect.y + offset.y, rect.width, rect.height), text, style);
            SetAllTextColors(style, textColor);
            GUI.Label(rect, text, style);

            style.normal.textColor = oldN;
            style.hover.textColor = oldH;
            style.active.textColor = oldA;
            style.focused.textColor = oldF;
        }

        private void DrawOutlinedLabel(Rect rect, string text, GUIStyle style, Color textColor, Color outlineColor, float thickness = 1.5f)
        {
            Color oldN = style.normal.textColor;
            Color oldH = style.hover.textColor;
            Color oldA = style.active.textColor;
            Color oldF = style.focused.textColor;

            SetAllTextColors(style, outlineColor);

            GUI.Label(new Rect(rect.x - thickness, rect.y, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x + thickness, rect.y, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x, rect.y - thickness, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x, rect.y + thickness, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x - thickness, rect.y - thickness, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x + thickness, rect.y - thickness, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x - thickness, rect.y + thickness, rect.width, rect.height), text, style);
            GUI.Label(new Rect(rect.x + thickness, rect.y + thickness, rect.width, rect.height), text, style);

            SetAllTextColors(style, textColor);
            GUI.Label(rect, text, style);

            style.normal.textColor = oldN;
            style.hover.textColor = oldH;
            style.active.textColor = oldA;
            style.focused.textColor = oldF;
        }

        private Texture2D GetBossDialogueBG(SinType sinType)
        {
            switch (sinType)
            {
                case SinType.Sloth:
                    return texDialogueBGSwamp ?? texDialogueBG;
                case SinType.Greed:
                    return texDialogueBGDesert ?? texDialogueBG;
                case SinType.Wrath:
                    return texDialogueBGWrath ?? texDialogueBG;
                default:
                    return texDialogueBG;
            }
        }

        private Color GetBossTitleColor(SinType sinType)
        {
            switch (sinType)
            {
                case SinType.Sloth:
                    return new Color(0.68f, 0.94f, 0.56f); // Xanh rêu ngái ngủ dịu mắt (Belphegor)
                case SinType.Greed:
                    return new Color(1.0f, 0.72f, 0.28f); // Vàng hổ phách sa mạc (Mammon/Imper)
                case SinType.Wrath:
                    return new Color(1.0f, 0.32f, 0.34f); // Đỏ rực phẫn nộ (Behemoth/Imphero)
                default:
                    return new Color(1f, 0.38f, 0.38f);
            }
        }

        private Color GetSpeakerTitleColor(string speakerId)
        {
            switch ((speakerId ?? "").ToLowerInvariant())
            {
                case "belphegor": return new Color(0.68f, 0.94f, 0.56f);
                case "mammon":
                case "imper": return new Color(1.0f, 0.76f, 0.30f);
                case "sin": return new Color(0.92f, 0.92f, 0.98f);
                default: return new Color(1f, 0.32f, 0.34f);
            }
        }

        private Texture2D GetPortraitBySpeaker(string speakerId)
        {
            switch ((speakerId ?? "").ToLowerInvariant())
            {
                case "belphegor":
                    return ResolveEmotionPortrait(texPortraitBelphegorSad ?? texPortraitBelphegor, texPortraitBelphegorHappy, texPortraitBelphegorDisappointed, texPortraitBelphegorAngry, texPortraitBelphegorSad);
                case "mammon":
                    return ResolveEmotionPortrait(texPortraitMammon, texPortraitMammonHappy, texPortraitMammonDisappointed, texPortraitMammonAngry);
                case "imper":
                    return ResolveEmotionPortrait(texPortraitImper, texPortraitImperHappy, texPortraitImperDisappointed, texPortraitImperAngry);
                case "imphero":
                    return ResolveEmotionPortrait(texPortraitImphero, texPortraitImpheroHappy, texPortraitImpheroDisappointed, texPortraitImpheroAngry);
                case "behemoth":
                    return ResolveEmotionPortrait(texPortraitBehemoth, texPortraitBehemothHappy, texPortraitBehemothDisappointed, texPortraitBehemothAngry);
                case "sin":
                    return texPortraitSin ?? texPortraitBehemoth;
                default:
                    return ResolveEmotionPortrait(texPortraitBehemoth, texPortraitBehemothHappy, texPortraitBehemothDisappointed, texPortraitBehemothAngry) ?? texPortraitLucifer;
            }
        }

        public void ShowCutsceneDialogue(List<CutsceneDialogueLine> lines, System.Action onComplete)
        {
            if (lines == null || lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }
            cutsceneLines = lines;
            cutsceneLineIndex = 0;
            onCutsceneDialogueComplete = onComplete;
            isCutsceneDialogueActive = true;
            ApplyCutsceneLine(cutsceneLines[0]);
        }

        private void ApplyCutsceneLine(CutsceneDialogueLine line)
        {
            if (line == null) return;
            currentBossEmotion = line.emotion;
            portraitPopTime = Time.unscaledTime;
            cutsceneLineShownTime = Time.unscaledTime;
            StartTypewriter(line.dialogueText ?? "");

            if (!string.IsNullOrEmpty(line.sfxHook))
            {
                switch (line.sfxHook)
                {
                    case "intro": AudioManager.Instance?.PlayJudgementIntro(); break;
                    case "land": AudioManager.Instance?.PlayJudgementLand(); break;
                    case "machine_start": AudioManager.Instance?.PlayMachineStart(); break;
                    case "bind": AudioManager.Instance?.PlayJudgementBind(); break;
                    case "spell": AudioManager.Instance?.PlayJudgementSpell(); break;
                }
            }
            if (line.screenShake)
            {
                CameraShake.Instance?.Shake(0.32f, 0.24f);
            }
        }

        private void AdvanceCutsceneDialogue()
        {
            if (!isCutsceneDialogueActive) return;
            cutsceneLineIndex++;
            if (cutsceneLines == null || cutsceneLineIndex >= cutsceneLines.Count)
            {
                isCutsceneDialogueActive = false;
                var cb = onCutsceneDialogueComplete;
                onCutsceneDialogueComplete = null;
                cutsceneLines = null;
                cb?.Invoke();
                return;
            }
            ApplyCutsceneLine(cutsceneLines[cutsceneLineIndex]);
        }

        private Texture2D texDialogueDivider;

        private void DrawDialogueBox(float screenW, float screenH)
        {
            // Thiết kế hội thoại 1:1 theo Helltaker: Dải bối cảnh trên + Nền đen tuyền + Chữ tách dòng chống chồng chữ + Khung chọn filigree & Banner SUCCESS
            if (texDimOverlay == null)
            {
                texDimOverlay = new Texture2D(1, 1);
                texDimOverlay.SetPixel(0, 0, new Color(0.015f, 0.010f, 0.025f, 0.995f));
                texDimOverlay.Apply();
            }
            if (texDialogueDivider == null)
            {
                texDialogueDivider = new Texture2D(1, 1);
                texDialogueDivider.SetPixel(0, 0, Color.white);
                texDialogueDivider.Apply();
            }

            // 1. Nền tối điện ảnh bao phủ toàn màn hình
            GUI.DrawTexture(new Rect(0f, 0f, screenW, screenH), texDimOverlay);

            float uiScale = Mathf.Clamp(screenH / 720f, 0.72f, 1.5f);

            CutsceneDialogueLine activeCutsceneLine = (isCutsceneDialogueActive && cutsceneLines != null && cutsceneLineIndex < cutsceneLines.Count)
                ? cutsceneLines[cutsceneLineIndex]
                : null;

            // 2. Dải bối cảnh chủ đề Boss cố định ở nửa trên
            float bandY = screenH * 0.09f;
            float bandH = screenH * 0.435f;

            SinType activeSinType = activeCutsceneLine != null ? SinType.Wrath : activeScenario.sinType;
            Texture2D themedBg = activeCutsceneLine != null ? (texDialogueBGWrath ?? texDialogueBG) : GetBossDialogueBG(activeSinType);
            if (themedBg != null)
            {
                GUI.DrawTexture(new Rect(0f, bandY, screenW, bandH), themedBg, ScaleMode.ScaleAndCrop);
            }

            // 3. Chân dung Boss đứng chính giữa với nhịp nhún bật nhẹ khi xuất hiện / đổi cảm xúc
            Texture2D portrait = activeCutsceneLine != null
                ? GetPortraitBySpeaker(activeCutsceneLine.speakerId)
                : GetBossPortrait(activeScenario.sinType);
            if (portrait != null)
            {
                float hopAge = Time.unscaledTime - portraitPopTime;
                float hopOffset = 0f;
                float hopScale = 1f;
                if (hopAge >= 0f && hopAge < 0.22f)
                {
                    float u = hopAge / 0.22f;
                    hopOffset = -14f * uiScale * Mathf.Sin(u * Mathf.PI);
                    hopScale = 1f + 0.035f * Mathf.Sin(u * Mathf.PI);
                }

                float portH = bandH * 1.12f * hopScale;
                float aspect = portrait.width / (float)Mathf.Max(1, portrait.height);
                float portW = portH * aspect;
                float portX = (screenW - portW) * 0.5f;
                float portY = bandY + bandH - portH + hopOffset;
                GUI.DrawTexture(new Rect(portX, portY, portW, portH), portrait, ScaleMode.ScaleToFit);
            }

            // 4. Khung hội thoại đen tuyền cố định bên dưới cắt gọn phần chân dải bối cảnh
            float deckY = bandY + bandH;
            float deckH = screenH - deckY;
            GUI.DrawTexture(new Rect(0f, deckY, screenW, deckH), texDimOverlay);

            Color accentColor = activeCutsceneLine != null
                ? GetSpeakerTitleColor(activeCutsceneLine.speakerId)
                : GetBossTitleColor(activeScenario.sinType);
            Color prevCol = GUI.color;

            float contentW = Mathf.Min(1100f * uiScale, screenW - 56f);
            float contentX = (screenW - contentW) * 0.5f;

            TextAnchor oldTitleAlign = bossTitleStyle.alignment;
            int oldTitleSize = bossTitleStyle.fontSize;
            bool oldTitleWrap = bossTitleStyle.wordWrap;
            RectOffset oldTitlePad = bossTitleStyle.padding;

            TextAnchor oldSpeechAlign = bossSpeechStyle.alignment;
            int oldSpeechSize = bossSpeechStyle.fontSize;
            bool oldSpeechWrap = bossSpeechStyle.wordWrap;
            RectOffset oldSpeechPad = bossSpeechStyle.padding;

            TextAnchor oldChoiceAlign = choiceButtonStyle.alignment;
            int oldChoiceSize = choiceButtonStyle.fontSize;
            bool oldChoiceWrap = choiceButtonStyle.wordWrap;
            RectOffset oldChoicePad = choiceButtonStyle.padding;

            try
            {
                bossTitleStyle.alignment = TextAnchor.MiddleCenter;
                bossSpeechStyle.alignment = TextAnchor.UpperCenter;
                choiceButtonStyle.alignment = TextAnchor.MiddleCenter;

                bool hasOutcome = activeCutsceneLine == null && !string.IsNullOrEmpty(dialogueOutcomeMsg);
                List<DialogueChoice> choices = (activeCutsceneLine != null || hasOutcome) ? null : GetActiveDialogueChoices();
                int cnt = choices != null ? choices.Count : 0;

                float btnW = Mathf.Min(1020f * uiScale, screenW - 48f);
                float btnX = (screenW - btnW) * 0.5f;
                float hPad = Mathf.Clamp(Mathf.RoundToInt(btnW * 0.082f), 42, 86);
                float choiceTextW = Mathf.Max(200f, btnW - hPad * 2f);

                string titleStr = activeCutsceneLine != null
                    ? $"• {activeCutsceneLine.speakerName.ToUpper()} — {activeCutsceneLine.speakerTitle} •"
                    : $"• {activeScenario.bossName.ToUpper()} — {activeScenario.bossTitle} •";
                string speechLayoutSource = !string.IsNullOrEmpty(fullDialogueText)
                    ? fullDialogueText
                    : (activeCutsceneLine != null ? activeCutsceneLine.dialogueText : (activeStage != null ? activeStage.bossDialogue : activeScenario.bossOpeningDialogue));

                float fit = 1.0f;
                float topMargin = 10f * uiScale;
                float gapTitleSpeech = 6f * uiScale;
                float gapSpeechBottom = 12f * uiScale;
                float btnGap = 8f * uiScale;
                float titleLineStep = 30f;
                float speechLineStep = 28f;
                float choiceLineStep = 24f;
                float titleBlockH = 30f;
                float speechBlockH = 60f;
                List<WrappedTextLine> titleLines = null;
                List<WrappedTextLine> speechLines = null;
                List<List<WrappedTextLine>> choiceWrapped = new List<List<WrappedTextLine>>();
                List<float> choiceHeights = new List<float>();

                for (int iter = 0; iter < 8; iter++)
                {
                    bossTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(23.5f * uiScale * fit), 14, 34);
                    bossSpeechStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(19.5f * uiScale * fit), 13, 30);
                    choiceButtonStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17.5f * uiScale * fit), 12, 27);

                    titleLineStep = Mathf.CeilToInt(bossTitleStyle.fontSize * 1.34f);
                    speechLineStep = Mathf.CeilToInt(bossSpeechStyle.fontSize * 1.40f);
                    choiceLineStep = Mathf.CeilToInt(choiceButtonStyle.fontSize * 1.34f);

                    topMargin = 10f * uiScale * fit;
                    gapTitleSpeech = 6f * uiScale * fit;
                    gapSpeechBottom = 12f * uiScale * fit;
                    btnGap = 8f * uiScale * fit;

                    titleLines = UIWrappedTextUtility.WrapText(titleStr, bossTitleStyle, contentW);
                    titleBlockH = Mathf.Max(titleLineStep, UIWrappedTextUtility.MeasureBlockHeight(titleLines, titleLineStep));

                    speechLines = UIWrappedTextUtility.WrapText(speechLayoutSource, bossSpeechStyle, contentW);
                    speechBlockH = Mathf.Max(speechLineStep, UIWrappedTextUtility.MeasureBlockHeight(speechLines, speechLineStep));

                    choiceWrapped.Clear();
                    choiceHeights.Clear();

                    float bottomNeededH;
                    if (hasOutcome)
                    {
                        bottomNeededH = dialogueOutcomeIsSuccess
                            ? Mathf.Clamp(92f * uiScale * fit, 58f, deckH * 0.34f)
                            : 44f * uiScale * fit;
                    }
                    else if (cnt > 0)
                    {
                        bottomNeededH = 0f;
                        for (int i = 0; i < cnt; i++)
                        {
                            string cLabel = choices[i] != null ? choices[i].choiceText : "";
                            List<WrappedTextLine> cLines = UIWrappedTextUtility.WrapText(cLabel, choiceButtonStyle, choiceTextW);
                            float cTextH = UIWrappedTextUtility.MeasureBlockHeight(cLines, choiceLineStep);
                            float cBtnH = Mathf.Max(36f * uiScale * fit, cTextH + 14f * uiScale * fit);
                            choiceWrapped.Add(cLines);
                            choiceHeights.Add(cBtnH);
                            bottomNeededH += cBtnH + (i > 0 ? btnGap : 0f);
                        }
                    }
                    else
                    {
                        bottomNeededH = 38f * uiScale * fit;
                    }

                    float totalNeededH = topMargin + titleBlockH + gapTitleSpeech + speechBlockH + gapSpeechBottom + bottomNeededH + 10f * uiScale * fit;
                    if (totalNeededH <= deckH || fit <= 0.60f)
                    {
                        break;
                    }

                    fit *= 0.89f;
                }

                // 5. Tên Boss căn giữa chuẩn Helltaker (• Tên — Danh hiệu •)
                float titleY = deckY + topMargin;
                UIWrappedTextUtility.DrawWrappedLines(
                    new Rect(contentX, titleY, contentW, titleBlockH),
                    titleLines,
                    titleLineStep,
                    bossTitleStyle,
                    accentColor,
                    new Color(0f, 0f, 0f, 0.94f),
                    new Vector2(1.8f, 1.8f));

                float speechY = titleY + titleBlockH + gapTitleSpeech;
                int visibleCharLimit = isTypewriterDone
                    ? -1
                    : (typedDialogueText ?? "").Replace("\r\n", "\n").Length;

                // 6. Kết quả sau khi chọn đáp án (lời thoại sắc nét không đè dấu + Banner S U C C E S S / Booper tách vùng)
                if (hasOutcome)
                {
                    bool isBadOutcome = !dialogueOutcomeIsSuccess && (currentBossEmotion == BossEmotion.Angry || currentBossEmotion == BossEmotion.Disappointed);
                    Color outColor = dialogueOutcomeIsSuccess
                        ? Color.white
                        : (isBadOutcome ? new Color(1f, 0.36f, 0.36f) : Color.white);

                    UIWrappedTextUtility.DrawWrappedLines(
                        new Rect(contentX, speechY, contentW, speechBlockH),
                        speechLines,
                        speechLineStep,
                        bossSpeechStyle,
                        outColor,
                        new Color(0f, 0f, 0f, 0.95f),
                        new Vector2(1.5f, 1.5f),
                        verticalCenter: false,
                        maxVisibleChars: visibleCharLimit);

                    float bottomTop = speechY + speechBlockH + gapSpeechBottom;
                    float availBottomH = Mathf.Max(36f, (deckY + deckH - 8f * uiScale) - bottomTop);
                    float centerBannerY = bottomTop + availBottomH * 0.5f;

                    if (dialogueOutcomeIsSuccess)
                    {
                        float outAge = Mathf.Max(0f, Time.time - outcomeStartTime);
                        float popT = Mathf.Clamp01(outAge / 0.16f);
                        float easeOut = 1f - Mathf.Pow(1f - popT, 3f);
                        float settleT = Mathf.Clamp01((outAge - 0.16f) / 0.12f);
                        float bannerScale = outAge < 0.16f
                            ? Mathf.Lerp(1.30f, 0.97f, easeOut)
                            : Mathf.Lerp(0.97f, 1.00f, 1f - Mathf.Pow(1f - settleT, 2f));

                        if (texDialogueSuccessRays != null && outAge < 0.72f)
                        {
                            float rayAlpha = outAge < 0.08f
                                ? Mathf.Clamp01(outAge / 0.08f)
                                : 1f - Mathf.Clamp01((outAge - 0.12f) / 0.60f);
                            float raySpread = 0.90f + 0.28f * Mathf.Clamp01(outAge / 0.42f);
                            float rayW = Mathf.Min(1280f * uiScale * raySpread, screenW - 12f);
                            float rayH = Mathf.Min(availBottomH * 0.96f, 96f * uiScale * Mathf.Lerp(1.12f, 0.72f, Mathf.Clamp01(outAge / 0.72f)));
                            GUI.color = new Color(1f, 1f, 1f, rayAlpha);
                            GUI.DrawTexture(new Rect((screenW - rayW) * 0.5f, centerBannerY - rayH * 0.5f, rayW, rayH), texDialogueSuccessRays, ScaleMode.ScaleToFit);
                            GUI.color = prevCol;
                        }

                        if (texDialogueSuccessBanner != null)
                        {
                            float maxBanH = availBottomH * 0.92f;
                            float maxBanWFromH = maxBanH * (960f / 160f);
                            float banW = Mathf.Min(960f * uiScale * bannerScale, screenW - 36f, maxBanWFromH);
                            float banH = banW * (160f / 960f);
                            Rect banRect = new Rect((screenW - banW) * 0.5f, centerBannerY - banH * 0.5f, banW, banH);

                            float entryAlpha = Mathf.Clamp01(outAge / 0.06f);
                            float breathe = outAge > 0.35f ? (0.93f + 0.07f * Mathf.Sin((outAge - 0.35f) * 3.2f)) : 1f;
                            GUI.color = new Color(1f, 1f, 1f, entryAlpha * breathe);
                            GUI.DrawTexture(banRect, texDialogueSuccessBanner, ScaleMode.ScaleToFit);

                            if (outAge < 0.36f)
                            {
                                float burstAlpha = (1f - Mathf.Clamp01(outAge / 0.36f)) * 0.55f;
                                GUI.color = new Color(1f, 1f, 1f, burstAlpha);
                                GUI.DrawTexture(banRect, texDialogueSuccessBanner, ScaleMode.ScaleToFit);
                            }
                            GUI.color = prevCol;
                        }
                    }
                    else
                    {
                        if (isTypewriterDone && texDialogueBooper != null)
                        {
                            float bob = 3f * uiScale * Mathf.Sin(Time.time * 6f);
                            float bh = Mathf.Min(32f * uiScale, availBottomH * 0.78f);
                            float bw = bh * 2f;
                            GUI.DrawTexture(new Rect((screenW - bw) * 0.5f, centerBannerY - bh * 0.5f + bob, bw, bh), texDialogueBooper, ScaleMode.ScaleToFit);
                        }
                    }
                    return;
                }

                // 7. Lời thoại mở đầu / câu hỏi hiện tại của Boss
                UIWrappedTextUtility.DrawWrappedLines(
                    new Rect(contentX, speechY, contentW, speechBlockH),
                    speechLines,
                    speechLineStep,
                    bossSpeechStyle,
                    new Color(0.98f, 0.98f, 1f),
                    new Color(0f, 0f, 0f, 0.95f),
                    new Vector2(1.5f, 1.5f),
                    verticalCenter: false,
                    maxVisibleChars: visibleCharLimit);

                float choiceStartY = speechY + speechBlockH + gapSpeechBottom;
                float availChoiceZoneH = Mathf.Max(36f, (deckY + deckH - 8f * uiScale) - choiceStartY);

                if (activeCutsceneLine != null)
                {
                    if (isTypewriterDone && texDialogueBooper != null)
                    {
                        float centerBannerY = choiceStartY + availChoiceZoneH * 0.5f;
                        float bob = 3f * uiScale * Mathf.Sin(Time.unscaledTime * 6f);
                        float bh = Mathf.Min(32f * uiScale, availChoiceZoneH * 0.78f);
                        float bw = bh * 2f;
                        GUI.DrawTexture(new Rect((screenW - bw) * 0.5f, centerBannerY - bh * 0.5f + bob, bw, bh), texDialogueBooper, ScaleMode.ScaleToFit);
                    }
                    return;
                }

                if (!isTypewriterDone)
                {
                    if (texDialogueBooper != null)
                    {
                        float bob = 3f * uiScale * Mathf.Sin(Time.time * 6.5f);
                        float bh = Mathf.Min(32f * uiScale, availChoiceZoneH * 0.78f);
                        float bw = bh * 2f;
                        float boopY = choiceStartY + availChoiceZoneH * 0.35f - bh * 0.5f + bob;
                        GUI.DrawTexture(new Rect((screenW - bw) * 0.5f, boopY, bw, bh), texDialogueBooper, ScaleMode.ScaleToFit);
                    }
                }
                else if (cnt > 0)
                {
                    float revT = Mathf.Clamp01((Time.time - choiceRevealTime) / 0.14f);
                    float revEase = 1f - Mathf.Pow(1f - revT, 2f);
                    float revealOffsetY = (1f - revEase) * 14f * uiScale;

                    int hoveredIndex = -1;
                    Vector2 mousePos = Event.current.mousePosition;

                    float scanY = choiceStartY + revealOffsetY;
                    for (int i = 0; i < cnt; i++)
                    {
                        float btnH = choiceHeights[i];
                        Rect rawRect = new Rect(btnX, scanY, btnW, btnH);
                        if (rawRect.Contains(mousePos))
                        {
                            hoveredIndex = i;
                        }
                        scanY += btnH + btnGap;
                    }

                    if (hoveredIndex != lastHoveredChoiceIndex)
                    {
                        if (hoveredIndex != -1 && hoveredIndex != selectedChoiceIndex)
                        {
                            selectedChoiceIndex = hoveredIndex;
                            choicePunchTime = Time.time;
                            AudioManager.Instance?.PlayDialogueHighlight();
                        }
                        else if (hoveredIndex != -1)
                        {
                            AudioManager.Instance?.PlayDialogueHighlight();
                        }
                        lastHoveredChoiceIndex = hoveredIndex;
                    }

                    int activeIdx = Mathf.Clamp(selectedChoiceIndex, 0, cnt - 1);
                    float curBtnY = choiceStartY + revealOffsetY;

                    for (int i = 0; i < cnt; i++)
                    {
                        float btnH = choiceHeights[i];
                        bool isSelected = (i == activeIdx);
                        float selScale = 1f;
                        if (isSelected)
                        {
                            float pAge = Mathf.Clamp01((Time.time - choicePunchTime) / 0.14f);
                            selScale = 1.022f + 0.025f * Mathf.Sin(pAge * Mathf.PI);
                        }

                        float drawW = btnW * selScale;
                        float drawH = btnH * (isSelected ? 1.04f : 1.0f);
                        Rect drawRect = new Rect((screenW - drawW) * 0.5f, curBtnY - (drawH - btnH) * 0.5f, drawW, drawH);

                        Texture2D btnTex = isSelected ? (texDialogueBtnActive ?? texDialogueBtn) : texDialogueBtn;
                        if (btnTex != null)
                        {
                            GUI.color = isSelected ? new Color(1f, 1f, 1f, revEase) : new Color(0.86f, 0.84f, 0.90f, 0.82f * revEase);
                            GUI.DrawTexture(drawRect, btnTex, ScaleMode.StretchToFill);
                            GUI.color = prevCol;
                        }

                        Color textCol = isSelected ? Color.white : new Color(0.76f, 0.75f, 0.80f, revEase);
                        Rect innerTextRect = new Rect(drawRect.x + hPad, drawRect.y, Mathf.Max(40f, drawRect.width - hPad * 2f), drawRect.height);
                        UIWrappedTextUtility.DrawWrappedLines(
                            innerTextRect,
                            choiceWrapped[i],
                            choiceLineStep,
                            choiceButtonStyle,
                            textCol,
                            new Color(0f, 0f, 0f, 0.95f),
                            new Vector2(1.5f, 1.5f),
                            verticalCenter: true);

                        if (GUI.Button(drawRect, "", GUIStyle.none) && CanConfirmDialogueChoice)
                        {
                            selectedChoiceIndex = i;
                            SinJudgmentManager.Instance?.SelectChoice(i);
                        }

                        curBtnY += btnH + btnGap;
                    }
                }
            }
            finally
            {
                bossTitleStyle.alignment = oldTitleAlign;
                bossTitleStyle.fontSize = oldTitleSize;
                bossTitleStyle.wordWrap = oldTitleWrap;
                bossTitleStyle.padding = oldTitlePad;

                bossSpeechStyle.alignment = oldSpeechAlign;
                bossSpeechStyle.fontSize = oldSpeechSize;
                bossSpeechStyle.wordWrap = oldSpeechWrap;
                bossSpeechStyle.padding = oldSpeechPad;

                choiceButtonStyle.alignment = oldChoiceAlign;
                choiceButtonStyle.fontSize = oldChoiceSize;
                choiceButtonStyle.wordWrap = oldChoiceWrap;
                choiceButtonStyle.padding = oldChoicePad;
            }
        }

        private void StartTypewriter(string text)
        {
            if (typewriterRoutine != null) StopCoroutine(typewriterRoutine);
            fullDialogueText = text ?? "";
            typedDialogueText = "";
            isTypewriterDone = false;
            typewriterRoutine = StartCoroutine(TypewriterRoutine());
        }

        private IEnumerator TypewriterRoutine()
        {
            isTypewriterDone = false;
            typedDialogueText = "";
            int blipCounter = 0;

            for (int i = 0; i < fullDialogueText.Length; i++)
            {
                typedDialogueText += fullDialogueText[i];
                blipCounter++;
                if (blipCounter % 3 == 0 && fullDialogueText[i] != ' ' && fullDialogueText[i] != '\n')
                {
                    AudioManager.Instance?.PlayDialogueBlip();
                }
                yield return new WaitForSecondsRealtime(0.018f);
            }
            isTypewriterDone = true;
            choiceRevealTime = Time.time;
            choicePunchTime = Time.time;
            AudioManager.Instance?.PlayDialogueTextEnd();
        }

        private void SkipTypewriter()
        {
            if (typewriterRoutine != null) StopCoroutine(typewriterRoutine);
            typedDialogueText = fullDialogueText;
            if (!isTypewriterDone)
            {
                isTypewriterDone = true;
                choiceRevealTime = Time.time;
                choicePunchTime = Time.time;
            }
        }

        private void DrawPauseMenu(float screenW, float screenH)
        {
            float uiScale = Mathf.Max(0.75f, screenH / 720f);
            Color oldColor = GUI.color;

            if (pauseEmptySliderStyle == null)
            {
                pauseEmptySliderStyle = new GUIStyle();
                pauseEmptySliderStyle.fixedHeight = 28f;
            }

            // Phủ mờ obsidian gothic toàn màn hình
            float openAge = Mathf.Clamp01((Time.unscaledTime - pauseOpenTime) / 0.16f);
            float openEase = 1f - Mathf.Pow(1f - openAge, 3f);
            float panelScale = Mathf.Lerp(0.94f, 1.00f, openEase);

            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.015f, 0.010f, 0.025f, 0.84f * openEase);
                GUI.DrawTexture(new Rect(0f, 0f, screenW, screenH), texPauseWhite);
            }
            GUI.color = new Color(1f, 1f, 1f, openEase);

            float menuW = Mathf.Clamp(680f * uiScale * panelScale, 460f, Mathf.Min(820f, screenW * 0.92f));
            float menuH = menuW * (700f / 960f);
            float menuX = (screenW - menuW) * 0.5f;
            float menuY = (screenH - menuH) * 0.5f;
            Rect panelRect = new Rect(menuX, menuY, menuW, menuH);

            if (texPausePanel != null)
            {
                GUI.DrawTexture(panelRect, texPausePanel, ScaleMode.StretchToFill);
            }
            else if (texPauseWhite != null)
            {
                GUI.color = new Color(0.05f, 0.035f, 0.06f, 0.96f);
                GUI.DrawTexture(panelRect, texPauseWhite);
            }
            GUI.color = Color.white;

            Font titleFont = helltakerTitleFont ?? crestBrushFont ?? headerStyle.font;
            Font bodyFont = helltakerFont ?? headerStyle.font;

            GUIStyle pauseTitleStyle = new GUIStyle(GUI.skin.label);
            if (titleFont != null) pauseTitleStyle.font = titleFont;
            pauseTitleStyle.fontStyle = FontStyle.Normal;
            pauseTitleStyle.alignment = TextAnchor.MiddleCenter;
            pauseTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(27f * uiScale), 18, 36);
            SetAllTextColors(pauseTitleStyle, new Color(0.95f, 0.30f, 0.34f));

            GUIStyle pauseBtnStyle = new GUIStyle(GUI.skin.label);
            if (bodyFont != null) pauseBtnStyle.font = bodyFont;
            pauseBtnStyle.fontStyle = FontStyle.Normal;
            pauseBtnStyle.alignment = TextAnchor.MiddleCenter;
            pauseBtnStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(20f * uiScale), 14, 28);

            GUIStyle pauseRowLabelStyle = new GUIStyle(GUI.skin.label);
            if (bodyFont != null) pauseRowLabelStyle.font = bodyFont;
            pauseRowLabelStyle.fontStyle = FontStyle.Normal;
            pauseRowLabelStyle.alignment = TextAnchor.MiddleLeft;
            pauseRowLabelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17f * uiScale), 12, 24);
            SetAllTextColors(pauseRowLabelStyle, new Color(0.96f, 0.88f, 0.72f));

            GUIStyle pausePctStyle = new GUIStyle(pauseRowLabelStyle);
            pausePctStyle.alignment = TextAnchor.MiddleRight;
            SetAllTextColors(pausePctStyle, new Color(0.95f, 0.80f, 0.54f));

            // Tiêu đề & dải tia phân cách đồng bộ Helltaker
            Rect titleRect = new Rect(menuX, menuY + menuH * 0.08f, menuW, 40f * uiScale);
            DrawOutlinedLabel(titleRect, "•  TẠM DỪNG  •", pauseTitleStyle, new Color(0.95f, 0.32f, 0.36f), Color.black, 1.8f);

            if (texDialogueSuccessRays != null)
            {
                GUI.color = new Color(0.92f, 0.32f, 0.38f, 0.85f * openEase);
                GUI.DrawTexture(new Rect(menuX + menuW * 0.14f, menuY + menuH * 0.165f, menuW * 0.72f, 22f * uiScale), texDialogueSuccessRays, ScaleMode.StretchToFill);
            }
            else if (texPauseWhite != null)
            {
                GUI.color = new Color(0.84f, 0.24f, 0.28f, 0.55f);
                GUI.DrawTexture(new Rect(menuX + menuW * 0.14f, menuY + menuH * 0.175f, menuW * 0.72f, 2f), texPauseWhite);
            }
            GUI.color = Color.white;

            bool blockPauseInput = AchievementUI.Instance != null && AchievementUI.Instance.IsGalleryOpen;
            Vector2 mousePos = Event.current.mousePosition;
            float btnW = menuW * 0.78f;
            float btnH = 44f * uiScale;
            float btnX = menuX + (menuW - btnW) * 0.5f;

            Rect continueRect = new Rect(btnX, menuY + menuH * 0.215f, btnW, btnH);
            Rect achRect = new Rect(btnX, menuY + menuH * 0.615f, btnW, btnH);
            Rect quitRect = new Rect(btnX, menuY + menuH * 0.765f, btnW, btnH);

            if (!blockPauseInput)
            {
                int hoveredBtn = -1;
                if (continueRect.Contains(mousePos)) hoveredBtn = 0;
                else if (achRect.Contains(mousePos)) hoveredBtn = 3;
                else if (quitRect.Contains(mousePos)) hoveredBtn = 4;
                if (hoveredBtn != -1 && hoveredBtn != lastHoveredPauseBtn)
                {
                    pauseSelectedIndex = hoveredBtn;
                    pausePunchTime = Time.unscaledTime;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }
                lastHoveredPauseBtn = hoveredBtn;
            }

            // --- Nút 1: TIẾP TỤC ---
            bool isContActive = (pauseSelectedIndex == 0);
            float contScale = isContActive ? (1.022f + 0.02f * Mathf.Sin(Mathf.Clamp01((Time.unscaledTime - pausePunchTime) / 0.14f) * Mathf.PI)) : 1f;
            Rect contDraw = new Rect(
                continueRect.x - continueRect.width * (contScale - 1f) * 0.5f,
                continueRect.y - continueRect.height * (contScale - 1f) * 0.5f,
                continueRect.width * contScale,
                continueRect.height * contScale);
            DrawHelltakerPauseButton(contDraw, "TIẾP TỤC", isContActive, pauseBtnStyle);
            if (!blockPauseInput && Event.current.type == EventType.MouseDown && Event.current.button == 0 && continueRect.Contains(mousePos))
            {
                Event.current.Use();
                showPauseMenu = false;
                AudioManager.Instance?.PlayUIClick();
                return;
            }

            // --- Thanh ngang 1: Âm lượng NHẠC NỀN ---
            float rowX = menuX + menuW * 0.13f;
            float rowW = menuW * 0.74f;
            float rowH = 44f * uiScale;
            float row1Y = menuY + menuH * 0.345f;
            float bgmVol = AudioManager.Instance != null ? AudioManager.Instance.BgmMasterVolume : 0.75f;
            SetAllTextColors(pauseRowLabelStyle, pauseSelectedIndex == 1 ? new Color(1f, 0.96f, 0.76f) : new Color(0.90f, 0.84f, 0.74f));
            float newBgm = DrawHelltakerVolumeRow(
                new Rect(rowX, row1Y, rowW, rowH),
                texIconMusic,
                pauseSelectedIndex == 1 ? "» Nhạc Nền" : "Nhạc Nền",
                bgmVol,
                uiScale,
                pauseRowLabelStyle,
                pausePctStyle,
                out bool bgmIconClicked
            );
            if (!blockPauseInput && bgmIconClicked)
            {
                pauseSelectedIndex = 1;
                float toggled = bgmVol > 0.01f ? 0f : 0.75f;
                AudioManager.Instance?.SetBgmMasterVolume(toggled);
                AudioManager.Instance?.PlayUIClick();
            }
            else if (!blockPauseInput && Mathf.Abs(newBgm - bgmVol) > 0.003f)
            {
                pauseSelectedIndex = 1;
                AudioManager.Instance?.SetBgmMasterVolume(newBgm);
            }

            // --- Thanh ngang 2: Âm lượng HIỆU ỨNG ---
            float row2Y = menuY + menuH * 0.475f;
            float sfxVol = AudioManager.Instance != null ? AudioManager.Instance.SfxMasterVolume : 0.85f;
            Texture2D sfxIcon = (sfxVol <= 0.01f && texIconSpeakerMuted != null) ? texIconSpeakerMuted : texIconSpeaker;
            SetAllTextColors(pauseRowLabelStyle, pauseSelectedIndex == 2 ? new Color(1f, 0.96f, 0.76f) : new Color(0.90f, 0.84f, 0.74f));
            float newSfx = DrawHelltakerVolumeRow(
                new Rect(rowX, row2Y, rowW, rowH),
                sfxIcon,
                pauseSelectedIndex == 2 ? "» Hiệu Ứng" : "Hiệu Ứng",
                sfxVol,
                uiScale,
                pauseRowLabelStyle,
                pausePctStyle,
                out bool sfxIconClicked
            );
            if (!blockPauseInput && sfxIconClicked)
            {
                pauseSelectedIndex = 2;
                float toggled = sfxVol > 0.01f ? 0f : 0.85f;
                AudioManager.Instance?.SetSfxMasterVolume(toggled);
                if (toggled > 0.01f) AudioManager.Instance?.PlayUIClick();
            }
            else if (!blockPauseInput && Mathf.Abs(newSfx - sfxVol) > 0.003f)
            {
                pauseSelectedIndex = 2;
                AudioManager.Instance?.SetSfxMasterVolume(newSfx);
            }

            // --- Nút 3: THÀNH TỰU ---
            int achUnlocked = AchievementManager.Instance != null ? AchievementManager.Instance.GetUnlockedCount() : 0;
            int achTotal = AchievementManager.Instance != null ? AchievementManager.Instance.GetTotalCount() : 12;
            bool isAchActive = (pauseSelectedIndex == 3);
            float achScale = isAchActive ? (1.022f + 0.02f * Mathf.Sin(Mathf.Clamp01((Time.unscaledTime - pausePunchTime) / 0.14f) * Mathf.PI)) : 1f;
            Rect achDraw = new Rect(
                achRect.x - achRect.width * (achScale - 1f) * 0.5f,
                achRect.y - achRect.height * (achScale - 1f) * 0.5f,
                achRect.width * achScale,
                achRect.height * achScale);
            DrawHelltakerPauseButton(achDraw, $"THÀNH TỰU ({achUnlocked}/{achTotal})", isAchActive, pauseBtnStyle);
            if (!blockPauseInput && Event.current.type == EventType.MouseDown && Event.current.button == 0 && achRect.Contains(mousePos))
            {
                Event.current.Use();
                AudioManager.Instance?.PlayUIClick();
                AchievementUI.Instance?.OpenGallery();
                return;
            }

            // --- Nút 4: THOÁT ---
            bool isQuitActive = (pauseSelectedIndex == 4);
            float quitScale = isQuitActive ? (1.022f + 0.02f * Mathf.Sin(Mathf.Clamp01((Time.unscaledTime - pausePunchTime) / 0.14f) * Mathf.PI)) : 1f;
            Rect quitDraw = new Rect(
                quitRect.x - quitRect.width * (quitScale - 1f) * 0.5f,
                quitRect.y - quitRect.height * (quitScale - 1f) * 0.5f,
                quitRect.width * quitScale,
                quitRect.height * quitScale);
            DrawHelltakerPauseButton(quitDraw, "THOÁT", isQuitActive, pauseBtnStyle);
            if (!blockPauseInput && Event.current.type == EventType.MouseDown && Event.current.button == 0 && quitRect.Contains(mousePos))
            {
                Event.current.Use();
                showPauseMenu = false;
                AudioManager.Instance?.PlayUIClick();
                GameManager.Instance?.ReturnToMainMenu();
                return;
            }

            GUI.color = oldColor;
        }

        private void DrawHelltakerPauseButton(Rect rect, string text, bool isActive, GUIStyle labelStyle)
        {
            Texture2D bg = isActive ? texPauseBtnActive : texPauseBtnIdle;
            if (bg != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(rect, bg, ScaleMode.StretchToFill);
            }
            else if (texPauseWhite != null)
            {
                GUI.color = isActive ? new Color(0.32f, 0.08f, 0.12f, 0.95f) : new Color(0.10f, 0.07f, 0.13f, 0.92f);
                GUI.DrawTexture(rect, texPauseWhite);
                GUI.color = Color.white;
            }

            SetAllTextColors(labelStyle, new Color(0f, 0f, 0f, 0.92f));
            GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, labelStyle);
            SetAllTextColors(labelStyle, isActive ? Color.white : new Color(0.80f, 0.78f, 0.84f));
            GUI.Label(rect, text, labelStyle);
        }

        private float DrawHelltakerVolumeRow(
            Rect rowRect,
            Texture2D iconTex,
            string label,
            float value,
            float uiScale,
            GUIStyle rowLabelStyle,
            GUIStyle pctStyle,
            out bool iconClicked)
        {
            iconClicked = false;
            float iconSize = 36f * uiScale;
            Rect iconRect = new Rect(rowRect.x, rowRect.y + (rowRect.height - iconSize) * 0.5f, iconSize, iconSize);
            if (iconTex != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(iconRect, iconTex, ScaleMode.ScaleToFit);
            }
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && iconRect.Contains(Event.current.mousePosition))
            {
                Event.current.Use();
                iconClicked = true;
            }

            float labelW = 92f * uiScale;
            Rect labelRect = new Rect(iconRect.xMax + 10f * uiScale, rowRect.y, labelW, rowRect.height);
            GUI.Label(labelRect, label, rowLabelStyle);

            float pctW = 46f * uiScale;
            Rect pctRect = new Rect(rowRect.xMax - pctW, rowRect.y, pctW, rowRect.height);

            float trackX = labelRect.xMax + 10f * uiScale;
            float trackW = Mathf.Max(80f, pctRect.x - 12f * uiScale - trackX);
            float trackH = Mathf.Max(8f, 10f * uiScale);
            float trackY = rowRect.y + (rowRect.height - trackH) * 0.5f;

            // Vẽ rãnh thanh âm lượng ngang kiểu Helltaker
            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.58f, 0.24f, 0.24f, 0.85f);
                GUI.DrawTexture(new Rect(trackX - 2f, trackY - 2f, trackW + 4f, trackH + 4f), texPauseWhite);

                GUI.color = new Color(0.08f, 0.05f, 0.11f, 0.98f);
                GUI.DrawTexture(new Rect(trackX, trackY, trackW, trackH), texPauseWhite);

                float fillW = trackW * Mathf.Clamp01(value);
                if (fillW > 1f)
                {
                    GUI.color = new Color(0.90f, 0.22f, 0.24f, 1f);
                    GUI.DrawTexture(new Rect(trackX, trackY, fillW, trackH), texPauseWhite);
                    // Viền sáng vàng trên mép thanh đã kéo
                    GUI.color = new Color(0.98f, 0.82f, 0.44f, 0.85f);
                    GUI.DrawTexture(new Rect(trackX, trackY, fillW, Mathf.Max(2f, trackH * 0.28f)), texPauseWhite);
                }

                // Nút gạt hình thoi đỏ-vàng sắc nét
                float knobW = 14f * uiScale;
                float knobH = 22f * uiScale;
                float knobX = trackX + fillW - knobW * 0.5f;
                float knobY = rowRect.y + (rowRect.height - knobH) * 0.5f;
                GUI.color = new Color(0.96f, 0.30f, 0.26f, 1f);
                GUI.DrawTexture(new Rect(knobX - 2f, knobY - 2f, knobW + 4f, knobH + 4f), texPauseWhite);
                GUI.color = new Color(1.0f, 0.88f, 0.56f, 1f);
                GUI.DrawTexture(new Rect(knobX, knobY, knobW, knobH), texPauseWhite);
                GUI.color = Color.white;
            }

            // Vùng tương tác chuẩn xác theo chiều ngang
            Rect hitRect = new Rect(trackX - 8f * uiScale, rowRect.y + 8f * uiScale, trackW + 16f * uiScale, rowRect.height - 16f * uiScale);
            float updated = GUI.HorizontalSlider(hitRect, value, 0f, 1f, pauseEmptySliderStyle, pauseEmptySliderStyle);

            int pct = Mathf.RoundToInt(Mathf.Clamp01(updated) * 100f);
            GUI.Label(pctRect, $"{pct}%", pctStyle);
            return Mathf.Clamp01(updated);
        }

        public void ShowChapterBanner(int levelIndex)
        {
            int chapter = (levelIndex / 3) + 1;
            int levelInChapter = (levelIndex % 3) + 1;
            string roman = GetChapterNumeral(chapter);

            if (levelIndex == 0)
            {
                chapterBannerTitle = "CHƯƠNG I: ĐẦM LẦY RÊU PHONG — MÀN 1";
                chapterBannerSubtitle = "Bước chân đầu tiên tiến vào thánh địa kỳ bí";
            }
            else if (levelIndex == 1)
            {
                chapterBannerTitle = "CHƯƠNG I: ĐẦM LẦY RÊU PHONG — MÀN 2";
                chapterBannerSubtitle = "Cẩn trọng chu kỳ bẫy gai & quái vật đầm lầy";
            }
            else if (levelIndex == 2)
            {
                chapterBannerTitle = "CHƯƠNG I: THIẾU NỮ NGÁI NGỦ — BOSS BELPHEGOR";
                chapterBannerSubtitle = "Tìm chìa khóa vàng & thu phục nữ quỷ đại diện Lười Biếng";
            }
            else if (levelIndex == 3)
            {
                chapterBannerTitle = "CHƯƠNG II: HOANG MẠC VÀNG — MÀN 4 (IMPER)";
                chapterBannerSubtitle = "Vượt bẫy vàng ròng & thu phục nữ quỷ thứ hai của Thất Đại Tội";
            }
            else if (levelIndex == 6)
            {
                chapterBannerTitle = "CHƯƠNG III: BÌNH NGUYÊN TRO BỤI — MÀN 7";
                chapterBannerSubtitle = "Vượt bẫy dung nham & Quái Xương Cuồng Nộ giữa vùng đất Địa Ngục";
            }
            else if (levelIndex == 7)
            {
                chapterBannerTitle = "CHƯƠNG III: ĐẠI SẢNH PHÁO ĐÀI — MINI-BOSS IMPHERO (MÀN 8)";
                chapterBannerSubtitle = "Vượt hàng 9 lính xương trong 12 bước & đối mặt Thư Ký Pháo Đài Phẫn Nộ";
            }
            else if (levelIndex == 8)
            {
                chapterBannerTitle = "CHƯƠNG III: CÁNH CỔNG PHẪN NỘ (MÀN 9)";
                chapterBannerSubtitle = "Vượt mê cung đá & gai lưu huỳnh để mở Cổng Pháo Đài Behemoth";
            }
            else
            {
                if (levelInChapter == 3)
                {
                    chapterBannerTitle = $"CHƯƠNG {roman}: TRẬN CHIẾN BOSS (MÀN {levelIndex + 1})";
                    chapterBannerSubtitle = "Vượt qua thử thách & đối thoại cùng Boss";
                }
                else
                {
                    chapterBannerTitle = $"CHƯƠNG {roman}: MÀN {levelIndex + 1}";
                    chapterBannerSubtitle = "Vượt qua chướng ngại vật & cạm bẫy cổ xưa";
                }
            }
            chapterBannerTimer = 2.8f;
        }

        private void DrawChapterBanner(float screenW, float screenH)
        {
            if (chapterBannerTimer <= 0f) return;

            float alpha = Mathf.Clamp01(chapterBannerTimer > 0.5f ? 1f : chapterBannerTimer / 0.5f);
            Color oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);

            float bannerW = 600f;
            float bannerH = 95f;
            float bannerX = (screenW - bannerW) * 0.5f;
            float bannerY = 85f;

            GUI.Box(new Rect(bannerX, bannerY, bannerW, bannerH), "", dialogBoxStyle);
            GUI.Label(new Rect(bannerX, bannerY + 12, bannerW, 35), chapterBannerTitle, headerStyle);
            GUI.Label(new Rect(bannerX, bannerY + 50, bannerW, 25), chapterBannerSubtitle, subHeaderStyle);

            GUI.color = oldCol;
        }

        private Texture2D ResolveEmotionPortrait(Texture2D normalTex, Texture2D happyTex, Texture2D disappointedTex, Texture2D angryTex, Texture2D sadTex = null)
        {
            switch (currentBossEmotion)
            {
                case BossEmotion.Happy: return happyTex ?? normalTex;
                case BossEmotion.Angry: return angryTex ?? normalTex;
                case BossEmotion.Disappointed: return disappointedTex ?? normalTex;
                case BossEmotion.Sad: return sadTex ?? normalTex;
                default: return normalTex;
            }
        }

        private Texture2D GetBossPortrait(SinType sin)
        {
            switch (sin)
            {
                case SinType.Sloth:
                    return ResolveEmotionPortrait(
                        texPortraitBelphegorSad ?? texPortraitBelphegor,
                        texPortraitBelphegorHappy,
                        texPortraitBelphegorDisappointed,
                        texPortraitBelphegorAngry,
                        texPortraitBelphegorSad);
                case SinType.Gluttony: return texPortraitBeelzebub;
                case SinType.Greed:
                    if (activeScenario != null && activeScenario.bossName == "Mammon")
                    {
                        return ResolveEmotionPortrait(
                            texPortraitMammon,
                            texPortraitMammonHappy,
                            texPortraitMammonDisappointed,
                            texPortraitMammonAngry);
                    }
                    return ResolveEmotionPortrait(
                        texPortraitImper,
                        texPortraitImperHappy,
                        texPortraitImperDisappointed,
                        texPortraitImperAngry);
                case SinType.Wrath:
                    if (activeScenario != null && activeScenario.bossName == "Imphero")
                    {
                        return ResolveEmotionPortrait(
                            texPortraitImphero,
                            texPortraitImpheroHappy,
                            texPortraitImpheroDisappointed,
                            texPortraitImpheroAngry);
                    }
                    return ResolveEmotionPortrait(
                        texPortraitBehemoth,
                        texPortraitBehemothHappy,
                        texPortraitBehemothDisappointed,
                        texPortraitBehemothAngry) ?? texPortraitLucifer;
                case SinType.Pride: return texPortraitLucifer;
                default: return texPortraitLucifer;
            }
        }

        private void DrawGameOverWindow(float screenW, float screenH)
        {
            float uiScale = Mathf.Clamp(screenH / 720f, 0.78f, 1.4f);
            float w = Mathf.Min(580f * uiScale, screenW - 36f);
            float h = Mathf.Min(320f * uiScale, screenH - 48f);
            float x = (screenW - w) * 0.5f;
            float y = (screenH - h) * 0.5f;

            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.02f, 0.01f, 0.025f, 0.80f);
                GUI.DrawTexture(new Rect(0f, 0f, screenW, screenH), texPauseWhite);
                GUI.color = Color.white;
            }

            Texture2D panelTex = texPopupCrimson ?? texPausePanel;
            if (panelTex != null) GUI.DrawTexture(new Rect(x, y, w, h), panelTex, ScaleMode.StretchToFill);
            else GUI.Box(new Rect(x, y, w, h), "", gameOverBoxStyle);

            int oldSz = bossTitleStyle.fontSize;
            TextAnchor oldAl = bossTitleStyle.alignment;
            bossTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(27f * uiScale), 18, 36);
            bossTitleStyle.alignment = TextAnchor.MiddleCenter;
            DrawShadowedLabel(new Rect(x + 24f, y + 20f * uiScale, w - 48f, 40f * uiScale), "•  THẤT BẠI  •", bossTitleStyle, new Color(1f, 0.34f, 0.36f), Color.black, new Vector2(2f, 2f));
            bossTitleStyle.fontSize = oldSz;
            bossTitleStyle.alignment = oldAl;

            int oldSubSz = bossSpeechStyle.fontSize;
            TextAnchor oldSubAl = bossSpeechStyle.alignment;
            bossSpeechStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(18f * uiScale), 14, 24);
            bossSpeechStyle.alignment = TextAnchor.UpperCenter;
            var reasonLines = UIWrappedTextUtility.WrapText(gameOverReason, bossSpeechStyle, w - 72f);
            UIWrappedTextUtility.DrawWrappedLines(
                new Rect(x + 36f, y + 78f * uiScale, w - 72f, 76f * uiScale),
                reasonLines,
                Mathf.CeilToInt(bossSpeechStyle.fontSize * 1.36f),
                bossSpeechStyle,
                new Color(0.96f, 0.93f, 0.96f),
                new Color(0f, 0f, 0f, 0.92f),
                new Vector2(1.5f, 1.5f),
                verticalCenter: true);
            bossSpeechStyle.fontSize = oldSubSz;
            bossSpeechStyle.alignment = oldSubAl;

            string retryLabel = (GameManager.Instance != null && GameManager.Instance.IsBossQuizFailed)
                ? "THỬ LẠI MÀN NÀY [R]"
                : "LÀM LẠI TỨC THÌ [R]";

            if (DrawThemedPopupButton(new Rect(x + 64f * uiScale, y + h - 132f * uiScale, w - 128f * uiScale, 48f * uiScale), retryLabel, Color.white))
            {
                AudioManager.Instance?.PlayUIClick();
                GameManager.Instance?.InstantReset();
            }

            if (DrawThemedPopupButton(new Rect(x + 110f * uiScale, y + h - 72f * uiScale, w - 220f * uiScale, 42f * uiScale), "VỀ MÀN HÌNH CHÍNH", new Color(0.86f, 0.84f, 0.90f)))
            {
                AudioManager.Instance?.PlayUIClick();
                GameManager.Instance?.ReturnToMainMenu();
            }
        }

        private void DrawVictoryWindow(float screenW, float screenH)
        {
            float uiScale = Mathf.Clamp(screenH / 720f, 0.78f, 1.4f);
            float w = Mathf.Min(600f * uiScale, screenW - 36f);
            float h = Mathf.Min(340f * uiScale, screenH - 48f);
            float x = (screenW - w) * 0.5f;
            float y = (screenH - h) * 0.5f;

            if (texPauseWhite != null)
            {
                GUI.color = new Color(0.015f, 0.012f, 0.028f, 0.78f);
                GUI.DrawTexture(new Rect(0f, 0f, screenW, screenH), texPauseWhite);
                GUI.color = Color.white;
            }

            int chapter = GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : 1;
            Texture2D panelTex = GetThemedPopupPanel(chapter);
            if (panelTex != null) GUI.DrawTexture(new Rect(x, y, w, h), panelTex, ScaleMode.StretchToFill);
            else GUI.Box(new Rect(x, y, w, h), "", winBoxStyle);

            int oldSz = bossTitleStyle.fontSize;
            TextAnchor oldAl = bossTitleStyle.alignment;
            bossTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(25f * uiScale), 17, 34);
            bossTitleStyle.alignment = TextAnchor.MiddleCenter;
            DrawShadowedLabel(new Rect(x + 24f, y + 20f * uiScale, w - 48f, 38f * uiScale), "•  THU PHỤC THÀNH CÔNG!  •", bossTitleStyle, new Color(1f, 0.86f, 0.36f), Color.black, new Vector2(2f, 2f));
            bossTitleStyle.fontSize = oldSz;
            bossTitleStyle.alignment = oldAl;

            string starText = $"★  ĐẠT {earnedStars} / 3 DẤU ẤN  ★\n{victorySummary}";
            int oldSubSz = bossSpeechStyle.fontSize;
            TextAnchor oldSubAl = bossSpeechStyle.alignment;
            bossSpeechStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(18f * uiScale), 14, 24);
            bossSpeechStyle.alignment = TextAnchor.UpperCenter;
            var sumLines = UIWrappedTextUtility.WrapText(starText, bossSpeechStyle, w - 72f);
            UIWrappedTextUtility.DrawWrappedLines(
                new Rect(x + 36f, y + 76f * uiScale, w - 72f, 92f * uiScale),
                sumLines,
                Mathf.CeilToInt(bossSpeechStyle.fontSize * 1.38f),
                bossSpeechStyle,
                new Color(0.98f, 0.96f, 0.98f),
                new Color(0f, 0f, 0f, 0.92f),
                new Vector2(1.5f, 1.5f),
                verticalCenter: true);
            bossSpeechStyle.fontSize = oldSubSz;
            bossSpeechStyle.alignment = oldSubAl;

            if (DrawThemedPopupButton(new Rect(x + 68f * uiScale, y + h - 134f * uiScale, w - 136f * uiScale, 48f * uiScale), "MÀN TIẾP THEO [ENTER]", Color.white))
            {
                AudioManager.Instance?.PlayUIClick();
                GameManager.Instance?.LoadNextLevel();
            }

            if (DrawThemedPopupButton(new Rect(x + 118f * uiScale, y + h - 74f * uiScale, w - 236f * uiScale, 42f * uiScale), "CHƠI LẠI MÀN NÀY", new Color(0.86f, 0.84f, 0.90f)))
            {
                AudioManager.Instance?.PlayUIClick();
                GameManager.Instance?.InstantReset();
            }
        }

        public int SelectedChoiceIndex => selectedChoiceIndex;
        public bool CanConfirmDialogueChoice => isTypewriterDone && (Time.time - choiceRevealTime) > 0.08f;

        private List<DialogueChoice> GetActiveDialogueChoices()
        {
            if (activeChoices != null && activeChoices.Count > 0)
            {
                return activeChoices;
            }
            if (activeStage != null && activeStage.choices != null)
            {
                return activeStage.choices;
            }
            return activeScenario != null ? activeScenario.choices : null;
        }

        public void MoveDialogueSelection(int delta)
        {
            List<DialogueChoice> choices = GetActiveDialogueChoices();
            if (choices == null || choices.Count == 0) return;
            int cnt = choices.Count;
            selectedChoiceIndex = ((selectedChoiceIndex + delta) % cnt + cnt) % cnt;
            choicePunchTime = Time.time;
            AudioManager.Instance?.PlayDialogueHighlight();
        }

        public void ShowDialogueBox(SinJudgmentScenario scenario)
        {
            ShowDialogueStage(scenario, scenario != null ? scenario.GetInitialStage() : null);
        }

        public void ShowDialogueStage(SinJudgmentScenario scenario, DialogueStage stage)
        {
            activeScenario = scenario;
            activeStage = stage;
            activeChoices = (stage != null && stage.choices != null)
                ? stage.choices
                : (scenario != null && scenario.choices != null ? scenario.choices : new List<DialogueChoice>());

            dialogueOutcomeMsg = "";
            dialogueOutcomeIsSuccess = false;
            currentBossEmotion = stage != null
                ? stage.initialEmotion
                : ((scenario != null && scenario.sinType == SinType.Sloth) ? BossEmotion.Sad : BossEmotion.Normal);
            selectedChoiceIndex = 0;
            lastHoveredChoiceIndex = -1;
            portraitPopTime = Time.time;
            showDialogue = true;

            string speechText = stage != null
                ? stage.bossDialogue
                : (scenario != null ? scenario.bossOpeningDialogue : "");

            if (!string.IsNullOrEmpty(speechText))
            {
                StartTypewriter(speechText);
            }
            else
            {
                isTypewriterDone = true;
                choiceRevealTime = Time.time;
                choicePunchTime = Time.time;
                AudioManager.Instance?.PlayDialogueBlip();
            }
        }

        public bool IsDialogueTypewriterDone => isTypewriterDone;

        public void CompleteDialogueTypewriter()
        {
            SkipTypewriter();
        }

        public void ShowDialogueOutcome(string outcome, BossEmotion emotion = BossEmotion.Normal, bool isSuccess = false)
        {
            bool wasAlreadySuccess = dialogueOutcomeIsSuccess && !string.IsNullOrEmpty(dialogueOutcomeMsg);
            dialogueOutcomeMsg = outcome;
            dialogueOutcomeIsSuccess = isSuccess;
            currentBossEmotion = emotion;
            portraitPopTime = Time.time;
            if (isSuccess && !wasAlreadySuccess)
            {
                outcomeStartTime = Time.time;
            }
            StartTypewriter(outcome);
        }

        public void SetBossEmotion(BossEmotion emotion)
        {
            currentBossEmotion = emotion;
            portraitPopTime = Time.time;
        }

        public void HideDialogueBox()
        {
            showDialogue = false;
            isCutsceneDialogueActive = false;
            cutsceneLines = null;
            onCutsceneDialogueComplete = null;
            activeScenario = null;
            activeStage = null;
            activeChoices = new List<DialogueChoice>();
            dialogueOutcomeMsg = "";
            dialogueOutcomeIsSuccess = false;
        }

        public void ShowGameOver(string reason)
        {
            gameOverReason = reason;
            showGameOver = true;
            showVictory = false;
        }

        public void HideGameOver()
        {
            showGameOver = false;
        }

        public void ShowVictory(int stars, string summary)
        {
            earnedStars = stars;
            victorySummary = summary;
            showVictory = true;
            showGameOver = false;
        }

        public void HideVictory()
        {
            showVictory = false;
        }
    }

    internal struct WrappedTextLine
    {
        public string text;
        public int startIndex;
    }

    internal static class UIWrappedTextUtility
    {
        private static readonly GUIContent s_measureContent = new GUIContent();

        public static List<WrappedTextLine> WrapText(string rawText, GUIStyle style, float maxWidth)
        {
            var lines = new List<WrappedTextLine>();
            if (string.IsNullOrEmpty(rawText) || style == null)
            {
                return lines;
            }

            string normalized = rawText.Replace("\r\n", "\n").Replace('\r', '\n');
            float safeWidth = Mathf.Max(36f, maxWidth);

            bool oldWrap = style.wordWrap;
            RectOffset oldPad = style.padding;
            style.wordWrap = false;
            style.padding = new RectOffset(0, 0, 0, 0);
            try
            {
                string currentLine = "";
                int currentLineStart = 0;
                int len = normalized.Length;
                int i = 0;

                while (i < len)
                {
                    if (normalized[i] == '\n')
                    {
                        lines.Add(new WrappedTextLine { text = currentLine, startIndex = currentLineStart });
                        i++;
                        currentLine = "";
                        currentLineStart = i;
                        continue;
                    }

                    if (normalized[i] == ' ')
                    {
                        i++;
                        if (currentLine.Length == 0)
                        {
                            currentLineStart = i;
                        }
                        continue;
                    }

                    int wordStart = i;
                    while (i < len && normalized[i] != ' ' && normalized[i] != '\n')
                    {
                        i++;
                    }
                    string word = normalized.Substring(wordStart, i - wordStart);

                    if (currentLine.Length == 0)
                    {
                        AppendWordOrBreak(word, wordStart, style, safeWidth, lines, out currentLine, out currentLineStart);
                    }
                    else
                    {
                        string candidate = currentLine + " " + word;
                        s_measureContent.text = candidate;
                        if (style.CalcSize(s_measureContent).x <= safeWidth)
                        {
                            currentLine = candidate;
                        }
                        else
                        {
                            lines.Add(new WrappedTextLine { text = currentLine, startIndex = currentLineStart });
                            AppendWordOrBreak(word, wordStart, style, safeWidth, lines, out currentLine, out currentLineStart);
                        }
                    }
                }

                if (currentLine.Length > 0 || (len > 0 && normalized[len - 1] == '\n') || lines.Count == 0)
                {
                    lines.Add(new WrappedTextLine { text = currentLine, startIndex = currentLineStart });
                }
            }
            finally
            {
                style.wordWrap = oldWrap;
                style.padding = oldPad;
            }

            return lines;
        }

        private static void AppendWordOrBreak(
            string word,
            int wordStart,
            GUIStyle style,
            float safeWidth,
            List<WrappedTextLine> lines,
            out string currentLine,
            out int currentLineStart)
        {
            s_measureContent.text = word;
            if (style.CalcSize(s_measureContent).x <= safeWidth)
            {
                currentLine = word;
                currentLineStart = wordStart;
                return;
            }

            string chunk = "";
            int chunkStart = wordStart;
            for (int c = 0; c < word.Length; c++)
            {
                string nextChunk = chunk + word[c];
                s_measureContent.text = nextChunk;
                if (chunk.Length > 0 && style.CalcSize(s_measureContent).x > safeWidth)
                {
                    lines.Add(new WrappedTextLine { text = chunk, startIndex = chunkStart });
                    chunk = word[c].ToString();
                    chunkStart = wordStart + c;
                }
                else
                {
                    chunk = nextChunk;
                }
            }
            currentLine = chunk;
            currentLineStart = chunkStart;
        }

        public static float MeasureBlockHeight(List<WrappedTextLine> lines, float lineStep, float emptyLineFactor = 0.45f)
        {
            if (lines == null || lines.Count == 0) return 0f;
            float total = 0f;
            for (int i = 0; i < lines.Count; i++)
            {
                total += string.IsNullOrEmpty(lines[i].text) ? lineStep * emptyLineFactor : lineStep;
            }
            return total;
        }

        public static void DrawWrappedLines(
            Rect area,
            List<WrappedTextLine> lines,
            float lineStep,
            GUIStyle style,
            Color textColor,
            Color shadowColor,
            Vector2 shadowOffset,
            bool verticalCenter = false,
            int maxVisibleChars = -1,
            float emptyLineFactor = 0.45f)
        {
            if (lines == null || lines.Count == 0 || style == null) return;

            bool oldWrap = style.wordWrap;
            TextAnchor oldAlign = style.alignment;
            RectOffset oldPad = style.padding;
            Color oldN = style.normal.textColor;
            Color oldH = style.hover.textColor;
            Color oldA = style.active.textColor;
            Color oldF = style.focused.textColor;
            Color oldContent = GUI.contentColor;

            style.wordWrap = false;
            style.padding = new RectOffset(0, 0, 0, 0);
            style.alignment = ToSingleLineHorizontalAlign(oldAlign);
            GUI.contentColor = Color.white;

            try
            {
                float totalH = MeasureBlockHeight(lines, lineStep, emptyLineFactor);
                float cursorY = verticalCenter
                    ? area.y + Mathf.Max(0f, (area.height - totalH) * 0.5f)
                    : area.y;

                float drawLineH = Mathf.Max(lineStep, Mathf.CeilToInt(style.fontSize * 1.75f));

                for (int i = 0; i < lines.Count; i++)
                {
                    WrappedTextLine line = lines[i];
                    float step = string.IsNullOrEmpty(line.text) ? lineStep * emptyLineFactor : lineStep;

                    if (!string.IsNullOrEmpty(line.text))
                    {
                        string toDraw = line.text;
                        if (maxVisibleChars >= 0)
                        {
                            int avail = maxVisibleChars - line.startIndex;
                            if (avail <= 0)
                            {
                                break;
                            }
                            if (avail < line.text.Length)
                            {
                                toDraw = line.text.Substring(0, avail);
                            }
                        }

                        if (!string.IsNullOrEmpty(toDraw))
                        {
                            float lineCenterY = cursorY + step * 0.5f;
                            Rect lineRect = new Rect(area.x, lineCenterY - drawLineH * 0.5f, area.width, drawLineH);

                            if (shadowColor.a > 0.01f)
                            {
                                SetTextColors(style, shadowColor);
                                GUI.Label(
                                    new Rect(lineRect.x + shadowOffset.x, lineRect.y + shadowOffset.y, lineRect.width, lineRect.height),
                                    toDraw,
                                    style);
                            }

                            SetTextColors(style, textColor);
                            GUI.Label(lineRect, toDraw, style);
                        }
                    }

                    cursorY += step;
                }
            }
            finally
            {
                style.wordWrap = oldWrap;
                style.alignment = oldAlign;
                style.padding = oldPad;
                style.normal.textColor = oldN;
                style.hover.textColor = oldH;
                style.active.textColor = oldA;
                style.focused.textColor = oldF;
                GUI.contentColor = oldContent;
            }
        }

        private static void SetTextColors(GUIStyle style, Color c)
        {
            style.normal.textColor = c;
            style.hover.textColor = c;
            style.active.textColor = c;
            style.focused.textColor = c;
        }

        private static TextAnchor ToSingleLineHorizontalAlign(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.UpperLeft:
                case TextAnchor.MiddleLeft:
                case TextAnchor.LowerLeft:
                    return TextAnchor.MiddleLeft;
                case TextAnchor.UpperRight:
                case TextAnchor.MiddleRight:
                case TextAnchor.LowerRight:
                    return TextAnchor.MiddleRight;
                default:
                    return TextAnchor.MiddleCenter;
            }
        }
    }
}
