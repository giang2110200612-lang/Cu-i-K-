using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.Playing;
        public LevelData CurrentLevelData { get; private set; }
        public int CurrentLevelIndex { get; private set; } = 0;
        public int CurrentTurnsLeft { get; private set; }
        public int TotalMovesMade { get; private set; }
        public bool TalismanCollectedThisLevel { get; private set; }
        public bool IsBossQuizFailed { get; private set; } = false;
        public int SpikeHitsThisLevel { get; private set; } = 0;

        public void SetBossQuizFailed(bool failed) => IsBossQuizFailed = failed;
        public void RecordSpikeHit() => SpikeHitsThisLevel++;

        private const string PREF_SAVED_LEVEL = "SOR_SavedLevelIndex";
        private const string PREF_HAS_SAVE = "SOR_HasSave";
        private const string PREF_MAX_UNLOCKED = "SOR_MaxUnlockedLevel";

        private List<LevelData> allLevels;
        private bool hasPlayedStartupSequence = false;
        private float lastInstantResetTime = -10f;

        public bool HasSavedGame() => PlayerPrefs.GetInt(PREF_HAS_SAVE, 0) == 1;

        public int GetSavedLevelIndex()
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            return Mathf.Clamp(PlayerPrefs.GetInt(PREF_SAVED_LEVEL, 0), 0, Mathf.Max(0, allLevels.Count - 1));
        }

        public int GetMaxUnlockedLevelIndex()
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            int maxPref = PlayerPrefs.GetInt(PREF_MAX_UNLOCKED, 0);
            int saved = HasSavedGame() ? GetSavedLevelIndex() : 0;
            return Mathf.Clamp(Mathf.Max(maxPref, saved), 0, Mathf.Max(0, allLevels.Count - 1));
        }

        public bool IsLevelUnlocked(int levelIndex)
        {
            return levelIndex >= 0 && levelIndex <= GetMaxUnlockedLevelIndex();
        }

        public int GetSavedChapter()
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            int idx = GetSavedLevelIndex();
            return (idx >= 0 && idx < allLevels.Count) ? allLevels[idx].chapter : 1;
        }

        private void SaveProgress(int levelIndex)
        {
            int prevMax = PlayerPrefs.GetInt(PREF_MAX_UNLOCKED, 0);
            int newMax = Mathf.Max(prevMax, levelIndex);
            PlayerPrefs.SetInt(PREF_SAVED_LEVEL, levelIndex);
            PlayerPrefs.SetInt(PREF_MAX_UNLOCKED, newMax);
            PlayerPrefs.SetInt(PREF_HAS_SAVE, 1);
            PlayerPrefs.Save();
        }

        public void UnlockAllLevelsForDemo()
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            int maxIdx = Mathf.Max(0, allLevels.Count - 1);
            PlayerPrefs.SetInt(PREF_MAX_UNLOCKED, maxIdx);
            PlayerPrefs.SetInt(PREF_HAS_SAVE, 1);
            PlayerPrefs.Save();
            AudioManager.Instance?.PlayKeyPickup();
            Debug.Log($"[SIN TAMER] Đã mở khóa tất cả {allLevels.Count} màn chơi cho chế độ demo.");
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                allLevels = LevelDatabase.GetAllLevels();
                CurrentLevelIndex = 0;
                CurrentLevelData = allLevels[0];
                CurrentTurnsLeft = CurrentLevelData.maxTurns;
                if (GetComponent<ScreenTransition>() == null)
                {
                    gameObject.AddComponent<ScreenTransition>();
                }
                if (GetComponent<StoryCutsceneController>() == null)
                {
                    gameObject.AddComponent<StoryCutsceneController>();
                }
                if (GetComponent<SinMachineBossManager>() == null)
                {
                    gameObject.AddComponent<SinMachineBossManager>();
                }
                if (AchievementManager.Instance == null && GetComponent<AchievementManager>() == null)
                {
                    gameObject.AddComponent<AchievementManager>();
                }
                if (AchievementUI.Instance == null && GetComponent<AchievementUI>() == null)
                {
                    gameObject.AddComponent<AchievementUI>();
                }
            }
            else if (Instance != this && Application.isPlaying)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (allLevels == null || allLevels.Count == 0)
            {
                allLevels = LevelDatabase.GetAllLevels();
            }

            if (!hasPlayedStartupSequence && StoryCutsceneController.Instance != null)
            {
                hasPlayedStartupSequence = true;
                CurrentState = GameState.MainMenu;
                StoryCutsceneController.Instance.OpenMainMenu();
                return;
            }

            LoadLevel(CurrentLevelIndex);
        }

        public void StartNewGame()
        {
            SaveProgress(0);
            if (StoryCutsceneController.Instance != null)
            {
                StoryCutsceneController.Instance.PlayNewGameSequence(() => PlayChapterIntroAndLoadLevel(0, 1));
            }
            else
            {
                TransitionToLevel(0, 1);
            }
        }

        public void ContinueSavedGame()
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            int idx = HasSavedGame() ? GetSavedLevelIndex() : 0;
            int chapter = allLevels[idx].chapter;
            SaveProgress(idx);
            PlayChapterIntroAndLoadLevel(idx, chapter);
        }

        public void PlaySelectedLevel(int levelIndex)
        {
            allLevels = LevelDatabase.GetAllLevels(true);
            int idx = Mathf.Clamp(levelIndex, 0, allLevels.Count - 1);
            if (!IsLevelUnlocked(idx))
            {
                AudioManager.Instance?.PlayBump();
                return;
            }
            int chapter = allLevels[idx].chapter;
            SaveProgress(idx);
            StoryCutsceneController.Instance?.CloseMenuImmediate();
            TransitionToLevel(idx, chapter);
        }

        public void PlayChapterIntroAndLoadLevel(int levelIndex, int chapter)
        {
            if (StoryCutsceneController.Instance != null)
            {
                StoryCutsceneController.Instance.PlayChapterCutscene(chapter, () => TransitionToLevel(levelIndex, chapter));
            }
            else
            {
                TransitionToLevel(levelIndex, chapter);
            }
        }

        private void TransitionToLevel(int levelIndex, int chapter)
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            bool isSinMachine = (levelIndex >= 0 && levelIndex < allLevels.Count && allLevels[levelIndex].isSinMachineBoss);
            if (ScreenTransition.Instance != null)
            {
                ScreenTransition.Instance.PlayTransition(chapter, () =>
                {
                    if (!isSinMachine) AudioManager.Instance?.PlayGameplayBGM();
                    LoadLevel(levelIndex);
                });
            }
            else
            {
                if (!isSinMachine) AudioManager.Instance?.PlayGameplayBGM();
                LoadLevel(levelIndex);
            }
        }

        public void ReturnToMainMenu()
        {
            SinMachineBossManager.Instance?.StopAndCleanup();
            AudioManager.Instance?.SetBgmDuckFactor(1f);
            if (allLevels != null && allLevels.Count > 0 && CurrentLevelIndex >= 0 && CurrentLevelIndex < allLevels.Count)
            {
                SaveProgress(CurrentLevelIndex);
            }
            HUDManager.Instance?.HideGameOver();
            HUDManager.Instance?.HideVictory();
            HUDManager.Instance?.HideDialogueBox();

            if (ScreenTransition.Instance != null)
            {
                // Chapter 0 = Cutscene vòng tròn 7 Đại Tội (không hiệu ứng) khi thoát ra màn hình chờ
                ScreenTransition.Instance.PlayTransition(0, () =>
                {
                    AudioManager.Instance?.PlayMenuBGM();
                    StoryCutsceneController.Instance?.OpenMainMenu();
                });
            }
            else
            {
                AudioManager.Instance?.PlayMenuBGM();
                StoryCutsceneController.Instance?.OpenMainMenu();
            }
        }

        public void QuitGame()
        {
            if (CurrentState == GameState.Playing || CurrentState == GameState.Dialogue)
            {
                SaveProgress(CurrentLevelIndex);
            }
            Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
        }

        private void Update()
        {
            if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) &&
                (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) &&
                Input.GetKeyDown(KeyCode.U))
            {
                UnlockAllLevelsForDemo();
            }

            if (HUDManager.Instance != null && HUDManager.Instance.IsPaused) return;
            if (AchievementUI.Instance != null && (AchievementUI.Instance.IsGalleryOpen || AchievementUI.Instance.LastClosedFrame == Time.frameCount)) return;

            if (CurrentState == GameState.GameOver || CurrentState == GameState.Playing)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    InstantReset();
                }
            }

            if (CurrentState == GameState.Victory)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                {
                    LoadNextLevel();
                }
            }
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
        }

        public void LoadLevel(int levelIndex)
        {
            SinMachineBossManager.Instance?.StopAndCleanup();
            AudioManager.Instance?.SetBgmDuckFactor(1f);
            PlayerDeathEffect.Clear();
            CameraShake.Instance?.ResetCamera();

            allLevels = LevelDatabase.GetAllLevels(true);
            CurrentLevelIndex = Mathf.Clamp(levelIndex, 0, allLevels.Count - 1);
            CurrentLevelData = allLevels[CurrentLevelIndex];
            SaveProgress(CurrentLevelIndex);

            CurrentTurnsLeft = CurrentLevelData.maxTurns;
            TotalMovesMade = 0;
            TalismanCollectedThisLevel = false;
            IsBossQuizFailed = false;
            SpikeHitsThisLevel = 0;

            HUDManager.Instance?.HideGameOver();
            HUDManager.Instance?.HideVictory();
            HUDManager.Instance?.HideDialogueBox();

            if (CurrentLevelData.isSinMachineBoss)
            {
                BoardBuilder.Instance?.ClearBoardForSinMachine(GridManager.Instance);
                CurrentState = GameState.Playing;
                SinMachineBossManager.Instance?.StartSinMachineEncounter();
                return;
            }

            BoardBuilder.Instance?.BuildLevel(CurrentLevelData, GridManager.Instance);
            CurrentState = GameState.Playing;
            // Bỏ toàn bộ các thông báo tiêu đề banner chương/màn theo yêu cầu người dùng
        }

        public void InstantReset()
        {
            if (Time.unscaledTime - lastInstantResetTime < 0.35f) return;
            lastInstantResetTime = Time.unscaledTime;

            if (SinMachineBossManager.Instance != null && SinMachineBossManager.Instance.IsActive)
            {
                SinMachineBossManager.Instance.RestartCurrentPhase();
                return;
            }

            IsBossQuizFailed = false;
            int target = CurrentLevelIndex;

            SinMarkManager.Instance?.TrackReset(CurrentLevelIndex);
            AchievementManager.Instance?.RecordResetOrDeath();
            ScreenTransition.Instance?.PlayTransition(() => LoadLevel(target));
        }

        public int GetChapterStartIndex(int levelIndex)
        {
            if (allLevels == null || allLevels.Count == 0) allLevels = LevelDatabase.GetAllLevels(true);
            int idx = Mathf.Clamp(levelIndex, 0, Mathf.Max(0, allLevels.Count - 1));
            int chap = allLevels[idx].chapter;
            for (int i = 0; i < allLevels.Count; i++)
            {
                if (allLevels[i].chapter == chap) return i;
            }
            return (levelIndex / 3) * 3;
        }

        public int GetCurrentChapter()
        {
            if (CurrentLevelData != null) return CurrentLevelData.chapter;
            return (CurrentLevelIndex / 3) + 1;
        }

        public void RestartGame()
        {
            ScreenTransition.Instance?.PlayTransition(() => LoadLevel(0));
        }

        public void LoadNextLevel()
        {
            int prevChapter = (CurrentLevelData != null) ? CurrentLevelData.chapter : 1;
            int nextIndex = CurrentLevelIndex + 1;
            if (nextIndex < allLevels.Count)
            {
                int targetChapter = allLevels[nextIndex].chapter;
                SaveProgress(nextIndex);
                if (targetChapter != prevChapter && StoryCutsceneController.Instance != null)
                {
                    PlayChapterIntroAndLoadLevel(nextIndex, targetChapter);
                    return;
                }
                if (!allLevels[nextIndex].isSinMachineBoss)
                {
                    AudioManager.Instance?.PlayGameplayBGM();
                }
                ScreenTransition.Instance?.PlayTransition(targetChapter, () => LoadLevel(nextIndex));
            }
            else
            {
                SinMarkManager.Instance?.UnlockAchievement("ACH_21", "CHỦ NHÂN THẤT ĐẠI TỘI (7 Dấu Ấn Hội Tụ)");
                AchievementManager.Instance?.RecordCampaignCompleted();
                ReturnToMainMenu();
            }
        }

        public void UseStamina(int amount)
        {
            if (CurrentState != GameState.Playing) return;

            CurrentTurnsLeft -= amount;
            TotalMovesMade += amount;

            if (CurrentTurnsLeft <= 0)
            {
                CurrentTurnsLeft = 0;
                if (GridManager.Instance.Player != null && !GridManager.Instance.Player.isDead)
                {
                    GridManager.Instance.Player.Die(PlayerController.DeathType.Exhausted);
                }
            }
        }

        public void OnTalismanCollected()
        {
            TalismanCollectedThisLevel = true;
            Debug.Log("Lá bùa phong ấn đã được thu thập!");
        }

        public void OnPlayerDied(PlayerController.DeathType deathType)
        {
            SetState(GameState.GameOver);

            IsBossQuizFailed = false;
            AchievementManager.Instance?.RecordResetOrDeath();
            int targetLevelIndex = CurrentLevelIndex;
            Debug.Log($"[GameManager] Nhân vật hy sinh! Chơi lại đúng màn hiện tại (Level {targetLevelIndex + 1}) qua cutscene chuyển màn.");

            HUDManager.Instance?.HideGameOver();
            HUDManager.Instance?.HideDialogueBox();

            // Automatically trigger cutscene transition and reload at target checkpoint
            ScreenTransition.Instance?.PlayTransition(() =>
            {
                LoadLevel(targetLevelIndex);
            });
        }

        public void OnEnemyKilled(Enemy.DeathCause cause)
        {
            switch (cause)
            {
                case Enemy.DeathCause.CrushedAgainstWall:
                    SinMarkManager.Instance?.UnlockAchievement("ACH_08", "Cú Đá Nhập Môn (Wall Crush)");
                    SinMarkManager.Instance?.UnlockAchievement("ACH_09", "Vạn Cổ Quy Tro");
                    break;
                case Enemy.DeathCause.FellIntoVoid:
                    SinMarkManager.Instance?.UnlockAchievement("ACH_10", "Rơi Xuống Vực Sâu (Abyss Kick)");
                    break;
                case Enemy.DeathCause.BurnedInFire:
                    SinMarkManager.Instance?.UnlockAchievement("ACH_11", "Hỏa Táng Tà Ma (Fire Burn)");
                    break;
            }
        }

        public void TriggerSinJudgment(BossEntity boss)
        {
            SinJudgmentManager.Instance?.StartJudgment(boss);
        }

        public void SkipToBossDialogue()
        {
            var boss = FindObjectOfType<BossEntity>();
            if (boss != null)
            {
                TriggerSinJudgment(boss);
            }
            else
            {
                OnStageVictory();
            }
        }

        public void OnStageVictory()
        {
            Debug.Log($"[GameManager] Sin đã đến cuối map (hoặc hoàn thành Map {CurrentLevelIndex + 1})! Kích hoạt cutscene chuyển màn (~1s)...");
            AchievementManager.Instance?.RecordLevelCleared(CurrentLevelData, TotalMovesMade, SpikeHitsThisLevel);
            LoadNextLevel();
        }
    }
}
