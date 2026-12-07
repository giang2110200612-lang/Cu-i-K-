using UnityEngine;

namespace SoulOfTheRelic
{
    /// <summary>
    /// Marks a UGUI showcase Canvas strictly for Unity Editor Scene View previewing.
    /// Automatically disables itself as soon as Play Mode or a built executable launches.
    /// </summary>
    public class EditorPreviewCanvas : MonoBehaviour
    {
        private void Awake()
        {
            if (Application.isPlaying)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
