using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    [Serializable]
    public class AchievementDefinition
    {
        public string id;
        public string title;
        public string subtitle;
        public string description;
        public string secretHint;
        public string iconFile;
        public string helltakerRef;
        public bool isSecret;
    }

    public class AchievementManager : MonoBehaviour
    {
        public static AchievementManager Instance { get; private set; }

        private const string PREF_ACH_PREFIX = "ST_ACH_";
        private const string PREF_DEMON_PREFIX = "ST_ACH_DEMON_";
        private const string PREF_TOTAL_RESETS = "ST_ACH_TOTAL_RESETS";

        private static readonly string[] RequiredDemons = new string[]
        {
            "belphegor", "imper", "mammon", "imphero", "behemoth"
        };

        private readonly List<AchievementDefinition> definitions = new List<AchievementDefinition>();
        private readonly Dictionary<string, AchievementDefinition> byId = new Dictionary<string, AchievementDefinition>(StringComparer.Ordinal);
        private readonly HashSet<string> unlockedIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> sessionUnlockedIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> recruitedDemons = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private int totalResetsOrDeaths = 0;

        public event Action<AchievementDefinition> OnAchievementUnlocked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("AchievementManager");
                Instance = go.AddComponent<AchievementManager>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                RegisterDefinitions();
                LoadState();
            }
            else if (Instance != this)
            {
                Destroy(this);
            }
        }

        private void RegisterDefinitions()
        {
            definitions.Clear();
            byId.Clear();

            AddDef(new AchievementDefinition
            {
                id = "ACH_DOOMTAMER",
                title = "SLOTHTAMER",
                subtitle = "Chinh phục nữ quỷ đầu tiên",
                description = "Thu phục thành công Belphegor và nhận Dấu Ấn Lười Biếng ở cuối Chương 1 (Màn 3).",
                secretHint = "",
                iconFile = "ach_slothtamer.png",
                helltakerRef = "Doomtaker",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_LIFETAMER",
                title = "LIFETAMER",
                subtitle = "Tìm chút bình yên",
                description = "Mở Lời Khuyên Sinh Tồn [L] và chọn nút \"Tìm chút bình yên\" để buông xuôi đúng chất Helltaker.",
                secretHint = "Mở [L] Lời Khuyên Sinh Tồn và tìm lựa chọn bỏ cuộc...",
                iconFile = "ach_lifetamer.png",
                helltakerRef = "Lifetaker",
                isSecret = true
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_GREEDTAMER",
                title = "GREEDTAMER",
                subtitle = "Vượt cửa ải hoàng kim",
                description = "Vượt qua Hoang Mạc Vàng và thu phục Nữ Bá Tước Mammon ở cuối Chương 2 (Màn 6).",
                secretHint = "",
                iconFile = "ach_greedtamer.png",
                helltakerRef = "Helltaker Ch.II",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_PATHTAMER",
                title = "PATHTAMER",
                subtitle = "Tối ưu từng bước chân",
                description = "Hoàn thành bất kỳ màn giải đố nào đạt chuẩn Par Moves mà không chạm bẫy gai lần nào.",
                secretHint = "",
                iconFile = "ach_pathtamer.png",
                helltakerRef = "Pathtaker",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_QUEENTAMER",
                title = "QUEENTAMER",
                subtitle = "Sống sót qua buổi diện kiến",
                description = "Vượt qua hàng 9 lính xương Đại Sảnh và thu phục Thư Ký Imphero ở Màn 8.",
                secretHint = "",
                iconFile = "ach_queentamer.png",
                helltakerRef = "Queentaker",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_GATETAMER",
                title = "GATETAMER",
                subtitle = "Chạm tới Cánh Cổng Phẫn Nộ",
                description = "Giải trọn vẹn mê cung đẩy đá 4 cụm tại Màn 9 và mở Cổng Sừng Địa Ngục.",
                secretHint = "",
                iconFile = "ach_gatetamer.png",
                helltakerRef = "Gatetaker",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_SINTAMER",
                title = "SINTAMER",
                subtitle = "Đối diện tội lỗi của chính mình",
                description = "Đánh bại Cỗ Máy Phẫn Nộ 3 Phase và thu phục Nữ Đao Phủ Behemoth ở Màn 10.",
                secretHint = "",
                iconFile = "ach_sintamer.png",
                helltakerRef = "Sintaker",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_HEAVENTAMER",
                title = "HEAVENTAMER",
                subtitle = "Chinh phục hành trình",
                description = "Hoàn thành toàn bộ 10 màn chơi của hành trình Sin Tamer.",
                secretHint = "Hoàn tất thử thách cuối cùng tại Màn 10...",
                iconFile = "ach_heaventamer.png",
                helltakerRef = "Heaventaker",
                isSecret = true
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_ABYSSTAMER",
                title = "ABYSSTAMER",
                subtitle = "Chủ nhân 3 Dấu Ấn Tội Lỗi",
                description = "Chinh phục trọn vẹn 3 Boss đại diện cho Lười Biếng, Tham Lam và Phẫn Nộ.",
                secretHint = "Hoàn thành cả 3 chương và thu phục đủ 3 Boss lớn...",
                iconFile = "ach_abysstamer.png",
                helltakerRef = "Abysstaker",
                isSecret = true
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_BATTLETAMER",
                title = "BATTLETAMER",
                subtitle = "Chứng minh bản lĩnh bất khuất",
                description = "Chiến thắng trọn vẹn Cỗ Máy Phẫn Nộ (Màn 10) mà không gục ngã lần nào (0 lần chết).",
                secretHint = "Sống sót hoàn hảo qua Cỗ Máy Phẫn Nộ không một lần ngã xuống...",
                iconFile = "ach_battletamer.png",
                helltakerRef = "Battletaker",
                isSecret = true
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_PUZZLETAMER",
                title = "PUZZLETAMER",
                subtitle = "Chứng minh trí tuệ",
                description = "Thu phục thành công cả 5 nữ quỷ xuất hiện trong 3 Chương (Belphegor, Imper, Mammon, Imphero, Behemoth).",
                secretHint = "",
                iconFile = "ach_puzzletamer.png",
                helltakerRef = "Puzzletaker",
                isSecret = false
            });

            AddDef(new AchievementDefinition
            {
                id = "ACH_SHATTERTAMER",
                title = "SHATTERTAMER",
                subtitle = "Bánh kếp không khuất phục",
                description = "Nếm trải ít nhất 1 Bad Ending hội thoại hoặc kiên trì thử lại (R / hy sinh) đủ 10 lần.",
                secretHint = "Thử chọn sai lời thoại trước một nữ quỷ, hoặc kiên trì đứng dậy...",
                iconFile = "ach_shattertamer.png",
                helltakerRef = "Bad End & Will",
                isSecret = true
            });
        }

        private void AddDef(AchievementDefinition def)
        {
            definitions.Add(def);
            byId[def.id] = def;
        }

        private void LoadState()
        {
            unlockedIds.Clear();
            foreach (var def in definitions)
            {
                if (PlayerPrefs.GetInt(PREF_ACH_PREFIX + def.id, 0) == 1)
                {
                    unlockedIds.Add(def.id);
                }
            }

            recruitedDemons.Clear();
            foreach (var d in RequiredDemons)
            {
                if (PlayerPrefs.GetInt(PREF_DEMON_PREFIX + d, 0) == 1)
                {
                    recruitedDemons.Add(d);
                }
            }

            totalResetsOrDeaths = Mathf.Max(0, PlayerPrefs.GetInt(PREF_TOTAL_RESETS, 0));
        }

        public bool Unlock(string id)
        {
            if (string.IsNullOrEmpty(id) || !byId.TryGetValue(id, out var def)) return false;
            if (unlockedIds.Contains(id)) return false;

            unlockedIds.Add(id);
            sessionUnlockedIds.Add(id);
            PlayerPrefs.SetInt(PREF_ACH_PREFIX + id, 1);
            PlayerPrefs.Save();

            Debug.Log($"<color=#FFD24A>[SinTamer Achievement]</color> Unlocked {def.id} ({def.title}): {def.subtitle}");
            AudioManager.Instance?.PlayAchievementUnlock();
            AchievementUI.Instance?.EnqueueToast(def);
            OnAchievementUnlocked?.Invoke(def);
            return true;
        }

        public bool IsUnlocked(string id) => !string.IsNullOrEmpty(id) && unlockedIds.Contains(id);
        public bool IsRecentlyUnlocked(string id) => !string.IsNullOrEmpty(id) && sessionUnlockedIds.Contains(id);
        public bool HasIncrementalProgress(string id) => id == "ACH_PUZZLETAMER" || id == "ACH_SHATTERTAMER";

        public float GetProgressNormalized(string id)
        {
            if (IsUnlocked(id)) return 1f;
            if (id == "ACH_PUZZLETAMER")
            {
                return Mathf.Clamp01(recruitedDemons.Count / (float)RequiredDemons.Length);
            }
            if (id == "ACH_SHATTERTAMER")
            {
                return Mathf.Clamp01(totalResetsOrDeaths / 10f);
            }
            return 0f;
        }

        public int GetUnlockedCount() => unlockedIds.Count;
        public int GetTotalCount() => definitions.Count;
        public IReadOnlyList<AchievementDefinition> GetAllDefinitions() => definitions;

        public string GetProgressText(string id)
        {
            if (id == "ACH_PUZZLETAMER")
            {
                return $"({Mathf.Min(recruitedDemons.Count, RequiredDemons.Length)}/{RequiredDemons.Length} nữ quỷ)";
            }
            if (id == "ACH_SHATTERTAMER")
            {
                int shown = IsUnlocked(id) ? 10 : Mathf.Min(totalResetsOrDeaths, 10);
                return $"({shown}/10 lần thử)";
            }
            return "";
        }

        public void RecordDemonRecruited(string demonKey)
        {
            if (string.IsNullOrEmpty(demonKey)) return;
            string norm = demonKey.Trim().ToLowerInvariant();
            if (!recruitedDemons.Contains(norm))
            {
                recruitedDemons.Add(norm);
                PlayerPrefs.SetInt(PREF_DEMON_PREFIX + norm, 1);
                PlayerPrefs.Save();
            }

            switch (norm)
            {
                case "belphegor":
                    Unlock("ACH_DOOMTAMER");
                    break;
                case "mammon":
                    Unlock("ACH_GREEDTAMER");
                    break;
                case "imphero":
                    Unlock("ACH_QUEENTAMER");
                    break;
                case "behemoth":
                    Unlock("ACH_SINTAMER");
                    break;
            }

            bool allDemons = true;
            for (int i = 0; i < RequiredDemons.Length; i++)
            {
                if (!recruitedDemons.Contains(RequiredDemons[i]))
                {
                    allDemons = false;
                    break;
                }
            }
            if (allDemons)
            {
                Unlock("ACH_PUZZLETAMER");
            }
        }

        public void RecordLevelCleared(LevelData level, int movesMade, int spikeHits)
        {
            if (level == null) return;

            if (!level.isSinMachineBoss && level.parMoves > 0 && movesMade > 0 && movesMade <= level.parMoves && spikeHits == 0)
            {
                Unlock("ACH_PATHTAMER");
            }

            if (string.Equals(level.levelCode, "L03_3", StringComparison.OrdinalIgnoreCase))
            {
                Unlock("ACH_GATETAMER");
            }
        }

        public void RecordLifeAdvicePeace()
        {
            Unlock("ACH_LIFETAMER");
        }

        public void RecordBadEnding()
        {
            Unlock("ACH_SHATTERTAMER");
        }

        public void RecordResetOrDeath()
        {
            totalResetsOrDeaths++;
            PlayerPrefs.SetInt(PREF_TOTAL_RESETS, totalResetsOrDeaths);
            PlayerPrefs.Save();

            if (totalResetsOrDeaths >= 10)
            {
                Unlock("ACH_SHATTERTAMER");
            }
        }

        public void RecordSinMachineVictory(int deathsInBossRun)
        {
            if (deathsInBossRun == 0)
            {
                Unlock("ACH_BATTLETAMER");
            }
        }

        public void RecordCampaignCompleted()
        {
            Unlock("ACH_HEAVENTAMER");
            if (IsUnlocked("ACH_SLOTHTAMER") && IsUnlocked("ACH_GREEDTAMER") && IsUnlocked("ACH_SINTAMER"))
            {
                Unlock("ACH_ABYSSTAMER");
            }
        }

        public void RecordFinalEndingChoice(int endingIndex)
        {
            if (endingIndex == 0)
            {
                Unlock("ACH_HEAVENTAMER");
            }
            else if (endingIndex == 1)
            {
                Unlock("ACH_ABYSSTAMER");
            }
        }

        public void ResetAllAchievements()
        {
            foreach (var def in definitions)
            {
                PlayerPrefs.DeleteKey(PREF_ACH_PREFIX + def.id);
            }
            foreach (var d in RequiredDemons)
            {
                PlayerPrefs.DeleteKey(PREF_DEMON_PREFIX + d);
            }
            PlayerPrefs.DeleteKey(PREF_TOTAL_RESETS);
            PlayerPrefs.Save();

            unlockedIds.Clear();
            sessionUnlockedIds.Clear();
            recruitedDemons.Clear();
            totalResetsOrDeaths = 0;
        }
    }
}
