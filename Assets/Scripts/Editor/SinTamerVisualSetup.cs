using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SoulOfTheRelic.Editor
{
    public static class SinTamerVisualSetup
    {
        private const string PrefabRoot = "Assets/Prefabs";
        private const string EntitiesFolder = "Assets/Prefabs/Entities";
        private const string EnvironmentFolder = "Assets/Prefabs/Environment";
        private const string UiFolder = "Assets/Prefabs/UI";
        private const string MaterialsFolder = "Assets/Materials";
        private const string AnimationsFolder = "Assets/Animations";
        private const string SoLevelsFolder = "Assets/ScriptableObjects/Levels";
        private const string SoAudioFolder = "Assets/ScriptableObjects/Audio";
        private const string SoAchievementsFolder = "Assets/ScriptableObjects/Achievements";

        [MenuItem("Sin Tamer/0. Dựng Prefabs, Animation, ScriptableObject & Inspector", false, 99)]
        public static void SetupVisualAssetsMenu()
        {
            SetupVisualAssetsAndInspector(showDialog: true);
        }

        public static void SetupVisualAssetsAndInspector(bool showDialog = false)
        {
            EnsureFolder(PrefabRoot);
            EnsureFolder(EntitiesFolder);
            EnsureFolder(EnvironmentFolder);
            EnsureFolder(UiFolder);
            EnsureFolder(MaterialsFolder);
            EnsureFolder("Assets/ScriptableObjects");
            EnsureFolder(SoLevelsFolder);
            EnsureFolder(SoAudioFolder);
            EnsureFolder(SoAchievementsFolder);
            EnsureFolder(AnimationsFolder);

            // 1. Create standard 2D Materials
            Material matDefault = CreateOrUpdateMaterial($"{MaterialsFolder}/Mat_SpriteDefault.mat", "Sprites/Default", Color.white);
            CreateOrUpdateMaterial($"{MaterialsFolder}/Mat_BossWhiteFlash.mat", "GUI/Text Shader", Color.white);
            CreateOrUpdateMaterial($"{MaterialsFolder}/Mat_TorchAdditiveGlow.mat", "Sprites/Default", new Color(1.0f, 0.72f, 0.28f, 0.85f));

            // 2. Load & ensure Sprite imports for 2D Entities & Environment (keep sin_tamer_app_icon.png as Default)
            Sprite spPlayer = LoadSpriteAsset("Assets/Sprites/Entities/sprite_chibi_sin.png", 200f);
            Sprite spSkel1 = LoadSpriteAsset("Assets/Sprites/Entities/Skeleton_Ch1/skeleton_idle_0.png", 92f);
            Sprite spSkel2 = LoadSpriteAsset("Assets/Sprites/Entities/Skeleton_Ch2/skeleton_idle_0.png", 92f);
            Sprite spSkel3 = LoadSpriteAsset("Assets/Sprites/Entities/Skeleton_Ch3/skeleton_idle_0.png", 92f);
            Sprite spBoulder1 = LoadSpriteAsset("Assets/Sprites/Entities/boulder_mossy_ch1.png", 220f);
            Sprite spBoulder2 = LoadSpriteAsset("Assets/Sprites/Entities/boulder_gold_ch2.png", 150f);
            Sprite spBoulder3 = LoadSpriteAsset("Assets/Sprites/Entities/boulder_wrath_ch3.png", 150f);
            Sprite spKey = LoadSpriteAsset("Assets/Sprites/Entities/item_key_2d.png", 256f);
            Sprite spGate = LoadSpriteAsset("Assets/Sprites/Entities/obstacle_gate_2d.png", 100f);
            Sprite spSpikesUp = LoadSpriteAsset("Assets/Sprites/Tiles/obstacle_spikes_up.png", 256f);
            Sprite spSpikesDown = LoadSpriteAsset("Assets/Sprites/Tiles/obstacle_spikes_down.png", 256f);

            Sprite spBelphegor = LoadSpriteAsset("Assets/Sprites/Entities/Belphegor/belphegor_idle_0.png", 100f);
            Sprite spImper = LoadSpriteAsset("Assets/Sprites/Entities/Imper/imper_idle_0.png", 100f);
            Sprite spMammon = LoadSpriteAsset("Assets/Sprites/Entities/Mammon/mammon_idle_0.png", 100f);
            Sprite spImphero = LoadSpriteAsset("Assets/Sprites/Entities/Imphero/imphero_idle_0.png", 100f);
            Sprite spBehemoth = LoadSpriteAsset("Assets/Sprites/Entities/Behemoth/behemoth_arena_idle_0.png", 100f);

            List<Sprite> stageBackdrops = new List<Sprite>();
            for (int i = 1; i <= 9; i++)
            {
                Sprite bg = LoadSpriteAsset($"Assets/Sprites/Environment/map{i}_stage.png", 100f);
                if (bg != null) stageBackdrops.Add(bg);
            }

            // 3. Create real 2D Sprite AnimationClips (10) & AnimatorControllers (9)
            AnimationClip animSinIdle = CreateSpriteAnim("Sin_Idle", "Assets/Sprites/Entities/Sin/sin_idle_{0}.png", 12, 12f, 200f, true);
            AnimationClip animSinKick = CreateSpriteAnim("Sin_Kick", "Assets/Sprites/Entities/Sin/sin_kick_{0}.png", 6, 18f, 200f, false);
            AnimatorController ctrlSin = CreateAnimatorController("Sin_Animator", animSinIdle, animSinKick, "Kick");

            AnimatorController ctrlSkel1 = CreateAnimatorController("Skeleton_Ch1_Animator",
                CreateSpriteAnim("Skeleton_Ch1_Idle", "Assets/Sprites/Entities/Skeleton_Ch1/skeleton_idle_{0}.png", 12, 10f, 92f, true));
            AnimatorController ctrlSkel2 = CreateAnimatorController("Skeleton_Ch2_Animator",
                CreateSpriteAnim("Skeleton_Ch2_Idle", "Assets/Sprites/Entities/Skeleton_Ch2/skeleton_idle_{0}.png", 12, 10f, 92f, true));
            AnimatorController ctrlSkel3 = CreateAnimatorController("Skeleton_Ch3_Animator",
                CreateSpriteAnim("Skeleton_Ch3_Idle", "Assets/Sprites/Entities/Skeleton_Ch3/skeleton_idle_{0}.png", 12, 10f, 92f, true));

            AnimatorController ctrlBelphegor = CreateAnimatorController("Belphegor_Animator",
                CreateSpriteAnim("Belphegor_Idle", "Assets/Sprites/Entities/Belphegor/belphegor_idle_{0}.png", 12, 10f, 100f, true));
            AnimatorController ctrlImper = CreateAnimatorController("Imper_Animator",
                CreateSpriteAnim("Imper_Idle", "Assets/Sprites/Entities/Imper/imper_idle_{0}.png", 12, 10f, 100f, true));
            AnimatorController ctrlMammon = CreateAnimatorController("Mammon_Animator",
                CreateSpriteAnim("Mammon_Idle", "Assets/Sprites/Entities/Mammon/mammon_idle_{0}.png", 12, 10f, 100f, true));
            AnimatorController ctrlImphero = CreateAnimatorController("Imphero_Animator",
                CreateSpriteAnim("Imphero_Idle", "Assets/Sprites/Entities/Imphero/imphero_idle_{0}.png", 12, 10f, 100f, true));
            AnimatorController ctrlBehemoth = CreateAnimatorController("Behemoth_Animator",
                CreateSpriteAnim("Behemoth_Idle", "Assets/Sprites/Entities/Behemoth/behemoth_arena_idle_{0}.png", 12, 10f, 100f, true));

            // 4. Create ScriptableObjects (10 Levels + AudioLibrary + AchievementCatalog)
            int soLevelCount = CreateLevelScriptableObjects();
            CreateAudioLibrarySO();
            CreateAchievementCatalogSO();

            // 5. Create real Prefabs with SpriteRenderer + Material + Animator + Gameplay components
            GameObject pfPlayer = SaveEntityPrefab($"{EntitiesFolder}/Player_Sin.prefab", "Player_Sin", spPlayer, 10, typeof(PlayerController), ctrlSin, matDefault);
            GameObject pfSkel1 = SaveEntityPrefab($"{EntitiesFolder}/Enemy_Skeleton_Ch1.prefab", "Enemy_Skeleton_Ch1", spSkel1, 8, typeof(Enemy), ctrlSkel1, matDefault);
            GameObject pfSkel2 = SaveEntityPrefab($"{EntitiesFolder}/Enemy_Skeleton_Ch2.prefab", "Enemy_Skeleton_Ch2", spSkel2, 8, typeof(Enemy), ctrlSkel2, matDefault);
            GameObject pfSkel3 = SaveEntityPrefab($"{EntitiesFolder}/Enemy_Skeleton_Ch3.prefab", "Enemy_Skeleton_Ch3", spSkel3, 8, typeof(Enemy), ctrlSkel3, matDefault);

            GameObject pfBelphegor = SaveEntityPrefab($"{EntitiesFolder}/Boss_Belphegor.prefab", "Boss_Belphegor", spBelphegor, 9, typeof(BossEntity), ctrlBelphegor, matDefault);
            GameObject pfImper = SaveEntityPrefab($"{EntitiesFolder}/Boss_Imper.prefab", "Boss_Imper", spImper, 9, typeof(BossEntity), ctrlImper, matDefault);
            GameObject pfMammon = SaveEntityPrefab($"{EntitiesFolder}/Boss_Mammon.prefab", "Boss_Mammon", spMammon, 9, typeof(BossEntity), ctrlMammon, matDefault);
            GameObject pfImphero = SaveEntityPrefab($"{EntitiesFolder}/Boss_Imphero.prefab", "Boss_Imphero", spImphero, 9, typeof(BossEntity), ctrlImphero, matDefault);
            GameObject pfBehemoth = SaveEntityPrefab($"{EntitiesFolder}/Boss_Behemoth.prefab", "Boss_Behemoth", spBehemoth, 9, typeof(BossEntity), ctrlBehemoth, matDefault);

            GameObject pfBoulder1 = SaveEntityPrefab($"{EnvironmentFolder}/Boulder_Ch1.prefab", "Boulder_Ch1", spBoulder1, 6, typeof(PushableBlock), null, matDefault);
            GameObject pfBoulder2 = SaveEntityPrefab($"{EnvironmentFolder}/Boulder_Ch2.prefab", "Boulder_Ch2", spBoulder2, 6, typeof(PushableBlock), null, matDefault);
            GameObject pfBoulder3 = SaveEntityPrefab($"{EnvironmentFolder}/Boulder_Ch3.prefab", "Boulder_Ch3", spBoulder3, 6, typeof(PushableBlock), null, matDefault);
            GameObject pfKey = SaveEntityPrefab($"{EnvironmentFolder}/Key_Gold.prefab", "Key_Gold", spKey, 7, typeof(KeyItem), null, matDefault);
            GameObject pfGate = SaveEntityPrefab($"{EnvironmentFolder}/Gate_Locked.prefab", "Gate_Locked", spGate, 6, typeof(Gate), null, matDefault);

            // 6. Create UGUI Showcase Canvas Prefab & place in Scene (auto-hides on Play via EditorPreviewCanvas)
            GameObject pfUiCanvas = CreateUiShowcasePrefab();
            PlaceUiShowcaseInScene(pfUiCanvas);

            // 7. Populate GameController Inspector fields
            GameObject controller = GameObject.Find("GameController");
            if (controller == null)
            {
                controller = new GameObject("GameController");
            }

            if (controller.GetComponent<GridManager>() == null) controller.AddComponent<GridManager>();
            BoardBuilder builder = controller.GetComponent<BoardBuilder>() ?? controller.AddComponent<BoardBuilder>();
            if (controller.GetComponent<SinMarkManager>() == null) controller.AddComponent<SinMarkManager>();
            if (controller.GetComponent<SinJudgmentManager>() == null) controller.AddComponent<SinJudgmentManager>();
            if (controller.GetComponent<SinMachineBossManager>() == null) controller.AddComponent<SinMachineBossManager>();
            if (controller.GetComponent<ScreenTransition>() == null) controller.AddComponent<ScreenTransition>();
            HUDManager hud = controller.GetComponent<HUDManager>() ?? controller.AddComponent<HUDManager>();
            StoryCutsceneController cutscene = controller.GetComponent<StoryCutsceneController>() ?? controller.AddComponent<StoryCutsceneController>();
            if (controller.GetComponent<GameManager>() == null) controller.AddComponent<GameManager>();

            Undo.RecordObject(builder, "Assign Sin Tamer Visual Library");
            builder.prefabPlayer = pfPlayer;
            builder.prefabSkeletonCh1 = pfSkel1;
            builder.prefabSkeletonCh2 = pfSkel2;
            builder.prefabSkeletonCh3 = pfSkel3;
            builder.prefabBoulderCh1 = pfBoulder1;
            builder.prefabBoulderCh2 = pfBoulder2;
            builder.prefabBoulderCh3 = pfBoulder3;
            builder.prefabKey = pfKey;
            builder.prefabGate = pfGate;
            builder.prefabBossBelphegor = pfBelphegor;
            builder.prefabBossImper = pfImper;
            builder.prefabBossMammon = pfMammon;
            builder.prefabBossImphero = pfImphero;
            builder.prefabBossBehemoth = pfBehemoth;

            builder.inspectorPlayerSprite = spPlayer;
            builder.inspectorSkeletonCh1 = spSkel1;
            builder.inspectorSkeletonCh2 = spSkel2;
            builder.inspectorSkeletonCh3 = spSkel3;
            builder.inspectorBoulderCh1 = spBoulder1;
            builder.inspectorBoulderCh2 = spBoulder2;
            builder.inspectorBoulderCh3 = spBoulder3;
            builder.inspectorKeySprite = spKey;
            builder.inspectorGateSprite = spGate;
            builder.inspectorSpikesUp = spSpikesUp;
            builder.inspectorSpikesDown = spSpikesDown;
            builder.inspectorStageBackdrops = stageBackdrops.ToArray();
            EditorUtility.SetDirty(builder);

            SerializedObject hudSo = new SerializedObject(hud);
            SetTex(hudSo, "inspectorSkull", "Assets/Sprites/UI/ui_turn_skull.png");
            SetTex(hudSo, "inspectorFrameLeft", "Assets/Sprites/UI/frame_tamer_left.png");
            SetTex(hudSo, "inspectorFrameRight", "Assets/Sprites/UI/frame_tamer_right.png");
            SetTex(hudSo, "inspectorDialogueBG", "Assets/Sprites/UI/dialogueBG_hell.png");
            SetTex(hudSo, "inspectorDialogueBGSwamp", "Assets/Sprites/UI/dialogueBG_swamp.png");
            SetTex(hudSo, "inspectorDialogueBGDesert", "Assets/Sprites/UI/dialogueBG_desert.png");
            SetTex(hudSo, "inspectorDialogueBGWrath", "Assets/Sprites/Environment/SinMachine/sm_dialogue_bg_wrath.png");
            SetTex(hudSo, "inspectorDialogueBtn", "Assets/Sprites/UI/dialogue_button.png");
            SetTex(hudSo, "inspectorDialogueBtnActive", "Assets/Sprites/UI/dialogue_button_active.png");
            SetTex(hudSo, "inspectorDialogueSuccessBanner", "Assets/Sprites/UI/dialogue_success_banner.png");
            SetTex(hudSo, "inspectorPausePanel", "Assets/Sprites/UI/helltaker_pause_panel.png");
            SetTex(hudSo, "inspectorMarkPanel", "Assets/Sprites/UI/helltaker_mark_panel.png");
            SetTex(hudSo, "inspectorPortraitSin", "Assets/Sprites/Portraits/portrait_sin.png");
            SetTex(hudSo, "inspectorPortraitBelphegor", "Assets/Sprites/Portraits/portrait_belphegor_sad.png");
            SetTex(hudSo, "inspectorPortraitImper", "Assets/Sprites/Portraits/portrait_imper.png");
            SetTex(hudSo, "inspectorPortraitMammon", "Assets/Sprites/Portraits/portrait_mammon.png");
            SetTex(hudSo, "inspectorPortraitImphero", "Assets/Sprites/Portraits/portrait_imphero.png");
            SetTex(hudSo, "inspectorPortraitBehemoth", "Assets/Sprites/Portraits/portrait_behemoth.png");
            SetTexArray(hudSo, "inspectorAchievementIcons", new string[]
            {
                "Assets/Sprites/UI/Achievements/ach_sintamer.png",
                "Assets/Sprites/UI/Achievements/ach_slothtamer.png",
                "Assets/Sprites/UI/Achievements/ach_greedtamer.png",
                "Assets/Sprites/UI/Achievements/ach_heaventamer.png",
                "Assets/Sprites/UI/Achievements/ach_queentamer.png",
                "Assets/Sprites/UI/Achievements/ach_lifetamer.png",
                "Assets/Sprites/UI/Achievements/ach_battletamer.png",
                "Assets/Sprites/UI/Achievements/ach_puzzletamer.png",
                "Assets/Sprites/UI/Achievements/ach_pathtamer.png",
                "Assets/Sprites/UI/Achievements/ach_shattertamer.png",
                "Assets/Sprites/UI/Achievements/ach_gatetamer.png",
                "Assets/Sprites/UI/Achievements/ach_abysstamer.png"
            });
            hudSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(hud);

            SerializedObject csSo = new SerializedObject(cutscene);
            SetTex(csSo, "inspectorMainMenuArt", "Assets/Sprites/UI/main_menu_7_sins.png");
            SetTex(csSo, "inspectorLoadingSplash", "Assets/Sprites/Cutscenes/Intro/loading_splash.png");
            SetTex(csSo, "inspectorMenuBtnIdle", "Assets/Sprites/UI/helltaker_menu_btn_idle.png");
            SetTex(csSo, "inspectorMenuBtnActive", "Assets/Sprites/UI/helltaker_menu_btn_active.png");
            SetTex(csSo, "inspectorAppLogo", "Assets/Sprites/UI/sin_tamer_app_icon.png");
            SetTex(csSo, "inspectorMenuTitleLogo", "Assets/Sprites/UI/sin_tamer_title_logo.png");
            SetTexArray(csSo, "inspectorIntroScenes", new string[]
            {
                "Assets/Sprites/Cutscenes/Intro/intro_01_sofa.png",
                "Assets/Sprites/Cutscenes/Intro/intro_02_dream.png",
                "Assets/Sprites/Cutscenes/Intro/intro_03_crash.png",
                "Assets/Sprites/Cutscenes/Intro/intro_04_forest.png",
                "Assets/Sprites/Cutscenes/Intro/intro_05_guide.png",
                "Assets/Sprites/Cutscenes/Intro/intro_06_ruins.png"
            });
            SetTexArray(csSo, "inspectorCh1ToCh2Scenes", new string[]
            {
                "Assets/Sprites/Cutscenes/Ch1ToCh2/scene_1_portal_erupt.png",
                "Assets/Sprites/Cutscenes/Ch1ToCh2/scene_3_vortex.png",
                "Assets/Sprites/Cutscenes/Ch1ToCh2/scene_4_wakeup.png",
                "Assets/Sprites/Cutscenes/Ch1ToCh2/scene_5_desert.png"
            });
            SetTexArray(csSo, "inspectorCh2ToCh3Scenes", new string[]
            {
                "Assets/Sprites/Cutscenes/Ch2ToCh3/scene_1_desert_portal_calm.png",
                "Assets/Sprites/Cutscenes/Ch2ToCh3/scene_2_hell_vortex.png",
                "Assets/Sprites/Cutscenes/Ch2ToCh3/scene_3_hell_heatwave.png",
                "Assets/Sprites/Cutscenes/Ch2ToCh3/scene_4_hell_smirk_begin.png"
            });
            csSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(cutscene);

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Debug.Log($"[SinTamerVisualSetup] Đã dựng 3 Materials, 10 AnimationClips, 9 AnimatorControllers, {soLevelCount + 2} ScriptableObjects, 15 Prefabs, UI_EditorShowcase_Canvas và gán Inspector.");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "SIN TAMER — Đã Dựng Đủ Kiến Trúc Game Chuẩn",
                    "Hoàn tất!\n" +
                    "• 3 Materials trong Assets/Materials/\n" +
                    "• 10 AnimationClips (.anim) + 9 AnimatorControllers (.controller) trong Assets/Animations/\n" +
                    $"• {soLevelCount} LevelConfigSO + AudioLibrarySO + AchievementCatalogSO trong Assets/ScriptableObjects/\n" +
                    "• 15 Prefabs (có Animator + SpriteRenderer) trong Assets/Prefabs/\n" +
                    "• UI_EditorShowcase_Canvas trong Scene & toàn bộ ảnh trên Inspector GameController!\n\n" +
                    "Nhớ bấm Ctrl+S để lưu SampleScene.unity trước khi Build.",
                    "OK");
            }
        }

        private static Material CreateOrUpdateMaterial(string assetPath, string shaderName, Color tint)
        {
            Shader shader = Shader.Find(shaderName) ?? Shader.Find("Sprites/Default");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null)
            {
                mat = new Material(shader);
                mat.color = tint;
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                mat.shader = shader;
                mat.color = tint;
                EditorUtility.SetDirty(mat);
            }
            return mat;
        }

        private static AnimationClip CreateSpriteAnim(string clipName, string pathFormat, int frameCount, float fps, float ppu, bool loop)
        {
            string clipPath = $"{AnimationsFolder}/{clipName}.anim";
            List<ObjectReferenceKeyframe> keyList = new List<ObjectReferenceKeyframe>();
            float frameTime = 1f / Mathf.Max(1f, fps);

            for (int i = 0; i < frameCount; i++)
            {
                string framePath = string.Format(pathFormat, i);
                Sprite sp = LoadSpriteAsset(framePath, ppu);
                if (sp != null)
                {
                    keyList.Add(new ObjectReferenceKeyframe
                    {
                        time = i * frameTime,
                        value = sp
                    });
                }
            }

            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, clipPath);
            }
            else
            {
                clip.ClearCurves();
            }

            clip.frameRate = fps;
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (keyList.Count > 0)
            {
                EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
                AnimationUtility.SetObjectReferenceCurve(clip, binding, keyList.ToArray());
            }

            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static AnimatorController CreateAnimatorController(string ctrlName, AnimationClip idleClip, AnimationClip secondaryClip = null, string secondaryTrigger = "")
        {
            string ctrlPath = $"{AnimationsFolder}/{ctrlName}.controller";
            if (File.Exists(ctrlPath))
            {
                AssetDatabase.DeleteAsset(ctrlPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState idleState = sm.AddState("Idle");
            idleState.motion = idleClip;
            sm.defaultState = idleState;

            if (secondaryClip != null && !string.IsNullOrEmpty(secondaryTrigger))
            {
                controller.AddParameter(secondaryTrigger, AnimatorControllerParameterType.Trigger);
                AnimatorState actState = sm.AddState(secondaryTrigger);
                actState.motion = secondaryClip;

                AnimatorStateTransition toAct = idleState.AddTransition(actState);
                toAct.hasExitTime = false;
                toAct.duration = 0.02f;
                toAct.AddCondition(AnimatorConditionMode.If, 0f, secondaryTrigger);

                AnimatorStateTransition backIdle = actState.AddTransition(idleState);
                backIdle.hasExitTime = true;
                backIdle.exitTime = 0.95f;
                backIdle.duration = 0.05f;
            }

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static int CreateLevelScriptableObjects()
        {
            List<LevelData> levels = LevelDatabase.GetAllLevels(true);
            for (int i = 0; i < levels.Count; i++)
            {
                LevelData lv = levels[i];
                string assetPath = $"{SoLevelsFolder}/Level_{i + 1:00}_{lv.levelCode}.asset";
                LevelConfigSO so = AssetDatabase.LoadAssetAtPath<LevelConfigSO>(assetPath);
                if (so == null)
                {
                    so = ScriptableObject.CreateInstance<LevelConfigSO>();
                    AssetDatabase.CreateAsset(so, assetPath);
                }

                so.levelCode = lv.levelCode;
                so.levelName = lv.levelName;
                so.chapter = lv.chapter;
                so.phase = lv.phase;
                so.sinType = lv.sinType;
                so.bossId = lv.bossId;
                so.isSinMachineBoss = lv.isSinMachineBoss;
                so.maxTurns = lv.maxTurns;
                so.parMoves = lv.parMoves;
                so.width = lv.width;
                so.height = lv.height;
                so.backdropSprite = !string.IsNullOrEmpty(lv.backdropPath) ? LoadSpriteAsset(lv.backdropPath, 100f) : null;
                so.layout = lv.layout != null ? (string[])lv.layout.Clone() : Array.Empty<string>();
                EditorUtility.SetDirty(so);
            }
            return levels.Count;
        }

        private static void CreateAudioLibrarySO()
        {
            string assetPath = $"{SoAudioFolder}/SinTamer_AudioLibrary.asset";
            AudioLibrarySO so = AssetDatabase.LoadAssetAtPath<AudioLibrarySO>(assetPath);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<AudioLibrarySO>();
                AssetDatabase.CreateAsset(so, assetPath);
            }

            so.bgmMenu = LoadClip("Assets/Audio/BGM/Apropos.wav");
            so.bgmGameplay = LoadClip("Assets/Audio/BGM/Vitality.wav");
            so.bgmBossTension = LoadClip("Assets/Audio/BGM/Alchemy.wav");
            so.bgmBossBattle = LoadClip("Assets/Audio/BGM/Epitomize.wav");
            so.bgmLuminescent = LoadClip("Assets/Audio/BGM/Luminescent.wav");
            so.bgmTitanium = LoadClip("Assets/Audio/BGM/Titanium.wav");

            so.sfxStep = LoadClip("Assets/Audio/SFX/character_move_01.wav");
            so.sfxBump = LoadClips("Assets/Audio/SFX/door_closed_kick_01.wav", "Assets/Audio/SFX/door_closed_kick_02.wav", "Assets/Audio/SFX/door_closed_kick_03.wav");
            so.sfxRockKick = LoadClips("Assets/Audio/SFX/stone_kick_01.wav", "Assets/Audio/SFX/stone_kick_02.wav", "Assets/Audio/SFX/stone_kick_03.wav");
            so.sfxEnemyKick = LoadClips("Assets/Audio/SFX/enemy_kick_01.wav", "Assets/Audio/SFX/enemy_kick_02.wav", "Assets/Audio/SFX/enemy_kick_03.wav");
            so.sfxEnemyDie = LoadClips("Assets/Audio/SFX/enemy_die_01.wav", "Assets/Audio/SFX/enemy_die_02.wav", "Assets/Audio/SFX/enemy_die_03.wav");
            so.sfxSpikesDamage = LoadClips("Assets/Audio/SFX/spikes_damage_01.wav", "Assets/Audio/SFX/spikes_damage_02.wav");
            so.sfxKeyPickup = LoadClip("Assets/Audio/SFX/key_pick_up_01.wav");
            so.sfxDoorOpen = LoadClip("Assets/Audio/SFX/door_opening_01.wav");
            so.sfxPlayerDeath = LoadClip("Assets/Audio/SFX/player_death_01.wav");

            so.sfxMachineStart = LoadClip("Assets/Audio/SFX/boss_machine_start_01.wav");
            so.sfxMachineLoop = LoadClip("Assets/Audio/SFX/boss_machine_loop_01.wav");
            so.sfxMachineOff = LoadClip("Assets/Audio/SFX/boss_machine_off_01.wav");
            so.sfxChainBlink = LoadClips("Assets/Audio/SFX/boss_chain_blink_01.wav", "Assets/Audio/SFX/boss_chain_blink_02.wav", "Assets/Audio/SFX/boss_chain_blink_03.wav", "Assets/Audio/SFX/boss_chain_blink_04.wav");
            so.sfxChainShow = LoadClips("Assets/Audio/SFX/boss_big_chain_show_01.wav", "Assets/Audio/SFX/boss_big_chain_show_02.wav");
            so.sfxChainMove = LoadClips("Assets/Audio/SFX/chainMove1A.wav", "Assets/Audio/SFX/chainMove1B.wav", "Assets/Audio/SFX/chainMove2A.wav", "Assets/Audio/SFX/chainMove2B.wav");
            so.sfxChainKickLeft = LoadClips("Assets/Audio/SFX/boss_chain_kick_01L.wav", "Assets/Audio/SFX/boss_chain_kick_02L.wav", "Assets/Audio/SFX/boss_chain_kick_03L.wav");
            so.sfxChainKickRight = LoadClips("Assets/Audio/SFX/boss_chain_kick_01R.wav", "Assets/Audio/SFX/boss_chain_kick_02R.wav", "Assets/Audio/SFX/boss_chain_kick_03R.wav");
            so.sfxChainHitsPlayer = LoadClips("Assets/Audio/SFX/boss_chain_damage_01.wav", "Assets/Audio/SFX/boss_chain_damage_02.wav", "Assets/Audio/SFX/boss_chain_damage_03.wav");
            so.sfxChainBreak = LoadClips("Assets/Audio/SFX/boss_chain_break_01.wav", "Assets/Audio/SFX/boss_chain_break_01L.wav", "Assets/Audio/SFX/boss_chain_break_01R.wav");
            so.sfxJudgementBind = LoadClip("Assets/Audio/SFX/judgement_chain_bind_01.wav");
            so.sfxJudgementSummon = LoadClip("Assets/Audio/SFX/judgement_chain_summon_01.wav");
            so.sfxJudgementSpell = LoadClip("Assets/Audio/SFX/judgement_spell_cast_01.wav");

            so.sfxUiConfirm = LoadClip("Assets/Audio/SFX/button_menu_confirm_01.wav");
            so.sfxUiHighlight = LoadClip("Assets/Audio/SFX/button_menu_highlight_01.wav");
            so.sfxDialogueSuccess = LoadClip("Assets/Audio/SFX/dialogue_success_01.wav");
            so.sfxAchievementUnlock = LoadClip("Assets/Audio/SFX/ancient_inscription_pickup_01.wav");

            EditorUtility.SetDirty(so);
        }

        private static void CreateAchievementCatalogSO()
        {
            string assetPath = $"{SoAchievementsFolder}/SinTamer_Achievements.asset";
            AchievementCatalogSO so = AssetDatabase.LoadAssetAtPath<AchievementCatalogSO>(assetPath);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<AchievementCatalogSO>();
                AssetDatabase.CreateAsset(so, assetPath);
            }

            so.lockedIconSprite = LoadSpriteAsset("Assets/Sprites/UI/Achievements/ach_locked.png", 100f);
            so.entries.Clear();

            AddAchEntry(so, "ACH_SINTAMER", "SIN TAMER", "Ác Quỷ Bắt Đầu Cuộc Chinh Phạt", "Hoàn thành Màn 1.", false, "ach_sintamer.png");
            AddAchEntry(so, "ACH_SLOTHTAMER", "SLOTH TAMER", "Giấc Ngủ Ngàn Năm", "Chinh phục Belphegor tại Màn 3.", false, "ach_slothtamer.png");
            AddAchEntry(so, "ACH_GREEDTAMER", "GREED TAMER", "Kho Báu Vô Giá", "Chiêu mộ Nữ Bá Tước Mammon tại Màn 6.", false, "ach_greedtamer.png");
            AddAchEntry(so, "ACH_HEAVENTAMER", "HEAVEN TAMER", "Đoạn Tuyệt Xiềng Xích", "Đánh bại Cỗ Máy Phẫn Nộ và chiêu mộ Behemoth tại Màn 10.", false, "ach_heaventamer.png");
            AddAchEntry(so, "ACH_QUEENTAMER", "QUEEN TAMER", "Lời Thề Dưới Ánh Nến", "Chọn ở lại cùng Thất Đại Tội bên bàn tiệc bánh kếp & rượu vang.", false, "ach_queentamer.png");
            AddAchEntry(so, "ACH_LIFETAMER", "LIFE TAMER", "Khúc Nhạc Hồi Sinh (Bí mật)", "Chọn quay trở về thế giới cũ ở ngã rẽ định mệnh cuối cùng.", true, "ach_lifetamer.png");
            AddAchEntry(so, "ACH_BATTLETAMER", "BATTLE TAMER", "Vũ Điệu Giữa Lằn Xích", "Vượt qua Màn 10 (Sin Machine) mà không tử nạn lần nào.", false, "ach_battletamer.png");
            AddAchEntry(so, "ACH_PUZZLETAMER", "PUZZLE TAMER", "Bậc Thầy Giải Đố", "Chiêu mộ đầy đủ cả 5 nữ quỷ: Belphegor, Imper, Mammon, Imphero, Behemoth.", false, "ach_puzzletamer.png");
            AddAchEntry(so, "ACH_PATHTAMER", "PATH TAMER", "Bước Chân Hoàn Hảo", "Vượt qua bất kỳ màn giải đố nào đúng bằng số bước tối ưu.", false, "ach_pathtamer.png");
            AddAchEntry(so, "ACH_SHATTERTAMER", "SHATTER TAMER", "Ngàn Lần Ngã Xuống (Bí mật)", "Thử thách ý chí: nhấn R (Reset) hoặc tử nạn đủ 10 lần.", true, "ach_shattertamer.png");
            AddAchEntry(so, "ACH_GATETAMER", "GATE TAMER", "Đôi Chân Nhanh Nhẹn", "Chạm bẫy gai ít nhất 10 lần mà vẫn kiên cường tiến bước.", false, "ach_gatetamer.png");
            AddAchEntry(so, "ACH_ABYSSTAMER", "ABYSS TAMER", "Lựa Chọn Định Mệnh (Bí mật)", "Gặp ít nhất 1 kết cục Bad Ending trong lúc đối thoại với Nữ Quỷ.", true, "ach_abysstamer.png");

            EditorUtility.SetDirty(so);
        }

        private static void AddAchEntry(AchievementCatalogSO so, string id, string title, string sub, string desc, bool isSecret, string iconFile)
        {
            so.entries.Add(new AchievementEntry
            {
                id = id,
                title = title,
                subtitle = sub,
                description = desc,
                isSecret = isSecret,
                iconSprite = LoadSpriteAsset($"Assets/Sprites/UI/Achievements/{iconFile}", 100f)
            });
        }

        private static AudioClip LoadClip(string path)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static AudioClip[] LoadClips(params string[] paths)
        {
            List<AudioClip> list = new List<AudioClip>();
            for (int i = 0; i < paths.Length; i++)
            {
                AudioClip c = LoadClip(paths[i]);
                if (c != null) list.Add(c);
            }
            return list.ToArray();
        }

        private static GameObject SaveEntityPrefab(
            string prefabPath,
            string objName,
            Sprite sprite,
            int sortingOrder,
            Type componentType,
            AnimatorController animCtrl,
            Material matDefault)
        {
            GameObject temp = new GameObject(objName);
            SpriteRenderer sr = temp.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            if (matDefault != null) sr.sharedMaterial = matDefault;

            if (animCtrl != null)
            {
                Animator anim = temp.AddComponent<Animator>();
                anim.runtimeAnimatorController = animCtrl;
            }

            if (componentType != null && temp.GetComponent(componentType) == null)
            {
                temp.AddComponent(componentType);
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
            UnityEngine.Object.DestroyImmediate(temp);
            return saved;
        }

        private static GameObject CreateUiShowcasePrefab()
        {
            string prefabPath = $"{UiFolder}/UI_MainMenu_Preview.prefab";
            GameObject root = new GameObject("UI_EditorShowcase_Canvas");
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            root.AddComponent<GraphicRaycaster>();
            root.AddComponent<EditorPreviewCanvas>();

            AddRawImageChild(root.transform, "MainMenuBackdrop", "Assets/Sprites/UI/main_menu_7_sins.png",
                new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0.92f));

            AddRawImageChild(root.transform, "GameLogo_TopLeft", "Assets/Sprites/UI/sin_tamer_app_icon.png",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(140f, -140f), new Vector2(200f, 200f), Color.white);

            AddRawImageChild(root.transform, "HUD_TurnFrame_Left", "Assets/Sprites/UI/frame_tamer_left.png",
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(160f, 140f), new Vector2(260f, 220f), Color.white);

            AddRawImageChild(root.transform, "HUD_MarkPanel_Right", "Assets/Sprites/UI/helltaker_mark_panel.png",
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-180f, 140f), new Vector2(300f, 220f), Color.white);

            AddRawImageChild(root.transform, "TitleButton_Preview", "Assets/Sprites/UI/helltaker_menu_btn_active.png",
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(460f, 78f), Color.white);

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static void PlaceUiShowcaseInScene(GameObject prefabAsset)
        {
            if (prefabAsset == null) return;
            GameObject existing = GameObject.Find("UI_EditorShowcase_Canvas");
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing);
            }
            GameObject instance = PrefabUtility.InstantiatePrefab(prefabAsset) as GameObject;
            if (instance != null)
            {
                instance.name = "UI_EditorShowcase_Canvas";
                instance.SetActive(false);
            }
        }

        private static void AddRawImageChild(
            Transform parent,
            string childName,
            string texPath,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            Color tint)
        {
            GameObject child = new GameObject(childName);
            child.transform.SetParent(parent, false);
            RectTransform rt = child.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            RawImage img = child.AddComponent<RawImage>();
            img.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            img.color = tint;
            img.raycastTarget = false;
        }

        private static Sprite LoadSpriteAsset(string path, float ppu)
        {
            if (!File.Exists(path)) return null;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }
                if (Mathf.Abs(importer.spritePixelsPerUnit - ppu) > 0.5f)
                {
                    importer.spritePixelsPerUnit = ppu;
                    dirty = true;
                }
                if (dirty)
                {
                    importer.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Texture2D LoadUiTextureAsset(string path)
        {
            if (File.Exists(path))
            {
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null && importer.npotScale != TextureImporterNPOTScale.None)
                {
                    importer.npotScale = TextureImporterNPOTScale.None;
                    importer.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void SetTex(SerializedObject so, string propName, string path)
        {
            SerializedProperty prop = so.FindProperty(propName);
            if (prop == null) return;
            prop.objectReferenceValue = LoadUiTextureAsset(path);
        }

        private static void SetTexArray(SerializedObject so, string propName, string[] paths)
        {
            SerializedProperty prop = so.FindProperty(propName);
            if (prop == null || !prop.isArray) return;
            prop.arraySize = paths.Length;
            for (int i = 0; i < paths.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = LoadUiTextureAsset(paths[i]);
            }
        }

        private static void EnsureFolder(string assetFolder)
        {
            if (AssetDatabase.IsValidFolder(assetFolder)) return;
            string parent = Path.GetDirectoryName(assetFolder).Replace('\\', '/');
            string folderName = Path.GetFileName(assetFolder);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
