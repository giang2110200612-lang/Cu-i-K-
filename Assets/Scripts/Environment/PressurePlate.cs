using UnityEngine;

namespace SoulOfTheRelic
{
    public class PressurePlate : MonoBehaviour
    {
        public Vector2Int gridPos;
        public int channel = 0;
        public bool isPressed = false;

        public void CheckPressure(GridManager gridManager)
        {
            bool occupied = (gridManager.Player != null && gridManager.Player.GridPos == gridPos)
                || (gridManager.GetEntityAt(gridPos) != null);

            if (occupied != isPressed)
            {
                isPressed = occupied;
                gridManager.OnPressurePlateStateChanged(channel, isPressed);
                UpdateVisual();
            }
        }

        private void UpdateVisual()
        {
            transform.localScale = isPressed 
                ? new Vector3(0.9f, 0.05f, 0.9f) 
                : new Vector3(0.9f, 0.15f, 0.9f);
        }
    }
}
