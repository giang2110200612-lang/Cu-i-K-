using UnityEngine;

namespace SoulOfTheRelic
{
    public class FireflyAtmosphere : MonoBehaviour
    {
        private struct Firefly
        {
            public Transform transform;
            public SpriteRenderer renderer;
            public Vector3 basePos;
            public float ampX;
            public float ampY;
            public float speedX;
            public float speedY;
            public float phaseX;
            public float phaseY;
            public float pulseSpeed;
            public float phasePulse;
            public float baseAlpha;
        }

        private Firefly[] fireflies;
        private Sprite dotSprite;

        public void Initialize(Sprite sprite, int count = 55)
        {
            dotSprite = sprite;
            fireflies = new Firefly[count];

            for (int i = 0; i < count; i++)
            {
                GameObject go = new GameObject($"Firefly_{i}");
                go.transform.SetParent(transform);

                // Distribute mostly in mist areas:
                // Right side forest (x: 2.5 to 7.5, y: -2.2 to 3.8)
                // Left & center around pillars (x: -5.5 to 2.0, y: -1.5 to 4.2)
                Vector3 pos;
                if (Random.value < 0.65f)
                {
                    // Right mist forest
                    pos = new Vector3(Random.Range(2.5f, 7.5f), Random.Range(-2.2f, 3.8f), -0.1f);
                }
                else
                {
                    // Upper and surrounding pillars
                    pos = new Vector3(Random.Range(-5.5f, 2.0f), Random.Range(-1.5f, 4.2f), -0.1f);
                }

                go.transform.localPosition = pos;
                float scale = Random.Range(0.25f, 0.65f);
                go.transform.localScale = new Vector3(scale, scale, 1f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = dotSprite;
                sr.sortingOrder = 5; // In front of background and floor
                float baseAlpha = Random.Range(0.5f, 0.95f);
                sr.color = new Color(1f, 0.95f, 0.6f, baseAlpha);

                fireflies[i] = new Firefly
                {
                    transform = go.transform,
                    renderer = sr,
                    basePos = pos,
                    ampX = Random.Range(0.08f, 0.22f),
                    ampY = Random.Range(0.06f, 0.18f),
                    speedX = Random.Range(0.7f, 1.6f),
                    speedY = Random.Range(0.6f, 1.4f),
                    phaseX = Random.Range(0f, Mathf.PI * 2f),
                    phaseY = Random.Range(0f, Mathf.PI * 2f),
                    pulseSpeed = Random.Range(1.2f, 2.8f),
                    phasePulse = Random.Range(0f, Mathf.PI * 2f),
                    baseAlpha = baseAlpha
                };
            }
        }

        private void Update()
        {
            if (fireflies == null) return;
            float t = Time.time;

            for (int i = 0; i < fireflies.Length; i++)
            {
                ref Firefly f = ref fireflies[i];
                float dx = Mathf.Sin(t * f.speedX + f.phaseX) * f.ampX;
                float dy = Mathf.Cos(t * f.speedY + f.phaseY) * f.ampY;
                f.transform.localPosition = f.basePos + new Vector3(dx, dy, 0f);

                float pulse = 0.6f + 0.4f * Mathf.Sin(t * f.pulseSpeed + f.phasePulse);
                Color c = f.renderer.color;
                c.a = f.baseAlpha * pulse;
                f.renderer.color = c;
            }
        }
    }
}
