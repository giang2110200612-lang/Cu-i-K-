using System.Collections;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class PushableBlock : GridEntity
    {
        public enum BlockType
        {
            TalismanStone,
            FoodPlatter,
            TreasureChest
        }

        public BlockType type = BlockType.TalismanStone;
        public bool isDestroyed = false;

        private Coroutine slideCoroutine = null;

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

        private IEnumerator SlideRoutine(Vector3 start, Vector3 end, float duration)
        {
            IsMoving = true;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                t = Mathf.Sin(t * Mathf.PI * 0.5f);
                transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }
            transform.position = end;
            UpdateSortingOrder();
            slideCoroutine = null;
            IsMoving = false;
        }

        private void AnimatePushTo(Vector2Int nextPos)
        {
            Vector3 startWorldPos = transform.position;
            SetGridPosInstant(nextPos);
            transform.position = startWorldPos;
            if (slideCoroutine != null) StopCoroutine(slideCoroutine);
            slideCoroutine = StartCoroutine(SlideRoutine(startWorldPos, gridManager.GridToWorldPos(nextPos), 0.055f));
        }

        protected override int GetSubSortingOrder() => 4;

        public bool OnKicked(Direction kickDir)
        {
            if (isDestroyed || IsMoving) return false;

            Vector2Int nextPos = GridPos + kickDir.ToVector2Int();

            // Check if there is an Enemy right in front of the block
            GridEntity entityAtNext = gridManager.GetEntityAt(nextPos);
            if (entityAtNext is Enemy enemy && !enemy.isDead)
            {
                Vector2Int behindEnemyPos = nextPos + kickDir.ToVector2Int();

                // If behind enemy is Wall, entity, or closed gate -> Crush enemy against wall!
                if (gridManager.IsWall(behindEnemyPos) || gridManager.GetEntityAt(behindEnemyPos) != null || gridManager.IsGateClosed(behindEnemyPos))
                {
                    CameraShake.Instance?.Shake(0.15f, 0.13f);
                    enemy.health = 0;
                    enemy.isDead = true;
                    enemy.StartCoroutine(enemy.DieRoutine(Enemy.DeathCause.CrushedAgainstWall));
                    AnimatePushTo(nextPos);
                    gridManager.OnEntityMoved();
                    return true;
                }
                else if (gridManager.IsVoid(behindEnemyPos))
                {
                    // Push enemy into abyss/void
                    CameraShake.Instance?.Shake(0.12f, 0.10f);
                    enemy.isDead = true;
                    enemy.StartCoroutine(enemy.DieRoutine(Enemy.DeathCause.FellIntoVoid, behindEnemyPos));
                    AnimatePushTo(nextPos);
                    gridManager.OnEntityMoved();
                    return true;
                }
                else if (gridManager.IsWalkable(behindEnemyPos))
                {
                    // Push enemy forward 1 tile, block moves into enemy's old spot
                    enemy.SetGridPosInstant(behindEnemyPos);
                    AnimatePushTo(nextPos);
                    gridManager.OnEntityMoved();
                    return true;
                }
            }

            // Obstacle / Wall behind -> Solid block bumps against wall (does not shatter)
            if (gridManager.IsWall(nextPos) || gridManager.GetEntityAt(nextPos) != null || gridManager.IsGateClosed(nextPos))
            {
                CameraShake.Instance?.Shake(0.08f, 0.06f);
                Bump(kickDir, 0.15f, 0.08f);
                return true;
            }

            // Void behind -> Fall into abyss!
            if (gridManager.IsVoid(nextPos))
            {
                StartCoroutine(FallIntoPitRoutine(nextPos));
                return true;
            }

            // Smooth visual slide 1 tile
            AnimatePushTo(nextPos);

            // Mud stops slide immediately
            if (gridManager.IsMud(nextPos))
            {
                gridManager.OnEntityMoved();
                if (type == BlockType.FoodPlatter && gridManager.IsGoal(nextPos))
                {
                    GameManager.Instance?.OnStageVictory();
                }
                return true;
            }

            // Wind draft pushes it further
            if (gridManager.IsWindDraft(nextPos))
            {
                Direction windDir = gridManager.GetWindDirection(nextPos);
                Vector2Int windTarget = nextPos + windDir.ToVector2Int() * 2;
                if (gridManager.IsWalkable(windTarget) && gridManager.GetEntityAt(windTarget) == null)
                {
                    MoveToGridPos(windTarget, 0.25f);
                }
            }

            gridManager.OnEntityMoved();

            // If food platter pushed onto altar/goal
            if (type == BlockType.FoodPlatter && gridManager.IsGoal(nextPos))
            {
                GameManager.Instance?.OnStageVictory();
            }

            return true;
        }

        private IEnumerator ShatterRoutine()
        {
            isDestroyed = true;
            gridManager.UnregisterEntity(this);

            float elapsed = 0f;
            float duration = 0.18f;
            Vector3 initialScale = transform.localScale;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);
                yield return null;
            }

            Destroy(gameObject);
        }

        private IEnumerator FallIntoPitRoutine(Vector2Int pitPos)
        {
            isDestroyed = true;
            gridManager.UnregisterEntity(this);

            Vector3 worldPitPos = gridManager.GridToWorldPos(pitPos);
            float elapsed = 0f;
            float duration = 0.25f;
            Vector3 startPos = transform.position;
            Vector3 targetPos = worldPitPos + Vector3.back * 2f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.position = Vector3.Lerp(startPos, targetPos, t);
                transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
