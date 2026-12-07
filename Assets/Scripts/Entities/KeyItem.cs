using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    /// <summary>
    /// Animates the cloned Helltaker skeleton key idle twinkle loop and plays
    /// the key pickup starburst & shockwave ring animation upon collection.
    /// </summary>
    public class KeyItem : MonoBehaviour
    {
        private static Sprite[] sharedIdleFrames;
        private static Sprite[] sharedPickupFrames;

        private SpriteRenderer spriteRenderer;
        private bool isCollected;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>() ?? GetComponentInChildren<SpriteRenderer>();
            EnsureSpritesLoaded();
            if (spriteRenderer != null && sharedIdleFrames != null && sharedIdleFrames.Length > 0)
            {
                spriteRenderer.sprite = sharedIdleFrames[0];
            }
        }

        private void Update()
        {
            if (isCollected || spriteRenderer == null) return;
            if (sharedIdleFrames == null || sharedIdleFrames.Length == 0) return;

            int frame = (int)(Time.time * 12f) % sharedIdleFrames.Length;
            if (sharedIdleFrames[frame] != null)
            {
                spriteRenderer.sprite = sharedIdleFrames[frame];
            }
        }

        public void PlayPickupAndDestroy()
        {
            if (isCollected) return;
            isCollected = true;

            var bouncer = GetComponent<HelltakerBouncer>() ?? GetComponentInChildren<HelltakerBouncer>();
            if (bouncer != null) Destroy(bouncer);

            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>() ?? GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null) spriteRenderer.sortingOrder = 16;

            EnsureSpritesLoaded();
            if (gameObject.activeInHierarchy && sharedPickupFrames != null && sharedPickupFrames.Length > 0 && spriteRenderer != null)
            {
                StartCoroutine(PickupRoutine());
            }
            else
            {
                Destroy(transform.parent != null ? transform.parent.gameObject : gameObject);
            }
        }

        private IEnumerator PickupRoutine()
        {
            Vector3 startPos = transform.localPosition;
            for (int i = 0; i < sharedPickupFrames.Length; i++)
            {
                if (sharedPickupFrames[i] != null && spriteRenderer != null)
                {
                    spriteRenderer.sprite = sharedPickupFrames[i];
                }
                float t = i / (float)Mathf.Max(1, sharedPickupFrames.Length - 1);
                transform.localPosition = startPos + new Vector3(0f, 0.14f * t, 0f);
                yield return new WaitForSeconds(0.036f);
            }
            Destroy(transform.parent != null ? transform.parent.gameObject : gameObject);
        }

        private static void EnsureSpritesLoaded()
        {
            if (sharedIdleFrames == null || sharedIdleFrames.Length == 0)
            {
                sharedIdleFrames = LoadSequence("Assets/Sprites/Entities/Key/key_idle_{0:00}.png", 12, 256f);
            }
            if (sharedPickupFrames == null || sharedPickupFrames.Length == 0)
            {
                sharedPickupFrames = LoadSequence("Assets/Sprites/Entities/Key/key_pickup_{0:00}.png", 10, 270f);
            }
        }

        private static Sprite[] LoadSequence(string pattern, int count, float ppu)
        {
            var list = new List<Sprite>();
            for (int i = 0; i < count; i++)
            {
                string relPath = string.Format(pattern, i);
                string fullPath = Path.Combine(Application.dataPath, "..", relPath);
                if (!File.Exists(fullPath)) continue;

                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 4;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                list.Add(Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu));
            }
            return list.ToArray();
        }
    }
}
