using System.Collections;
using UnityEngine;

namespace SoulOfTheRelic
{
    public abstract class GridEntity : MonoBehaviour
    {
        public Vector2Int GridPos { get; protected set; }
        public bool IsMoving { get; protected set; }

        protected GridManager gridManager;
        protected SpriteRenderer spriteRenderer;

        public virtual void Init(Vector2Int startPos, GridManager manager)
        {
            GridPos = startPos;
            gridManager = manager;
            transform.position = gridManager.GridToWorldPos(startPos);
            UpdateSortingOrder();
        }

        protected Coroutine bumpCoroutine = null;

        public virtual void SetGridPosInstant(Vector2Int newPos)
        {
            if (bumpCoroutine != null)
            {
                StopCoroutine(bumpCoroutine);
                bumpCoroutine = null;
            }
            GridPos = newPos;
            transform.position = gridManager.GridToWorldPos(newPos);
            UpdateSortingOrder();
        }

        public virtual void UpdateSortingOrder()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                // Top-down depth sorting: lower Y on screen renders IN FRONT of higher Y
                spriteRenderer.sortingOrder = (50 - GridPos.y) * 10 + GetSubSortingOrder();
            }
        }

        protected virtual int GetSubSortingOrder() => 5;

        public virtual Coroutine MoveToGridPos(Vector2Int targetPos, float duration = 0.13f)
        {
            GridPos = targetPos;
            return StartCoroutine(AnimateMove(gridManager.GridToWorldPos(targetPos), duration));
        }

        protected virtual IEnumerator AnimateMove(Vector3 targetWorldPos, float duration)
        {
            IsMoving = true;
            Vector3 startPos = transform.position;
            float elapsed = 0f;

            // When moving downward (towards camera), update sorting order immediately so we draw in front
            if (targetWorldPos.y < startPos.y)
            {
                UpdateSortingOrder();
            }

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                // Snappy ease-out curve matching Helltaker's fast tactile step
                t = Mathf.Sin(t * Mathf.PI * 0.5f);
                transform.position = Vector3.Lerp(startPos, targetWorldPos, t);
                yield return null;
            }

            transform.position = targetWorldPos;
            UpdateSortingOrder();
            IsMoving = false;
        }

        public virtual Coroutine Bump(Direction dir, float strength = 0.2f, float duration = 0.12f)
        {
            if (bumpCoroutine != null) StopCoroutine(bumpCoroutine);
            bumpCoroutine = StartCoroutine(AnimateBump(dir, strength, duration));
            return bumpCoroutine;
        }

        protected virtual IEnumerator AnimateBump(Direction dir, float strength, float duration)
        {
            Vector3 originalPos = gridManager != null ? gridManager.GridToWorldPos(GridPos) : transform.position;
            Vector3 bumpOffset = gridManager != null ? gridManager.GetDirectionWorldVector(dir) * strength : Vector3.zero;
            float halfDuration = Mathf.Max(duration * 0.5f, 0.01f);

            float elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(originalPos, originalPos + bumpOffset, elapsed / halfDuration);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(originalPos + bumpOffset, originalPos, elapsed / halfDuration);
                yield return null;
            }

            transform.position = originalPos;
        }
    }
}
