using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    /// <summary>
    /// Helltaker Judgement / Sin Machine real-time boss battle engine for Level 10 (L03_4 — Behemoth).
    /// Clones 1:1 original Helltaker level11 Sin Machine sprites, layer stack, coordinates, animations,
    /// tiled attack chains, breakable anchor chains, diagonal gigachains, 4-pyre flames, and 3 story phases,
    /// while preserving exact manual PlayerController movement parity (no auto-scroll push, no hop).
    /// </summary>
    public class SinMachineBossManager : MonoBehaviour
    {
        public static SinMachineBossManager Instance { get; private set; }

        public bool IsActive { get; private set; } = false;

        private enum BossBattleState
        {
            Inactive,
            IntroDialogue,
            PhaseSurvive,
            PhaseAnchorChains,
            IntermissionDialogue,
            Phase3Surge,
            MachineDestruction,
            FinalJudgment,
            PlayerDying,
            Complete
        }

        private enum PlayerDamageSource
        {
            Chain,
            FloorSpike,
            SpikeJaw
        }

        private class ChainHazard
        {
            public List<Vector2Int> cells;
            public GameObject go;
            public GameObject warningGo;
            public SpriteRenderer warningSr;
            public GameObject chainBodyGo;
            public List<SpriteRenderer> linkRenderers = new List<SpriteRenderer>();
            public float age;
            public float telegraphDuration;
            public float shootDuration = 0.085f;
            public float activeHoldDuration = 0.165f;
            public float fadeDuration = 0.15f;
            public bool isActiveSlam;
            public bool whiteFlashedCleared;
            public bool hitChecked;
            public bool shardsSpawned;
            public Vector3 fullCenter;
            public Vector3 shootDir;
            public float fullWorldLen;
        }

        private class AnchorChainObj
        {
            public Vector2Int gridPos;
            public int hp = 4;
            public int maxHp = 4;
            public GameObject go;
            public SpriteRenderer sr;
            public int gigachainIndex = -1;
            public float hitFlashTimer;
            public float rattleTimer;
            public Vector3 baseWorldPos;
        }

        private class FloorSpikeNode
        {
            public Vector2Int gridPos;
            public bool groupB;
            public SpriteRenderer sr;
            public int visualStage; // 0=down, 1=warn, 2=thrusting, 3=up
            public float transitionTimer;
            public bool targetUp;
        }

        private class ShardParticle
        {
            public GameObject go;
            public SpriteRenderer sr;
            public Vector3 vel;
            public float rotSpeed;
            public float age;
            public float life;
        }

        private const int COLS = 7;
        private const int ROWS = 5;
        private const float TILE_SIZE = 1.0f;
        private const float GRID_OFFSET_Y = -1.0f;
        private const int MAX_FLAMES = 4;
        private const float ORIG_PPU = 100f;
        private const int CHAIN_MAX_HP = 500;
        private const int KICK_DAMAGE = 25;
        private const float RETRACT_SEC_PHASE1 = 10.0f;
        private const float RETRACT_SEC_PHASE2 = 7.5f;
        private const float RETRACT_SEC_PHASE3 = 5.0f;

        private static readonly float[] PYRE_X = { -4.70f, -2.60f, 2.60f, 4.70f };
        private static readonly Vector2[] GIGACHAIN_POS =
        {
            new Vector2(-6.15f, -0.55f),
            new Vector2( 6.15f, -0.55f),
            new Vector2( 6.15f,  2.15f),
            new Vector2(-6.15f,  2.15f)
        };

        private BossBattleState state = BossBattleState.Inactive;
        private int currentPhase = 1; // 1, 2, or 3
        private bool phase3InSubWaveB = false;
        private int playerHealth = MAX_FLAMES;
        private int phaseChainHp = CHAIN_MAX_HP;
        private float displayChainHp = CHAIN_MAX_HP;
        private int nextRetractThresholdHp = 375;
        private int escalationTier = 0;
        private float surviveTimer = 0f;
        private float chainBarFlashTimer = 0f;
        private Texture2D guiWhiteTex;
        private Texture2D texHpBarFrame;

        // Player state (exact PlayerController.cs parity)
        private Vector2Int playerGridPos = new Vector2Int(3, 2);
        private Vector3 playerMoveFrom;
        private Vector3 playerMoveTo;
        private float playerMoveT = 1f;
        private float playerKickTimer = 0f;
        private Vector2 playerKickDir = Vector2.zero;
        private float invulnTimer = 0f;
        private float hitFlashTimer = 0f;
        private bool facingRight = true;

        // Rhythm & arena animation clocks
        private float beatTimer = 0f;
        private float beatDuration = 0.40f;
        private int beatCounter = 0;
        private int waveStep = 0;
        private float bridgeScrollY = 0f;
        private float pitScrollY = 0f;
        private float sideChainScrollY = 0f;
        private bool machineRunning = false;
        private float spikeTopFlashTimer = 0f;
        private float spikeBotFlashTimer = 0f;
        private float lastSlamSfxTime = -10f;
        private float lastBlinkSfxTime = -10f;
        private float animTimer = 0f;
        private float behemothCastTimer = 0f;
        private float destructionSparkTimer = 0f;
        private float stateTimer = 0f;

        private GameObject arenaRoot;
        private Transform arenaTransform;
        private Material defaultSpriteMat;
        private Material whiteMaskMat;

        // Exact Helltaker Sin Machine arena parts
        private List<Transform> pitTransforms = new List<Transform>();
        private List<float> pitBaseY = new List<float>();
        private List<float> pitX = new List<float>();
        private List<Transform> bridgeChunkTransforms = new List<Transform>();
        private List<float> bridgeChunkBaseY = new List<float>();
        private List<Transform> sideChainTransforms = new List<Transform>();
        private List<float> sideChainBaseY = new List<float>();
        private List<float> sideChainX = new List<float>();

        private SpriteRenderer[] srGears = new SpriteRenderer[2];
        private SpriteRenderer[] srPistonBack = new SpriteRenderer[2];
        private SpriteRenderer[] srPistonTop1 = new SpriteRenderer[2];
        private SpriteRenderer[] srPistonTop2 = new SpriteRenderer[2];
        private Transform wheelTransform;
        private float currentWheelAngle = 72f;
        private SpriteRenderer srMist;
        private SpriteRenderer srEye;
        private SpriteRenderer[] srTopBorderSpikes = new SpriteRenderer[COLS];
        private SpriteRenderer[] srBotBorderSpikes = new SpriteRenderer[COLS];
        private List<SpriteRenderer> gigachainBaseRenderers = new List<SpriteRenderer>();
        private List<SpriteRenderer> gigachainWhiteRenderers = new List<SpriteRenderer>();
        private List<float> gigachainFlashTimers = new List<float>();
        private List<GameObject> gigachainRootObjects = new List<GameObject>();

        private SpriteRenderer srBehemoth;
        private SpriteRenderer srPlayer;
        private Transform playerVisualTr;
        private Transform behemothTr;

        private List<FloorSpikeNode> floorSpikes = new List<FloorSpikeNode>();
        private SpriteRenderer[] flamePedestalRenderers = new SpriteRenderer[MAX_FLAMES];
        private SpriteRenderer[] flameFireRenderers = new SpriteRenderer[MAX_FLAMES];

        private List<ChainHazard> activeHazards = new List<ChainHazard>();
        private List<AnchorChainObj> activeAnchors = new List<AnchorChainObj>();
        private List<ShardParticle> particles = new List<ShardParticle>();

        // Loaded genuine original sprites
        private Sprite spBridgeInner;
        private Sprite spBridgeOuter;
        private Sprite spSinPit;
        private Sprite spSinMist;
        private Sprite spSinMaw;
        private Sprite spSinCore;
        private Sprite spSinArm;
        private Sprite spSinShield;
        private Sprite spSinShieldTop;
        private Sprite spFrontShadow;
        private Sprite spSinPanel;
        private Sprite spSinEye;
        private Sprite spSinWheel;
        private Sprite spSinSkullBack;
        private Sprite spSinSkullFront;
        private Sprite spSinPyreLit;
        private Sprite spSinPyreOff;
        private Sprite spSideChainLink2;
        private Sprite spAttackChainLink;
        private Sprite spGigachainIntact;
        private Sprite spGigachainBroken;
        private Sprite spParticleSkull;
        private Sprite spWhiteSq;

        private Sprite[] spSinGears = new Sprite[15];
        private Sprite[] spSinPistons = new Sprite[12];
        private Sprite[] spOrigSpikes = new Sprite[8]; // assets100V20116..0123
        private Sprite[] spOrigFires = new Sprite[12]; // fire0001..0012
        private Sprite[] spAnchors = new Sprite[4];

        private List<Sprite> spSinIdle = new List<Sprite>();
        private List<Sprite> spSinKick = new List<Sprite>();
        private List<Sprite> spBehemothIdle = new List<Sprite>();
        private Sprite spBehemothCast;
        private bool spritesLoaded = false;
        private int bossDeathsThisRun = 0;
        private float lastPhaseRestartTime = -10f;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) { Destroy(this); return; }

            if (Application.isPlaying)
            {
                GameObject leftoverPreview = GameObject.Find("SinMachineArenaPreview");
                if (leftoverPreview != null)
                {
                    Destroy(leftoverPreview);
                }
            }
        }

        public void StartSinMachineEncounter()
        {
            StopAndCleanup();
            LoadArenaSprites();

            IsActive = true;
            currentPhase = 1;
            phase3InSubWaveB = false;
            playerHealth = MAX_FLAMES;
            bossDeathsThisRun = 0;

            BuildArenaVisuals();
            UpdateFlamesVisual();

            state = BossBattleState.IntroDialogue;
            AudioManager.Instance?.PlaySinMachineTensionBGM();
            HUDManager.Instance?.ShowCutsceneDialogue(
                SinJudgmentDatabase.GetSinMachineIntroLines(),
                OnIntroDialogueFinished
            );
        }

        public void StopAndCleanup()
        {
            StopAllCoroutines();
            IsActive = false;
            state = BossBattleState.Inactive;
            machineRunning = false;
            activeHazards.Clear();
            activeAnchors.Clear();
            particles.Clear();
            pitTransforms.Clear();
            pitBaseY.Clear();
            pitX.Clear();
            bridgeChunkTransforms.Clear();
            bridgeChunkBaseY.Clear();
            sideChainTransforms.Clear();
            sideChainBaseY.Clear();
            sideChainX.Clear();
            gigachainBaseRenderers.Clear();
            gigachainWhiteRenderers.Clear();
            gigachainFlashTimers.Clear();
            gigachainRootObjects.Clear();
            floorSpikes.Clear();

            if (arenaRoot != null)
            {
                Destroy(arenaRoot);
                arenaRoot = null;
            }
            AudioManager.Instance?.StopMachineLoop();
            AudioManager.Instance?.SetBgmDuckFactor(1f);
        }

        public void ClearEditorPreviewArena()
        {
            IsActive = false;
            state = BossBattleState.Inactive;
            machineRunning = false;
            activeHazards.Clear();
            activeAnchors.Clear();
            particles.Clear();
            pitTransforms.Clear();
            pitBaseY.Clear();
            pitX.Clear();
            bridgeChunkTransforms.Clear();
            bridgeChunkBaseY.Clear();
            sideChainTransforms.Clear();
            sideChainBaseY.Clear();
            sideChainX.Clear();
            gigachainBaseRenderers.Clear();
            gigachainWhiteRenderers.Clear();
            gigachainFlashTimers.Clear();
            gigachainRootObjects.Clear();
            floorSpikes.Clear();

            if (arenaRoot != null)
            {
                if (Application.isPlaying) Destroy(arenaRoot);
                else DestroyImmediate(arenaRoot);
                arenaRoot = null;
            }

            string[] leftoverNames = { "SinMachineArenaPreview", "SinMachineArenaRoot" };
            for (int i = 0; i < leftoverNames.Length; i++)
            {
                GameObject existing = GameObject.Find(leftoverNames[i]);
                if (existing != null)
                {
                    if (Application.isPlaying) Destroy(existing);
                    else DestroyImmediate(existing);
                }
            }
            arenaTransform = null;
        }

        public void BuildEditorPreviewArena()
        {
            ClearEditorPreviewArena();
            spritesLoaded = false;
            LoadArenaSprites();

            currentPhase = 1;
            phase3InSubWaveB = false;
            playerHealth = MAX_FLAMES;

            BuildArenaVisuals();
            UpdateFlamesVisual();

            int g0 = SpawnGigachainVisual(0);
            SpawnAnchorChain(new Vector2Int(0, 2), g0);
            int g1 = SpawnGigachainVisual(1);
            SpawnAnchorChain(new Vector2Int(6, 2), g1);

            if (arenaRoot != null)
            {
                arenaRoot.name = "SinMachineArenaPreview";
                if (arenaRoot.GetComponent<EditorPreviewCanvas>() == null)
                {
                    arenaRoot.AddComponent<EditorPreviewCanvas>();
                }
            }

            IsActive = false;
            state = BossBattleState.Inactive;
        }

        public void RestartCurrentPhase()
        {
            if (!IsActive) return;
            if (state == BossBattleState.IntroDialogue ||
                state == BossBattleState.IntermissionDialogue ||
                state == BossBattleState.FinalJudgment ||
                state == BossBattleState.Complete)
            {
                return;
            }
            if (Time.unscaledTime - lastPhaseRestartTime < 0.35f) return;
            lastPhaseRestartTime = Time.unscaledTime;

            bossDeathsThisRun++;
            AchievementManager.Instance?.RecordResetOrDeath();
            AudioManager.Instance?.StopMachineLoop();
            AudioManager.Instance?.PlayRestart();
            ScreenTransition.Instance?.PlayTransition(3, () =>
            {
                if (!IsActive) return;
                BeginPhaseCombat(currentPhase, currentPhase == 3 && phase3InSubWaveB);
            });
        }

        private void OnIntroDialogueFinished()
        {
            if (!IsActive) return;
            AudioManager.Instance?.PlaySinMachineBGM();
            AudioManager.Instance?.SetBgmDuckFactor(1.0f);
            BeginPhaseCombat(1, false);
        }

        private float GetBeatDurationForState(int phase, bool is3B, int tier)
        {
            float baseDur = (phase == 1) ? 0.43f : ((phase == 2) ? 0.37f : (is3B ? 0.33f : 0.35f));
            return Mathf.Max(0.24f, baseDur * (1f - tier * 0.09f));
        }

        private float GetRetractDurationForPhase(int phase)
        {
            if (phase == 2) return RETRACT_SEC_PHASE2;
            if (phase >= 3) return RETRACT_SEC_PHASE3;
            return RETRACT_SEC_PHASE1;
        }

        private Vector2Int[] GetAnchorPositionsForCurrentWave()
        {
            if (currentPhase == 3 && phase3InSubWaveB)
            {
                return new Vector2Int[]
                {
                    new Vector2Int(0, 1),
                    new Vector2Int(0, 3),
                    new Vector2Int(6, 1),
                    new Vector2Int(6, 3)
                };
            }
            return new Vector2Int[] { new Vector2Int(0, 2), new Vector2Int(6, 2) };
        }

        private float GetTargetWheelAngle()
        {
            if (state == BossBattleState.MachineDestruction || state == BossBattleState.FinalJudgment || state == BossBattleState.Complete)
                return 360f;
            if (currentPhase == 2) return 144f;
            if (currentPhase >= 3) return 216f;
            return 72f;
        }

        private void BeginPhaseCombat(int phase, bool startAt3B)
        {
            ClearDynamicObjects();
            currentPhase = phase;
            if (phase == 1 && currentWheelAngle > 300f) currentWheelAngle = 72f;
            phase3InSubWaveB = (phase == 3 && startAt3B);
            playerHealth = MAX_FLAMES;
            phaseChainHp = CHAIN_MAX_HP;
            displayChainHp = CHAIN_MAX_HP;
            nextRetractThresholdHp = 375;
            escalationTier = 0;
            surviveTimer = 4.5f;
            chainBarFlashTimer = 0f;
            invulnTimer = 0f;
            hitFlashTimer = 0f;
            playerKickTimer = 0f;
            SetPlayerGridInstant(new Vector2Int(3, 2));
            ResetFloorSpikes();
            UpdateFlamesVisual();

            beatTimer = 0f;
            beatCounter = 0;
            waveStep = 0;
            machineRunning = true;
            beatDuration = GetBeatDurationForState(phase, phase3InSubWaveB, 0);

            state = BossBattleState.PhaseSurvive;
            AudioManager.Instance?.PlaySinMachineBGM();
            AudioManager.Instance?.SetBgmDuckFactor(1.0f);
            AudioManager.Instance?.PlayMachineStart();
            AudioManager.Instance?.StartMachineLoop(0.40f);
        }

        private void Update()
        {
            if (!IsActive || arenaRoot == null) return;
            bool isPaused = HUDManager.Instance != null && HUDManager.Instance.IsPaused;
            AudioManager.Instance?.SetMachineLoopPaused(isPaused);
            if (isPaused) return;

            float dt = Time.deltaTime;
            animTimer += dt;
            displayChainHp = Mathf.MoveTowards(displayChainHp, phaseChainHp, dt * 380f);
            if (chainBarFlashTimer > 0f) chainBarFlashTimer -= dt;

            UpdateAmbientVisuals(dt);
            UpdateParticles(dt);
            UpdatePlayerVisual(dt);

            if (state == BossBattleState.PhaseSurvive || state == BossBattleState.PhaseAnchorChains)
            {
                HandleManualCombatInput();
                UpdateFloorSpikes(dt);
                UpdateHazards(dt);
                UpdateAnchors(dt);
                UpdateBeatClock(dt);

                if (state == BossBattleState.PhaseSurvive)
                {
                    surviveTimer -= dt;
                    if (surviveTimer <= 0f)
                    {
                        EnterAnchorChainStage(GetAnchorPositionsForCurrentWave());
                    }
                }
            }
            else if (state == BossBattleState.Phase3Surge)
            {
                stateTimer -= dt;
                UpdateHazards(dt);
                if (stateTimer <= 0f)
                {
                    EnterSubWave3B();
                }
            }
            else if (state == BossBattleState.MachineDestruction)
            {
                stateTimer -= dt;
                destructionSparkTimer -= dt;
                if (destructionSparkTimer <= 0f)
                {
                    destructionSparkTimer = 0.22f;
                    float sx = UnityEngine.Random.Range(-7.6f, 7.6f);
                    float sy = UnityEngine.Random.Range(-3.2f, 3.8f);
                    SpawnChainShardBurst(new Vector3(sx, sy, -0.35f), 5, true);
                }
                if (stateTimer <= 0f)
                {
                    StartFinalBehemothJudgment();
                }
            }
        }

        /// <summary>
        /// Exact normal-map PlayerController movement: 1 discrete tap = 1 tile linear slide (0.055s) + foot smoke puff.
        /// Never auto-moves or hops vertically.
        /// </summary>
        private void HandleManualCombatInput()
        {
            int dx = 0;
            int dy = 0;

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) dy = 1;
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) dy = -1;
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) dx = -1;
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) dx = 1;

            if (dx == 0 && dy == 0) return;

            if (dx != 0)
            {
                facingRight = (dx > 0);
            }

            Vector3 snapPos = GridToWorld(playerGridPos);
            if (playerVisualTr != null && playerVisualTr.parent != null)
            {
                playerVisualTr.parent.position = new Vector3(snapPos.x, snapPos.y, -0.35f);
            }
            playerMoveT = 1f;

            int nx = Mathf.Clamp(playerGridPos.x + dx, 0, COLS - 1);
            int ny = playerGridPos.y + dy;

            if (ny >= ROWS)
            {
                spikeTopFlashTimer = 0.28f;
                DamagePlayer(PlayerDamageSource.SpikeJaw, ROWS - 1);
                return;
            }
            if (ny < 0)
            {
                spikeBotFlashTimer = 0.28f;
                DamagePlayer(PlayerDamageSource.SpikeJaw, 0);
                return;
            }

            Vector2Int targetPos = new Vector2Int(nx, ny);
            AnchorChainObj hitAnchor = FindAnchorAt(targetPos);
            if (hitAnchor != null)
            {
                KickAnchorChain(hitAnchor, new Vector2(dx, dy));
                return;
            }

            SmokeEffect.Spawn(snapPos, !facingRight);
            AudioManager.Instance?.PlayStep();

            playerGridPos = targetPos;
            playerMoveFrom = snapPos;
            playerMoveTo = GridToWorld(playerGridPos);
            playerMoveT = 0f;
        }

        private AnchorChainObj FindAnchorAt(Vector2Int pos)
        {
            for (int i = 0; i < activeAnchors.Count; i++)
            {
                if (activeAnchors[i].gridPos == pos) return activeAnchors[i];
            }
            return null;
        }

        private void KickAnchorChain(AnchorChainObj anchor, Vector2 dir)
        {
            playerKickTimer = 0.14f;
            playerKickDir = dir;

            bool isRight = anchor.gridPos.x >= 3;
            AudioManager.Instance?.PlayChainKick(isRight);
            CameraShake.Instance?.Shake(0.11f, 0.09f);

            phaseChainHp = Mathf.Max(0, phaseChainHp - KICK_DAMAGE);
            chainBarFlashTimer = 0.14f;
            SpawnChainShardBurst(anchor.baseWorldPos, 4, true);

            for (int i = 0; i < activeAnchors.Count; i++)
            {
                AnchorChainObj a = activeAnchors[i];
                a.hitFlashTimer = 0.14f;
                a.rattleTimer = 0.18f;
                if (a.sr != null && spAnchors.Length > 0)
                {
                    int crackIdx = Mathf.Clamp(Mathf.FloorToInt((1f - (float)phaseChainHp / CHAIN_MAX_HP) * spAnchors.Length), 0, spAnchors.Length - 1);
                    if (spAnchors[crackIdx] != null) a.sr.sprite = spAnchors[crackIdx];
                }
            }

            if (phaseChainHp <= 0)
            {
                AudioManager.Instance?.PlayChainBreak(isRight);
                CameraShake.Instance?.Shake(0.28f, 0.22f);
                for (int i = activeAnchors.Count - 1; i >= 0; i--)
                {
                    AnchorChainObj a = activeAnchors[i];
                    SpawnChainShardBurst(a.baseWorldPos, 12, true);
                    BreakGigachainVisual(a.gigachainIndex);
                    if (a.go != null) Destroy(a.go);
                }
                activeAnchors.Clear();
                if (state == BossBattleState.PhaseAnchorChains)
                {
                    OnAllAnchorsShattered();
                }
            }
            else if (phaseChainHp <= nextRetractThresholdHp)
            {
                nextRetractThresholdHp -= 125;
                escalationTier = Mathf.Min(3, escalationTier + 1);
                RetractChainsForEscalationWave();
            }
        }

        private void RetractChainsForEscalationWave()
        {
            for (int i = 0; i < activeAnchors.Count; i++)
            {
                AnchorChainObj a = activeAnchors[i];
                if (a != null)
                {
                    SpawnChainShardBurst(a.baseWorldPos, 6, true);
                    if (a.go != null) Destroy(a.go);
                }
            }
            activeAnchors.Clear();
            ClearGigachainsOnly();

            state = BossBattleState.PhaseSurvive;
            machineRunning = true;
            surviveTimer = GetRetractDurationForPhase(currentPhase);
            beatCounter = 0;
            waveStep = 0;
            beatTimer = 0f;
            beatDuration = GetBeatDurationForState(currentPhase, phase3InSubWaveB, escalationTier);
            behemothCastTimer = 0.85f;

            AudioManager.Instance?.PlayChainMove();
            AudioManager.Instance?.PlayMachineStart();
            AudioManager.Instance?.StartMachineLoop(0.40f);
            AudioManager.Instance?.PlayJudgementSpell();
            CameraShake.Instance?.Shake(0.32f, 0.22f);
        }

        private void BreakGigachainVisual(int idx)
        {
            if (idx < 0 || idx >= gigachainBaseRenderers.Count) return;
            SpriteRenderer bSr = gigachainBaseRenderers[idx];
            if (bSr != null && spGigachainBroken != null)
            {
                bSr.sprite = spGigachainBroken;
            }
            SpriteRenderer wSr = gigachainWhiteRenderers[idx];
            if (wSr != null && spGigachainBroken != null)
            {
                wSr.sprite = spGigachainBroken;
                wSr.color = Color.white;
            }
            if (idx < gigachainFlashTimers.Count)
            {
                gigachainFlashTimers[idx] = 0.22f;
            }
            if (idx < GIGACHAIN_POS.Length)
            {
                SpawnChainShardBurst(new Vector3(GIGACHAIN_POS[idx].x * 0.72f, GIGACHAIN_POS[idx].y * 0.72f, -0.35f), 10, true);
            }
        }

        private void UpdateBeatClock(float dt)
        {
            beatTimer += dt;
            if (beatTimer < beatDuration) return;
            beatTimer -= beatDuration;
            beatCounter++;

            AdvanceFloorSpikesOnBeat();

            if (state == BossBattleState.PhaseSurvive)
            {
                RunSurvivalChoreography();
            }
            else if (state == BossBattleState.PhaseAnchorChains)
            {
                RunAnchorPhaseChoreography();
            }
        }

        private void AdvanceFloorSpikesOnBeat()
        {
            if (state != BossBattleState.PhaseSurvive)
            {
                ResetFloorSpikes();
                return;
            }

            int period = (currentPhase == 1) ? 8 : 6;
            int ph = beatCounter % period;

            for (int i = 0; i < floorSpikes.Count; i++)
            {
                FloorSpikeNode fs = floorSpikes[i];
                int localPh = fs.groupB ? (ph + period / 2) % period : ph;
                if (localPh == 0)
                {
                    SetFloorSpikeStage(fs, 1, false);
                }
                else if (localPh == 1 || localPh == 2)
                {
                    SetFloorSpikeStage(fs, 2, true);
                }
                else
                {
                    SetFloorSpikeStage(fs, fs.visualStage >= 2 ? 2 : 0, false);
                }
            }
        }

        private Sprite GetFloorSpikeSprite(int stage)
        {
            // Helltaker assets100V20116..0123: 0120=down, 0121=warn, 0122/0118=thrust, 0116=full up
            if (stage <= 0) return spOrigSpikes[4] ?? spWhiteSq; // 0120
            if (stage == 1) return spOrigSpikes[5] ?? spWhiteSq; // 0121
            if (stage == 2) return spOrigSpikes[6] ?? spWhiteSq; // 0122
            return spOrigSpikes[0] ?? spWhiteSq;                 // 0116
        }

        private void SetFloorSpikeStage(FloorSpikeNode fs, int stage, bool targetUp)
        {
            if (fs.visualStage == stage && fs.targetUp == targetUp) return;
            fs.visualStage = stage;
            fs.targetUp = targetUp;
            fs.transitionTimer = 0f;
            if (fs.sr != null)
            {
                fs.sr.sprite = GetFloorSpikeSprite(stage);
                fs.sr.color = (stage == 1) ? new Color(1f, 0.52f, 0.54f, 1f) : Color.white;
            }
        }

        private void UpdateFloorSpikes(float dt)
        {
            for (int i = 0; i < floorSpikes.Count; i++)
            {
                FloorSpikeNode fs = floorSpikes[i];
                if (fs.sr == null) continue;

                if (fs.targetUp && fs.visualStage == 2)
                {
                    fs.transitionTimer += dt;
                    if (fs.transitionTimer >= 0.08f)
                    {
                        fs.visualStage = 3;
                        fs.sr.sprite = GetFloorSpikeSprite(3);
                        fs.sr.color = Color.white;
                    }
                }
                else if (!fs.targetUp && fs.visualStage == 2)
                {
                    fs.transitionTimer += dt;
                    if (fs.transitionTimer >= 0.08f)
                    {
                        fs.visualStage = 0;
                        fs.sr.sprite = GetFloorSpikeSprite(0);
                        fs.sr.color = Color.white;
                    }
                }

                if (fs.visualStage == 3 && playerMoveT >= 0.85f && playerGridPos == fs.gridPos)
                {
                    DamagePlayer(PlayerDamageSource.FloorSpike, fs.gridPos.y);
                }
            }
        }

        private void ResetFloorSpikes()
        {
            for (int i = 0; i < floorSpikes.Count; i++)
            {
                floorSpikes[i].visualStage = 0;
                floorSpikes[i].targetUp = false;
                floorSpikes[i].transitionTimer = 0f;
                if (floorSpikes[i].sr != null)
                {
                    floorSpikes[i].sr.sprite = GetFloorSpikeSprite(0);
                    floorSpikes[i].sr.color = Color.white;
                }
            }
        }

        private void RunSurvivalChoreography()
        {
            int interval;
            float tel;
            if (currentPhase == 1)
            {
                interval = (escalationTier == 0) ? 6 : ((escalationTier == 1) ? 5 : 4);
                tel = (escalationTier == 0) ? 2.20f : ((escalationTier == 1) ? 1.95f : ((escalationTier == 2) ? 1.78f : 1.62f));
            }
            else if (currentPhase == 2)
            {
                interval = (escalationTier == 0) ? 4 : ((escalationTier <= 2) ? 3 : 2);
                tel = (escalationTier == 0) ? 1.85f : ((escalationTier == 1) ? 1.65f : ((escalationTier == 2) ? 1.48f : 1.35f));
            }
            else
            {
                interval = (escalationTier == 0) ? 4 : ((escalationTier == 1) ? 3 : 2);
                if (phase3InSubWaveB)
                    tel = (escalationTier == 0) ? 1.65f : ((escalationTier == 1) ? 1.48f : ((escalationTier == 2) ? 1.34f : 1.24f));
                else
                    tel = (escalationTier == 0) ? 1.75f : ((escalationTier == 1) ? 1.56f : ((escalationTier == 2) ? 1.40f : 1.28f));
            }

            if (beatCounter % interval != 0) return;
            waveStep++;

            int pat = (waveStep + currentPhase * 2 + escalationTier) % 6;
            if (currentPhase == 1)
            {
                if (escalationTier == 0)
                {
                    if (pat % 2 == 0) SpawnColumnHazard(3, tel);
                    else SpawnRowHazard(2, tel);
                }
                else if (escalationTier == 1)
                {
                    if (pat % 3 == 0) { SpawnColumnHazard(1, tel); SpawnColumnHazard(5, tel); }
                    else if (pat % 3 == 1) { SpawnRowHazard(1, tel); SpawnRowHazard(3, tel); }
                    else { SpawnColumnHazard(3, tel); SpawnRowHazard(2, tel); }
                }
                else if (escalationTier == 2)
                {
                    if (pat % 4 == 0) { SpawnColumnHazard(0, tel); SpawnColumnHazard(6, tel); }
                    else if (pat % 4 == 1) { SpawnRowHazard(0, tel); SpawnRowHazard(4, tel); }
                    else if (pat % 4 == 2) { SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); }
                    else { SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); SpawnColumnHazard(6, tel); }
                }
                else
                {
                    if (pat % 4 == 0) { SpawnColumnHazard(1, tel); SpawnColumnHazard(3, tel); SpawnColumnHazard(5, tel); }
                    else if (pat % 4 == 1) { SpawnRowHazard(1, tel); SpawnRowHazard(3, tel); SpawnColumnHazard(3, tel); }
                    else if (pat % 4 == 2) { SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); SpawnRowHazard(2, tel); }
                    else { SpawnColumnHazard(0, tel); SpawnColumnHazard(6, tel); SpawnRowHazard(2, tel); }
                }
                return;
            }

            // Phase 2 & Phase 3: denser multi-lane chains escalating sharply across tiers
            if (escalationTier == 0)
            {
                if (pat % 2 == 0) { SpawnColumnHazard(0, tel); SpawnColumnHazard(6, tel); }
                else { SpawnColumnHazard(3, tel); SpawnRowHazard(1, tel); }
            }
            else if (escalationTier == 1)
            {
                if (pat == 0) { SpawnColumnHazard(1, tel); SpawnColumnHazard(5, tel); }
                else if (pat == 1) { SpawnRowHazard(0, tel); SpawnRowHazard(3, tel); SpawnColumnHazard(3, tel); }
                else if (pat == 2) { SpawnColumnHazard(0, tel); SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); }
                else if (pat == 3) { SpawnRowHazard(1, tel); SpawnRowHazard(4, tel); }
                else if (pat == 4) { SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); SpawnRowHazard(2, tel); }
                else { SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); SpawnColumnHazard(6, tel); }
            }
            else if (escalationTier == 2)
            {
                if (pat == 0) { SpawnColumnHazard(0, tel); SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); SpawnColumnHazard(6, tel); }
                else if (pat == 1) { SpawnRowHazard(0, tel); SpawnRowHazard(2, tel); SpawnRowHazard(4, tel); }
                else if (pat == 2) { SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); SpawnDiagHazard(new Vector2Int(3, 2), 1, -1, tel); }
                else if (pat == 3) { SpawnColumnHazard(1, tel); SpawnColumnHazard(3, tel); SpawnColumnHazard(5, tel); SpawnRowHazard(1, tel); }
                else if (pat == 4) { SpawnRowHazard(1, tel); SpawnRowHazard(3, tel); SpawnColumnHazard(0, tel); SpawnColumnHazard(6, tel); }
                else { SpawnDiagHazard(new Vector2Int(2, 2), 1, 1, tel); SpawnDiagHazard(new Vector2Int(4, 2), 1, -1, tel); SpawnRowHazard(2, tel); }
            }
            else
            {
                if (pat == 0) { SpawnColumnHazard(1, tel); SpawnColumnHazard(3, tel); SpawnColumnHazard(5, tel); SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); }
                else if (pat == 1) { SpawnRowHazard(0, tel); SpawnRowHazard(2, tel); SpawnRowHazard(4, tel); SpawnColumnHazard(2, tel); }
                else if (pat == 2) { SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); SpawnDiagHazard(new Vector2Int(3, 2), 1, -1, tel); SpawnColumnHazard(0, tel); SpawnColumnHazard(6, tel); }
                else if (pat == 3) { SpawnColumnHazard(0, tel); SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); SpawnRowHazard(3, tel); }
                else if (pat == 4) { SpawnRowHazard(1, tel); SpawnRowHazard(3, tel); SpawnColumnHazard(3, tel); SpawnDiagHazard(new Vector2Int(4, 2), 1, -1, tel); }
                else { SpawnColumnHazard(1, tel); SpawnColumnHazard(5, tel); SpawnRowHazard(0, tel); SpawnRowHazard(4, tel); }
            }
        }

        private void RunAnchorPhaseChoreography()
        {
            int interval;
            float tel;
            if (currentPhase == 1)
            {
                interval = (escalationTier >= 2) ? 5 : 6;
                tel = Mathf.Max(1.60f, 2.25f - escalationTier * 0.14f);
            }
            else if (currentPhase == 2)
            {
                interval = (escalationTier >= 2) ? 3 : 4;
                tel = Mathf.Max(1.42f, 2.00f - escalationTier * 0.14f);
            }
            else
            {
                interval = (escalationTier >= 1) ? 3 : 4;
                tel = Mathf.Max(1.30f, 1.80f - escalationTier * 0.14f);
            }

            if (beatCounter % interval != 0) return;

            waveStep++;

            if (currentPhase == 1)
            {
                if (escalationTier <= 1)
                {
                    if (waveStep % 3 == 1) SpawnColumnHazard(3, tel);
                    else if (waveStep % 3 == 2) SpawnRowHazard(2, tel);
                    else SpawnColumnHazard(2, tel);
                }
                else
                {
                    if (waveStep % 3 == 1) { SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); }
                    else if (waveStep % 3 == 2) { SpawnRowHazard(1, tel); SpawnRowHazard(3, tel); }
                    else SpawnColumnHazard(3, tel);
                }
            }
            else if (currentPhase == 2)
            {
                if (waveStep % 3 == 1)
                {
                    SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel);
                    if (escalationTier >= 2) SpawnRowHazard(2, tel);
                }
                else if (waveStep % 3 == 2)
                {
                    SpawnRowHazard(1, tel); SpawnRowHazard(3, tel);
                    if (escalationTier >= 2) SpawnColumnHazard(3, tel);
                }
                else { SpawnColumnHazard(3, tel); SpawnRowHazard(2, tel); }
            }
            else
            {
                if (waveStep % 4 == 1) { SpawnDiagHazard(new Vector2Int(3, 2), 1, 1, tel); SpawnDiagHazard(new Vector2Int(3, 2), 1, -1, tel); }
                else if (waveStep % 4 == 2) { SpawnColumnHazard(2, tel); SpawnColumnHazard(4, tel); }
                else if (waveStep % 4 == 3) { SpawnRowHazard(0, tel); SpawnRowHazard(2, tel); SpawnRowHazard(4, tel); }
                else { SpawnColumnHazard(3, tel); SpawnRowHazard(1, tel); }
            }
        }

        private void EnterAnchorChainStage(Vector2Int[] positions)
        {
            state = BossBattleState.PhaseAnchorChains;
            machineRunning = false;
            ResetFloorSpikes();
            ClearGigachainsOnly();
            beatCounter = 0;
            waveStep = 0;
            behemothCastTimer = 0.55f;
            AudioManager.Instance?.StopMachineLoop();
            AudioManager.Instance?.PlayMachineOff();
            AudioManager.Instance?.PlayJudgementBind();
            CameraShake.Instance?.Shake(0.24f, 0.16f);

            for (int i = 0; i < positions.Length; i++)
            {
                Vector2Int pos = positions[i];
                if (playerGridPos == pos)
                {
                    int safeX = (pos.x <= 3) ? pos.x + 1 : pos.x - 1;
                    SetPlayerGridInstant(new Vector2Int(safeX, pos.y));
                }
                int gigaIdx = SpawnGigachainVisual(i);
                SpawnAnchorChain(pos, gigaIdx);
            }
        }

        private int SpawnGigachainVisual(int index)
        {
            if (spGigachainIntact == null || arenaTransform == null) return -1;
            int idx = index % GIGACHAIN_POS.Length;
            Vector2 p = GIGACHAIN_POS[idx];
            bool mirror = (idx == 1 || idx == 2);

            GameObject root = new GameObject($"Gigachain_{index}");
            root.transform.SetParent(arenaTransform);
            root.transform.position = new Vector3(p.x, p.y, -0.32f);
            root.transform.rotation = Quaternion.Euler(0f, 0f, mirror ? -25f : 25f);
            root.transform.localScale = new Vector3(mirror ? -0.92f : 0.92f, 0.92f, 1f);

            SpriteRenderer baseSr = root.AddComponent<SpriteRenderer>();
            baseSr.sprite = spGigachainIntact;
            baseSr.sortingOrder = 18;
            baseSr.color = new Color(1f, 1f, 1f, 0.72f);

            GameObject whiteObj = new GameObject("WhiteOverlay");
            whiteObj.transform.SetParent(root.transform);
            whiteObj.transform.localPosition = Vector3.zero;
            whiteObj.transform.localRotation = Quaternion.identity;
            whiteObj.transform.localScale = Vector3.one;
            SpriteRenderer wSr = whiteObj.AddComponent<SpriteRenderer>();
            wSr.sprite = spGigachainIntact;
            wSr.sortingOrder = 19;
            if (whiteMaskMat != null) wSr.material = whiteMaskMat;
            wSr.color = new Color(1f, 1f, 1f, 0.42f);

            int registeredIdx = gigachainRootObjects.Count;
            gigachainRootObjects.Add(root);
            gigachainBaseRenderers.Add(baseSr);
            gigachainWhiteRenderers.Add(wSr);
            gigachainFlashTimers.Add(0f);
            return registeredIdx;
        }

        private void OnAllAnchorsShattered()
        {
            ClearHazardsOnly();
            ResetFloorSpikes();

            if (currentPhase == 1)
            {
                state = BossBattleState.IntermissionDialogue;
                AudioManager.Instance?.SetBgmDuckFactor(0.55f);
                HUDManager.Instance?.ShowCutsceneDialogue(
                    SinJudgmentDatabase.GetPhase1ClearLines(),
                    () =>
                    {
                        if (!IsActive) return;
                        BeginPhaseCombat(2, false);
                    }
                );
            }
            else if (currentPhase == 2)
            {
                state = BossBattleState.IntermissionDialogue;
                AudioManager.Instance?.SetBgmDuckFactor(0.55f);
                HUDManager.Instance?.ShowCutsceneDialogue(
                    SinJudgmentDatabase.GetPhase2ClearLines(),
                    () =>
                    {
                        if (!IsActive) return;
                        BeginPhaseCombat(3, false);
                    }
                );
            }
            else if (currentPhase == 3 && !phase3InSubWaveB)
            {
                state = BossBattleState.Phase3Surge;
                stateTimer = 1.65f;
                behemothCastTimer = 1.2f;
                AudioManager.Instance?.PlayJudgementChainSummon();
                AudioManager.Instance?.PlayJudgementSpell();
                CameraShake.Instance?.Shake(0.45f, 0.25f);
                if (playerHealth < MAX_FLAMES)
                {
                    playerHealth = Mathf.Min(MAX_FLAMES, playerHealth + 1);
                    UpdateFlamesVisual();
                }
            }
            else
            {
                StartMachineDestruction();
            }
        }

        private void EnterSubWave3B()
        {
            ClearGigachainsOnly();
            phase3InSubWaveB = true;
            phaseChainHp = CHAIN_MAX_HP;
            displayChainHp = CHAIN_MAX_HP;
            nextRetractThresholdHp = 375;
            escalationTier = 0;
            surviveTimer = 4.5f;
            chainBarFlashTimer = 0f;
            beatDuration = GetBeatDurationForState(3, true, 0);
            beatTimer = 0f;
            beatCounter = 0;
            waveStep = 0;
            machineRunning = true;
            state = BossBattleState.PhaseSurvive;
            AudioManager.Instance?.PlayMachineStart();
            AudioManager.Instance?.StartMachineLoop(0.42f);
        }

        private void StartMachineDestruction()
        {
            state = BossBattleState.MachineDestruction;
            machineRunning = false;
            ClearDynamicObjects();
            ResetFloorSpikes();
            AchievementManager.Instance?.RecordSinMachineVictory(bossDeathsThisRun);
            stateTimer = 1.65f;
            destructionSparkTimer = 0.05f;
            behemothCastTimer = 1.65f;
            AudioManager.Instance?.StopMachineLoop();
            AudioManager.Instance?.PlayMachineOff();
            AudioManager.Instance?.PlayLevelClear();
            CameraShake.Instance?.Shake(0.85f, 0.32f);
            SpawnChainShardBurst(new Vector3(-3.8f, 0.5f, 0f), 14, true);
            SpawnChainShardBurst(new Vector3(3.8f, -2.0f, 0f), 14, true);
        }

        private void StartFinalBehemothJudgment()
        {
            state = BossBattleState.FinalJudgment;
            SinJudgmentManager.Instance?.StartBehemothFinalJudgment(() =>
            {
                state = BossBattleState.Complete;
                StopAndCleanup();
                GameManager.Instance?.OnStageVictory();
            });
        }

        private void DamagePlayer(PlayerDamageSource source, int safeY)
        {
            if (source == PlayerDamageSource.SpikeJaw)
            {
                SetPlayerGridInstant(new Vector2Int(playerGridPos.x, Mathf.Clamp(safeY, 0, ROWS - 1)));
            }
            if (invulnTimer > 0f || state == BossBattleState.PlayerDying) return;

            if (source == PlayerDamageSource.Chain)
            {
                AudioManager.Instance?.PlayPlayerChainDamage();
            }
            else
            {
                AudioManager.Instance?.PlaySpikeDamage();
            }

            playerHealth = Mathf.Max(0, playerHealth - 1);
            invulnTimer = 0.90f;
            hitFlashTimer = 0.25f;
            UpdateFlamesVisual();
            CameraShake.Instance?.Shake(0.24f, 0.20f);
            SpawnSparkBurst(GridToWorld(playerGridPos), 10, new Color(1f, 0.32f, 0.28f, 1f));

            if (playerHealth <= 0)
            {
                StartCoroutine(HandlePlayerDeathRoutine());
            }
        }

        private IEnumerator HandlePlayerDeathRoutine()
        {
            state = BossBattleState.PlayerDying;
            machineRunning = false;
            bossDeathsThisRun++;
            AchievementManager.Instance?.RecordResetOrDeath();
            ClearHazardsOnly();
            ResetFloorSpikes();
            AudioManager.Instance?.StopMachineLoop();
            AudioManager.Instance?.PlayPlayerDeath();
            CameraShake.Instance?.Shake(0.42f, 0.30f);

            float t = 0f;
            while (t < 0.75f)
            {
                t += Time.deltaTime;
                if (srPlayer != null)
                {
                    srPlayer.color = Color.Lerp(Color.red, new Color(1f, 0.1f, 0.1f, 0f), t / 0.75f);
                }
                yield return null;
            }

            if (!IsActive) yield break;
            ScreenTransition.Instance?.PlayTransition(3, () =>
            {
                if (!IsActive) return;
                BeginPhaseCombat(currentPhase, currentPhase == 3 && phase3InSubWaveB);
            });
        }

        // ==================== Whipping / Shooting Original Helltaker Chain Hazards ====================

        private void SpawnColumnHazard(int col, float telegraphSec)
        {
            List<Vector2Int> cells = new List<Vector2Int>();
            for (int y = 0; y < ROWS; y++) cells.Add(new Vector2Int(col, y));
            Vector3 center = GridToWorld(new Vector2(col, (ROWS - 1) * 0.5f));
            CreateChainHazard(cells, center, 0f, Vector3.down, 9.0f, telegraphSec);
        }

        private void SpawnRowHazard(int row, float telegraphSec)
        {
            List<Vector2Int> cells = new List<Vector2Int>();
            for (int x = 0; x < COLS; x++) cells.Add(new Vector2Int(x, row));
            Vector3 center = GridToWorld(new Vector2((COLS - 1) * 0.5f, row));
            Vector3 dir = (row % 2 == 0) ? Vector3.right : Vector3.left;
            CreateChainHazard(cells, center, 90f, dir, 13.5f, telegraphSec);
        }

        private void SpawnDiagHazard(Vector2Int anchor, int stepX, int stepY, float telegraphSec)
        {
            List<Vector2Int> cells = new List<Vector2Int>();
            for (int k = -6; k <= 6; k++)
            {
                int gx = anchor.x + k * stepX;
                int gy = anchor.y + k * stepY;
                if (gx >= 0 && gx < COLS && gy >= 0 && gy < ROWS)
                {
                    cells.Add(new Vector2Int(gx, gy));
                }
            }
            if (cells.Count == 0) return;

            Vector3 p0 = GridToWorld(cells[0]);
            Vector3 p1 = GridToWorld(cells[cells.Count - 1]);
            Vector3 center = (p0 + p1) * 0.5f;
            float angleDeg = (stepX * stepY > 0) ? -45f : 45f;
            Vector3 dir = (p1 - p0).normalized;
            CreateChainHazard(cells, center, angleDeg, dir, 15.0f, telegraphSec);
        }

        private void CreateChainHazard(List<Vector2Int> cells, Vector3 worldCenter, float rotZDeg, Vector3 shootDir, float worldLength, float telegraphSec)
        {
            GameObject go = new GameObject("SinChainHazard");
            go.transform.SetParent(arenaTransform);
            go.transform.position = new Vector3(worldCenter.x, worldCenter.y, -0.22f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, rotZDeg);

            // 1. Clean original Helltaker single white-rose telegraph beam
            GameObject warnObj = new GameObject("TelegraphBeam");
            warnObj.transform.SetParent(go.transform);
            warnObj.transform.localPosition = Vector3.zero;
            warnObj.transform.localRotation = Quaternion.identity;
            warnObj.transform.localScale = new Vector3(0.16f, worldLength, 1f);
            SpriteRenderer warnSr = warnObj.AddComponent<SpriteRenderer>();
            warnSr.sprite = spWhiteSq;
            warnSr.sortingOrder = 11;
            warnSr.color = new Color(1f, 0.90f, 0.94f, 0.55f);

            // 2. Authentic Helltaker tiled chainlink body (each chainlink.png = 72x150 = 0.72 x 1.50 units)
            GameObject bodyObj = new GameObject("ChainBody");
            bodyObj.transform.SetParent(go.transform);
            bodyObj.transform.localPosition = Vector3.zero;
            bodyObj.transform.localRotation = Quaternion.identity;
            bodyObj.SetActive(false);

            ChainHazard hazard = new ChainHazard
            {
                cells = cells,
                go = go,
                warningGo = warnObj,
                warningSr = warnSr,
                chainBodyGo = bodyObj,
                age = 0f,
                telegraphDuration = telegraphSec,
                isActiveSlam = false,
                whiteFlashedCleared = false,
                hitChecked = false,
                shardsSpawned = false,
                fullCenter = new Vector3(worldCenter.x, worldCenter.y, -0.22f),
                shootDir = shootDir.normalized,
                fullWorldLen = worldLength
            };

            const float linkPitch = 1.50f;
            int linkCount = Mathf.Max(5, Mathf.CeilToInt(worldLength / linkPitch) + 1);
            float startOffset = -(linkCount - 1) * 0.5f * linkPitch;
            for (int i = 0; i < linkCount; i++)
            {
                GameObject lObj = new GameObject($"ChainLink_{i}");
                lObj.transform.SetParent(bodyObj.transform);
                lObj.transform.localPosition = new Vector3(0f, startOffset + i * linkPitch, 0f);
                lObj.transform.localRotation = Quaternion.identity;
                lObj.transform.localScale = new Vector3(1.12f, 1.0f, 1.0f);
                SpriteRenderer lSr = lObj.AddComponent<SpriteRenderer>();
                lSr.sprite = spAttackChainLink ?? spWhiteSq;
                lSr.sortingOrder = 12;
                if (whiteMaskMat != null) lSr.material = whiteMaskMat;
                lSr.color = Color.white;
                hazard.linkRenderers.Add(lSr);
            }

            activeHazards.Add(hazard);

            if (Time.time - lastBlinkSfxTime > 0.16f)
            {
                lastBlinkSfxTime = Time.time;
                AudioManager.Instance?.PlayChainBlink();
            }
            behemothCastTimer = 0.25f;
        }

        private void UpdateHazards(float dt)
        {
            for (int i = activeHazards.Count - 1; i >= 0; i--)
            {
                ChainHazard h = activeHazards[i];
                h.age += dt;

                if (!h.isActiveSlam)
                {
                    if (h.age < h.telegraphDuration)
                    {
                        float prog = Mathf.Clamp01(h.age / h.telegraphDuration);
                        float pulse = 0.32f + 0.68f * Mathf.Abs(Mathf.Sin(h.age * (prog > 0.72f ? 32f : 18f)));
                        float beamW = prog < 0.75f ? 0.14f : Mathf.Lerp(0.14f, 0.34f, (prog - 0.75f) / 0.25f);
                        if (h.warningGo != null)
                            h.warningGo.transform.localScale = new Vector3(beamW, h.fullWorldLen, 1f);
                        if (h.warningSr != null)
                            h.warningSr.color = new Color(1f, 0.92f, 0.95f, pulse * 0.86f);
                    }
                    else
                    {
                        h.isActiveSlam = true;
                        h.age = 0f;
                        if (h.warningGo != null) h.warningGo.SetActive(false);
                        if (h.chainBodyGo != null)
                        {
                            h.chainBodyGo.SetActive(true);
                            h.chainBodyGo.transform.localScale = new Vector3(1.18f, 0.08f, 1f);
                        }

                        if (Time.time - lastSlamSfxTime > 0.11f)
                        {
                            lastSlamSfxTime = Time.time;
                            AudioManager.Instance?.PlayChainShow();
                            AudioManager.Instance?.PlayChainMove();
                            CameraShake.Instance?.Shake(0.11f, 0.09f);
                        }
                    }
                }
                else
                {
                    float shootEnd = h.shootDuration;
                    float holdEnd = shootEnd + h.activeHoldDuration;

                    if (h.age >= 0.085f && !h.whiteFlashedCleared)
                    {
                        h.whiteFlashedCleared = true;
                        for (int k = 0; k < h.linkRenderers.Count; k++)
                        {
                            SpriteRenderer lSr = h.linkRenderers[k];
                            if (lSr == null) continue;
                            if (defaultSpriteMat != null) lSr.material = defaultSpriteMat;
                            lSr.color = Color.white;
                        }
                    }

                    if (h.age < shootEnd)
                    {
                        float u = Mathf.Clamp01(h.age / shootEnd);
                        float ease = 1f - Mathf.Pow(1f - u, 2f);
                        Vector3 startAnchor = h.fullCenter - h.shootDir * (h.fullWorldLen * 0.5f);
                        Vector3 curPos = startAnchor + h.shootDir * (h.fullWorldLen * 0.5f * ease);
                        if (h.go != null) h.go.transform.position = curPos;
                        if (h.chainBodyGo != null)
                        {
                            h.chainBodyGo.transform.localScale = new Vector3(1.15f, Mathf.Lerp(0.08f, 1.0f, ease), 1f);
                        }
                    }
                    else if (h.age <= holdEnd)
                    {
                        Vector3 perp = new Vector3(-h.shootDir.y, h.shootDir.x, 0f);
                        float rattle = Mathf.Sin((h.age - shootEnd) * 95f) * 0.045f;
                        if (h.go != null) h.go.transform.position = h.fullCenter + perp * rattle;
                        if (h.chainBodyGo != null) h.chainBodyGo.transform.localScale = Vector3.one;

                        if (!h.hitChecked && h.cells != null)
                        {
                            for (int c = 0; c < h.cells.Count; c++)
                            {
                                if (h.cells[c] == playerGridPos)
                                {
                                    h.hitChecked = true;
                                    DamagePlayer(PlayerDamageSource.Chain, playerGridPos.y);
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (!h.shardsSpawned)
                        {
                            h.shardsSpawned = true;
                            SpawnChainShardBurst(h.fullCenter, 3, false);
                        }
                        float fadeT = (h.age - holdEnd) / h.fadeDuration;
                        if (fadeT >= 1f)
                        {
                            if (h.go != null) Destroy(h.go);
                            activeHazards.RemoveAt(i);
                        }
                        else
                        {
                            float a = 1f - fadeT;
                            for (int k = 0; k < h.linkRenderers.Count; k++)
                            {
                                if (h.linkRenderers[k] != null)
                                {
                                    h.linkRenderers[k].color = new Color(1f, 1f, 1f, a);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void SpawnAnchorChain(Vector2Int pos, int gigachainIndex)
        {
            GameObject go = new GameObject($"AnchorChain_{pos.x}_{pos.y}");
            go.transform.SetParent(arenaTransform);
            Vector3 world = GridToWorld(pos) + new Vector3(0f, 0f, -0.3f);
            go.transform.position = world;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spAnchors[0];
            sr.sortingOrder = 16;
            go.transform.localScale = new Vector3(0.95f, 0.72f, 1f);

            activeAnchors.Add(new AnchorChainObj
            {
                gridPos = pos,
                hp = 4,
                maxHp = 4,
                go = go,
                sr = sr,
                gigachainIndex = gigachainIndex,
                baseWorldPos = world
            });
            SpawnSparkBurst(world, 10, new Color(1f, 0.35f, 0.35f, 1f));
        }

        private void UpdateAnchors(float dt)
        {
            for (int i = 0; i < activeAnchors.Count; i++)
            {
                AnchorChainObj a = activeAnchors[i];
                if (a.go == null) continue;

                if (a.hitFlashTimer > 0f)
                {
                    a.hitFlashTimer -= dt;
                    if (a.sr != null)
                    {
                        if (a.hitFlashTimer > 0.06f && whiteMaskMat != null)
                        {
                            a.sr.material = whiteMaskMat;
                            a.sr.color = Color.white;
                        }
                        else
                        {
                            if (defaultSpriteMat != null) a.sr.material = defaultSpriteMat;
                            a.sr.color = Color.Lerp(Color.white, new Color(1f, 0.55f, 0.55f, 1f), Mathf.Clamp01(a.hitFlashTimer / 0.06f));
                        }
                    }
                }
                else if (a.sr != null)
                {
                    if (defaultSpriteMat != null) a.sr.material = defaultSpriteMat;
                    a.sr.color = Color.white;
                }

                if (a.rattleTimer > 0f)
                {
                    a.rattleTimer -= dt;
                    float rx = Mathf.Sin(a.rattleTimer * 85f) * 0.08f;
                    a.go.transform.position = a.baseWorldPos + new Vector3(rx, 0f, 0f);
                }
                else
                {
                    a.go.transform.position = a.baseWorldPos;
                }
            }
        }

        // ==================== 1:1 Helltaker level11 Arena Construction ====================

        private void BuildArenaVisuals()
        {
            arenaRoot = new GameObject("SinMachineArenaRoot");
            arenaTransform = arenaRoot.transform;

            // O = -30: Scrolling canyon pit walls (left & right, exact Helltaker sinPit)
            for (int side = 0; side < 2; side++)
            {
                float sx = (side == 0) ? -6.93f : 6.93f;
                float flipX = (side == 0) ? 1f : -1f;
                for (int k = 0; k < 4; k++)
                {
                    float py = -8.5f + k * 6.56f;
                    GameObject pitObj = new GameObject($"SinPit_{side}_{k}");
                    pitObj.transform.SetParent(arenaTransform);
                    pitObj.transform.position = new Vector3(sx, py, 3.0f);
                    pitObj.transform.localScale = new Vector3(flipX, 1f, 1f);
                    SpriteRenderer sr = pitObj.AddComponent<SpriteRenderer>();
                    sr.sprite = spSinPit;
                    sr.sortingOrder = -30;
                    pitTransforms.Add(pitObj.transform);
                    pitBaseY.Add(py);
                    pitX.Add(sx);
                }
            }

            // O = -28: Atmospheric red-violet mist gradient across center
            srMist = CreatePart("SinMist", spSinMist, new Vector3(-0.06f, -0.08f, 2.8f), new Vector3(140.22f, 1f, 1f), -28);

            // O = -25: Animated 15-frame churning gears on left & right
            srGears[0] = CreatePart("SinGears_L", spSinGears[0], new Vector3(-7.73f, -3.99f, 2.5f), new Vector3(1f, 1f, 1f), -25);
            srGears[1] = CreatePart("SinGears_R", spSinGears[0], new Vector3( 7.73f, -3.99f, 2.5f), new Vector3(-1f, 1f, 1f), -25);

            // O = -24: Dark Abyss maw behind bridge edges
            CreatePart("SinMaw_L", spSinMaw, new Vector3(-2.80f, 0.39f, 2.4f), new Vector3( 43.05f, 1f, 1f), -24);
            CreatePart("SinMaw_R", spSinMaw, new Vector3( 2.80f, 0.39f, 2.4f), new Vector3(-43.05f, 1f, 1f), -24);

            // O = -22 & -20: Side mechanical core & articulated arm
            CreatePart("SinCore_L", spSinCore, new Vector3(-6.10f,  0.30f, 2.2f), new Vector3( 1f, 1f, 1f), -22);
            CreatePart("SinCore_R", spSinCore, new Vector3( 6.10f,  0.30f, 2.2f), new Vector3(-1f, 1f, 1f), -22);
            CreatePart("SinArm_L",  spSinArm,  new Vector3(-5.85f, -0.18f, 2.0f), new Vector3( 1f, 1f, 1f), -20);
            CreatePart("SinArm_R",  spSinArm,  new Vector3( 5.85f, -0.18f, 2.0f), new Vector3(-1f, 1f, 1f), -20);

            // O = -15: Scrolling Conveyor Bridge (bridgeInner + left/right bridgeOuter, period = 6.00f)
            for (int k = 0; k < 4; k++)
            {
                float cy = -6.0f + k * 6.00f;
                GameObject chunk = new GameObject($"BridgeChunk_{k}");
                chunk.transform.SetParent(arenaTransform);
                chunk.transform.position = new Vector3(0f, cy, 1.5f);

                SpriteRenderer srIn = CreatePart("BridgeInner", spBridgeInner, Vector3.zero, Vector3.one, -15);
                srIn.transform.SetParent(chunk.transform, false);

                SpriteRenderer srOutL = CreatePart("BridgeOuter_L", spBridgeOuter, new Vector3(-4.40f, 0f, -0.01f), Vector3.one, -15);
                srOutL.transform.SetParent(chunk.transform, false);

                SpriteRenderer srOutR = CreatePart("BridgeOuter_R", spBridgeOuter, new Vector3( 4.40f, 0f, -0.01f), new Vector3(-1f, 1f, 1f), -15);
                srOutR.transform.SetParent(chunk.transform, false);

                bridgeChunkTransforms.Add(chunk.transform);
                bridgeChunkBaseY.Add(cy);
            }

            // O = -10: Top Armored Side Shields (exact Helltaker sinShield)
            CreatePart("SinShield_L", spSinShield, new Vector3(-3.40f, 4.02f, 1.0f), new Vector3( 1f, 1f, 1f), -10);
            CreatePart("SinShield_R", spSinShield, new Vector3( 3.40f, 4.02f, 1.0f), new Vector3(-1f, 1f, 1f), -10);

            // O = -8: Animated Hydraulic Pistons (sinPiston0001..0006 back layer)
            srPistonBack[0] = CreatePart("SinPiston1_L", spSinPistons[0], new Vector3(-7.90f, 6.00f, 0.8f), new Vector3( 1f, 1f, 1f), -8);
            srPistonBack[1] = CreatePart("SinPiston1_R", spSinPistons[0], new Vector3( 7.90f, 6.00f, 0.8f), new Vector3(-1f, 1f, 1f), -8);

            // O = -6: Back Demon Skulls (sinSkull0001)
            CreatePart("SinSkull_L", spSinSkullBack, new Vector3(-7.90f, 0.25f, 0.6f), new Vector3( 1f, 1f, 1f), -6);
            CreatePart("SinSkull_R", spSinSkullBack, new Vector3( 7.90f, 0.25f, 0.6f), new Vector3(-1f, 1f, 1f), -6);

            // O = -4: Scrolling Side Chains (chainlink2 at x = ±7.90, scale = ±0.75, pitch = 1.50)
            for (int side = 0; side < 2; side++)
            {
                float sx = (side == 0) ? -7.90f : 7.90f;
                float scaleX = (side == 0) ? -0.75f : 0.75f;
                for (int k = 0; k < 12; k++)
                {
                    float cy = -7.9f + k * 1.50f;
                    SpriteRenderer scSr = CreatePart($"SideChain_{side}_{k}", spSideChainLink2, new Vector3(sx, cy, 0.4f), new Vector3(scaleX, 0.75f, 1f), -4);
                    sideChainTransforms.Add(scSr.transform);
                    sideChainBaseY.Add(cy);
                    sideChainX.Add(sx);
                }
            }

            // O = -3: Piston Front Collars (sinPiston0007..0012 at top & bottom)
            srPistonTop1[0] = CreatePart("SinPiston1Top_L", spSinPistons[6], new Vector3(-7.90f,  6.00f, 0.3f), new Vector3( 1f, 1f, 1f), -3);
            srPistonTop1[1] = CreatePart("SinPiston1Top_R", spSinPistons[6], new Vector3( 7.90f,  6.00f, 0.3f), new Vector3(-1f, 1f, 1f), -3);
            srPistonTop2[0] = CreatePart("SinPiston2Top_L", spSinPistons[6], new Vector3(-7.90f, -8.00f, 0.3f), new Vector3( 1f, 1f, 1f), -3);
            srPistonTop2[1] = CreatePart("SinPiston2Top_R", spSinPistons[6], new Vector3( 7.90f, -8.00f, 0.3f), new Vector3(-1f, 1f, 1f), -3);

            // O = -2: Front Demon Skulls (sinSkull0002 — lets side chains feed straight through the skull mouth!)
            CreatePart("SinSkullTop_L", spSinSkullFront, new Vector3(-7.90f, 0.25f, 0.2f), new Vector3( 1f, 1f, 1f), -2);
            CreatePart("SinSkullTop_R", spSinSkullFront, new Vector3( 7.90f, 0.25f, 0.2f), new Vector3(-1f, 1f, 1f), -2);

            // O = 0: Top & Bottom Spike Lines (exact Helltaker assets100V20116 along y = +2.00 and y = -4.00)
            for (int col = 0; col < COLS; col++)
            {
                float wx = col - 3.0f;
                srTopBorderSpikes[col] = CreatePart($"TopSpike_{col}", spOrigSpikes[0], new Vector3(wx,  2.00f, 0.05f), Vector3.one, 0);
                srBotBorderSpikes[col] = CreatePart($"BotSpike_{col}", spOrigSpikes[0], new Vector3(wx, -4.00f, 0.05f), Vector3.one, 0);
            }

            // O = 1: Periodic Bridge Floor Spikes (alternating timing columns)
            int[] spikeCols = { 1, 3, 5 };
            for (int i = 0; i < spikeCols.Length; i++)
            {
                int col = spikeCols[i];
                CreateFloorSpikeNode(new Vector2Int(col, ROWS - 1), (i % 2 == 1));
                CreateFloorSpikeNode(new Vector2Int(col, 0), (i % 2 == 0));
            }

            // O = 10: Sin (Manual Player)
            GameObject pObj = new GameObject("SinArenaPlayer");
            pObj.transform.SetParent(arenaTransform);
            GameObject pVis = new GameObject("Visual");
            pVis.transform.SetParent(pObj.transform);
            pVis.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            playerVisualTr = pVis.transform;
            srPlayer = pVis.AddComponent<SpriteRenderer>();
            if (spSinIdle.Count > 0) srPlayer.sprite = spSinIdle[0];
            srPlayer.sortingOrder = 10;
            SetPlayerGridInstant(new Vector2Int(3, 2));

            // O = 20..25: Foreground Frame (Wheel, Top Shields, Front Shadow, Bottom Panels, Eye, 4 Pyres + Fires, Behemoth)
            SpriteRenderer wheelSr = CreatePart("SinWheel", spSinWheel, new Vector3(0f, -6.70f, -0.24f), Vector3.one, 20);
            wheelTransform = wheelSr.transform;
            currentWheelAngle = 72f;
            wheelTransform.localRotation = Quaternion.Euler(0f, 0f, currentWheelAngle);

            CreatePart("SinShieldTop_L", spSinShieldTop, new Vector3(-2.17f, 4.02f, -0.25f), new Vector3( 1f, 1f, 1f), 21);
            CreatePart("SinShieldTop_R", spSinShieldTop, new Vector3( 2.17f, 4.02f, -0.25f), new Vector3(-1f, 1f, 1f), 21);

            CreatePart("TopShadowFront", spFrontShadow, new Vector3(-0.02f, 1.92f, -0.26f), new Vector3(54.45f, 1f, 1f), 22);
            CreatePart("SinPanel_L", spSinPanel, new Vector3(-4.42f, -4.99f, -0.26f), new Vector3( 1f, 1f, 1f), 22);
            CreatePart("SinPanel_R", spSinPanel, new Vector3( 4.42f, -4.99f, -0.26f), new Vector3(-1f, 1f, 1f), 22);

            srEye = CreatePart("SinEye", spSinEye, new Vector3(0f, -4.95f, -0.28f), Vector3.one, 23);

            for (int i = 0; i < MAX_FLAMES; i++)
            {
                float px = PYRE_X[i];
                flamePedestalRenderers[i] = CreatePart($"SinPyre_{i}", spSinPyreLit, new Vector3(px, -5.00f, -0.30f), Vector3.one, 24);
                flameFireRenderers[i] = CreatePart($"SinFire_{i}", spOrigFires[0], new Vector3(px, -4.60f, -0.32f), Vector3.one, 25);
            }

            // Reskinned Helltaker-style Behemoth sprite standing cleanly in top Sin Machine alcove
            GameObject behObj = new GameObject("BehemothArenaBoss");
            behObj.transform.SetParent(arenaTransform);
            behObj.transform.position = new Vector3(0f, 4.08f, -0.30f);
            behemothTr = behObj.transform;
            srBehemoth = behObj.AddComponent<SpriteRenderer>();
            if (spBehemothIdle.Count > 0) srBehemoth.sprite = spBehemothIdle[0];
            srBehemoth.sortingOrder = 24;
        }

        private SpriteRenderer CreatePart(string name, Sprite sp, Vector3 pos, Vector3 scale, int sortOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(arenaTransform);
            go.transform.position = pos;
            go.transform.localScale = scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = sortOrder;
            if (defaultSpriteMat == null) defaultSpriteMat = sr.sharedMaterial;
            return sr;
        }

        private void CreateFloorSpikeNode(Vector2Int pos, bool groupB)
        {
            GameObject go = new GameObject($"FloorSpike_{pos.x}_{pos.y}");
            go.transform.SetParent(arenaTransform);
            go.transform.position = GridToWorld(pos) + new Vector3(0f, 0f, -0.05f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetFloorSpikeSprite(0);
            sr.sortingOrder = 1;
            floorSpikes.Add(new FloorSpikeNode
            {
                gridPos = pos,
                groupB = groupB,
                sr = sr,
                visualStage = 0,
                targetUp = false
            });
        }

        private void UpdateAmbientVisuals(float dt)
        {
            float scrollSpeed = machineRunning ? (3.20f + (currentPhase - 1) * 1.10f + escalationTier * 0.70f) : 0.45f;

            // Scroll bridge chunks cleanly modulo 24.0 (4 chunks * 6.00 tall)
            bridgeScrollY = (bridgeScrollY + dt * scrollSpeed) % 24.0f;
            for (int i = 0; i < bridgeChunkTransforms.Count; i++)
            {
                if (bridgeChunkTransforms[i] == null) continue;
                float y = bridgeChunkBaseY[i] - bridgeScrollY;
                while (y < -9.0f) y += 24.0f;
                bridgeChunkTransforms[i].position = new Vector3(0f, y, 1.5f);
            }

            // Scroll canyon pit slowly modulo 26.24 (4 tiles * 6.56 tall)
            pitScrollY = (pitScrollY + dt * scrollSpeed * 0.42f) % 26.24f;
            for (int i = 0; i < pitTransforms.Count; i++)
            {
                if (pitTransforms[i] == null) continue;
                float y = pitBaseY[i] - pitScrollY;
                while (y < -11.5f) y += 26.24f;
                pitTransforms[i].position = new Vector3(pitX[i], y, 3.0f);
            }

            // Scroll side chains cleanly modulo 18.0 (12 links * 1.50 tall)
            sideChainScrollY = (sideChainScrollY + dt * scrollSpeed * 0.85f) % 18.0f;
            for (int i = 0; i < sideChainTransforms.Count; i++)
            {
                if (sideChainTransforms[i] == null) continue;
                float y = sideChainBaseY[i] - sideChainScrollY;
                while (y < -9.2f) y += 18.0f;
                sideChainTransforms[i].position = new Vector3(sideChainX[i], y, 0.4f);
            }

            // Animate 15-frame churning gears (sinGears0001..0015)
            float gearFps = machineRunning ? (24f + (currentPhase - 1) * 5f + escalationTier * 5f) : 6f;
            int gFrame = Mathf.FloorToInt(animTimer * gearFps) % 15;
            for (int side = 0; side < 2; side++)
            {
                if (srGears[side] != null && spSinGears[gFrame] != null)
                {
                    srGears[side].sprite = spSinGears[gFrame];
                }
            }

            // Animate 6-frame reciprocating pistons (0001..0006 back, 0007..0012 front collars)
            float pistonFps = machineRunning ? (16f + (currentPhase - 1) * 4f + escalationTier * 4f) : 4f;
            int pFrame = Mathf.FloorToInt(animTimer * pistonFps) % 6;
            for (int side = 0; side < 2; side++)
            {
                if (srPistonBack[side] != null && spSinPistons[pFrame] != null)
                    srPistonBack[side].sprite = spSinPistons[pFrame];
                if (srPistonTop1[side] != null && spSinPistons[6 + pFrame] != null)
                    srPistonTop1[side].sprite = spSinPistons[6 + pFrame];
                if (srPistonTop2[side] != null && spSinPistons[6 + pFrame] != null)
                    srPistonTop2[side].sprite = spSinPistons[6 + pFrame];
            }

            // Align bottom stone wheel dial cleanly to Roman numeral I (72°), II (144°), III (216°), or crack (360°)
            if (wheelTransform != null)
            {
                float targetAngle = GetTargetWheelAngle();
                currentWheelAngle = Mathf.MoveTowards(currentWheelAngle, targetAngle, 110f * dt);
                wheelTransform.localRotation = Quaternion.Euler(0f, 0f, currentWheelAngle);
            }

            // Phase 3B Overdrive crimson heat glow on sinEye & mist (sinEye stays completely unobstructed)
            float heat = (currentPhase == 3 && phase3InSubWaveB) ? (0.5f + 0.5f * Mathf.Sin(animTimer * 8.5f)) : 0f;
            if (srEye != null)
            {
                srEye.color = Color.Lerp(Color.white, new Color(1f, 0.58f, 0.62f, 1f), heat * 0.65f);
            }
            if (srMist != null)
            {
                srMist.color = Color.Lerp(Color.white, new Color(1f, 0.72f, 0.72f, 1f), heat * 0.50f);
            }

            // Border spike hit flash + subtle machine vibration
            int borderFrame = (machineRunning && (Mathf.FloorToInt(animTimer * 10f) % 8 == 0)) ? 1 : 0;
            Color topSpikeCol = Color.white;
            if (spikeTopFlashTimer > 0f)
            {
                spikeTopFlashTimer -= dt;
                topSpikeCol = Color.Lerp(Color.white, new Color(1f, 0.25f, 0.25f, 1f), Mathf.Clamp01(spikeTopFlashTimer / 0.28f));
            }
            Color botSpikeCol = Color.white;
            if (spikeBotFlashTimer > 0f)
            {
                spikeBotFlashTimer -= dt;
                botSpikeCol = Color.Lerp(Color.white, new Color(1f, 0.25f, 0.25f, 1f), Mathf.Clamp01(spikeBotFlashTimer / 0.28f));
            }
            for (int c = 0; c < COLS; c++)
            {
                if (srTopBorderSpikes[c] != null)
                {
                    if (spOrigSpikes[borderFrame] != null) srTopBorderSpikes[c].sprite = spOrigSpikes[borderFrame];
                    srTopBorderSpikes[c].color = topSpikeCol;
                }
                if (srBotBorderSpikes[c] != null)
                {
                    if (spOrigSpikes[borderFrame] != null) srBotBorderSpikes[c].sprite = spOrigSpikes[borderFrame];
                    srBotBorderSpikes[c].color = botSpikeCol;
                }
            }

            // Reskinned Behemoth 11.5 FPS grounded Helltaker beat-dance atop Sin Machine
            if (behemothTr != null && srBehemoth != null)
            {
                behemothTr.position = new Vector3(0f, 4.08f, -0.30f);
                if ((behemothCastTimer > 0f || state == BossBattleState.MachineDestruction) && spBehemothCast != null)
                {
                    if (behemothCastTimer > 0f) behemothCastTimer -= dt;
                    srBehemoth.sprite = spBehemothCast;
                    behemothTr.localScale = Vector3.one * (1f + 0.06f * Mathf.Clamp01(behemothCastTimer / 0.35f));
                }
                else
                {
                    behemothTr.localScale = Vector3.one;
                    if (spBehemothIdle.Count > 0)
                    {
                        int frame = Mathf.FloorToInt(animTimer * 11.5f) % spBehemothIdle.Count;
                        srBehemoth.sprite = spBehemothIdle[frame];
                    }
                }
            }

            // Animate 12-frame original Helltaker soul flames on bottom pyres
            for (int i = 0; i < MAX_FLAMES; i++)
            {
                SpriteRenderer fSr = flameFireRenderers[i];
                if (fSr == null) continue;
                bool alive = (i < playerHealth);
                fSr.enabled = alive;
                if (alive)
                {
                    int frame = (Mathf.FloorToInt(animTimer * 14f) + i * 3) % 12;
                    if (spOrigFires[frame] != null) fSr.sprite = spOrigFires[frame];
                }
            }

            // Subtle white sheen pulse on intact diagonal gigachains + snap flash decay on broken ones
            float gPulse = 0.28f + 0.28f * Mathf.Abs(Mathf.Sin(animTimer * 4.5f));
            for (int i = 0; i < gigachainWhiteRenderers.Count; i++)
            {
                SpriteRenderer wSr = gigachainWhiteRenderers[i];
                if (wSr == null) continue;
                if (wSr.sprite == spGigachainIntact)
                {
                    wSr.color = new Color(1f, 1f, 1f, gPulse);
                }
                else if (i < gigachainFlashTimers.Count && gigachainFlashTimers[i] > 0f)
                {
                    gigachainFlashTimers[i] -= dt;
                    float fa = Mathf.Clamp01(gigachainFlashTimers[i] / 0.22f);
                    wSr.color = new Color(1f, 1f, 1f, fa * 0.90f);
                }
                else
                {
                    wSr.color = new Color(1f, 1f, 1f, 0f);
                }
            }
        }

        private void UpdatePlayerVisual(float dt)
        {
            if (srPlayer == null || playerVisualTr == null) return;

            Transform rootTr = playerVisualTr.parent;
            if (playerMoveT < 1f)
            {
                playerMoveT = Mathf.Clamp01(playerMoveT + dt / 0.055f);
                Vector3 pos = Vector3.Lerp(playerMoveFrom, playerMoveTo, playerMoveT);
                rootTr.position = new Vector3(pos.x, pos.y, -0.35f);
            }
            else
            {
                Vector3 target = GridToWorld(playerGridPos);
                rootTr.position = new Vector3(target.x, target.y, -0.35f);
            }

            if (playerKickTimer > 0f)
            {
                playerKickTimer -= dt;
                float u = 1f - Mathf.Clamp01(playerKickTimer / 0.14f);
                float lunge = Mathf.Sin(u * Mathf.PI) * 0.16f;
                playerVisualTr.localPosition = new Vector3(playerKickDir.x * lunge, 0.04f + playerKickDir.y * lunge, 0f);
                if (spSinKick.Count > 0)
                {
                    int kFrame = Mathf.Clamp(Mathf.FloorToInt(u * spSinKick.Count), 0, spSinKick.Count - 1);
                    srPlayer.sprite = spSinKick[kFrame];
                }
            }
            else
            {
                playerVisualTr.localPosition = new Vector3(0f, 0.04f, 0f);
                if (spSinIdle.Count > 0)
                {
                    int iFrame = Mathf.FloorToInt(animTimer * 11.5f) % spSinIdle.Count;
                    srPlayer.sprite = spSinIdle[iFrame];
                }
            }

            srPlayer.flipX = !facingRight;

            if (state != BossBattleState.PlayerDying)
            {
                if (invulnTimer > 0f)
                {
                    invulnTimer -= dt;
                    if (hitFlashTimer > 0f)
                    {
                        hitFlashTimer -= dt;
                        srPlayer.color = new Color(1f, 0.25f, 0.25f, 1f);
                    }
                    else
                    {
                        float blinkA = (Mathf.FloorToInt(animTimer * 22f) % 2 == 0) ? 0.35f : 1.0f;
                        srPlayer.color = new Color(1f, 0.85f, 0.85f, blinkA);
                    }
                }
                else
                {
                    srPlayer.color = Color.white;
                }
            }
        }

        private void UpdateFlamesVisual()
        {
            for (int i = 0; i < MAX_FLAMES; i++)
            {
                bool alive = (i < playerHealth);
                if (flamePedestalRenderers[i] != null)
                {
                    flamePedestalRenderers[i].sprite = alive ? spSinPyreLit : spSinPyreOff;
                }
                if (flameFireRenderers[i] != null)
                {
                    flameFireRenderers[i].enabled = alive;
                }
            }
        }

        private void SpawnChainShardBurst(Vector3 center, int count, bool withSparks)
        {
            if (arenaTransform == null) return;
            Sprite shardSp = spParticleSkull ?? spWhiteSq;
            if (shardSp != null)
            {
                for (int i = 0; i < count; i++)
                {
                    GameObject go = new GameObject("ChainShard");
                    go.transform.SetParent(arenaTransform);
                    go.transform.position = center + new Vector3(UnityEngine.Random.Range(-0.22f, 0.22f), UnityEngine.Random.Range(-0.22f, 0.22f), -0.45f);
                    float sz = UnityEngine.Random.Range(0.28f, 0.52f);
                    go.transform.localScale = new Vector3(sz, sz, 1f);
                    SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = shardSp;
                    sr.color = Color.white;
                    sr.sortingOrder = 28;
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(2.4f, 6.0f);
                    particles.Add(new ShardParticle
                    {
                        go = go,
                        sr = sr,
                        vel = new Vector3(Mathf.Cos(ang) * spd, Mathf.Sin(ang) * spd + 1.8f, 0f),
                        rotSpeed = UnityEngine.Random.Range(-420f, 420f),
                        age = 0f,
                        life = UnityEngine.Random.Range(0.32f, 0.55f)
                    });
                }
            }
            if (withSparks)
            {
                SpawnSparkBurst(center, 8, new Color(1f, 0.78f, 0.36f, 1f));
            }
        }

        private void SpawnSparkBurst(Vector3 center, int count, Color col)
        {
            if (arenaTransform == null || spWhiteSq == null) return;
            for (int i = 0; i < count; i++)
            {
                GameObject go = new GameObject("Spark");
                go.transform.SetParent(arenaTransform);
                go.transform.position = center + new Vector3(0f, 0f, -0.45f);
                float sz = UnityEngine.Random.Range(0.07f, 0.14f);
                go.transform.localScale = new Vector3(sz, sz, 1f);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spWhiteSq;
                sr.color = col;
                sr.sortingOrder = 27;
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float spd = UnityEngine.Random.Range(1.8f, 5.2f);
                particles.Add(new ShardParticle
                {
                    go = go,
                    sr = sr,
                    vel = new Vector3(Mathf.Cos(ang) * spd, Mathf.Sin(ang) * spd + 1.2f, 0f),
                    rotSpeed = 0f,
                    age = 0f,
                    life = UnityEngine.Random.Range(0.22f, 0.42f)
                });
            }
        }

        private void UpdateParticles(float dt)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                ShardParticle p = particles[i];
                p.age += dt;
                if (p.age >= p.life || p.go == null)
                {
                    if (p.go != null) Destroy(p.go);
                    particles.RemoveAt(i);
                    continue;
                }
                p.vel.y -= 8.5f * dt;
                p.go.transform.position += p.vel * dt;
                if (Mathf.Abs(p.rotSpeed) > 1f)
                {
                    p.go.transform.Rotate(0f, 0f, p.rotSpeed * dt);
                }
                if (p.sr != null)
                {
                    Color c = p.sr.color;
                    c.a = 1f - Mathf.Pow(p.age / p.life, 1.4f);
                    p.sr.color = c;
                }
            }
        }

        private void ClearHazardsOnly()
        {
            for (int i = 0; i < activeHazards.Count; i++)
            {
                if (activeHazards[i].go != null) Destroy(activeHazards[i].go);
            }
            activeHazards.Clear();
        }

        private void ClearGigachainsOnly()
        {
            for (int i = 0; i < gigachainRootObjects.Count; i++)
            {
                if (gigachainRootObjects[i] != null) Destroy(gigachainRootObjects[i]);
            }
            gigachainRootObjects.Clear();
            gigachainBaseRenderers.Clear();
            gigachainWhiteRenderers.Clear();
            gigachainFlashTimers.Clear();
        }

        private void ClearDynamicObjects()
        {
            ClearHazardsOnly();
            ClearGigachainsOnly();
            for (int i = 0; i < activeAnchors.Count; i++)
            {
                if (activeAnchors[i].go != null) Destroy(activeAnchors[i].go);
            }
            activeAnchors.Clear();
        }

        private void SetPlayerGridInstant(Vector2Int pos)
        {
            playerGridPos = new Vector2Int(Mathf.Clamp(pos.x, 0, COLS - 1), Mathf.Clamp(pos.y, 0, ROWS - 1));
            Vector3 w = GridToWorld(playerGridPos);
            playerMoveFrom = w;
            playerMoveTo = w;
            playerMoveT = 1f;
            if (playerVisualTr != null && playerVisualTr.parent != null)
            {
                playerVisualTr.parent.position = new Vector3(w.x, w.y, -0.35f);
            }
        }

        private Vector3 GridToWorld(Vector2 grid)
        {
            return new Vector3((grid.x - (COLS - 1) * 0.5f) * TILE_SIZE, (grid.y - (ROWS - 1) * 0.5f) * TILE_SIZE + GRID_OFFSET_Y, 0f);
        }

        private Vector3 GridToWorld(Vector2Int grid) => GridToWorld(new Vector2(grid.x, grid.y));

        // ==================== Minimal Helltaker Chain HP Bar ====================

        private void EnsureGuiWhiteTex()
        {
            if (guiWhiteTex != null) return;
            guiWhiteTex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            guiWhiteTex.SetPixel(0, 0, Color.white);
            guiWhiteTex.Apply();
        }

        private void DrawGuiRect(Rect r, Color col)
        {
            EnsureGuiWhiteTex();
            Color prev = GUI.color;
            GUI.color = col;
            GUI.DrawTexture(r, guiWhiteTex);
            GUI.color = prev;
        }

        private void OnGUI()
        {
            if (!IsActive) return;
            if (HUDManager.Instance != null && (HUDManager.Instance.IsCutsceneDialogueActive || HUDManager.Instance.IsPaused)) return;
            if (state != BossBattleState.PhaseSurvive && state != BossBattleState.PhaseAnchorChains && state != BossBattleState.Phase3Surge) return;

            float sw = Screen.width;
            float sh = Screen.height;
            float sc = Mathf.Clamp(sh / 720f, 0.78f, 1.45f);

            float barW = 460f * sc;
            float barH = barW * 0.10f;
            Rect frameRect = new Rect((sw - barW) * 0.5f, 14f * sc, barW, barH);
            Rect track = new Rect(
                frameRect.x + frameRect.width * 0.070f,
                frameRect.y + frameRect.height * 0.26f,
                frameRect.width * 0.860f,
                frameRect.height * 0.43f
            );

            // Recessed track inside genuine Helltaker frame
            DrawGuiRect(track, new Color(0.05f, 0.02f, 0.09f, 0.94f));

            float dispRatio = Mathf.Clamp01(displayChainHp / CHAIN_MAX_HP);
            float curRatio = Mathf.Clamp01((float)phaseChainHp / CHAIN_MAX_HP);
            if (dispRatio > curRatio)
            {
                DrawGuiRect(new Rect(track.x, track.y, track.width * dispRatio, track.height), new Color(1f, 0.78f, 0.82f, 0.90f));
            }

            if (curRatio > 0f)
            {
                Color fillCol = (chainBarFlashTimer > 0f)
                    ? Color.white
                    : ((state == BossBattleState.PhaseAnchorChains) ? new Color(0.88f, 0.14f, 0.24f, 1f) : new Color(0.55f, 0.20f, 0.26f, 0.85f));
                DrawGuiRect(new Rect(track.x, track.y, track.width * curRatio, track.height), fillCol);
            }

            // 25%, 50%, 75% escalation threshold notches
            for (int t = 1; t <= 3; t++)
            {
                float tx = track.x + track.width * (t * 0.25f) - 1f;
                DrawGuiRect(new Rect(tx, track.y, 2f, track.height), new Color(0.05f, 0.02f, 0.09f, 0.95f));
            }

            if (texHpBarFrame != null)
            {
                Color prev = GUI.color;
                GUI.color = (chainBarFlashTimer > 0f) ? new Color(1f, 0.92f, 0.78f, 1f) : new Color(0.98f, 0.94f, 0.96f, 0.98f);
                GUI.DrawTexture(frameRect, texHpBarFrame, ScaleMode.StretchToFill);
                GUI.color = prev;
            }
            else
            {
                DrawGuiRect(new Rect(track.x - 2f, track.y - 2f, track.width + 4f, 2f), Color.white);
                DrawGuiRect(new Rect(track.x - 2f, track.yMax, track.width + 4f, 2f), Color.white);
            }
        }

        // ==================== Genuine Helltaker Sprite Loading ====================

        private void LoadArenaSprites()
        {
            if (spritesLoaded) return;
            spritesLoaded = true;

            Shader guiText = Shader.Find("GUI/Text Shader");
            if (guiText != null) whiteMaskMat = new Material(guiText);

            const string ORIG = "Assets/Sprites/Environment/SinMachine/Original/";
            spBridgeInner = LoadOriginalSprite(ORIG + "bridgeInner.png", ORIG_PPU);
            spBridgeOuter = LoadOriginalSprite(ORIG + "bridgeOuter.png", ORIG_PPU);
            spSinPit = LoadOriginalSprite(ORIG + "sinPit.png", ORIG_PPU);
            spSinMist = LoadOriginalSprite(ORIG + "sinMist.png", ORIG_PPU);
            spSinMaw = LoadOriginalSprite(ORIG + "sinMaw.png", ORIG_PPU);
            spSinCore = LoadOriginalSprite(ORIG + "sinCore.png", ORIG_PPU);
            spSinArm = LoadOriginalSprite(ORIG + "sinArm.png", ORIG_PPU);
            spSinShield = LoadOriginalSprite(ORIG + "sinShield.png", ORIG_PPU);
            spSinShieldTop = LoadOriginalSprite(ORIG + "sinShieldTop.png", ORIG_PPU);
            spFrontShadow = LoadOriginalSprite(ORIG + "front.png", ORIG_PPU);
            spSinPanel = LoadOriginalSprite(ORIG + "sinPanel.png", ORIG_PPU);
            spSinEye = LoadOriginalSprite(ORIG + "sinEye.png", ORIG_PPU);
            spSinWheel = LoadOriginalSprite(ORIG + "sinWheel.png", ORIG_PPU);
            spSinSkullBack = LoadOriginalSprite(ORIG + "sinSkull0001.png", ORIG_PPU);
            spSinSkullFront = LoadOriginalSprite(ORIG + "sinSkull0002.png", ORIG_PPU);
            spSinPyreLit = LoadOriginalSprite(ORIG + "sinPyre0001.png", ORIG_PPU);
            spSinPyreOff = LoadOriginalSprite(ORIG + "sinPyre0002.png", ORIG_PPU);
            spSideChainLink2 = LoadOriginalSprite(ORIG + "chainlink2.png", ORIG_PPU);
            spAttackChainLink = LoadOriginalSprite(ORIG + "chainlink.png", ORIG_PPU);
            spGigachainIntact = LoadOriginalSprite(ORIG + "chain25angle.png", ORIG_PPU);
            spGigachainBroken = LoadOriginalSprite(ORIG + "chain25angleBroken.png", ORIG_PPU);
            spParticleSkull = LoadOriginalSprite(ORIG + "particle0012.png", ORIG_PPU);

            string hpFrameFull = Path.Combine(Application.dataPath, "..", ORIG + "ht_hp_bar_frame.png");
            if (File.Exists(hpFrameFull))
            {
                texHpBarFrame = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                texHpBarFrame.filterMode = FilterMode.Bilinear;
                texHpBarFrame.wrapMode = TextureWrapMode.Clamp;
                texHpBarFrame.LoadImage(File.ReadAllBytes(hpFrameFull));
            }

            for (int i = 0; i < 15; i++)
                spSinGears[i] = LoadOriginalSprite(ORIG + $"sinGears{i + 1:0000}.png", ORIG_PPU);

            for (int i = 0; i < 12; i++)
                spSinPistons[i] = LoadOriginalSprite(ORIG + $"sinPiston{i + 1:0000}.png", ORIG_PPU);

            for (int i = 0; i < 8; i++)
                spOrigSpikes[i] = LoadOriginalSprite(ORIG + $"assets100V2{116 + i:0000}.png", ORIG_PPU);

            for (int i = 0; i < 12; i++)
                spOrigFires[i] = LoadOriginalSprite(ORIG + $"fire{i + 1:0000}.png", ORIG_PPU);

            for (int i = 0; i < 4; i++)
            {
                spAnchors[i] = spSideChainLink2
                            ?? LoadSpriteFittedWidth($"Assets/Sprites/Environment/SinMachine/sm_anchor_chain_{i}.png", TILE_SIZE * 0.95f);
            }

            for (int i = 0; i < 12; i++)
            {
                Sprite s = LoadSpriteFittedWidth($"Assets/Sprites/Entities/Sin/sin_idle_{i}.png", TILE_SIZE * 0.94f);
                if (s != null) spSinIdle.Add(s);
            }
            for (int i = 0; i < 6; i++)
            {
                Sprite s = LoadSpriteFittedWidth($"Assets/Sprites/Entities/Sin/sin_kick_{i}.png", TILE_SIZE * 0.96f);
                if (s != null) spSinKick.Add(s);
            }
            for (int i = 0; i < 12; i++)
            {
                Sprite s = LoadSpriteFittedWidth($"Assets/Sprites/Entities/Behemoth/behemoth_arena_idle_{i}.png", 1.35f, FilterMode.Bilinear);
                if (s != null) spBehemothIdle.Add(s);
            }
            spBehemothCast = LoadSpriteFittedWidth("Assets/Sprites/Entities/Behemoth/behemoth_arena_cast.png", 1.35f, FilterMode.Bilinear);

            Texture2D wTex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            Color[] cols = new Color[16];
            for (int i = 0; i < 16; i++) cols[i] = Color.white;
            wTex.SetPixels(cols);
            wTex.Apply();
            spWhiteSq = Sprite.Create(wTex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }

        private Sprite LoadOriginalSprite(string relPath, float ppu)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.LoadImage(data);
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
        }

        private Sprite LoadSpriteFittedWidth(string relPath, float targetWorldWidth, FilterMode filterMode = FilterMode.Bilinear)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.filterMode = filterMode;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.LoadImage(data);
            float ppu = tex.width / Mathf.Max(0.01f, targetWorldWidth);
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
        }
    }
}
