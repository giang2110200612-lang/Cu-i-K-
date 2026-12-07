using UnityEngine;

namespace SoulOfTheRelic
{
    public class FireTrap : MonoBehaviour
    {
        public Vector2Int gridPos;
        public bool isOddCycle = true;
        public bool isExtinguishedBySwitch = false;
        public bool isActive = false;

        private GameObject flameVisual;

        public void Init(Vector2Int pos, bool oddCycle)
        {
            gridPos = pos;
            isOddCycle = oddCycle;
            CreateFlameVisual();
            UpdateState(0);
        }

        private void CreateFlameVisual()
        {
            flameVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            flameVisual.transform.SetParent(transform);
            flameVisual.transform.localPosition = new Vector3(0, 0.4f, 0);
            flameVisual.transform.localScale = new Vector3(0.5f, 0.4f, 0.5f);
            Destroy(flameVisual.GetComponent<Collider>());

            Renderer rend = flameVisual.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = new Color(1f, 0.35f, 0.05f, 0.9f);
            }
        }

        public void UpdateState(int currentStepCount)
        {
            if (isExtinguishedBySwitch)
            {
                isActive = false;
            }
            else
            {
                bool isOdd = (currentStepCount % 2 != 0);
                isActive = (isOdd == isOddCycle);
            }

            if (flameVisual != null)
            {
                flameVisual.SetActive(isActive);
            }
        }

        public void SetExtinguished(bool extinguished)
        {
            isExtinguishedBySwitch = extinguished;
            if (isExtinguishedBySwitch)
            {
                isActive = false;
                if (flameVisual != null) flameVisual.SetActive(false);
            }
        }
    }
}
