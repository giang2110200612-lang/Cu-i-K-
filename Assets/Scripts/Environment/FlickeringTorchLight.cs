using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    /// <summary>
    /// Animates warm flickering lantern/brazier light halos and flame spark cores anchored to map stone pillars.
    /// Produces organic "sáng bập bùng" firelight pulses across Maps 1-4 instead of static painted highlights.
    /// </summary>
    public class FlickeringTorchLight : MonoBehaviour
    {
        private class TorchNode
        {
            public SpriteRenderer outerHalo;
            public SpriteRenderer midGlow;
            public SpriteRenderer flameCore;
            public Vector3 basePos;
            public float baseScale;
            public float seed;
            public Color outerColor;
            public Color coreColor;
        }

        private readonly List<TorchNode> nodes = new List<TorchNode>();
        private static Sprite cachedHaloSprite;

        private static Sprite LoadHaloSprite()
        {
            if (cachedHaloSprite != null) return cachedHaloSprite;
            string fullPath = Path.Combine(Application.dataPath, "..", "Assets/Sprites/Environment/torch_halo_soft.png");
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                tex.LoadImage(data);
                cachedHaloSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 128f);
            }
            return cachedHaloSprite;
        }

        /// <summary>
        /// Spawns a multi-layer flickering light node at local backdrop pixel coordinates (1024px reference).
        /// </summary>
        public void AddTorchAtRefPixel(float refPxX, float refPxY, float refImgHeight, Color outerTint, Color coreTint, float scale = 1.6f, float seedOffset = 0f)
        {
            Sprite halo = LoadHaloSprite();
            if (halo == null) return;

            float lx = (refPxX - 512f) / 50f;
            float ly = (refImgHeight * 0.5f - refPxY) / 50f;
            Vector3 localPos = new Vector3(lx, ly, -0.08f);

            var node = new TorchNode
            {
                basePos = localPos,
                baseScale = scale,
                seed = seedOffset,
                outerColor = outerTint,
                coreColor = coreTint
            };

            GameObject outerObj = new GameObject("TorchOuterHalo");
            outerObj.transform.SetParent(transform, false);
            outerObj.transform.localPosition = localPos;
            outerObj.transform.localScale = Vector3.one * (scale * 1.45f);
            node.outerHalo = outerObj.AddComponent<SpriteRenderer>();
            node.outerHalo.sprite = halo;
            node.outerHalo.color = outerTint;
            node.outerHalo.sortingOrder = 1;

            GameObject midObj = new GameObject("TorchMidGlow");
            midObj.transform.SetParent(transform, false);
            midObj.transform.localPosition = localPos + new Vector3(0f, 0.02f, -0.01f);
            midObj.transform.localScale = Vector3.one * (scale * 0.85f);
            node.midGlow = midObj.AddComponent<SpriteRenderer>();
            node.midGlow.sprite = halo;
            node.midGlow.color = coreTint;
            node.midGlow.sortingOrder = 3;

            GameObject coreObj = new GameObject("TorchFlameCore");
            coreObj.transform.SetParent(transform, false);
            coreObj.transform.localPosition = localPos + new Vector3(0f, 0.03f, -0.02f);
            coreObj.transform.localScale = Vector3.one * (scale * 0.34f);
            node.flameCore = coreObj.AddComponent<SpriteRenderer>();
            node.flameCore.sprite = halo;
            node.flameCore.color = Color.white;
            node.flameCore.sortingOrder = 4;

            nodes.Add(node);
        }

        private void Update()
        {
            float t = Time.time;
            for (int i = 0; i < nodes.Count; i++)
            {
                TorchNode n = nodes[i];
                float p = t + n.seed;

                // Layered Perlin + tri-harmonic firelight curve for pronounced "phập phùng" pulsing glow & motion
                float n1 = Mathf.PerlinNoise(p * 3.6f, n.seed * 0.37f);
                float n2 = Mathf.PerlinNoise(p * 9.8f + 13.7f, n.seed * 0.71f);
                float wave = 0.5f + 0.5f * Mathf.Sin(p * 5.4f + Mathf.Sin(p * 11.2f) * 0.85f);
                float flame = Mathf.Clamp01(0.20f + 0.44f * n1 + 0.20f * n2 + 0.22f * wave);

                // Vivid organic breathing & flickering pillar light ("ánh sáng phập phùng chuyển động")
                float outerAlpha = Mathf.Lerp(0.10f, 0.32f, flame);
                float midAlpha = Mathf.Lerp(0.16f, 0.46f, flame);
                float coreAlpha = Mathf.Lerp(0.26f, 0.68f, flame);

                float scalePulse = Mathf.Lerp(0.80f, 1.28f, flame);
                float driftX = (Mathf.PerlinNoise(p * 4.8f, 7.1f) - 0.5f) * 0.065f;
                float driftY = (flame - 0.5f) * 0.075f;

                if (n.outerHalo != null)
                {
                    Color oc = n.outerColor;
                    oc.a = outerAlpha;
                    n.outerHalo.color = oc;
                    n.outerHalo.transform.localPosition = n.basePos + new Vector3(driftX * 0.45f, driftY * 0.45f, 0f);
                    n.outerHalo.transform.localScale = Vector3.one * (n.baseScale * 1.24f * scalePulse);
                }

                if (n.midGlow != null)
                {
                    Color mc = n.coreColor;
                    mc.a = midAlpha;
                    n.midGlow.color = mc;
                    n.midGlow.transform.localPosition = n.basePos + new Vector3(driftX * 0.85f, 0.02f + driftY, -0.01f);
                    n.midGlow.transform.localScale = new Vector3(n.baseScale * 0.66f * scalePulse, n.baseScale * 0.74f * scalePulse, 1f);
                }

                if (n.flameCore != null)
                {
                    Color cc = new Color(1f, 0.92f, 0.58f, coreAlpha);
                    n.flameCore.color = cc;
                    n.flameCore.transform.localPosition = n.basePos + new Vector3(driftX * 1.1f, 0.025f + driftY * 1.25f, -0.02f);
                    float tallY = Mathf.Lerp(0.82f, 1.32f, n2);
                    n.flameCore.transform.localScale = new Vector3(n.baseScale * 0.28f * scalePulse, n.baseScale * 0.32f * tallY, 1f);
                }
            }
        }
    }
}
