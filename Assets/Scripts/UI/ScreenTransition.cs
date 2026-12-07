using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class ScreenTransition : MonoBehaviour
    {
        private static ScreenTransition _instance;
        public static ScreenTransition Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindObjectOfType<ScreenTransition>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("ScreenTransition");
                        _instance = go.AddComponent<ScreenTransition>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        private static Texture2D[] transitionTexturesDefault;
        private static Texture2D[] transitionTexturesAll7Sins;
        private static Texture2D[] transitionTexturesCh1;
        private static Texture2D[] transitionTexturesCh2;
        private static Texture2D[] transitionTexturesCh3;
        private Texture2D[] activeTransitionTextures;
        private Texture2D currentTexture = null;
        private bool isTransitioning = false;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            else if (_instance != this)
            {
                Destroy(this);
            }
        }

        private void LoadTextures(int chapter)
        {
            if (chapter == 0)
            {
                if (transitionTexturesAll7Sins == null || transitionTexturesAll7Sins.Length == 0)
                {
                    transitionTexturesAll7Sins = LoadTextureArray("Sprites/VFX/Transition_All7Sins");
                }
                activeTransitionTextures = (transitionTexturesAll7Sins != null && transitionTexturesAll7Sins.Length > 0)
                    ? transitionTexturesAll7Sins
                    : transitionTexturesDefault;
            }
            else if (chapter == 1)
            {
                if (transitionTexturesCh1 == null || transitionTexturesCh1.Length == 0)
                {
                    transitionTexturesCh1 = LoadTextureArray("Sprites/VFX/Transition_Ch1");
                }
                activeTransitionTextures = (transitionTexturesCh1 != null && transitionTexturesCh1.Length > 0)
                    ? transitionTexturesCh1
                    : transitionTexturesDefault;
            }
            else if (chapter == 2)
            {
                if (transitionTexturesCh2 == null || transitionTexturesCh2.Length == 0)
                {
                    transitionTexturesCh2 = LoadTextureArray("Sprites/VFX/Transition_Ch2");
                }
                activeTransitionTextures = (transitionTexturesCh2 != null && transitionTexturesCh2.Length > 0)
                    ? transitionTexturesCh2
                    : transitionTexturesDefault;
            }
            else if (chapter == 3)
            {
                if (transitionTexturesCh3 == null || transitionTexturesCh3.Length == 0)
                {
                    transitionTexturesCh3 = LoadTextureArray("Sprites/VFX/Transition_Ch3");
                }
                activeTransitionTextures = (transitionTexturesCh3 != null && transitionTexturesCh3.Length > 0)
                    ? transitionTexturesCh3
                    : transitionTexturesDefault;
            }
            else
            {
                if (transitionTexturesDefault == null || transitionTexturesDefault.Length == 0)
                {
                    transitionTexturesDefault = LoadTextureArray("Sprites/VFX/Transition");
                }
                activeTransitionTextures = transitionTexturesDefault;
            }
        }

        private Texture2D[] LoadTextureArray(string relativeDir)
        {
            string dir = Path.Combine(Application.dataPath, relativeDir);
            if (!Directory.Exists(dir))
            {
                dir = Path.Combine(Application.dataPath, "..", "Assets", relativeDir);
            }

            if (Directory.Exists(dir))
            {
                string[] files = Directory.GetFiles(dir, "transition00*.png");
                System.Array.Sort(files);
                var list = new System.Collections.Generic.List<Texture2D>();
                for (int i = 0; i < files.Length; i++)
                {
                    byte[] data = File.ReadAllBytes(files[i]);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.LoadImage(data);
                    list.Add(tex);
                }
                Debug.Log($"[ScreenTransition] Loaded {list.Count} frames from {relativeDir}.");
                return list.ToArray();
            }
            else
            {
                Debug.LogWarning("[ScreenTransition] Directory not found: " + dir);
                return null;
            }
        }

        public void PlayTransition(int targetChapter, System.Action onMidpoint, System.Action onComplete = null)
        {
            if (isTransitioning)
            {
                onMidpoint?.Invoke();
                return;
            }
            LoadTextures(targetChapter);
            StartCoroutine(TransitionRoutine(onMidpoint, onComplete));
        }

        public void PlayTransition(System.Action onMidpoint, System.Action onComplete = null)
        {
            int chapter = GameManager.Instance != null ? GameManager.Instance.GetCurrentChapter() : 1;
            PlayTransition(chapter, onMidpoint, onComplete);
        }

        private IEnumerator TransitionRoutine(System.Action onMidpoint, System.Action onComplete)
        {
            isTransitioning = true;
            if (activeTransitionTextures == null || activeTransitionTextures.Length == 0)
            {
                Debug.LogWarning("[ScreenTransition] activeTransitionTextures is empty! Loading level directly.");
                onMidpoint?.Invoke();
                isTransitioning = false;
                onComplete?.Invoke();
                yield break;
            }

            AudioManager.Instance?.PlayScreenChangerPart1();

            // Phase 1: Closing curtain (frames 0 to 14) ~ 0.4s
            int midIndex = Mathf.Min(15, activeTransitionTextures.Length / 2);
            for (int i = 0; i < midIndex; i++)
            {
                currentTexture = activeTransitionTextures[i];
                yield return new WaitForSeconds(0.026f);
            }

            // Screen is 100% covered in crimson transition curtain!
            try
            {
                onMidpoint?.Invoke();
            }
            catch (System.Exception ex)
            {
                Debug.LogError("[ScreenTransition] Error during onMidpoint: " + ex);
            }

            // Hold full coverage for a brief cinematic beat (frames 15 to 20) ~ 0.15s
            int openStart = Mathf.Min(20, activeTransitionTextures.Length - 1);
            for (int i = midIndex; i < openStart; i++)
            {
                currentTexture = activeTransitionTextures[i];
                yield return new WaitForSeconds(0.026f);
            }

            AudioManager.Instance?.PlayScreenChangerPart2();

            // Phase 2: Opening curtain (frames 21 to end) ~ 0.3s
            for (int i = openStart; i < activeTransitionTextures.Length; i++)
            {
                currentTexture = activeTransitionTextures[i];
                yield return new WaitForSeconds(0.026f);
            }

            isTransitioning = false;
            currentTexture = null;
            onComplete?.Invoke();
        }

        private void OnGUI()
        {
            if (isTransitioning && currentTexture != null)
            {
                GUI.depth = -2000; // Always renders on top of everything
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), currentTexture, ScaleMode.StretchToFill);
            }
        }
    }
}
