using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class PlayerController : GridEntity
    {
        public int charmConfusionTurnsLeft = 0;
        public bool isDead = false;



        private static Sprite[] idleFrames;
        private static Sprite[] kickFrames;
        private static Sprite[] victoryFrames;
        private bool isKicking = false;
        private bool isCelebrating = false;
        private Coroutine slideCoroutine = null;
        private Coroutine kickCoroutine = null;

        public bool IsBusy => isDead || isCelebrating;

        public override void Init(Vector2Int startPos, GridManager manager)
        {
            isDead = false;
            isKicking = false;
            isCelebrating = false;
            base.Init(startPos, manager);
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                float uniScale = manager.cellSizeX * 1.00f;
                spriteRenderer.transform.localScale = new Vector3(uniScale, uniScale, 1f);
                spriteRenderer.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            }
            InitSprites();
        }

        private void InitSprites()
        {
            idleFrames = new Sprite[12];
            for (int i = 0; i < 12; i++)
            {
                idleFrames[i] = LoadSinSprite($"Assets/Sprites/Entities/Sin/sin_idle_{i}.png");
            }

            kickFrames = new Sprite[6];
            for (int i = 0; i < 6; i++)
            {
                kickFrames[i] = LoadSinSprite($"Assets/Sprites/Entities/Sin/sin_kick_{i}.png");
            }

            victoryFrames = new Sprite[19];
            for (int i = 0; i < 19; i++)
            {
                victoryFrames[i] = LoadSinSprite($"Assets/Sprites/Entities/Sin/Victory/sin_victory_{i}.png");
            }

            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && idleFrames != null && idleFrames[0] != null)
            {
                spriteRenderer.sprite = idleFrames[0];
            }
        }

        private static Sprite LoadSinSprite(string path)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", path);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 4;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                float ppu = (tex.height > 150) ? tex.height : 92f;
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
            }
            return null;
        }

        private void Update()
        {
            if (isDead) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            if (HUDManager.Instance != null && HUDManager.Instance.IsPaused) return;

            // Instant Reset via R key
            if (Input.GetKeyDown(KeyCode.R))
            {
                AudioManager.Instance?.PlayRestart();
                GameManager.Instance.InstantReset();
                return;
            }

            // Idle bobbing / dancing animation (Helltaker beat rhythm)
            if (!isKicking && !isCelebrating && idleFrames != null && idleFrames.Length > 0 && spriteRenderer != null)
            {
                int frame = (int)(Time.time * 11.5f) % idleFrames.Length;
                if (idleFrames[frame] != null)
                {
                    spriteRenderer.sprite = idleFrames[frame];
                }
            }

            // Only discrete key presses (GetKeyDown): each press moves strictly 1 tile!
            // Holding key will NEVER move continuously.
            if (isDead || isKicking || isCelebrating || IsMoving) return;

            Direction tapDir = GetTappedDirection();
            if (tapDir != Direction.None)
            {
                ExecuteAction(tapDir);
            }
        }

        private Direction GetTappedDirection()
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) return Direction.Up;
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) return Direction.Down;
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) return Direction.Left;
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) return Direction.Right;
            return Direction.None;
        }

        public void ExecuteAction(Direction dir)
        {
            if (isDead) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            if (HUDManager.Instance != null && HUDManager.Instance.IsPaused) return;
            if (dir == Direction.None) return;

            // Instantly stop and snap previous slide or bump so rapid inputs never get lost or delayed!
            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                slideCoroutine = null;
            }
            if (bumpCoroutine != null)
            {
                StopCoroutine(bumpCoroutine);
                bumpCoroutine = null;
            }
            transform.position = gridManager.GridToWorldPos(GridPos);

            if (charmConfusionTurnsLeft > 0)
            {
                dir = dir.Opposite();
            }

            // Character only turns Left or Right (flips X), maintains direction when moving Up or Down
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                if (dir == Direction.Left) spriteRenderer.flipX = true;
                else if (dir == Direction.Right) spriteRenderer.flipX = false;
                // If dir is Up or Down, maintain current flipX facing direction!
            }

            Vector2Int targetPos = GridPos + dir.ToVector2Int();

            // 1. Check if obstacle entity at target position (Boss, Pushable Rock, Enemy)
            GridEntity entity = gridManager.GetEntityAt(targetPos);
            if (entity != null)
            {
                if (entity is BossEntity boss)
                {
                    boss.TriggerSinJudgment();
                    return;
                }

                if (entity is PushableBlock block)
                {
                    // Kick rock forward with kick animation and sound
                    CameraShake.Instance?.Shake(0.08f, 0.06f);
                    AudioManager.Instance?.PlayKickRock();
                    TriggerKickAnimation();
                    block.OnKicked(dir);
                    DeductTurnAndAdvance(1);
                    Bump(dir, 0.10f, 0.06f);
                    return;
                }

                if (entity is Enemy enemy)
                {
                    // Kick enemy forward with kick animation
                    CameraShake.Instance?.Shake(0.08f, 0.06f);
                    AudioManager.Instance?.PlayKickEnemy();
                    TriggerKickAnimation();
                    enemy.OnKicked(dir);
                    DeductTurnAndAdvance(1);
                    Bump(dir, 0.10f, 0.06f);
                    return;
                }
            }

            // 2. Check if locked stone or closed gate at target position
            Gate targetGate = gridManager.GetGateAt(targetPos);
            if (targetGate != null && !targetGate.isOpen)
            {
                if (targetGate.isLockedStone)
                {
                    if (gridManager.HasKey)
                    {
                        // Player uses key to shatter the locked stone!
                        gridManager.HasKey = false;
                        TriggerKickAnimation();
                        AudioManager.Instance?.PlayKickRock();
                        targetGate.ShatterStone();
                        DeductTurnAndAdvance(1);
                        Bump(dir, 0.10f, 0.06f);
                        return;
                    }
                    else
                    {
                        // Locked stone without key: bump with thud
                        CameraShake.Instance?.Shake(0.06f, 0.05f);
                        AudioManager.Instance?.PlayBump();
                        Bump(dir, 0.08f, 0.05f);
                        return;
                    }
                }
            }

            if (gridManager.IsWall(targetPos) || gridManager.IsGateClosed(targetPos))
            {
                CameraShake.Instance?.Shake(0.05f, 0.04f);
                AudioManager.Instance?.PlayBump();
                Bump(dir, 0.08f, 0.05f);
                return;
            }

            // 3. Move forward: Slide quickly & spawn smoke puff behind feet (Helltaker dash style)
            int turnCost = 1;
            if (gridManager.IsMud(targetPos)) turnCost = 3;
            if (gridManager.IsSpikes(targetPos) && gridManager.SpikesAreUp)
            {
                turnCost = 2;
                AudioManager.Instance?.PlaySpikesDamage();
                GameManager.Instance?.RecordSpikeHit();
            }

            Vector3 startWorldPos = transform.position;
            SmokeEffect.Spawn(startWorldPos, spriteRenderer != null && spriteRenderer.flipX);
            AudioManager.Instance?.PlayStep();

            SetGridPosInstant(targetPos);
            // Visual slide smoothly to new position over 0.055s
            transform.position = startWorldPos;
            if (slideCoroutine != null) StopCoroutine(slideCoroutine);
            slideCoroutine = StartCoroutine(SlideRoutine(startWorldPos, gridManager.GridToWorldPos(targetPos), 0.055f));

            DeductTurnAndAdvance(turnCost);

            foreach (var enemy in gridManager.Enemies.ToArray())
            {
                enemy.OnPlayerMoved(dir);
            }

            if (gridManager.IsVoid(targetPos))
            {
                Die(DeathType.VoidFall);
                return;
            }

            if (gridManager.IsFireTrapActive(targetPos))
            {
                Die(DeathType.Incinerated);
                return;
            }

            if (gridManager.IsCharmZone(targetPos))
            {
                charmConfusionTurnsLeft = 3;
            }
            else if (charmConfusionTurnsLeft > 0)
            {
                charmConfusionTurnsLeft--;
            }

            if (gridManager.IsWindDraft(targetPos))
            {
                Direction windDir = gridManager.GetWindDirection(targetPos);
                Vector2Int windDest = targetPos + windDir.ToVector2Int() * 2;
                if (gridManager.IsVoid(windDest))
                {
                    SetGridPosInstant(windDest);
                    Die(DeathType.VoidFall);
                    return;
                }
                else if (gridManager.IsWalkable(windDest) && gridManager.GetEntityAt(windDest) == null)
                {
                    SetGridPosInstant(windDest);
                }
            }

            gridManager.OnEntityMoved();
            gridManager.CheckCollectibles(GridPos);

            // Reached Goal / Exit / Altar / End of Map
            bool isAtEnd = gridManager.IsGoal(GridPos);
            var curData = GameManager.Instance?.CurrentLevelData;
            if (curData != null && curData.customEndPos.HasValue && GridPos == curData.customEndPos.Value)
            {
                isAtEnd = true;
            }

            if (isAtEnd)
            {
                CameraShake.Instance?.Shake(0.08f, 0.05f);
                GameManager.Instance?.OnStageVictory();
                return;
            }

            if (gridManager.Boss != null)
            {
                int dist = Mathf.Abs(gridManager.Boss.GridPos.x - GridPos.x) + Mathf.Abs(gridManager.Boss.GridPos.y - GridPos.y);
                if (dist == 1)
                {
                    gridManager.Boss.TriggerSinJudgment();
                    return;
                }
            }
        }

        private IEnumerator SlideRoutine(Vector3 start, Vector3 end, float duration)
        {
            IsMoving = true;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                t = Mathf.Sin(t * Mathf.PI * 0.5f); // Fast dash ease-out
                transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }
            transform.position = end;
            UpdateSortingOrder();
            slideCoroutine = null;
            IsMoving = false;
        }

        public override void SetGridPosInstant(Vector2Int newPos)
        {
            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                slideCoroutine = null;
            }
            IsMoving = false;
            base.SetGridPosInstant(newPos);
        }

        public void TriggerKickAnimation()
        {
            if (kickCoroutine != null) StopCoroutine(kickCoroutine);
            kickCoroutine = StartCoroutine(KickRoutine());
        }

        public IEnumerator PlayBossVictoryRoutine(float duration = 1.25f)
        {
            if (isDead) yield break;
            isCelebrating = true;
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (victoryFrames != null && victoryFrames.Length > 0 && spriteRenderer != null)
            {
                float step = duration / victoryFrames.Length;
                float elapsed = 0f;
                for (int i = 0; i < victoryFrames.Length; i++)
                {
                    if (isDead) { isCelebrating = false; yield break; }
                    if (victoryFrames[i] != null)
                    {
                        spriteRenderer.sprite = victoryFrames[i];
                    }
                    float t = 0f;
                    while (t < step)
                    {
                        t += Time.deltaTime;
                        elapsed += Time.deltaTime;
                        if (elapsed > 0.35f && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
                        {
                            // Hold final proud grin briefly then advance immediately when skipped
                            if (victoryFrames[victoryFrames.Length - 1] != null)
                                spriteRenderer.sprite = victoryFrames[victoryFrames.Length - 1];
                            isCelebrating = false;
                            yield break;
                        }
                        yield return null;
                    }
                }
            }
            else
            {
                yield return new WaitForSeconds(0.6f);
            }

            isCelebrating = false;
        }

        private IEnumerator KickRoutine()
        {
            isKicking = true;
            if (kickFrames != null)
            {
                for (int i = 0; i < kickFrames.Length; i++)
                {
                    if (kickFrames[i] != null && spriteRenderer != null)
                    {
                        spriteRenderer.sprite = kickFrames[i];
                    }
                    yield return new WaitForSeconds(0.028f);
                }
            }
            isKicking = false;
        }

        private void DeductTurnAndAdvance(int cost)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UseStamina(cost);
                gridManager.UpdateCycleTraps(GameManager.Instance.TotalMovesMade);
            }
        }

        public enum DeathType
        {
            Exhausted,
            VoidFall,
            Incinerated,
            SmittenByBoss
        }

        public void Die(DeathType deathType)
        {
            if (isDead) return;
            isDead = true;
            StopAllCoroutines();

            if (spriteRenderer != null) spriteRenderer.enabled = false;
            PlayerDeathEffect.Spawn(transform.position, () =>
            {
                GameManager.Instance?.OnPlayerDied(deathType);
            });
        }

        protected override int GetSubSortingOrder() => 7;
    }
}
