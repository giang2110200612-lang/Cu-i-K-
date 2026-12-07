using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class AchievementUI : MonoBehaviour
    {
        public static AchievementUI Instance { get; private set; }

        public bool IsGalleryOpen { get; private set; } = false;
        public int LastClosedFrame { get; private set; } = -1;

        private enum GalleryFilter
        {
            All = 0,
            Unlocked = 1,
            Locked = 2,
            Secret = 3
        }

        private const float TOAST_SLIDE_IN = 0.34f;
        private const float TOAST_HOLD = 3.66f;
        private const float TOAST_SLIDE_OUT = 0.34f;
        private const float TOAST_TOTAL = TOAST_SLIDE_IN + TOAST_HOLD + TOAST_SLIDE_OUT;

        private readonly Queue<AchievementDefinition> toastQueue = new Queue<AchievementDefinition>();
        private AchievementDefinition activeToast = null;
        private float toastElapsed = 0f;

        private Action onGalleryClosedCallback = null;
        private Vector2 galleryScroll = Vector2.zero;
        private GalleryFilter activeFilter = GalleryFilter.All;
        private float openTime = 0f;

        private Font uiFont;
        private Texture2D texWhite;
        private Texture2D texRadialGlow;
        private Texture2D texShimmer;
        private Texture2D texGradBar;
        private Texture2D texSparkle;
        private Texture2D texPanelBg;
        private Texture2D texBtnIdle;
        private Texture2D texBtnActive;
        private Texture2D texRays;
        private Texture2D texMarkHalo;
        private Texture2D texLockBadge;
        private readonly Dictionary<string, Texture2D> iconCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

        private GUIStyle headerStyle;
        private GUIStyle subHeaderStyle;
        private GUIStyle tabLabelStyle;
        private GUIStyle cardTitleStyle;
        private GUIStyle cardSubStyle;
        private GUIStyle cardDescStyle;
        private GUIStyle badgeTagStyle;
        private GUIStyle pillLabelStyle;
        private GUIStyle btnLabelStyle;
        private GUIStyle toastHeaderStyle;
        private GUIStyle toastTitleStyle;
        private GUIStyle toastSubStyle;
        private GUIStyle emptyStateStyle;
        private bool stylesInitialized = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("AchievementUI");
                Instance = go.AddComponent<AchievementUI>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadBaseAssets();
            }
            else if (Instance != this)
            {
                Destroy(this);
            }
        }

        private void LoadBaseAssets()
        {
            texWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texWhite.SetPixel(0, 0, Color.white);
            texWhite.Apply();

            texRadialGlow = CreateRadialGlowTexture(128);
            texShimmer = CreateShimmerTexture(128, 64);
            texGradBar = CreateHorizontalGradientTexture(128);
            texSparkle = CreateFourPointStarTexture(32);

            uiFont = Resources.Load<Font>("Fonts/CrimsonPro-Medium");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont(
                    new string[] { "Crimson Pro", "Constantia", "Times New Roman", "Segoe UI" }, 24);
            }

            texPanelBg = LoadTexture("Assets/Sprites/UI/helltaker_pause_panel.png");
            texBtnIdle = LoadTexture("Assets/Sprites/UI/helltaker_menu_btn_idle.png");
            texBtnActive = LoadTexture("Assets/Sprites/UI/helltaker_menu_btn_active.png");
            texRays = LoadTexture("Assets/Sprites/UI/dialogue_success_rays.png");
            texMarkHalo = LoadTexture("Assets/Sprites/UI/helltaker_mark_halo.png");
            texLockBadge = LoadTexture("Assets/Sprites/UI/level_select_lock.png");
        }

        private static Texture2D CreateRadialGlowTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - dist);
                    a = Mathf.Pow(a, 2.2f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateShimmerTexture(int width, int height)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            for (int y = 0; y < height; y++)
            {
                float ny = y / (float)(height - 1);
                for (int x = 0; x < width; x++)
                {
                    float nx = x / (float)(width - 1);
                    float diag = nx + (ny - 0.5f) * 0.34f;
                    float band = Mathf.Exp(-Mathf.Pow((diag - 0.5f) / 0.19f, 2f));
                    tex.SetPixel(x, y, new Color(1f, 0.96f, 0.84f, band * 0.85f));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateHorizontalGradientTexture(int width)
        {
            Texture2D tex = new Texture2D(width, 4, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color cLeft = new Color(0.84f, 0.22f, 0.30f, 1f);
            Color cMid = new Color(0.96f, 0.54f, 0.22f, 1f);
            Color cRight = new Color(1.00f, 0.84f, 0.36f, 1f);

            for (int x = 0; x < width; x++)
            {
                float t = x / (float)(width - 1);
                Color c = t < 0.5f
                    ? Color.Lerp(cLeft, cMid, t * 2f)
                    : Color.Lerp(cMid, cRight, (t - 0.5f) * 2f);
                for (int y = 0; y < 4; y++)
                {
                    float sheen = (y == 3) ? 1.15f : (y == 0 ? 0.82f : 1.0f);
                    tex.SetPixel(x, y, new Color(Mathf.Min(1f, c.r * sheen), Mathf.Min(1f, c.g * sheen), Mathf.Min(1f, c.b * sheen), 1f));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateFourPointStarTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x - half) / half;
                    float dy = Mathf.Abs(y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float armH = Mathf.Exp(-dx * 2.1f) * Mathf.Exp(-dy * 8.5f);
                    float armV = Mathf.Exp(-dy * 2.1f) * Mathf.Exp(-dx * 8.5f);
                    float core = Mathf.Exp(-r * 4.2f);
                    float edgeFade = Mathf.Clamp01((1.0f - r) * 3.0f);
                    float a = Mathf.Clamp01(Mathf.Max(core, armH + armV) * edgeFade);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D LoadTexture(string relPath)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", relPath);
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.LoadImage(data);
            return tex;
        }

        private Texture2D GetAchievementIcon(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) fileName = "ach_locked.png";
            if (iconCache.TryGetValue(fileName, out var cached)) return cached;

            Texture2D tex = LoadTexture("Assets/Sprites/UI/Achievements/" + fileName);
            iconCache[fileName] = tex;
            return tex;
        }

        private static Color GetAccentColor(string id)
        {
            switch (id)
            {
                case "ACH_DOOMTAMER": return new Color(0.26f, 0.90f, 0.53f, 1f);
                case "ACH_LIFETAMER": return new Color(0.81f, 0.66f, 1.00f, 1f);
                case "ACH_GREEDTAMER": return new Color(1.00f, 0.83f, 0.28f, 1f);
                case "ACH_PATHTAMER": return new Color(1.00f, 0.43f, 0.51f, 1f);
                case "ACH_QUEENTAMER": return new Color(1.00f, 0.31f, 0.45f, 1f);
                case "ACH_GATETAMER": return new Color(1.00f, 0.55f, 0.26f, 1f);
                case "ACH_SINTAMER": return new Color(1.00f, 0.45f, 0.18f, 1f);
                case "ACH_HEAVENTAMER": return new Color(0.47f, 0.85f, 1.00f, 1f);
                case "ACH_ABYSSTAMER": return new Color(1.00f, 0.45f, 0.72f, 1f);
                case "ACH_BATTLETAMER": return new Color(1.00f, 0.58f, 0.26f, 1f);
                case "ACH_PUZZLETAMER": return new Color(0.77f, 0.55f, 1.00f, 1f);
                case "ACH_SHATTERTAMER": return new Color(1.00f, 0.35f, 0.41f, 1f);
                default: return new Color(0.98f, 0.78f, 0.34f, 1f);
            }
        }

        private void EnsureStyles()
        {
            if (stylesInitialized) return;
            stylesInitialized = true;

            headerStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) headerStyle.font = uiFont;
            headerStyle.alignment = TextAnchor.MiddleCenter;
            headerStyle.fontStyle = FontStyle.Bold;

            subHeaderStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) subHeaderStyle.font = uiFont;
            subHeaderStyle.alignment = TextAnchor.MiddleCenter;

            tabLabelStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) tabLabelStyle.font = uiFont;
            tabLabelStyle.alignment = TextAnchor.MiddleCenter;
            tabLabelStyle.fontStyle = FontStyle.Bold;

            cardTitleStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) cardTitleStyle.font = uiFont;
            cardTitleStyle.alignment = TextAnchor.MiddleLeft;
            cardTitleStyle.fontStyle = FontStyle.Bold;

            cardSubStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) cardSubStyle.font = uiFont;
            cardSubStyle.alignment = TextAnchor.MiddleLeft;

            cardDescStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) cardDescStyle.font = uiFont;
            cardDescStyle.alignment = TextAnchor.UpperLeft;
            cardDescStyle.wordWrap = true;

            badgeTagStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) badgeTagStyle.font = uiFont;
            badgeTagStyle.alignment = TextAnchor.MiddleRight;

            pillLabelStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) pillLabelStyle.font = uiFont;
            pillLabelStyle.alignment = TextAnchor.MiddleCenter;
            pillLabelStyle.fontStyle = FontStyle.Bold;

            btnLabelStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) btnLabelStyle.font = uiFont;
            btnLabelStyle.alignment = TextAnchor.MiddleCenter;
            btnLabelStyle.fontStyle = FontStyle.Bold;

            toastHeaderStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) toastHeaderStyle.font = uiFont;
            toastHeaderStyle.alignment = TextAnchor.MiddleLeft;
            toastHeaderStyle.fontStyle = FontStyle.Bold;

            toastTitleStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) toastTitleStyle.font = uiFont;
            toastTitleStyle.alignment = TextAnchor.MiddleLeft;
            toastTitleStyle.fontStyle = FontStyle.Bold;

            toastSubStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) toastSubStyle.font = uiFont;
            toastSubStyle.alignment = TextAnchor.UpperLeft;
            toastSubStyle.wordWrap = true;

            emptyStateStyle = new GUIStyle(GUI.skin.label);
            if (uiFont != null) emptyStateStyle.font = uiFont;
            emptyStateStyle.alignment = TextAnchor.MiddleCenter;
        }

        public void EnqueueToast(AchievementDefinition def)
        {
            if (def == null) return;
            toastQueue.Enqueue(def);
        }

        public void OpenGallery(Action onClosed = null)
        {
            onGalleryClosedCallback = onClosed;
            IsGalleryOpen = true;
            openTime = Time.unscaledTime;
            galleryScroll = Vector2.zero;
            activeFilter = GalleryFilter.All;
        }

        public void CloseGallery()
        {
            if (!IsGalleryOpen) return;
            IsGalleryOpen = false;
            LastClosedFrame = Time.frameCount;
            var cb = onGalleryClosedCallback;
            onGalleryClosedCallback = null;
            cb?.Invoke();
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            if (activeToast == null && toastQueue.Count > 0)
            {
                activeToast = toastQueue.Dequeue();
                toastElapsed = 0f;
            }
            else if (activeToast != null)
            {
                toastElapsed += dt;
                if (toastElapsed >= TOAST_TOTAL)
                {
                    activeToast = null;
                    toastElapsed = 0f;
                }
            }

            if (IsGalleryOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
                {
                    AudioManager.Instance?.PlayUIClick();
                    CloseGallery();
                    return;
                }

                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.Q))
                {
                    activeFilter = (GalleryFilter)(((int)activeFilter + 3) % 4);
                    galleryScroll = Vector2.zero;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.E))
                {
                    activeFilter = (GalleryFilter)(((int)activeFilter + 1) % 4);
                    galleryScroll = Vector2.zero;
                    AudioManager.Instance?.PlayDialogueHighlight();
                }

                if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                {
                    galleryScroll.y += 380f * dt;
                }
                else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                {
                    galleryScroll.y = Mathf.Max(0f, galleryScroll.y - 380f * dt);
                }
            }
        }

        private void OnGUI()
        {
            if (!IsGalleryOpen && activeToast == null) return;

            EnsureStyles();
            int prevDepth = GUI.depth;
            GUI.depth = -1200;
            Color prevColor = GUI.color;

            float sw = Screen.width;
            float sh = Screen.height;
            float uiScale = Mathf.Clamp(sh / 720f, 0.72f, 1.45f);

            if (IsGalleryOpen)
            {
                DrawGallery(sw, sh, uiScale);
            }

            if (activeToast != null)
            {
                DrawActiveToast(sw, sh, uiScale);
            }

            GUI.color = prevColor;
            GUI.depth = prevDepth;
        }

        private void DrawActiveToast(float sw, float sh, float uiScale)
        {
            float toastW = Mathf.Clamp(430f * uiScale, 330f, Mathf.Min(540f, sw - 28f));
            float toastH = Mathf.Clamp(98f * uiScale, 78f, 126f);
            float marginX = 22f * uiScale;
            float targetX = sw - toastW - marginX;
            float hiddenX = sw + 28f;
            float y = 20f * uiScale;

            float x;
            float alpha = 1f;
            if (toastElapsed < TOAST_SLIDE_IN)
            {
                float t = Mathf.Clamp01(toastElapsed / TOAST_SLIDE_IN);
                float c1 = 1.70158f;
                float c3 = c1 + 1f;
                float eased = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
                x = Mathf.LerpUnclamped(hiddenX, targetX, eased);
                alpha = Mathf.Clamp01(t * 2.2f);
            }
            else if (toastElapsed > TOAST_SLIDE_IN + TOAST_HOLD)
            {
                float t = Mathf.Clamp01((toastElapsed - TOAST_SLIDE_IN - TOAST_HOLD) / TOAST_SLIDE_OUT);
                float eased = t * t;
                x = Mathf.Lerp(targetX, hiddenX, eased);
                alpha = 1f - eased;
            }
            else
            {
                x = targetX;
            }

            Rect rect = new Rect(x, y, toastW, toastH);
            Color accent = GetAccentColor(activeToast.id);
            float now = Time.unscaledTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(now * 5.2f);
            Color gold = new Color(1.00f, 0.82f, 0.34f, alpha);
            Color borderCol = Color.Lerp(new Color(accent.r, accent.g, accent.b, alpha), gold, 0.40f + 0.45f * pulse);

            // Soft layered outer bloom
            DrawRoundedRect(new Rect(rect.x - 5f, rect.y - 5f, rect.width + 10f, rect.height + 10f),
                new Color(accent.r, accent.g, accent.b, (0.14f + 0.12f * pulse) * alpha), 15f);
            DrawRoundedRect(new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, rect.height + 4f),
                new Color(gold.r, gold.g, gold.b, (0.20f + 0.14f * pulse) * alpha), 13f);

            // Obsidian panel + ambient radial highlight behind medallion
            DrawRoundedRect(rect, new Color(0.065f, 0.042f, 0.095f, 0.97f * alpha), 11f);
            float iconSize = 66f * uiScale;
            Rect iconRect = new Rect(rect.x + 15f * uiScale, rect.y + (toastH - iconSize) * 0.5f, iconSize, iconSize);
            Vector2 iconCenter = new Vector2(iconRect.x + iconRect.width * 0.5f, iconRect.y + iconRect.height * 0.5f);

            GUI.BeginGroup(rect);
            if (texRadialGlow != null)
            {
                float glowDiam = toastH * 1.65f;
                GUI.color = new Color(accent.r, accent.g, accent.b, (0.28f + 0.14f * pulse) * alpha);
                GUI.DrawTexture(new Rect(iconCenter.x - rect.x - glowDiam * 0.5f, iconCenter.y - rect.y - glowDiam * 0.5f, glowDiam, glowDiam), texRadialGlow);
            }
            if (texShimmer != null)
            {
                float sweepNorm = Mathf.Repeat(toastElapsed / 1.45f, 1.35f) - 0.18f;
                float swW = rect.width * 0.42f;
                GUI.color = new Color(1f, 0.94f, 0.78f, 0.15f * alpha);
                GUI.DrawTexture(new Rect((rect.width + swW) * sweepNorm - swW, 0f, swW, rect.height), texShimmer, ScaleMode.StretchToFill);
            }
            GUI.color = Color.white;
            GUI.EndGroup();

            DrawRoundedOutline(rect, borderCol, 2.2f, 11f);
            DrawRoundedOutline(new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f),
                new Color(1.0f, 0.84f, 0.42f, 0.34f * alpha), 1.0f, 8f);

            // Rotating halo + crisp medallion + twinkling glints
            if (texMarkHalo != null)
            {
                float haloSize = iconSize * 1.24f;
                Rect haloRect = new Rect(iconCenter.x - haloSize * 0.5f, iconCenter.y - haloSize * 0.5f, haloSize, haloSize);
                Matrix4x4 prevMat = GUI.matrix;
                GUIUtility.RotateAroundPivot(now * 26f, iconCenter);
                GUI.color = new Color(accent.r, accent.g, accent.b, (0.36f + 0.18f * pulse) * alpha);
                GUI.DrawTexture(haloRect, texMarkHalo, ScaleMode.ScaleToFit);
                GUI.matrix = prevMat;
            }

            Texture2D iconTex = GetAchievementIcon(activeToast.iconFile);
            if (iconTex != null)
            {
                GUI.color = new Color(1f, 1f, 1f, alpha);
                GUI.DrawTexture(iconRect, iconTex, ScaleMode.ScaleToFit);
            }
            DrawOrbitingSparkles(iconCenter, iconSize * 0.49f, accent, alpha, now, 1.3f, uiScale);
            GUI.color = Color.white;

            float textX = iconRect.xMax + 14f * uiScale;
            float textW = rect.xMax - textX - 14f * uiScale;

            toastHeaderStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(11.5f * uiScale), 10, 16);
            toastTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(17.5f * uiScale), 13, 25);
            toastSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13.5f * uiScale), 11, 19);
            badgeTagStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(10.5f * uiScale), 9, 14);

            float starSz = 14f * uiScale;
            if (texSparkle != null)
            {
                GUI.color = new Color(1.0f, 0.86f, 0.38f, alpha);
                GUI.DrawTexture(new Rect(textX, rect.y + 11f * uiScale, starSz, starSz), texSparkle, ScaleMode.ScaleToFit);
                GUI.color = Color.white;
            }
            DrawShadowedLabel(
                new Rect(textX + starSz + 5f * uiScale, rect.y + 9f * uiScale, textW - starSz - 5f * uiScale, 18f * uiScale),
                "THÀNH TỰU ĐÃ MỞ KHÓA",
                toastHeaderStyle,
                new Color(1.0f, 0.84f, 0.36f, alpha),
                new Color(0f, 0f, 0f, 0.92f * alpha));

            DrawShadowedLabel(
                new Rect(textX, rect.y + 29f * uiScale, textW * 0.66f, 24f * uiScale),
                activeToast.title,
                toastTitleStyle,
                new Color(1f, 0.98f, 0.94f, alpha),
                new Color(0f, 0f, 0f, 0.95f * alpha));

            if (!string.IsNullOrEmpty(activeToast.helltakerRef))
            {
                DrawShadowedLabel(
                    new Rect(textX + textW * 0.52f, rect.y + 32f * uiScale, textW * 0.48f, 20f * uiScale),
                    $"[{activeToast.helltakerRef}]",
                    badgeTagStyle,
                    new Color(accent.r * 0.7f + 0.3f, accent.g * 0.7f + 0.3f, accent.b * 0.7f + 0.3f, 0.92f * alpha),
                    new Color(0f, 0f, 0f, 0.88f * alpha));
            }

            DrawShadowedLabel(
                new Rect(textX, rect.y + 55f * uiScale, textW, 32f * uiScale),
                activeToast.subtitle,
                toastSubStyle,
                new Color(0.92f, 0.89f, 0.95f, alpha),
                new Color(0f, 0f, 0f, 0.92f * alpha));
        }

        private void DrawGallery(float sw, float sh, float uiScale)
        {
            float now = Time.unscaledTime;
            float openAge = Mathf.Clamp01((now - openTime) / 0.18f);
            float ease = 1f - Mathf.Pow(1f - openAge, 3f);

            // Obsidian blurred-feel backdrop
            DrawSolidRect(new Rect(0f, 0f, sw, sh), new Color(0.012f, 0.008f, 0.022f, 0.90f * ease));

            float targetW = Mathf.Min(sw * 0.92f, 1140f * uiScale);
            float targetH = Mathf.Min(sh * 0.92f, 710f * uiScale);
            float scaleAnim = Mathf.Lerp(0.96f, 1.0f, ease);
            float modalW = targetW * scaleAnim;
            float modalH = targetH * scaleAnim;
            Rect modalRect = new Rect((sw - modalW) * 0.5f, (sh - modalH) * 0.5f, modalW, modalH);

            // Outer ambient crimson-gold modal bloom
            DrawRoundedRect(new Rect(modalRect.x - 6f, modalRect.y - 6f, modalRect.width + 12f, modalRect.height + 12f),
                new Color(0.86f, 0.24f, 0.32f, 0.12f * ease), 18f);

            // Main layered modal surface
            DrawRoundedRect(modalRect, new Color(0.052f, 0.036f, 0.076f, 0.985f * ease), 14f);
            if (texPanelBg != null)
            {
                GUI.BeginGroup(modalRect);
                GUI.color = new Color(1f, 1f, 1f, 0.18f * ease);
                GUI.DrawTexture(new Rect(0f, 0f, modalRect.width, modalRect.height), texPanelBg, ScaleMode.StretchToFill);
                if (texRadialGlow != null)
                {
                    GUI.color = new Color(0.90f, 0.28f, 0.34f, 0.16f * ease);
                    GUI.DrawTexture(new Rect(modalRect.width * 0.10f, -modalRect.height * 0.34f, modalRect.width * 0.80f, modalRect.height * 0.68f), texRadialGlow);
                }
                GUI.color = Color.white;
                GUI.EndGroup();
            }

            DrawRoundedOutline(modalRect, new Color(0.88f, 0.26f, 0.34f, 0.92f * ease), 2.2f, 14f);
            DrawRoundedOutline(new Rect(modalRect.x + 6f, modalRect.y + 6f, modalRect.width - 12f, modalRect.height - 12f),
                new Color(0.96f, 0.78f, 0.36f, 0.36f * ease), 1.0f, 10f);
            DrawCornerFiligree(modalRect, new Color(0.98f, 0.78f, 0.34f, 0.78f * ease), 16f * uiScale);

            float closeSize = Mathf.Clamp(36f * uiScale, 28f, 44f);
            Rect closeRect = new Rect(modalRect.x + 16f * uiScale, modalRect.y + 14f * uiScale, closeSize, closeSize);
            if (DrawTopLeftCloseButton(closeRect, uiScale, ease))
            {
                AudioManager.Instance?.PlayUIClick();
                CloseGallery();
                return;
            }

            var achMgr = AchievementManager.Instance;
            IReadOnlyList<AchievementDefinition> allDefs = achMgr != null ? achMgr.GetAllDefinitions() : null;
            int total = achMgr != null ? achMgr.GetTotalCount() : 12;
            int unlocked = achMgr != null ? achMgr.GetUnlockedCount() : 0;
            int lockedCount = Mathf.Max(0, total - unlocked);
            int secretCount = 0;
            if (allDefs != null)
            {
                for (int i = 0; i < allDefs.Count; i++)
                {
                    if (allDefs[i].isSecret) secretCount++;
                }
            }
            float pct = total > 0 ? (unlocked / (float)total) : 0f;

            headerStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(25f * uiScale), 17, 34);
            subHeaderStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(13.5f * uiScale), 10, 19);
            tabLabelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(12.5f * uiScale), 10, 17);

            // Header title
            DrawShadowedLabel(
                new Rect(modalRect.x + 28f, modalRect.y + 14f * uiScale, modalRect.width - 56f, 34f * uiScale),
                "THÀNH TỰU  -  SIN TAMER",
                headerStyle,
                new Color(1.00f, 0.84f, 0.42f, ease),
                new Color(0f, 0f, 0f, 0.95f * ease));

            if (texRays != null)
            {
                GUI.color = new Color(0.95f, 0.36f, 0.40f, 0.78f * ease);
                GUI.DrawTexture(new Rect(modalRect.x + modalW * 0.20f, modalRect.y + 47f * uiScale, modalW * 0.60f, 12f * uiScale), texRays, ScaleMode.StretchToFill);
                GUI.color = Color.white;
            }

            // Radiant completion progress bar
            float barW = modalW * 0.72f;
            float barH = 22f * uiScale;
            Rect barRect = new Rect(modalRect.x + (modalW - barW) * 0.5f, modalRect.y + 62f * uiScale, barW, barH);
            DrawRoundedRect(barRect, new Color(0.025f, 0.018f, 0.042f, 0.96f * ease), 11f);
            DrawRoundedOutline(barRect, pct >= 0.999f ? new Color(1.0f, 0.84f, 0.32f, 0.95f * ease) : new Color(0.66f, 0.46f, 0.24f, 0.86f * ease), 1.5f, 11f);

            if (pct > 0f)
            {
                Rect fillRect = new Rect(barRect.x + 2.5f, barRect.y + 2.5f, Mathf.Max(12f, (barRect.width - 5f) * pct), barRect.height - 5f);
                GUI.BeginGroup(fillRect);
                if (texGradBar != null)
                {
                    GUI.color = new Color(1f, 1f, 1f, 0.95f * ease);
                    GUI.DrawTexture(new Rect(0f, 0f, barRect.width - 5f, fillRect.height), texGradBar, ScaleMode.StretchToFill);
                }
                else
                {
                    DrawSolidRect(new Rect(0f, 0f, fillRect.width, fillRect.height), new Color(0.96f, 0.68f, 0.28f, ease));
                }
                if (texShimmer != null)
                {
                    float barSweep = Mathf.Repeat(now * 0.36f, 1.4f) - 0.2f;
                    float bsW = fillRect.width * 0.35f + 40f;
                    GUI.color = new Color(1f, 0.98f, 0.85f, 0.36f * ease);
                    GUI.DrawTexture(new Rect((fillRect.width + bsW) * barSweep - bsW, 0f, bsW, fillRect.height), texShimmer, ScaleMode.StretchToFill);
                }
                GUI.color = Color.white;
                GUI.EndGroup();

                // Bright tip flare at progress edge
                if (texRadialGlow != null)
                {
                    float tipSize = barH * 1.85f;
                    GUI.color = new Color(1.0f, 0.86f, 0.40f, (0.55f + 0.25f * Mathf.Sin(now * 4f)) * ease);
                    GUI.DrawTexture(new Rect(fillRect.xMax - tipSize * 0.5f, barRect.y + (barH - tipSize) * 0.5f, tipSize, tipSize), texRadialGlow);
                    GUI.color = Color.white;
                }
            }

            string pctLabel = unlocked >= total && total > 0
                ? $"HOÀN HẢO  100%  ({unlocked}/{total})"
                : $"ĐÃ MỞ KHÓA:  {unlocked} / {total}   ({Mathf.RoundToInt(pct * 100f)}%)";
            DrawShadowedLabel(
                barRect,
                pctLabel,
                subHeaderStyle,
                new Color(1f, 0.97f, 0.88f, ease),
                new Color(0f, 0f, 0f, 0.95f * ease));

            // 4 Interactive Filter Tabs
            float padX = 26f * uiScale;
            float tabsY = barRect.yMax + 10f * uiScale;
            float tabH = 28f * uiScale;
            float tabGap = 10f * uiScale;
            float tabsAreaW = modalW - padX * 2f;
            float tabW = (tabsAreaW - tabGap * 3f) / 4f;

            string[] tabLabels = new string[]
            {
                $"TẤT CẢ ({total})",
                $"ĐÃ MỞ ({unlocked})",
                $"CHƯA MỞ ({lockedCount})",
                $"BÍ MẬT ({secretCount})"
            };

            for (int tIdx = 0; tIdx < 4; tIdx++)
            {
                Rect tr = new Rect(modalRect.x + padX + tIdx * (tabW + tabGap), tabsY, tabW, tabH);
                if (DrawFilterTab(tr, tabLabels[tIdx], (int)activeFilter == tIdx, uiScale, ease))
                {
                    activeFilter = (GalleryFilter)tIdx;
                    galleryScroll = Vector2.zero;
                    AudioManager.Instance?.PlayUIClick();
                }
            }

            // Build filtered list
            List<AchievementDefinition> filtered = new List<AchievementDefinition>();
            if (allDefs != null)
            {
                for (int i = 0; i < allDefs.Count; i++)
                {
                    var d = allDefs[i];
                    bool isUnl = achMgr != null && achMgr.IsUnlocked(d.id);
                    if (activeFilter == GalleryFilter.All ||
                        (activeFilter == GalleryFilter.Unlocked && isUnl) ||
                        (activeFilter == GalleryFilter.Locked && !isUnl) ||
                        (activeFilter == GalleryFilter.Secret && d.isSecret))
                    {
                        filtered.Add(d);
                    }
                }
            }

            // Cards grid viewport
            float gridTop = tabsY + tabH + 10f * uiScale;
            float footerH = 20f * uiScale;
            float gridBottom = modalRect.yMax - footerH;
            Rect viewRect = new Rect(modalRect.x + padX, gridTop, tabsAreaW, Mathf.Max(140f, gridBottom - gridTop));

            if (filtered.Count == 0)
            {
                emptyStateStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(16f * uiScale), 12, 22);
                string emptyMsg = activeFilter == GalleryFilter.Unlocked
                    ? "Chưa mở khóa thành tựu nào. Hãy chinh phục thử thách để thắp sáng các huy hiệu!"
                    : "Tuyệt vời! Bạn đã mở khóa toàn bộ thành tựu trong mục này.";
                DrawRoundedRect(viewRect, new Color(0.035f, 0.024f, 0.052f, 0.72f * ease), 10f);
                DrawShadowedLabel(viewRect, emptyMsg, emptyStateStyle, new Color(0.78f, 0.74f, 0.84f, ease), new Color(0f, 0f, 0f, 0.9f * ease));
            }
            else
            {
                int cols = 2;
                int rows = Mathf.CeilToInt(filtered.Count / (float)cols);
                float colGap = 14f * uiScale;
                float rowGap = 11f * uiScale;
                float minCardH = 92f * uiScale;
                float naturalCardH = (viewRect.height - rowGap * Mathf.Max(0, 6 - 1)) / 6f;
                float cardH = Mathf.Max(minCardH, naturalCardH);
                float contentH = rows * cardH + Mathf.Max(0, rows - 1) * rowGap;
                float scrollGutter = contentH > viewRect.height + 1f ? 18f : 0f;
                float cardW = (viewRect.width - colGap * (cols - 1) - scrollGutter) / cols;

                Rect contentRect = new Rect(0f, 0f, viewRect.width - scrollGutter, contentH);
                galleryScroll = GUI.BeginScrollView(viewRect, galleryScroll, contentRect);

                cardTitleStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(15.5f * uiScale), 12, 22);
                cardSubStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(12.5f * uiScale), 10, 18);
                cardDescStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(11.8f * uiScale), 10, 16);
                badgeTagStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(10.5f * uiScale), 9, 14);
                pillLabelStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(9.8f * uiScale), 8, 13);

                for (int i = 0; i < filtered.Count; i++)
                {
                    int col = i % cols;
                    int row = i / cols;
                    Rect cr = new Rect(col * (cardW + colGap), row * (cardH + rowGap), cardW, cardH);
                    DrawAchievementCard(cr, filtered[i], achMgr, uiScale, ease, i, now);
                }

                GUI.EndScrollView();
            }

            if (Event.current.type == EventType.MouseDown)
            {
                Event.current.Use();
            }
        }

        private bool DrawFilterTab(Rect rect, string label, bool isActive, float uiScale, float ease)
        {
            bool hov = rect.Contains(Event.current.mousePosition);
            Color bg = isActive
                ? new Color(0.24f, 0.085f, 0.14f, 0.96f * ease)
                : (hov ? new Color(0.12f, 0.075f, 0.14f, 0.92f * ease) : new Color(0.06f, 0.045f, 0.085f, 0.88f * ease));
            Color border = isActive
                ? new Color(1.00f, 0.78f, 0.34f, 0.96f * ease)
                : (hov ? new Color(0.84f, 0.34f, 0.42f, 0.82f * ease) : new Color(0.32f, 0.24f, 0.38f, 0.65f * ease));

            if (isActive)
            {
                DrawRoundedRect(new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, rect.height + 4f),
                    new Color(1.00f, 0.72f, 0.28f, 0.18f * ease), 9f);
            }
            DrawRoundedRect(rect, bg, 8f);
            DrawRoundedOutline(rect, border, isActive ? 1.8f : 1.0f, 8f);

            Color txtCol = isActive
                ? new Color(1.00f, 0.94f, 0.72f, ease)
                : (hov ? new Color(0.95f, 0.88f, 0.94f, ease) : new Color(0.68f, 0.64f, 0.74f, ease));
            DrawShadowedLabel(rect, label, tabLabelStyle, txtCol, new Color(0f, 0f, 0f, 0.9f * ease));

            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && hov)
            {
                Event.current.Use();
                return true;
            }
            return false;
        }

        private void DrawAchievementCard(Rect cr, AchievementDefinition def, AchievementManager achMgr, float uiScale, float ease, int cardIndex, float now)
        {
            bool isUnlocked = achMgr != null && achMgr.IsUnlocked(def.id);
            bool isRecent = isUnlocked && achMgr.IsRecentlyUnlocked(def.id);
            bool hideSecret = def.isSecret && !isUnlocked;
            bool hov = cr.Contains(Event.current.mousePosition);

            Color accent = GetAccentColor(def.id);
            float pulse = 0.5f + 0.5f * Mathf.Sin(now * (isRecent ? 4.2f : 2.5f) + cardIndex * 0.72f);

            if (isUnlocked)
            {
                // 1. Soft breathing outer glow halo
                float haloExpand = (isRecent ? 5.0f : 3.5f) * (0.75f + 0.35f * pulse);
                DrawRoundedRect(
                    new Rect(cr.x - haloExpand, cr.y - haloExpand, cr.width + haloExpand * 2f, cr.height + haloExpand * 2f),
                    new Color(accent.r, accent.g, accent.b, (isRecent ? 0.24f : 0.14f) * (0.75f + 0.35f * pulse) * ease),
                    13f);

                // 2. Luminous plum-crimson card body
                Color bgCol = Color.Lerp(
                    new Color(0.115f, 0.060f, 0.140f, 0.96f * ease),
                    new Color(0.155f, 0.080f, 0.175f, 0.98f * ease),
                    hov ? 0.85f : 0.35f * pulse);
                DrawRoundedRect(cr, bgCol, 10f);
            }
            else
            {
                // Matte dark locked card
                Color bgCol = hov
                    ? new Color(0.068f, 0.052f, 0.095f, 0.94f * ease)
                    : new Color(0.044f, 0.034f, 0.064f, 0.92f * ease);
                DrawRoundedRect(cr, bgCol, 10f);
            }

            float iconSize = Mathf.Min(cr.height - 18f * uiScale, 68f * uiScale);
            float iconOffsetX = 12f * uiScale;
            float baseIconX = cr.x + iconOffsetX;
            float baseIconY = cr.y + (cr.height - iconSize) * 0.5f;
            float iconHoverScale = (isUnlocked && hov) ? 1.07f : 1.0f;
            float drawnIconSize = iconSize * iconHoverScale;
            Rect iconRect = new Rect(
                baseIconX - (drawnIconSize - iconSize) * 0.5f,
                baseIconY - (drawnIconSize - iconSize) * 0.5f,
                drawnIconSize,
                drawnIconSize);
            Vector2 iconCenterLocal = new Vector2(iconOffsetX + iconSize * 0.5f, cr.height * 0.5f);
            Vector2 iconCenterCard = new Vector2(baseIconX + iconSize * 0.5f, baseIconY + iconSize * 0.5f);

            // Interior card spotlight + diagonal shimmer sweep clipped cleanly inside card bounds
            if (isUnlocked)
            {
                GUI.BeginGroup(cr);
                if (texRadialGlow != null)
                {
                    float spot = cr.height * 2.15f;
                    GUI.color = new Color(accent.r, accent.g, accent.b, (0.30f + 0.15f * pulse + (isRecent ? 0.12f : 0f)) * ease);
                    GUI.DrawTexture(new Rect(iconCenterLocal.x - spot * 0.48f, iconCenterLocal.y - spot * 0.5f, spot, spot), texRadialGlow);
                }

                // Periodic staggered metallic shimmer sweep across unlocked cards
                if (texShimmer != null)
                {
                    float cycle = 4.6f;
                    float phase = Mathf.Repeat(now + cardIndex * 0.55f, cycle);
                    if (phase < 1.15f)
                    {
                        float p = phase / 1.15f;
                        float sweepW = cr.width * 0.36f;
                        GUI.color = new Color(1.0f, 0.95f, 0.78f, (isRecent ? 0.22f : 0.15f) * ease);
                        GUI.DrawTexture(new Rect((cr.width + sweepW) * p - sweepW, 0f, sweepW, cr.height), texShimmer, ScaleMode.StretchToFill);
                    }
                }
                GUI.color = Color.white;
                GUI.EndGroup();
            }

            // Card border (breathing accent+gold when unlocked; muted when locked)
            if (isUnlocked)
            {
                Color gold = new Color(1.00f, 0.82f, 0.34f, ease);
                Color borderCol = Color.Lerp(new Color(accent.r, accent.g, accent.b, ease), gold, 0.45f + 0.42f * pulse);
                DrawRoundedOutline(cr, borderCol, (hov || isRecent) ? 2.4f : 2.0f, 10f);
                DrawRoundedOutline(new Rect(cr.x + 2.5f, cr.y + 2.5f, cr.width - 5f, cr.height - 5f),
                    new Color(1.0f, 0.88f, 0.48f, (0.24f + 0.16f * pulse) * ease), 1.0f, 8f);
            }
            else
            {
                Color borderCol = hov
                    ? new Color(0.42f, 0.32f, 0.52f, 0.82f * ease)
                    : new Color(0.26f, 0.20f, 0.34f, 0.65f * ease);
                DrawRoundedOutline(cr, borderCol, 1.0f, 10f);
            }

            // Rotating halo aura behind unlocked medallion
            if (isUnlocked && texMarkHalo != null)
            {
                float haloSize = drawnIconSize * 1.26f;
                Rect haloRect = new Rect(iconCenterCard.x - haloSize * 0.5f, iconCenterCard.y - haloSize * 0.5f, haloSize, haloSize);
                Matrix4x4 prevMat = GUI.matrix;
                GUIUtility.RotateAroundPivot(now * 16f + cardIndex * 37f, iconCenterCard);
                GUI.color = new Color(accent.r, accent.g, accent.b, (0.34f + 0.18f * pulse) * ease);
                GUI.DrawTexture(haloRect, texMarkHalo, ScaleMode.ScaleToFit);
                GUI.matrix = prevMat;
                GUI.color = Color.white;
            }

            // Medallion Icon
            Texture2D iconTex = GetAchievementIcon(hideSecret ? "ach_locked.png" : def.iconFile);
            if (iconTex != null)
            {
                GUI.color = isUnlocked
                    ? new Color(1f, 1f, 1f, ease)
                    : (hideSecret ? new Color(0.75f, 0.72f, 0.86f, 0.62f * ease) : new Color(0.46f, 0.43f, 0.54f, 0.52f * ease));
                GUI.DrawTexture(iconRect, iconTex, ScaleMode.ScaleToFit);
                GUI.color = Color.white;
            }

            if (isUnlocked)
            {
                DrawOrbitingSparkles(iconCenterCard, drawnIconSize * 0.51f, accent, ease, now + cardIndex * 0.9f, 1.0f, uiScale);
            }
            else if (!hideSecret && texLockBadge != null)
            {
                // Small crisp padlock overlay on non-secret locked medals
                float lockSz = 18f * uiScale;
                Rect lockR = new Rect(iconRect.xMax - lockSz * 0.82f, iconRect.yMax - lockSz * 0.82f, lockSz, lockSz);
                DrawRoundedRect(new Rect(lockR.x - 2f, lockR.y - 2f, lockR.width + 4f, lockR.height + 4f), new Color(0.05f, 0.04f, 0.08f, 0.90f * ease), lockSz * 0.5f);
                GUI.color = new Color(0.86f, 0.82f, 0.94f, 0.88f * ease);
                GUI.DrawTexture(lockR, texLockBadge, ScaleMode.ScaleToFit);
                GUI.color = Color.white;
            }

            // Card typography layout
            float tx = cr.x + iconOffsetX + iconSize + 13f * uiScale;
            float rightPad = 11f * uiScale;
            float tw = cr.xMax - tx - rightPad;

            string titleText = hideSecret ? $"??? ({def.title})" : def.title;
            string subText = hideSecret ? "Thành tựu bí mật" : def.subtitle;
            string prog = achMgr != null ? achMgr.GetProgressText(def.id) : "";
            string bodyText = hideSecret
                ? (string.IsNullOrEmpty(def.secretHint) ? "Khám phá bí mật để mở khóa." : def.secretHint)
                : def.description;
            if (!string.IsNullOrEmpty(prog) && !hideSecret)
            {
                bodyText = $"{bodyText} {prog}";
            }

            Color titleCol = isUnlocked ? new Color(1.00f, 0.86f, 0.38f, ease) : new Color(0.64f, 0.60f, 0.72f, ease);
            Color subCol = isUnlocked ? new Color(0.99f, 0.95f, 0.99f, ease) : new Color(0.58f, 0.54f, 0.66f, ease);
            Color descCol = isUnlocked ? new Color(0.88f, 0.86f, 0.93f, ease) : new Color(0.50f, 0.47f, 0.58f, ease);

            // Top row: Title + Status Pill
            float pillW = isUnlocked ? 92f * uiScale : (def.isSecret ? 62f * uiScale : 68f * uiScale);
            float pillH = 18f * uiScale;
            float newPillW = isRecent ? 40f * uiScale : 0f;
            float pillGap = isRecent ? 4f * uiScale : 0f;
            float reservedRight = pillW + newPillW + pillGap + 6f * uiScale;

            DrawShadowedLabel(
                new Rect(tx, cr.y + 6f * uiScale, Mathf.Max(80f, tw - reservedRight), 20f * uiScale),
                titleText,
                cardTitleStyle,
                titleCol,
                new Color(0f, 0f, 0f, 0.92f * ease));

            if (isRecent)
            {
                Rect newR = new Rect(cr.xMax - rightPad - pillW - pillGap - newPillW, cr.y + 7f * uiScale, newPillW, pillH);
                DrawRoundedRect(newR, new Color(0.95f, 0.65f, 0.14f, 0.95f * ease), 6f);
                DrawShadowedLabel(newR, "MỚI!", pillLabelStyle, new Color(1f, 0.98f, 0.90f, ease), new Color(0.25f, 0.1f, 0f, 0.9f * ease));
            }

            Rect pillR = new Rect(cr.xMax - rightPad - pillW, cr.y + 7f * uiScale, pillW, pillH);
            if (isUnlocked)
            {
                DrawRoundedRect(pillR, new Color(0.12f, 0.34f, 0.22f, 0.92f * ease), 6f);
                DrawRoundedOutline(pillR, new Color(0.45f, 0.95f, 0.62f, (0.75f + 0.25f * pulse) * ease), 1.0f, 6f);
                if (texSparkle != null)
                {
                    float sSz = 11f * uiScale;
                    GUI.color = new Color(0.62f, 1.0f, 0.72f, ease);
                    GUI.DrawTexture(new Rect(pillR.x + 5f * uiScale, pillR.y + (pillH - sSz) * 0.5f, sSz, sSz), texSparkle, ScaleMode.ScaleToFit);
                    GUI.color = Color.white;
                }
                DrawShadowedLabel(
                    new Rect(pillR.x + 14f * uiScale, pillR.y, pillR.width - 15f * uiScale, pillR.height),
                    "ĐÃ MỞ",
                    pillLabelStyle,
                    new Color(0.70f, 1.00f, 0.78f, ease),
                    new Color(0f, 0f, 0f, 0.9f * ease));
            }
            else
            {
                DrawRoundedRect(pillR, new Color(0.08f, 0.06f, 0.12f, 0.85f * ease), 6f);
                DrawRoundedOutline(pillR, def.isSecret ? new Color(0.55f, 0.36f, 0.64f, 0.70f * ease) : new Color(0.30f, 0.25f, 0.38f, 0.65f * ease), 1.0f, 6f);
                DrawShadowedLabel(
                    pillR,
                    def.isSecret ? "BÍ MẬT" : "CHƯA MỞ",
                    pillLabelStyle,
                    def.isSecret ? new Color(0.78f, 0.62f, 0.90f, ease) : new Color(0.56f, 0.52f, 0.64f, ease),
                    new Color(0f, 0f, 0f, 0.85f * ease));
            }

            // Subtitle row + subtle Helltaker ref tag
            DrawShadowedLabel(new Rect(tx, cr.y + 25f * uiScale, tw * 0.72f, 18f * uiScale), subText, cardSubStyle, subCol, new Color(0f, 0f, 0f, 0.9f * ease));
            if (!string.IsNullOrEmpty(def.helltakerRef))
            {
                DrawShadowedLabel(
                    new Rect(tx + tw * 0.65f, cr.y + 25f * uiScale, tw * 0.35f, 18f * uiScale),
                    $"[{def.helltakerRef}]",
                    badgeTagStyle,
                    isUnlocked ? new Color(accent.r * 0.65f + 0.35f, accent.g * 0.65f + 0.35f, accent.b * 0.65f + 0.35f, 0.86f * ease) : new Color(0.46f, 0.42f, 0.54f, 0.75f * ease),
                    new Color(0f, 0f, 0f, 0.85f * ease));
            }

            // Mini incremental progress bar for PUZZLETAMER (x/5) & SHATTERTAMER (x/10)
            bool showMiniProg = achMgr != null && achMgr.HasIncrementalProgress(def.id) && (!hideSecret || achMgr.GetProgressNormalized(def.id) > 0f);
            float bottomReserve = showMiniProg ? 13f * uiScale : 5f * uiScale;
            Rect descRect = new Rect(tx, cr.y + 44f * uiScale, tw, Mathf.Max(22f, cr.yMax - (cr.y + 44f * uiScale) - bottomReserve));
            List<WrappedTextLine> lines = UIWrappedTextUtility.WrapText(bodyText, cardDescStyle, descRect.width);
            float step = Mathf.CeilToInt(cardDescStyle.fontSize * 1.24f);
            UIWrappedTextUtility.DrawWrappedLines(
                descRect,
                lines,
                step,
                cardDescStyle,
                descCol,
                new Color(0f, 0f, 0f, 0.88f * ease),
                new Vector2(1.2f, 1.2f),
                verticalCenter: false);

            if (showMiniProg)
            {
                float pNorm = achMgr.GetProgressNormalized(def.id);
                Rect mpTrack = new Rect(tx, cr.yMax - 9f * uiScale, tw, 4.5f * uiScale);
                DrawRoundedRect(mpTrack, new Color(0.03f, 0.02f, 0.05f, 0.9f * ease), 2.5f);
                if (pNorm > 0f)
                {
                    Rect mpFill = new Rect(mpTrack.x, mpTrack.y, Mathf.Max(5f, mpTrack.width * pNorm), mpTrack.height);
                    Color mpCol = isUnlocked ? new Color(0.55f, 0.96f, 0.66f, ease) : new Color(accent.r, accent.g, accent.b, 0.85f * ease);
                    DrawRoundedRect(mpFill, mpCol, 2.5f);
                }
            }
        }

        private void DrawOrbitingSparkles(Vector2 center, float orbitRadius, Color accent, float alpha, float t, float scaleMult, float uiScale)
        {
            if (texSparkle == null) return;
            for (int i = 0; i < 3; i++)
            {
                float ang = (t * 0.65f + i * 2.094f);
                float blink = Mathf.Clamp01(0.25f + 0.75f * Mathf.Sin(t * 3.8f + i * 2.1f));
                float sz = (9f + 5f * blink) * uiScale * scaleMult;
                Vector2 pos = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * orbitRadius;
                Color spCol = Color.Lerp(accent, Color.white, 0.55f);
                GUI.color = new Color(spCol.r, spCol.g, spCol.b, blink * 0.92f * alpha);
                GUI.DrawTexture(new Rect(pos.x - sz * 0.5f, pos.y - sz * 0.5f, sz, sz), texSparkle, ScaleMode.ScaleToFit);
            }
            GUI.color = Color.white;
        }

        private void DrawCornerFiligree(Rect rect, Color col, float armLen)
        {
            float pad = 11f;
            float t = 2.0f;
            float x0 = rect.x + pad;
            float y0 = rect.y + pad;
            float x1 = rect.xMax - pad;
            float y1 = rect.yMax - pad;

            DrawSolidRect(new Rect(x0, y0, armLen, t), col);
            DrawSolidRect(new Rect(x0, y0, t, armLen), col);

            DrawSolidRect(new Rect(x1 - armLen, y0, armLen, t), col);
            DrawSolidRect(new Rect(x1 - t, y0, t, armLen), col);

            DrawSolidRect(new Rect(x0, y1 - t, armLen, t), col);
            DrawSolidRect(new Rect(x0, y1 - armLen, t, armLen), col);

            DrawSolidRect(new Rect(x1 - armLen, y1 - t, armLen, t), col);
            DrawSolidRect(new Rect(x1 - t, y1 - armLen, t, armLen), col);
        }

        private bool DrawTopLeftCloseButton(Rect rect, float uiScale, float ease)
        {
            bool hov = rect.Contains(Event.current.mousePosition);

            if (hov)
            {
                DrawRoundedRect(
                    new Rect(rect.x - 2.5f, rect.y - 2.5f, rect.width + 5f, rect.height + 5f),
                    new Color(0.96f, 0.34f, 0.36f, 0.28f * ease),
                    10f);
            }

            Color bgCol = hov
                ? new Color(0.34f, 0.085f, 0.14f, 0.96f * ease)
                : new Color(0.11f, 0.065f, 0.14f, 0.92f * ease);
            Color borderCol = hov
                ? new Color(1.00f, 0.80f, 0.36f, 0.98f * ease)
                : new Color(0.84f, 0.30f, 0.38f, 0.85f * ease);

            DrawRoundedRect(rect, bgCol, 8f);
            DrawRoundedOutline(rect, borderCol, hov ? 2.0f : 1.5f, 8f);

            float len = rect.width * 0.44f;
            float thick = Mathf.Max(2.2f, 2.8f * uiScale);
            Vector2 c = rect.center;
            Rect bar = new Rect(c.x - len * 0.5f, c.y - thick * 0.5f, len, thick);
            Rect shadowBar = new Rect(bar.x + 1f, bar.y + 1f, bar.width, bar.height);
            Color shadowCol = new Color(0f, 0f, 0f, 0.88f * ease);
            Color xCol = hov
                ? new Color(1.00f, 0.94f, 0.72f, ease)
                : new Color(0.95f, 0.84f, 0.78f, 0.94f * ease);

            Matrix4x4 prevMatrix = GUI.matrix;

            GUIUtility.RotateAroundPivot(45f, c);
            DrawSolidRect(shadowBar, shadowCol);
            DrawSolidRect(bar, xCol);
            GUI.matrix = prevMatrix;

            GUIUtility.RotateAroundPivot(-45f, c);
            DrawSolidRect(shadowBar, shadowCol);
            DrawSolidRect(bar, xCol);
            GUI.matrix = prevMatrix;

            GUI.color = Color.white;
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        private bool DrawGalleryButton(Rect rect, string label, bool dangerHighlight)
        {
            Vector2 m = Event.current.mousePosition;
            bool hov = rect.Contains(m);

            Texture2D tex = (hov || dangerHighlight) ? (texBtnActive ?? texBtnIdle) : texBtnIdle;
            if (tex != null)
            {
                GUI.color = dangerHighlight ? new Color(1.0f, 0.58f, 0.58f, 1f) : Color.white;
                GUI.DrawTexture(rect, tex, ScaleMode.StretchToFill);
                GUI.color = Color.white;
            }
            else
            {
                DrawRoundedRect(rect, (hov || dangerHighlight) ? new Color(0.36f, 0.08f, 0.14f, 0.96f) : new Color(0.11f, 0.08f, 0.15f, 0.94f), 8f);
                DrawRoundedOutline(rect, (hov || dangerHighlight) ? new Color(1f, 0.72f, 0.34f, 0.95f) : new Color(0.55f, 0.24f, 0.30f, 0.8f), 1.5f, 8f);
            }

            Color col = dangerHighlight
                ? new Color(1.0f, 0.88f, 0.62f)
                : (hov ? new Color(1f, 0.96f, 0.76f) : new Color(0.88f, 0.84f, 0.90f));
            DrawShadowedLabel(rect, label, btnLabelStyle, col, new Color(0f, 0f, 0f, 0.92f));

            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && hov)
            {
                Event.current.Use();
                return true;
            }
            return false;
        }

        private void DrawRoundedRect(Rect rect, Color color, float radius)
        {
            if (texWhite == null) return;
            GUI.DrawTexture(rect, texWhite, ScaleMode.StretchToFill, true, 0f, color, 0f, radius);
        }

        private void DrawRoundedOutline(Rect rect, Color color, float borderWidth, float radius)
        {
            if (texWhite == null) return;
            GUI.DrawTexture(rect, texWhite, ScaleMode.StretchToFill, true, 0f, color, borderWidth, radius);
        }

        private void DrawSolidRect(Rect rect, Color color)
        {
            if (texWhite == null) return;
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, texWhite);
            GUI.color = old;
        }

        private static void SetStyleColor(GUIStyle style, Color c)
        {
            style.normal.textColor = c;
            style.hover.textColor = c;
            style.active.textColor = c;
            style.focused.textColor = c;
        }

        private void DrawShadowedLabel(Rect rect, string text, GUIStyle style, Color textColor, Color shadowColor)
        {
            Color oldC = GUI.contentColor;
            GUI.contentColor = Color.white;
            SetStyleColor(style, shadowColor);
            GUI.Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), text, style);
            SetStyleColor(style, textColor);
            GUI.Label(rect, text, style);
            GUI.contentColor = oldC;
        }
    }
}
