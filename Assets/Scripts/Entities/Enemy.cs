using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public enum EnemyType
    {
        StandardDemon,
        HungryGhoul,
        Doppelganger,
        ArmoredSentinel
    }

    public class Enemy : GridEntity
    {
        public EnemyType enemyType = EnemyType.StandardDemon;
        public int health = 1;
        public bool isDead = false;

        private static Sprite[] idleFramesDefault;
        private static Sprite[] defeatFramesDefault;
        private static Sprite[] idleFramesCh1;
        private static Sprite[] defeatFramesCh1;
        private static Sprite[] idleFramesCh2;
        private static Sprite[] defeatFramesCh2;
        private static Sprite[] idleFramesCh3;
        private static Sprite[] defeatFramesCh3;
        private static Sprite[] smashFrames;

        private Sprite[] activeIdleFrames;
        private Sprite[] activeDefeatFrames;
        private int spriteChapter = 1;

        public override void Init(Vector2Int startPos, GridManager manager)
        {
            base.Init(startPos, manager);
            health = (enemyType == EnemyType.ArmoredSentinel) ? 2 : 1;
            InitSprites();
        }

        private void InitSprites()
        {
            int chapter = GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : 1;
            spriteChapter = chapter;

            if (chapter == 1)
            {
                if (idleFramesCh1 == null)
                {
                    idleFramesCh1 = new Sprite[12];
                    for (int i = 0; i < 12; i++)
                    {
                        idleFramesCh1[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton_Ch1/skeleton_idle_{i}.png", 92f);
                    }
                }

                if (defeatFramesCh1 == null)
                {
                    defeatFramesCh1 = new Sprite[6];
                    for (int i = 0; i < 6; i++)
                    {
                        defeatFramesCh1[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton_Ch1/skeleton_defeat_{i}.png", 92f);
                    }
                }

                activeIdleFrames = idleFramesCh1;
                activeDefeatFrames = defeatFramesCh1;
            }
            else if (chapter == 2)
            {
                if (idleFramesCh2 == null)
                {
                    idleFramesCh2 = new Sprite[12];
                    for (int i = 0; i < 12; i++)
                    {
                        idleFramesCh2[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton_Ch2/skeleton_idle_{i}.png", 92f);
                    }
                }

                if (defeatFramesCh2 == null)
                {
                    defeatFramesCh2 = new Sprite[6];
                    for (int i = 0; i < 6; i++)
                    {
                        defeatFramesCh2[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton_Ch2/skeleton_defeat_{i}.png", 92f);
                    }
                }

                activeIdleFrames = idleFramesCh2;
                activeDefeatFrames = defeatFramesCh2;
            }
            else if (chapter == 3)
            {
                if (idleFramesCh3 == null)
                {
                    idleFramesCh3 = new Sprite[12];
                    for (int i = 0; i < 12; i++)
                    {
                        idleFramesCh3[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton_Ch3/skeleton_idle_{i}.png", 92f);
                    }
                }

                if (defeatFramesCh3 == null)
                {
                    defeatFramesCh3 = new Sprite[6];
                    for (int i = 0; i < 6; i++)
                    {
                        defeatFramesCh3[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton_Ch3/skeleton_defeat_{i}.png", 92f);
                    }
                }

                activeIdleFrames = idleFramesCh3;
                activeDefeatFrames = defeatFramesCh3;
            }
            else
            {
                if (idleFramesDefault == null)
                {
                    idleFramesDefault = new Sprite[12];
                    for (int i = 0; i < 12; i++)
                    {
                        idleFramesDefault[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton/skeleton_idle_{i}.png", 92f);
                    }
                }

                if (defeatFramesDefault == null)
                {
                    defeatFramesDefault = new Sprite[6];
                    for (int i = 0; i < 6; i++)
                    {
                        defeatFramesDefault[i] = LoadSkeletonSprite($"Assets/Sprites/Entities/Skeleton/skeleton_defeat_{i}.png", 92f);
                    }
                }

                activeIdleFrames = idleFramesDefault;
                activeDefeatFrames = defeatFramesDefault;
            }

            if (smashFrames == null)
            {
                var smashList = new System.Collections.Generic.List<Sprite>();
                for (int i = 0; i < 20; i++)
                {
                    string p = $"Assets/Sprites/Entities/Skeleton/Smash/skeleton_smash_{i:02d}.png";
                    Sprite s = LoadSkeletonSprite(p, 220f);
                    if (s != null) smashList.Add(s);
                }
                smashFrames = smashList.ToArray();
            }

            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && activeIdleFrames != null && activeIdleFrames.Length > 0 && activeIdleFrames[0] != null)
            {
                spriteRenderer.sprite = activeIdleFrames[0];
            }
        }

        private static Sprite LoadSkeletonSprite(string path, float ppu = 92f)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", path);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                tex.LoadImage(data);
                float actualPPU = (tex.width > 120 && ppu < 150f) ? (ppu * (tex.width / 85f)) : ppu;
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), actualPPU);
            }
            return null;
        }

        private void Update()
        {
            if (isDead) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            if (activeIdleFrames != null && activeIdleFrames.Length > 0 && spriteRenderer != null)
            {
                int frame = (int)(Time.time * 11.5f) % activeIdleFrames.Length;
                if (activeIdleFrames[frame] != null)
                {
                    spriteRenderer.sprite = activeIdleFrames[frame];
                }
            }
        }

        protected override int GetSubSortingOrder() => 5;

        public bool OnKicked(Direction kickDir)
        {
            if (isDead || IsMoving) return false;

            Vector2Int nextPos = GridPos + kickDir.ToVector2Int();

            // Check if there is another enemy behind (Chain Kick - Level 10)
            GridEntity entityBehind = gridManager.GetEntityAt(nextPos);
            if (entityBehind is Enemy behindEnemy && !behindEnemy.isDead)
            {
                Vector2Int behind2 = nextPos + kickDir.ToVector2Int();
                if (gridManager.IsVoid(behind2))
                {
                    // Second enemy falls into abyss!
                    CameraShake.Instance?.Shake(0.14f, 0.12f);
                    behindEnemy.isDead = true;
                    behindEnemy.StartCoroutine(behindEnemy.DieRoutine(DeathCause.FellIntoVoid, behind2));
                    SetGridPosInstant(nextPos);
                    return true;
                }
                else if (gridManager.IsWalkable(behind2) && gridManager.GetEntityAt(behind2) == null)
                {
                    // Both move back instantly
                    CameraShake.Instance?.Shake(0.08f, 0.07f);
                    behindEnemy.SetGridPosInstant(behind2);
                    SetGridPosInstant(nextPos);
                    return true;
                }
                else if (gridManager.IsWall(behind2) || gridManager.GetEntityAt(behind2) != null)
                {
                    // Second enemy crushed against wall
                    CameraShake.Instance?.Shake(0.12f, 0.10f);
                    behindEnemy.health--;
                    if (behindEnemy.health <= 0)
                    {
                        behindEnemy.isDead = true;
                        behindEnemy.StartCoroutine(behindEnemy.DieRoutine(DeathCause.CrushedAgainstWall));
                        SetGridPosInstant(nextPos);
                    }
                    else
                    {
                        behindEnemy.Bump(kickDir, 0.20f, 0.08f);
                    }
                    return true;
                }
            }

            if (gridManager.IsWall(nextPos) || gridManager.GetEntityAt(nextPos) != null || gridManager.IsGateClosed(nextPos))
            {
                health--;
                if (health <= 0)
                {
                    CameraShake.Instance?.Shake(0.12f, 0.10f);
                    StartCoroutine(DieRoutine(DeathCause.CrushedAgainstWall));
                }
                else
                {
                    CameraShake.Instance?.Shake(0.08f, 0.06f);
                    Bump(kickDir, 0.20f, 0.08f);
                    StartCoroutine(DamageFlashRoutine());
                }
                return true;
            }

            if (gridManager.IsVoid(nextPos))
            {
                StartCoroutine(DieRoutine(DeathCause.FellIntoVoid, nextPos));
                return true;
            }

            if (gridManager.IsFireTrapActive(nextPos) || (gridManager.IsSpikes(nextPos) && gridManager.SpikesAreUp))
            {
                StartCoroutine(DieRoutine(DeathCause.BurnedInFire, nextPos));
                return true;
            }

            SetGridPosInstant(nextPos);
            MoveToGridPos(nextPos, 0.12f);

            if (gridManager.IsMud(nextPos))
            {
                gridManager.OnEntityMoved();
                return true;
            }

            if (gridManager.IsWindDraft(nextPos))
            {
                Direction windDir = gridManager.GetWindDirection(nextPos);
                Vector2Int windTarget = nextPos + windDir.ToVector2Int() * 2;
                if (gridManager.IsVoid(windTarget))
                {
                    StartCoroutine(DieRoutine(DeathCause.FellIntoVoid, windTarget));
                    return true;
                }
                else if (gridManager.IsWalkable(windTarget) && gridManager.GetEntityAt(windTarget) == null)
                {
                    MoveToGridPos(windTarget, 0.22f);
                }
            }

            gridManager.OnEntityMoved();
            return true;
        }

        public void OnPlayerMoved(Direction playerMoveDir)
        {
            if (isDead) return;

            if (enemyType == EnemyType.Doppelganger)
            {
                Direction mirrorDir = playerMoveDir.Opposite();
                Vector2Int nextPos = GridPos + mirrorDir.ToVector2Int();

                if (gridManager.IsWalkable(nextPos) && gridManager.GetEntityAt(nextPos) == null)
                {
                    MoveToGridPos(nextPos, 0.15f);
                }
                else if (gridManager.IsVoid(nextPos))
                {
                    StartCoroutine(DieRoutine(DeathCause.FellIntoVoid, nextPos));
                }
            }
        }

        public enum DeathCause
        {
            CrushedAgainstWall,
            FellIntoVoid,
            BurnedInFire
        }

        public IEnumerator DieRoutine(DeathCause cause, Vector2Int? targetVoidPos = null)
        {
            isDead = true;
            gridManager.UnregisterEntity(this);
            GameManager.Instance?.OnEnemyKilled(cause);

            if (cause == DeathCause.CrushedAgainstWall)
            {
                CameraShake.Instance?.Shake(0.22f, 0.20f);
                AudioManager.Instance?.PlaySkeletonSmash();
                SkeletonShatterEffect.Spawn(transform.position, spriteChapter, false);

                if (spriteRenderer != null) spriteRenderer.enabled = false;
                Destroy(gameObject, 0.1f);
                yield break;
            }

            if (activeDefeatFrames != null && activeDefeatFrames.Length > 0 && spriteRenderer != null)
            {
                for (int i = 0; i < activeDefeatFrames.Length; i++)
                {
                    if (activeDefeatFrames[i] != null) spriteRenderer.sprite = activeDefeatFrames[i];
                    yield return new WaitForSeconds(0.04f);
                }
            }

            if (spriteChapter == 2)
            {
                SkeletonShatterEffect.Spawn(transform.position, 2, true);
            }

            float elapsed = 0f;
            float duration = 0.15f;
            Vector3 initialScale = transform.localScale;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(initialScale, new Vector3(initialScale.x * 1.4f, 0.05f, 1f), t);
                yield return null;
            }

            Destroy(gameObject);
        }

        private IEnumerator DamageFlashRoutine()
        {
            SpriteRenderer rend = GetComponentInChildren<SpriteRenderer>();
            if (rend != null)
            {
                Color orig = rend.color;
                rend.color = Color.white;
                yield return new WaitForSeconds(0.1f);
                rend.color = orig;
            }
        }
    }
}
