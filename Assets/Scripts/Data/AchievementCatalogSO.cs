using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    [Serializable]
    public class AchievementEntry
    {
        public string id;
        public string title;
        public string subtitle;
        [TextArea(2, 4)] public string description;
        public bool isSecret;
        public Sprite iconSprite;
    }

    [CreateAssetMenu(fileName = "SinTamer_Achievements", menuName = "Sin Tamer/Achievement Catalog")]
    public class AchievementCatalogSO : ScriptableObject
    {
        [Header("Locked Fallback Icon")]
        public Sprite lockedIconSprite;

        [Header("All 12 Sin Tamer Achievements")]
        public List<AchievementEntry> entries = new List<AchievementEntry>();
    }
}
