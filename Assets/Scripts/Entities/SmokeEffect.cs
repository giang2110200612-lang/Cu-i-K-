using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class SmokeEffect : MonoBehaviour
    {
        private static Sprite[] smokeFrames;

        public static void Spawn(Vector3 worldPos, bool flipX)
        {
            GameObject go = new GameObject("SmokePuff");
            go.transform.position = new Vector3(worldPos.x, worldPos.y - 0.15f, worldPos.z + 0.05f);
            go.transform.localScale = Vector3.one * 0.85f;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 4;
            sr.flipX = flipX;

            SmokeEffect smoke = go.AddComponent<SmokeEffect>();
            smoke.Play();
        }

        public void Play()
        {
            if (smokeFrames == null)
            {
                smokeFrames = new Sprite[4];
                for (int i = 0; i < 4; i++)
                {
                    smokeFrames[i] = LoadSprite($"Assets/Sprites/Entities/Effects/smoke_puff_{i}.png");
                }
            }
            StartCoroutine(AnimateRoutine());
        }

        private static Sprite LoadSprite(string path)
        {
            string fullPath = Path.Combine(Application.dataPath, "..", path);
            if (File.Exists(fullPath))
            {
                byte[] data = File.ReadAllBytes(fullPath);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                tex.LoadImage(data);
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            }
            return null;
        }

        private IEnumerator AnimateRoutine()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            for (int i = 0; i < 4; i++)
            {
                if (smokeFrames != null && i < smokeFrames.Length && smokeFrames[i] != null)
                {
                    sr.sprite = smokeFrames[i];
                }
                yield return new WaitForSeconds(0.038f);
            }
            Destroy(gameObject);
        }
    }
}
