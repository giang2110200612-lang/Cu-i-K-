using UnityEngine;

namespace SoulOfTheRelic
{
    public class TalismanCollectible : MonoBehaviour
    {
        public Vector2Int gridPos;
        public bool isCollected = false;

        private void Update()
        {
            transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
            float newY = 0.5f + Mathf.Sin(Time.time * 3f) * 0.1f;
            transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);
        }

        public void Collect()
        {
            if (isCollected) return;
            isCollected = true;
            GameManager.Instance?.OnTalismanCollected();
            Destroy(gameObject);
        }
    }
}
