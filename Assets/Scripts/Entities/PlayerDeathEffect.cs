using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class PlayerDeathEffect : MonoBehaviour
    {
        public static bool IsActive { get; private set; } = false;

        private static Sprite[] heroKneelSprites;
        private static Sprite[] sinDeathSprites;
        private static Sprite[] exploSprites;
        private static Sprite blackOverlaySprite;
        private static Sprite spotlightSprite;
        private static Color originalCamBg = new Color(0.04f, 0.03f, 0.08f);

        public static void Clear()
        {
            IsActive = false;
            if (Camera.main != null) Camera.main.backgroundColor = originalCamBg;

            var existing = Object.FindObjectsOfType<PlayerDeathEffect>();
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != null) Destroy(existing[i].gameObject);
            }
        }

        private void OnDestroy()
        {
            IsActive = false;
        }

        public static void Spawn(Vector3 worldPos, System.Action onComplete)
        {
            Clear();
            IsActive = true;
            if (Camera.main != null)
            {
                originalCamBg = Camera.main.backgroundColor;
                Camera.main.backgroundColor = Color.black;
            }

            GameObject container = new GameObject("PlayerDeathEffect");
            container.transform.position = worldPos;
            PlayerDeathEffect effect = container.AddComponent<PlayerDeathEffect>();
            effect.Play(worldPos, onComplete);
        }

        public void Play(Vector3 worldPos, System.Action onComplete)
        {
            LoadAssets();
            StartCoroutine(DeathRoutine(worldPos, onComplete));
        }

        private static void LoadAssets()
        {
            if (sinDeathSprites == null || sinDeathSprites.Length == 0 || heroKneelSprites == null || heroKneelSprites.Length == 0)
            {
                string dir = Path.Combine(Application.dataPath, "..", "Assets/Sprites/VFX/PlayerDeath");
                if (Directory.Exists(dir))
                {
                    string[] heroFiles = Directory.GetFiles(dir, "hero_death_*.png");
                    if (heroFiles.Length == 0)
                    {
                        heroFiles = Directory.GetFiles(dir, "hero00*.png");
                    }
                    System.Array.Sort(heroFiles);
                    heroKneelSprites = new Sprite[heroFiles.Length];
                    for (int i = 0; i < heroFiles.Length; i++)
                    {
                        heroKneelSprites[i] = LoadHeroDeathSprite(heroFiles[i]);
                    }

                    string[] deathFiles = Directory.GetFiles(dir, "death_P2*.png");
                    System.Array.Sort(deathFiles);
                    sinDeathSprites = new Sprite[deathFiles.Length];
                    for (int i = 0; i < deathFiles.Length; i++)
                        sinDeathSprites[i] = LoadSprite(deathFiles[i], 100f);

                    string[] exploFiles = Directory.GetFiles(dir, "explo_EXPORT*.png");
                    System.Array.Sort(exploFiles);
                    exploSprites = new Sprite[exploFiles.Length];
                    for (int i = 0; i < exploFiles.Length; i++)
                        exploSprites[i] = LoadSprite(exploFiles[i], 100f);

                    string blackPath = Path.Combine(dir, "black_overlay.png");
                    if (File.Exists(blackPath))
                        blackOverlaySprite = LoadSprite(blackPath, 16f);

                    string spotPath = Path.Combine(dir, "spotlight_glow.png");
                    if (File.Exists(spotPath))
                        spotlightSprite = LoadSprite(spotPath, 100f);
                }
            }

            if (blackOverlaySprite == null)
            {
                Texture2D bTex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                Color[] cols = new Color[] { Color.black, Color.black, Color.black, Color.black };
                bTex.SetPixels(cols);
                bTex.Apply();
                blackOverlaySprite = Sprite.Create(bTex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 1f);
            }

            if (spotlightSprite == null)
            {
                int sz = 128;
                Texture2D sTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
                Vector2 c = new Vector2(sz * 0.5f, sz * 0.5f);
                float maxR = sz * 0.5f;
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), c);
                        float falloff = Mathf.Clamp01(1f - (dist / maxR));
                        falloff = falloff * falloff;
                        sTex.SetPixel(x, y, new Color(1f, 1f, 1f, falloff * 0.85f));
                    }
                }
                sTex.Apply();
                spotlightSprite = Sprite.Create(sTex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        private static Sprite LoadHeroDeathSprite(string fullPath)
        {
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.LoadImage(data);
            float ppu = (tex.height > 150) ? tex.height : 92f;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
        }

        private static Sprite LoadSprite(string fullPath, float pixelsPerUnit = 100f)
        {
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.LoadImage(data);
            float effectivePPU = (tex.height > 300) ? pixelsPerUnit * (tex.height / 220f) : pixelsPerUnit;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), effectivePPU);
        }

        private IEnumerator DeathRoutine(Vector3 worldPos, System.Action onComplete)
        {
            // 1. Dramatic Helltaker-style close-up Camera Zoom onto the sacrifice crater
            CameraShake.Instance?.ZoomTo(worldPos + new Vector3(0f, 0.55f, 0f), 2.45f, 0.34f);
            CameraShake.Instance?.Shake(0.32f, 0.16f);
            AudioManager.Instance?.PlayRestart();

            // 2. Full Map Blackout Overlay: covers ALL map tiles, walls, enemies, pushable blocks, boss, pillars
            GameObject blackObj = new GameObject("FullMapBlackout");
            blackObj.transform.parent = transform;
            blackObj.transform.localPosition = Vector3.zero;
            SpriteRenderer blackSr = blackObj.AddComponent<SpriteRenderer>();
            blackSr.sprite = blackOverlaySprite;
            blackSr.sortingOrder = 1000;
            blackObj.transform.localScale = new Vector3(1000f, 1000f, 1f);
            blackSr.color = Color.black; // Total pitch black

            // 3. Glowing Radiant Spotlight centered on player (sortingOrder = 1010)
            GameObject spotObj = new GameObject("SpotlightGlow");
            spotObj.transform.parent = transform;
            spotObj.transform.localPosition = new Vector3(0f, 0.35f, -0.05f);
            SpriteRenderer spotSr = spotObj.AddComponent<SpriteRenderer>();
            spotSr.sprite = spotlightSprite;
            spotSr.sortingOrder = 1010;
            spotObj.transform.localScale = Vector3.one * 3.1f;
            spotSr.color = new Color(0.9f, 0.95f, 1f, 0.9f);
            StartCoroutine(PulseSpotlight(spotSr));

            // 4. Hero kneeling sprite in defeat (plays first cleanly BEFORE lightning obliterates him into a skeleton!)
            GameObject heroObj = new GameObject("HeroKneel");
            heroObj.transform.parent = transform;
            heroObj.transform.localPosition = new Vector3(0f, 0.05f, -0.1f);
            float scaleFit = (GridManager.Instance != null) ? GridManager.Instance.cellSizeX : 0.92f;
            heroObj.transform.localScale = new Vector3(scaleFit * 1.18f, scaleFit * 1.18f, 1f);
            SpriteRenderer heroSr = heroObj.AddComponent<SpriteRenderer>();
            heroSr.sortingOrder = 1020;
            heroSr.color = Color.white;

            if (heroKneelSprites != null && heroKneelSprites.Length > 0)
            {
                StartCoroutine(PlayHeroKneel(heroSr));
            }

            // Brief beat while Sin drops onto his knee under the spotlight before strike
            yield return new WaitForSeconds(0.28f);

            // 5. Large shockwave burst centered around the impact crater (sortingOrder = 1030)
            if (exploSprites != null && exploSprites.Length > 0)
            {
                GameObject exploObj = new GameObject("DeathBurst");
                exploObj.transform.parent = transform;
                exploObj.transform.localPosition = new Vector3(0f, 0.22f, -0.15f);
                exploObj.transform.localScale = Vector3.one * 0.98f;
                SpriteRenderer exploSr = exploObj.AddComponent<SpriteRenderer>();
                exploSr.sortingOrder = 1030;
                StartCoroutine(PlayExplo(exploSr));
            }

            // 6. Massive Lightning & Crater Sacrifice Strike (extends tall out the top of the zoomed screen like sample!)
            if (sinDeathSprites != null && sinDeathSprites.Length > 0)
            {
                GameObject sinObj = new GameObject("LightningSinStrike");
                sinObj.transform.parent = transform;
                sinObj.transform.localPosition = new Vector3(0f, 1.02f, -0.2f);
                sinObj.transform.localScale = Vector3.one * 1.80f;
                SpriteRenderer sinSr = sinObj.AddComponent<SpriteRenderer>();
                sinSr.sortingOrder = 1040;
                StartCoroutine(PlaySinAnimation(sinSr, heroSr));
            }

            yield return new WaitForSeconds(0.95f);
            onComplete?.Invoke();
        }

        private IEnumerator PulseSpotlight(SpriteRenderer sr)
        {
            float elapsed = 0f;
            while (sr != null)
            {
                elapsed += Time.deltaTime;
                float alpha = 0.75f + 0.15f * Mathf.Sin(elapsed * 6f);
                sr.color = new Color(0.85f, 0.95f, 1f, alpha);
                yield return null;
            }
        }

        private IEnumerator PlayHeroKneel(SpriteRenderer sr)
        {
            for (int i = 0; i < heroKneelSprites.Length; i++)
            {
                if (heroKneelSprites[i] != null) sr.sprite = heroKneelSprites[i];
                yield return new WaitForSeconds(0.055f);
            }
        }

        private IEnumerator PlayExplo(SpriteRenderer sr)
        {
            for (int i = 0; i < exploSprites.Length; i++)
            {
                if (exploSprites[i] != null) sr.sprite = exploSprites[i];
                yield return new WaitForSeconds(0.04f);
            }
            Destroy(sr.gameObject);
        }

        private IEnumerator PlaySinAnimation(SpriteRenderer sr, SpriteRenderer heroSr)
        {
            for (int i = 0; i < sinDeathSprites.Length; i++)
            {
                // On impact bolt frame (index >= 2), hide living Sin so only the charred skeleton inside lightning remains
                if (i == 2 && heroSr != null)
                {
                    heroSr.enabled = false;
                }
                if (sinDeathSprites[i] != null) sr.sprite = sinDeathSprites[i];
                yield return new WaitForSeconds(0.045f);
            }
        }
    }
}
