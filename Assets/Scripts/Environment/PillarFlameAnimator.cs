using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class PillarFlameAnimator : MonoBehaviour
    {
        private Sprite[] flameFrames;
        private SpriteRenderer srFrontLeft;
        private SpriteRenderer srBackRight;

        // Pillar flame positions relative to backdropObj
        // Pixel coordinates in 1024x571 backdrop:
        // Front-left: cx = 376, base_y = 348 -> local dx = (376 - 512)/50 = -2.72, dy = (285.5 - 348)/50 = -1.25
        // Back-right: cx = 701, base_y = 156 -> local dx = (701 - 512)/50 = +3.78, dy = (285.5 - 156)/50 = +2.59
        private Vector3 posFrontLeft = new Vector3(-2.72f, -1.25f, -0.1f);
        private Vector3 posBackRight = new Vector3(3.78f, 2.59f, -0.1f);

        private float scaleFrontLeft = 0.29f;
        private float scaleBackRight = 0.23f;

        public void Initialize()
        {
            LoadFrames();
            CreateFlames();
        }

        private void LoadFrames()
        {
            flameFrames = new Sprite[8];
            for (int i = 0; i < 8; i++)
            {
                string path = Path.Combine(Application.dataPath, "..", $"Assets/Sprites/Environment/Flame/flame_{i}.png");
                if (File.Exists(path))
                {
                    byte[] data = File.ReadAllBytes(path);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    tex.filterMode = FilterMode.Point;
                    tex.LoadImage(data);
                    // Pivot at bottom center (0.5f, 0.05f) so the base sits inside the brazier bowl
                    flameFrames[i] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.05f), 50f);
                }
            }
        }

        private void CreateFlames()
        {
            if (flameFrames == null || flameFrames.Length == 0 || flameFrames[0] == null) return;

            // Front-left Flame
            GameObject goFL = new GameObject("PillarFlame_FrontLeft");
            goFL.transform.SetParent(transform);
            goFL.transform.localPosition = posFrontLeft;
            goFL.transform.localScale = Vector3.one * scaleFrontLeft;
            srFrontLeft = goFL.AddComponent<SpriteRenderer>();
            srFrontLeft.sprite = flameFrames[0];
            srFrontLeft.sortingOrder = 6;

            // Back-right Flame
            GameObject goBR = new GameObject("PillarFlame_BackRight");
            goBR.transform.SetParent(transform);
            goBR.transform.localPosition = posBackRight;
            goBR.transform.localScale = Vector3.one * scaleBackRight;
            srBackRight = goBR.AddComponent<SpriteRenderer>();
            srBackRight.sprite = flameFrames[0];
            srBackRight.sortingOrder = 6;
        }

        private void Update()
        {
            if (flameFrames == null || flameFrames.Length == 0 || flameFrames[0] == null) return;

            // 11.5 FPS animation matching Helltaker's frame rate
            int frameFL = (int)(Time.time * 11.5f) % flameFrames.Length;
            if (srFrontLeft != null && flameFrames[frameFL] != null)
            {
                srFrontLeft.sprite = flameFrames[frameFL];
                // Subtle organic fire flicker
                float flicker = 1f + 0.035f * Mathf.Sin(Time.time * 19f);
                srFrontLeft.transform.localScale = new Vector3(scaleFrontLeft * flicker, scaleFrontLeft * (2f - flicker), 1f);
            }

            // Offset phase by 3 frames for natural visual variety
            int frameBR = (int)(Time.time * 11.5f + 3f) % flameFrames.Length;
            if (srBackRight != null && flameFrames[frameBR] != null)
            {
                srBackRight.sprite = flameFrames[frameBR];
                float flickerBR = 1f + 0.035f * Mathf.Cos(Time.time * 17f + 1f);
                srBackRight.transform.localScale = new Vector3(scaleBackRight * flickerBR, scaleBackRight * (2f - flickerBR), 1f);
            }
        }
    }
}
