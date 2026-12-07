using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class SinMarkManager : MonoBehaviour
    {
        public static SinMarkManager Instance { get; private set; }

        public bool[] unlockedMarks = new bool[7];
        public HashSet<string> unlockedAchievements = new HashSet<string>();

        public event Action<SinType> OnSinMarkUnlocked;
        public event Action<string, string> OnAchievementUnlocked;

        private int resetCountInSameLevel = 0;
        private int currentLevelIndexForReset = -1;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(this);
                return;
            }
        }

        public bool HasMark(SinType sin) => unlockedMarks[(int)sin];

        public void UnlockMark(SinType sin)
        {
            int idx = (int)sin;
            if (!unlockedMarks[idx])
            {
                unlockedMarks[idx] = true;
                OnSinMarkUnlocked?.Invoke(sin);

                switch (sin)
                {
                    case SinType.Sloth:
                        UnlockAchievement("ACH_01", "Giấc Ngủ Ngàn Năm (Eternal Slumber)");
                        break;
                    case SinType.Gluttony:
                        UnlockAchievement("ACH_02", "Mỹ Vị Nhân Gian (Feast of Sins)");
                        break;
                    case SinType.Envy:
                        UnlockAchievement("ACH_03", "Tâm Gương Tĩnh Lặng (Reflected Soul)");
                        break;
                    case SinType.Wrath:
                        UnlockAchievement("ACH_04", "Ngọn Lửa Bình Tâm (Quenched Fury)");
                        break;
                    case SinType.Lust:
                        UnlockAchievement("ACH_05", "Tâm Định Tà Khử (Pure Heart)");
                        break;
                    case SinType.Greed:
                        UnlockAchievement("ACH_06", "Giao Kèo Vô Giá (Priceless Pact)");
                        break;
                    case SinType.Pride:
                        UnlockAchievement("ACH_07", "Kiêu Hãnh Đế Vương (Monarch's Pride)");
                        break;
                }

                CheckFullCompletion();
            }
        }

        public void TrackReset(int levelIndex)
        {
            if (currentLevelIndexForReset != levelIndex)
            {
                currentLevelIndexForReset = levelIndex;
                resetCountInSameLevel = 0;
            }

            resetCountInSameLevel++;
            if (resetCountInSameLevel >= 20)
            {
                UnlockAchievement("ACH_20", "Kiên Trì Bất Khuất (Indomitable Will)");
            }
        }

        public void UnlockAchievement(string achId, string achTitle)
        {
            if (!unlockedAchievements.Contains(achId))
            {
                unlockedAchievements.Add(achId);
                Debug.Log($"<color=gold>[ACHIEVEMENT UNLOCKED]</color> {achId}: {achTitle}");
                OnAchievementUnlocked?.Invoke(achId, achTitle);
            }
        }

        public void CheckFullCompletion()
        {
            bool allMarks = true;
            for (int i = 0; i < 7; i++)
            {
                if (!unlockedMarks[i])
                {
                    allMarks = false;
                    break;
                }
            }

            if (allMarks)
            {
                UnlockAchievement("ACH_21", "CHỦ NHÂN THẤT ĐẠI TỘI (7 Dấu Ấn Hội Tụ)");
            }
        }
    }
}
