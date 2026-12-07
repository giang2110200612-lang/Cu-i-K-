using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class Gate : MonoBehaviour
    {
        public Vector2Int gridPos;
        public int channel = 0;
        public int chapter = 1;
        public bool isOpen = false;

        private Vector3 closedPos;
        private Vector3 openPos;
        private SpriteRenderer spriteRenderer;
        private Sprite[] shatterFrames;

        public bool isLockedStone => channel == 99;

        public void Init(Vector2Int pos, int chan, int chap = 1)
        {
            gridPos = pos;
            channel = chan;
            chapter = chap;
            closedPos = transform.position;
            openPos = closedPos + Vector3.down * 1.5f;
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (isLockedStone)
            {
                LoadShatterFrames(chapter);
            }
        }

        private void LoadShatterFrames(int chap)
        {
            var list = new System.Collections.Generic.List<Sprite>();
            string prefix = (chap == 3) ? "lock_stone_wrath" : ((chap == 2) ? "lock_stone_gold" : "lock_stone_mossy");
            for (int i = 0; i < 15; i++)
            {
                string relPath = $"Assets/Sprites/Entities/LockStone/{prefix}_shatter_{i:02d}.png";
                string fullPath = Path.Combine(Application.dataPath, "..", relPath);
                if (File.Exists(fullPath))
                {
                    byte[] data = File.ReadAllBytes(fullPath);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.LoadImage(data);
                    float ppu = (tex.width > 200) ? 320f : 160f;
                    Sprite s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
                    list.Add(s);
                }
            }
            if (list.Count == 0)
            {
                for (int i = 0; i < 15; i++)
                {
                    string relPath = $"Assets/Sprites/Entities/LockStone/lock_stone_shatter_{i:02d}.png";
                    string fullPath = Path.Combine(Application.dataPath, "..", relPath);
                    if (File.Exists(fullPath))
                    {
                        byte[] data = File.ReadAllBytes(fullPath);
                        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                        tex.filterMode = FilterMode.Point;
                        tex.LoadImage(data);
                        Sprite s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 260f);
                        list.Add(s);
                    }
                }
            }
            shatterFrames = list.ToArray();
        }

        public void SetOpen(bool open)
        {
            if (isOpen == open) return;
            isOpen = open;
            StopAllCoroutines();

            if (isLockedStone && open)
            {
                StartCoroutine(ShatterRoutine());
            }
            else
            {
                StartCoroutine(AnimateGate(isOpen ? openPos : closedPos));
            }
        }

        public void ShatterStone()
        {
            if (isOpen) return;
            isOpen = true;
            StopAllCoroutines();
            StartCoroutine(ShatterRoutine());
        }

        private IEnumerator ShatterRoutine()
        {
            CameraShake.Instance?.Shake(0.18f, 0.14f);
            AudioManager.Instance?.PlayStoneShatter();

            if (shatterFrames != null && shatterFrames.Length > 0 && spriteRenderer != null)
            {
                for (int i = 0; i < shatterFrames.Length; i++)
                {
                    if (shatterFrames[i] != null) spriteRenderer.sprite = shatterFrames[i];
                    yield return new WaitForSeconds(0.03f);
                }
            }

            if (spriteRenderer != null) spriteRenderer.enabled = false;
            gameObject.SetActive(false);
        }

        private IEnumerator AnimateGate(Vector3 targetPos)
        {
            float elapsed = 0f;
            float duration = 0.2f;
            Vector3 startPos = transform.position;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
                yield return null;
            }
            transform.position = targetPos;
        }
    }
}