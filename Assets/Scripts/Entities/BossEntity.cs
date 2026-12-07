using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class BossEntity : GridEntity
    {
        public SinType sinType;
        public string bossId = "";
        public string bossName;
        public string bossTitle;

        private Sprite[] idleFrames;
        private bool isCaptured = false;

        public override void Init(Vector2Int startPos, GridManager manager)
        {
            isCaptured = false;
            base.Init(startPos, manager);
            InitSprites();
        }

        private void InitSprites()
        {
            if (idleFrames == null || idleFrames.Length == 0)
            {
                var list = new System.Collections.Generic.List<Sprite>();
                if (sinType == SinType.Sloth)
                {
                    // Belphegor: 12 Helltaker-style minimalist crisp chibi idle frames
                    for (int i = 0; i < 15; i++)
                    {
                        var sp = LoadBossSpriteScaled($"Assets/Sprites/Entities/Belphegor/belphegor_idle_{i}.png", 100f, 92f, new Vector2(0.5f, 0.08f));
                        if (sp != null) list.Add(sp);
                        else break;
                    }
                }
                else if (sinType == SinType.Gluttony)
                {
                    var sp = LoadBossSprite("Assets/Sprites/Entities/sprite_beelzebub_gluttony.png", 92f, new Vector2(0.5f, 0.2f));
                    if (sp != null) list.Add(sp);
                }
                else if (string.Equals(bossId, "mammon", System.StringComparison.OrdinalIgnoreCase) || bossName == "Mammon")
                {
                    for (int i = 0; i < 12; i++)
                    {
                        var sp = LoadBossSpriteScaled($"Assets/Sprites/Entities/Mammon/mammon_idle_{i}.png", 100f, 92f, new Vector2(0.5f, 0.08f));
                        if (sp != null) list.Add(sp);
                        else break;
                    }
                }
                else if (string.Equals(bossId, "imphero", System.StringComparison.OrdinalIgnoreCase) || bossName == "Imphero")
                {
                    for (int i = 0; i < 12; i++)
                    {
                        var sp = LoadBossSpriteScaled($"Assets/Sprites/Entities/Imphero/imphero_idle_{i}.png", 100f, 92f, new Vector2(0.5f, 0.08f));
                        if (sp != null) list.Add(sp);
                        else break;
                    }
                }
                else if (sinType == SinType.Greed || bossName == "Imper")
                {
                    for (int i = 0; i < 12; i++)
                    {
                        var sp = LoadBossSpriteScaled($"Assets/Sprites/Entities/Imper/imper_idle_{i}.png", 100f, 92f, new Vector2(0.5f, 0.08f));
                        if (sp != null) list.Add(sp);
                        else break;
                    }
                }

                if (list.Count == 0)
                {
                    for (int i = 0; i < 30; i++)
                    {
                        var sp = LoadBossSprite($"Assets/Sprites/Entities/Pandemonica/boss_idle_{i}.png", 92f, new Vector2(0.5f, 0.5f));
                        if (sp != null) list.Add(sp);
                        else break;
                    }
                }
                idleFrames = list.Count > 0 ? list.ToArray() : new Sprite[0];
            }

            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && idleFrames != null && idleFrames.Length > 0 && idleFrames[0] != null)
            {
                spriteRenderer.sprite = idleFrames[0];
            }
        }

        private Sprite LoadBossSpriteScaled(string path, float origRefWidth, float origRefPPU, Vector2 pivot)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", path);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 1;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                float ppu = origRefPPU * (tex.width / Mathf.Max(1f, origRefWidth));
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu);
            }
            return null;
        }

        private Sprite LoadBossSprite(string path, float ppu, Vector2 pivot)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", path);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 1;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.LoadImage(data);
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu);
            }
            return null;
        }

        private void Update()
        {
            if (isCaptured) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing && GameManager.Instance.CurrentState != GameState.Dialogue) return;

            if (idleFrames != null && idleFrames.Length > 0 && spriteRenderer != null)
            {
                float fps = (sinType == SinType.Sloth) ? 11.5f : 11.5f;
                int frame = (int)(Time.time * fps) % idleFrames.Length;
                if (idleFrames[frame] != null)
                {
                    spriteRenderer.sprite = idleFrames[frame];
                }
            }
        }

        public void TriggerSinJudgment()
        {
            GameManager.Instance?.TriggerSinJudgment(this);
        }

        /// <summary>
        /// Fades out and hides the captured Boss sprite so it never overlaps Sin during his victory pose.
        /// </summary>
        public void OnCapturedDismiss(float fadeDuration = 0.22f)
        {
            if (isCaptured) return;
            isCaptured = true;
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(FadeOutCaptureRoutine(fadeDuration));
            }
            else if (spriteRenderer != null)
            {
                spriteRenderer.enabled = false;
            }
        }

        private System.Collections.IEnumerator FadeOutCaptureRoutine(float duration)
        {
            if (spriteRenderer == null) yield break;
            Color c = spriteRenderer.color;
            float elapsed = 0f;
            Vector3 startPos = spriteRenderer.transform.localPosition;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
                spriteRenderer.color = new Color(c.r, c.g, c.b, 1f - t);
                spriteRenderer.transform.localPosition = startPos + new Vector3(0f, t * 0.18f, 0f);
                yield return null;
            }
            spriteRenderer.enabled = false;
        }

        protected override int GetSubSortingOrder() => 6;
    }
}
