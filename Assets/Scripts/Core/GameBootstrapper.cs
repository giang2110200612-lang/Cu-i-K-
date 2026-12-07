using UnityEngine;

namespace SoulOfTheRelic
{
    public static class GameBootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnSceneLoaded()
        {
            var existingGm = Object.FindObjectOfType<GameManager>();
            if (existingGm != null)
            {
                if (existingGm.GetComponent<ScreenTransition>() == null)
                {
                    existingGm.gameObject.AddComponent<ScreenTransition>();
                }
                if (AchievementManager.Instance == null && existingGm.GetComponent<AchievementManager>() == null)
                {
                    existingGm.gameObject.AddComponent<AchievementManager>();
                }
                if (AchievementUI.Instance == null && existingGm.GetComponent<AchievementUI>() == null)
                {
                    existingGm.gameObject.AddComponent<AchievementUI>();
                }
                return;
            }

            Debug.Log("<color=red>[SoulOfTheRelic]</color> Bootstrapping 2D Helltaker Camera & Grid...");

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
            }

            // Pure 2D Orthographic Helltaker Top-Down Camera
            mainCam.orthographic = true;
            mainCam.orthographicSize = 5.76f;
            mainCam.transform.position = new Vector3(0.34f, 0.60f, -10f);
            mainCam.transform.rotation = Quaternion.identity;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.04f, 0.03f, 0.08f); // Japanese Shrine night indigo

            var shake = mainCam.GetComponent<CameraShake>() ?? mainCam.gameObject.AddComponent<CameraShake>();
            shake.SetInitialPos(new Vector3(0.34f, 0.60f, -10f));

            GameObject rootObj = new GameObject("GameController");
            rootObj.AddComponent<GridManager>();
            rootObj.AddComponent<BoardBuilder>();
            rootObj.AddComponent<SinMarkManager>();
            if (AchievementManager.Instance == null) rootObj.AddComponent<AchievementManager>();
            if (AchievementUI.Instance == null) rootObj.AddComponent<AchievementUI>();
            rootObj.AddComponent<SinJudgmentManager>();
            rootObj.AddComponent<HUDManager>();
            rootObj.AddComponent<ScreenTransition>();
            rootObj.AddComponent<GameManager>();

            Debug.Log("<color=green>[SoulOfTheRelic]</color> 2D Helltaker setup completed!");
        }
    }

    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private Vector3 initialPos;
        private Vector3 currentFocusPos;
        private Vector2 currentShakeOffset;
        private float initialOrthoSize = 5.76f;
        private Coroutine shakeCoroutine;
        private Coroutine zoomCoroutine;
        private Camera cam;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(this);

            initialPos = transform.position;
            currentFocusPos = initialPos;
            currentShakeOffset = Vector2.zero;
            cam = GetComponent<Camera>();
            if (cam != null) initialOrthoSize = cam.orthographicSize;
        }

        public void SetInitialPos(Vector3 pos)
        {
            initialPos = pos;
            currentFocusPos = pos;
            currentShakeOffset = Vector2.zero;
            if (cam == null) cam = GetComponent<Camera>();
            if (cam != null) initialOrthoSize = cam.orthographicSize;
        }

        public void Shake(float duration = 0.08f, float magnitude = 0.08f)
        {
            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
        }

        public void ZoomTo(Vector3 targetPos, float targetOrthoSize, float duration = 0.5f)
        {
            if (zoomCoroutine != null) StopCoroutine(zoomCoroutine);
            zoomCoroutine = StartCoroutine(ZoomRoutine(targetPos, targetOrthoSize, duration));
        }

        public void ResetCamera()
        {
            if (shakeCoroutine != null) { StopCoroutine(shakeCoroutine); shakeCoroutine = null; }
            if (zoomCoroutine != null) { StopCoroutine(zoomCoroutine); zoomCoroutine = null; }
            currentFocusPos = initialPos;
            currentShakeOffset = Vector2.zero;
            transform.position = initialPos;
            if (cam == null) cam = GetComponent<Camera>();
            if (cam != null) cam.orthographicSize = initialOrthoSize;
        }

        private void ApplyCameraPosition()
        {
            transform.position = new Vector3(
                currentFocusPos.x + currentShakeOffset.x,
                currentFocusPos.y + currentShakeOffset.y,
                initialPos.z
            );
        }

        private System.Collections.IEnumerator ZoomRoutine(Vector3 targetPos, float targetOrthoSize, float duration)
        {
            if (cam == null) cam = GetComponent<Camera>();
            float startOrtho = cam != null ? cam.orthographicSize : initialOrthoSize;
            Vector3 startFocus = currentFocusPos;
            Vector3 endFocus = new Vector3(targetPos.x, targetPos.y, initialPos.z);

            float elapsed = 0f;
            float safeDuration = Mathf.Max(0.01f, duration);
            while (elapsed < safeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / safeDuration));
                if (cam != null) cam.orthographicSize = Mathf.Lerp(startOrtho, targetOrthoSize, t);
                currentFocusPos = Vector3.Lerp(startFocus, endFocus, t);
                ApplyCameraPosition();
                yield return null;
            }
            if (cam != null) cam.orthographicSize = targetOrthoSize;
            currentFocusPos = endFocus;
            ApplyCameraPosition();
            zoomCoroutine = null;
        }

        private System.Collections.IEnumerator ShakeRoutine(float duration, float magnitude)
        {
            float elapsed = 0f;
            float safeDuration = Mathf.Max(0.01f, duration);
            while (elapsed < safeDuration)
            {
                elapsed += Time.deltaTime;
                float damp = 1f - Mathf.Clamp01(elapsed / safeDuration);
                float x = UnityEngine.Random.Range(-1f, 1f) * magnitude * damp;
                float y = UnityEngine.Random.Range(-1f, 1f) * magnitude * damp;
                currentShakeOffset = new Vector2(x, y);
                ApplyCameraPosition();
                yield return null;
            }
            currentShakeOffset = Vector2.zero;
            ApplyCameraPosition();
            shakeCoroutine = null;
        }
    }
}
