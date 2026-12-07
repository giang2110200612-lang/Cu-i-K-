using System.Collections;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class SkeletonShatterEffect : MonoBehaviour
    {
        private static Sprite[] boneSprites;
        private static Sprite[] exploSprites;
        private static Sprite[] goldShardSprites;
        private static Sprite[] goldExploSprites;

        private int activeChapter = 1;
        private bool activeBurstOnly = false;

        public static void Spawn(Vector3 worldPos, int chapter = 1, bool burstOnly = false)
        {
            GameObject container = new GameObject("SkeletonShatter");
            container.transform.position = worldPos;
            SkeletonShatterEffect effect = container.AddComponent<SkeletonShatterEffect>();
            effect.Play(chapter, burstOnly);
        }

        public void Play(int chapter = 1, bool burstOnly = false)
        {
            activeChapter = chapter;
            activeBurstOnly = burstOnly;
            LoadAssets();
            StartCoroutine(ShatterRoutine());
        }

        private static void LoadAssets()
        {
            if (boneSprites == null || boneSprites.Length == 0)
            {
                string dir = Path.Combine(Application.dataPath, "..", "Assets/Sprites/VFX/SkeletonShatter");
                if (Directory.Exists(dir))
                {
                    string[] boneFiles = Directory.GetFiles(dir, "particle00*.png");
                    boneSprites = new Sprite[boneFiles.Length];
                    for (int i = 0; i < boneFiles.Length; i++)
                    {
                        boneSprites[i] = LoadSprite(boneFiles[i], 64f, FilterMode.Point);
                    }

                    string[] exploFiles = Directory.GetFiles(dir, "explo_EXPORT*.png");
                    exploSprites = new Sprite[exploFiles.Length];
                    for (int i = 0; i < exploFiles.Length; i++)
                    {
                        exploSprites[i] = LoadSprite(exploFiles[i], 100f, FilterMode.Point);
                    }
                }
            }

            if (goldShardSprites == null || goldShardSprites.Length == 0)
            {
                string gDir = Path.Combine(Application.dataPath, "..", "Assets/Sprites/VFX/SkeletonShatterGold");
                if (Directory.Exists(gDir))
                {
                    string[] shardFiles = Directory.GetFiles(gDir, "gold_shard_*.png");
                    System.Array.Sort(shardFiles);
                    goldShardSprites = new Sprite[shardFiles.Length];
                    for (int i = 0; i < shardFiles.Length; i++)
                    {
                        goldShardSprites[i] = LoadSprite(shardFiles[i], 96f, FilterMode.Bilinear);
                    }

                    string[] gExploFiles = Directory.GetFiles(gDir, "gold_explo_*.png");
                    System.Array.Sort(gExploFiles);
                    goldExploSprites = new Sprite[gExploFiles.Length];
                    for (int i = 0; i < gExploFiles.Length; i++)
                    {
                        goldExploSprites[i] = LoadSprite(gExploFiles[i], 110f, FilterMode.Bilinear);
                    }
                }
            }
        }

        private static Sprite LoadSprite(string fullPath, float pixelsPerUnit = 64f, FilterMode filterMode = FilterMode.Point)
        {
            if (!File.Exists(fullPath)) return null;
            byte[] data = File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.filterMode = filterMode;
            tex.LoadImage(data);
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        private IEnumerator ShatterRoutine()
        {
            bool isGold = (activeChapter == 2) && (goldShardSprites != null && goldShardSprites.Length > 0);
            Sprite[] useExplo = (isGold && goldExploSprites != null && goldExploSprites.Length > 0) ? goldExploSprites : exploSprites;
            Sprite[] useShards = isGold ? goldShardSprites : boneSprites;

            // 1. Impact burst shockwave (crimson-gold slash ring for Chapter 2)
            if (useExplo != null && useExplo.Length > 0)
            {
                GameObject exploObj = new GameObject("ExploBurst");
                exploObj.transform.parent = transform;
                exploObj.transform.localPosition = new Vector3(0, 0.12f, -0.1f);
                exploObj.transform.localScale = Vector3.one * (isGold ? (activeBurstOnly ? 0.65f : 0.92f) : 0.38f);
                SpriteRenderer exploSr = exploObj.AddComponent<SpriteRenderer>();
                exploSr.sortingOrder = 16;
                StartCoroutine(PlayExplo(exploSr, useExplo));
            }

            // 2. Bone chips (Ch.1) OR Lethal Razor Golden Shard Dust Storm (Ch.2)
            if (useShards != null && useShards.Length > 0)
            {
                int shardCount = isGold ? (activeBurstOnly ? 16 : 26) : Mathf.Min(10, useShards.Length);
                for (int i = 0; i < shardCount; i++)
                {
                    Sprite sp = useShards[i % useShards.Length];
                    if (sp == null) continue;

                    GameObject pieceObj = new GameObject($"ShardPiece_{i}");
                    pieceObj.transform.parent = transform;
                    pieceObj.transform.localPosition = new Vector3(Random.Range(-0.10f, 0.10f), Random.Range(0.06f, 0.28f), -0.05f);
                    float pieceScale = isGold ? Random.Range(0.38f, 0.62f) : 0.32f;
                    pieceObj.transform.localScale = Vector3.one * pieceScale;

                    SpriteRenderer sr = pieceObj.AddComponent<SpriteRenderer>();
                    sr.sprite = sp;
                    sr.sortingOrder = 15;

                    float angle = isGold ? Random.Range(-15f, 195f) * Mathf.Deg2Rad : Random.Range(25f, 155f) * Mathf.Deg2Rad;
                    float speed = isGold ? Random.Range(1.5f, 3.1f) : Random.Range(1.1f, 2.2f);
                    Vector2 vel = isGold
                        ? new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed + 0.5f)
                        : new Vector2(Mathf.Cos(angle) * speed * (Random.value > 0.5f ? 1f : -1f), Mathf.Sin(angle) * speed);
                    float rotSpeed = Random.Range(-540f, 540f);

                    StartCoroutine(AnimateBone(pieceObj, vel, rotSpeed, pieceScale));
                }
            }

            yield return new WaitForSeconds(0.65f);
            Destroy(gameObject);
        }

        private IEnumerator PlayExplo(SpriteRenderer sr, Sprite[] frames)
        {
            for (int i = 0; i < frames.Length; i++)
            {
                if (frames[i] != null) sr.sprite = frames[i];
                yield return new WaitForSeconds(0.04f);
            }
            Destroy(sr.gameObject);
        }

        private IEnumerator AnimateBone(GameObject bone, Vector2 vel, float rotSpeed, float startScale = 0.32f)
        {
            float elapsed = 0f;
            float duration = 0.56f;
            Vector3 pos = bone.transform.localPosition;
            SpriteRenderer sr = bone.GetComponent<SpriteRenderer>();

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                vel.y -= 8.5f * Time.deltaTime;
                pos += (Vector3)vel * Time.deltaTime;
                bone.transform.localPosition = pos;
                bone.transform.Rotate(0, 0, rotSpeed * Time.deltaTime);

                float t = elapsed / duration;
                bone.transform.localScale = Vector3.one * startScale * Mathf.Clamp01(1f - t * 0.45f);

                if (elapsed > 0.28f && sr != null)
                {
                    Color c = sr.color;
                    c.a = Mathf.Lerp(1f, 0f, (elapsed - 0.28f) / 0.28f);
                    sr.color = c;
                }
                yield return null;
            }
            Destroy(bone);
        }
    }
}
