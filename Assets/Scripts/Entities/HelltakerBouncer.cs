using UnityEngine;

namespace SoulOfTheRelic
{
    /// <summary>
    /// Signature Helltaker 120 BPM rhythmic idle bounce and head-bobbing animation in 2D.
    /// Operates on a child visual object without affecting parent grid position.
    /// </summary>
    public class HelltakerBouncer : MonoBehaviour
    {
        public float bpm = 120f;
        public float bounceHeight = 0.07f;
        public float squashAmount = 0.05f;
        public float swayAngle = 2.5f;

        private void Update()
        {
            float bps = bpm / 60f; // 2 beats per second at 120 BPM
            float cycle = (Time.time * bps * Mathf.PI * 2f);

            // Bouncing vertical curve (+Y)
            float bounceSin = Mathf.Abs(Mathf.Sin(cycle));
            float yOffset = bounceSin * bounceHeight;

            // Squash & stretch
            float squashFactor = (1f - bounceSin) * squashAmount;
            Vector3 targetScale = new Vector3(
                1f + squashFactor * 0.5f,
                1f - squashFactor,
                1f
            );

            // Subtle rhythmic swaying on Z axis
            float sway = Mathf.Sin(cycle * 0.5f) * swayAngle;

            transform.localPosition = new Vector3(0f, yOffset, 0f);
            transform.localScale = targetScale;
            transform.localRotation = Quaternion.Euler(0f, 0f, sway);
        }
    }
}
