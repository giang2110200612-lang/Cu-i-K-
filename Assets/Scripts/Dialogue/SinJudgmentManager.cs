using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class SinJudgmentManager : MonoBehaviour
    {
        public static SinJudgmentManager Instance { get; private set; }

        private SinJudgmentScenario currentScenario;
        private DialogueStage currentStage;
        private bool isWaitingForChoice = false;
        private int consecutiveFirstSlotWins = 0;
        private System.Action onCustomJudgmentComplete = null;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(this); return; }
        }

        private List<DialogueChoice> GetCurrentChoices()
        {
            if (currentStage != null && currentStage.choices != null)
            {
                return currentStage.choices;
            }
            return currentScenario != null ? currentScenario.choices : null;
        }

        private int FindSingleWinningChoiceIndex(List<DialogueChoice> list)
        {
            if (list == null) return -1;
            int foundIndex = -1;
            int winningCount = 0;
            for (int i = 0; i < list.Count; i++)
            {
                DialogueChoice c = list[i];
                if (c != null && (c.isCorrect || (!c.isBadEnd && !string.IsNullOrEmpty(c.nextStageId))))
                {
                    foundIndex = i;
                    winningCount++;
                    if (winningCount > 1) return -1;
                }
            }
            return winningCount == 1 ? foundIndex : -1;
        }

        private void ShuffleStageChoices(DialogueStage stage)
        {
            List<DialogueChoice> list = (stage != null && stage.choices != null)
                ? stage.choices
                : (currentScenario != null ? currentScenario.choices : null);
            if (list == null || list.Count <= 1) return;

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                if (i != j)
                {
                    DialogueChoice tmp = list[i];
                    list[i] = list[j];
                    list[j] = tmp;
                }
            }

            int winIdx = FindSingleWinningChoiceIndex(list);
            if (winIdx >= 0)
            {
                if (winIdx == 0 && consecutiveFirstSlotWins >= 1 && list.Count > 1)
                {
                    int swapIdx = UnityEngine.Random.Range(1, list.Count);
                    DialogueChoice tmp = list[0];
                    list[0] = list[swapIdx];
                    list[swapIdx] = tmp;
                    winIdx = swapIdx;
                }
                consecutiveFirstSlotWins = (winIdx == 0) ? (consecutiveFirstSlotWins + 1) : 0;
            }
        }

        private void Update()
        {
            if (!isWaitingForChoice || currentScenario == null) return;
            if (HUDManager.Instance == null || !HUDManager.Instance.CanConfirmDialogueChoice) return;

            List<DialogueChoice> activeChoices = GetCurrentChoices();
            int count = activeChoices != null ? activeChoices.Count : 0;
            if (count <= 0) return;

            // Helltaker 1:1 Choice Navigation: W/S or Up/Down switches option with highlight SFX,
            // Space/Return confirms the currently highlighted choice, 1/2/3 selects directly.
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                HUDManager.Instance.MoveDialogueSelection(-1);
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                HUDManager.Instance.MoveDialogueSelection(1);
            }
            else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                SelectChoice(HUDManager.Instance.SelectedChoiceIndex);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            {
                SelectChoice(0);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            {
                SelectChoice(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            {
                if (count > 2)
                {
                    SelectChoice(2);
                }
            }
        }

        public void StartJudgment(BossEntity boss)
        {
            onCustomJudgmentComplete = null;
            currentScenario = SinJudgmentDatabase.GetScenario(boss.sinType, boss.bossId);
            if (currentScenario == null) return;
            currentStage = currentScenario.GetInitialStage();
            ShuffleStageChoices(currentStage);

            AudioManager.Instance?.PlayDialogueStart();
            AudioManager.Instance?.PlayDialogueBGM();
            GameManager.Instance.SetState(GameState.Dialogue);
            HUDManager.Instance?.ShowDialogueStage(currentScenario, currentStage);
            isWaitingForChoice = true;
        }

        public void StartBehemothFinalJudgment(System.Action onComplete = null)
        {
            onCustomJudgmentComplete = onComplete;
            currentScenario = SinJudgmentDatabase.GetBehemothScenario();
            if (currentScenario == null) return;
            currentStage = currentScenario.GetInitialStage();
            ShuffleStageChoices(currentStage);

            AudioManager.Instance?.PlayDialogueStart();
            AudioManager.Instance?.PlaySinMachineBGM();
            AudioManager.Instance?.SetBgmDuckFactor(0.62f);
            GameManager.Instance?.SetState(GameState.Dialogue);
            HUDManager.Instance?.ShowDialogueStage(currentScenario, currentStage);
            isWaitingForChoice = true;
        }

        public void SelectChoice(int choiceIndex)
        {
            if (!isWaitingForChoice || currentScenario == null) return;
            List<DialogueChoice> activeChoices = GetCurrentChoices();
            if (activeChoices == null || choiceIndex < 0 || choiceIndex >= activeChoices.Count) return;

            isWaitingForChoice = false;
            AudioManager.Instance?.PlayDialogueConfirm();
            DialogueChoice chosen = activeChoices[choiceIndex];
            StartCoroutine(HandleChoiceOutcome(chosen));
        }

        private IEnumerator WaitForDialogueAdvance(float autoTimeout = -1f)
        {
            float elapsed = 0f;
            float doneElapsed = 0f;
            while (autoTimeout < 0f || doneElapsed < autoTimeout)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                bool isDone = HUDManager.Instance == null || HUDManager.Instance.IsDialogueTypewriterDone;
                if (isDone)
                {
                    doneElapsed += dt;
                }

                bool pressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0);
                if (elapsed > 0.14f && pressed)
                {
                    if (HUDManager.Instance != null && !HUDManager.Instance.IsDialogueTypewriterDone)
                    {
                        HUDManager.Instance.CompleteDialogueTypewriter();
                        elapsed = 0.05f;
                        doneElapsed = 0f;
                    }
                    else if (elapsed > 0.22f)
                    {
                        AudioManager.Instance?.PlayDialogueConfirm();
                        yield break;
                    }
                }
                yield return null;
            }
        }

        private IEnumerator HandleChoiceOutcome(DialogueChoice choice)
        {
            BossEmotion em = choice.resultingEmotion != BossEmotion.Normal
                ? choice.resultingEmotion
                : (choice.isCorrect ? BossEmotion.Happy : BossEmotion.Angry);

            if (choice.isCorrect)
            {
                // Gom toàn bộ các câu thoại sau lựa chọn đúng; khung S U C C E S S & SFX chiêu mộ
                // bùng nổ đúng vào câu kết hoàn hảo cuối đoạn hội thoại (giống Helltaker 1:1).
                List<string> winLines = new List<string>();
                if (!string.IsNullOrEmpty(choice.outcomeText))
                {
                    winLines.Add(choice.outcomeText);
                }
                if (choice.victoryFollowUpDialogues != null)
                {
                    for (int i = 0; i < choice.victoryFollowUpDialogues.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(choice.victoryFollowUpDialogues[i]))
                        {
                            winLines.Add(choice.victoryFollowUpDialogues[i]);
                        }
                    }
                }
                if (winLines.Count == 0)
                {
                    winLines.Add("...");
                }

                for (int i = 0; i < winLines.Count; i++)
                {
                    bool isFinalSuccessLine = (i == winLines.Count - 1);
                    if (isFinalSuccessLine)
                    {
                        AudioManager.Instance?.PlayDialogueSuccessBanner();
                    }
                    HUDManager.Instance?.ShowDialogueOutcome(winLines[i], em, isFinalSuccessLine);
                    yield return StartCoroutine(WaitForDialogueAdvance(-1f));
                    yield return null;
                }

                HUDManager.Instance?.HideDialogueBox();
                AudioManager.Instance?.PlayDemonCaptureSFX();
                bool isMiniBossImphero = (currentScenario.sinType == SinType.Wrath && currentScenario.bossName == "Imphero");
                if (!isMiniBossImphero)
                {
                    SinMarkManager.Instance?.UnlockMark(currentScenario.sinType);
                }
                if (currentScenario.sinType == SinType.Sloth)
                {
                    SinMarkManager.Instance?.UnlockAchievement("ACH_SLOTH", "Giấc Ngủ Ngàn Năm");
                    AchievementManager.Instance?.RecordDemonRecruited("belphegor");
                }
                else if (currentScenario.sinType == SinType.Gluttony)
                {
                    SinMarkManager.Instance?.UnlockAchievement("ACH_GLUTTONY", "Mỹ Vị Nhân Gian");
                }
                else if (currentScenario.sinType == SinType.Greed && currentScenario.bossName == "Imper")
                {
                    AchievementManager.Instance?.RecordDemonRecruited("imper");
                }
                else if (currentScenario.sinType == SinType.Greed && currentScenario.bossName == "Mammon")
                {
                    SinMarkManager.Instance?.UnlockAchievement("ACH_GREED", "Kho Báu Vô Giá");
                    AchievementManager.Instance?.RecordDemonRecruited("mammon");
                }
                else if (currentScenario.sinType == SinType.Wrath && currentScenario.bossName == "Behemoth")
                {
                    SinMarkManager.Instance?.UnlockAchievement("ACH_WRATH", "Nữ Đao Phủ Phẫn Nộ");
                    AchievementManager.Instance?.RecordDemonRecruited("behemoth");
                }
                else if (isMiniBossImphero)
                {
                    SinMarkManager.Instance?.UnlockAchievement("ACH_IMPHERO", "Thư Ký Pháo Đài Phẫn Nộ");
                    AchievementManager.Instance?.RecordDemonRecruited("imphero");
                }

                // Dismiss captured Boss cleanly first so two character sprites NEVER overlap,
                // then play Sin's celebratory Boss-Capture animation alone on his tile!
                if (GridManager.Instance != null && GridManager.Instance.Boss != null)
                {
                    GridManager.Instance.Boss.OnCapturedDismiss(0.18f);
                }

                if (GridManager.Instance != null && GridManager.Instance.Player != null)
                {
                    GameManager.Instance?.SetState(GameState.Cutscene);
                    yield return StartCoroutine(GridManager.Instance.Player.PlayBossVictoryRoutine(1.25f));
                }

                if (currentScenario.sinType == SinType.Sloth)
                {
                    yield return StartCoroutine(ShowMarkRevealAndWaitRoutine(
                        SinType.Sloth,
                        "Dấu Ấn Lười Biếng",
                        "Cổ thạch rêu xanh khắc ấn gấu lười. Nguồn ma lực cổ xưa khẽ hòa vào cơ thể."));

                    if (StoryCutsceneController.Instance != null)
                    {
                        StoryCutsceneController.Instance.PlayCh1ToCh2Cutscene(() => GameManager.Instance?.OnStageVictory());
                        yield break;
                    }
                }
                else if (currentScenario.sinType == SinType.Greed && currentScenario.bossName == "Mammon")
                {
                    yield return StartCoroutine(ShowMarkRevealAndWaitRoutine(
                        SinType.Greed,
                        "Dấu Ấn Tham Lam",
                        "Phiến đá sa mạc nạm vàng khắc ấn Cáo Vàng. Giao ước thứ hai đã được niêm phong."));

                    if (StoryCutsceneController.Instance != null)
                    {
                        StoryCutsceneController.Instance.PlayCh2ToCh3Cutscene(() => GameManager.Instance?.OnStageVictory());
                        yield break;
                    }
                }
                else if (currentScenario.sinType == SinType.Wrath && currentScenario.bossName == "Behemoth")
                {
                    AudioManager.Instance?.SetBgmDuckFactor(1.0f);
                    yield return StartCoroutine(ShowMarkRevealAndWaitRoutine(
                        SinType.Wrath,
                        "Dấu Ấn Phẫn Nộ",
                        "Bia đá dung nham khắc ấn Rồng Lửa của Behemoth. Mảnh nghi thức thứ ba đã thức tỉnh."));

                    if (onCustomJudgmentComplete != null)
                    {
                        var cb = onCustomJudgmentComplete;
                        onCustomJudgmentComplete = null;
                        cb.Invoke();
                        yield break;
                    }
                }
                GameManager.Instance?.OnStageVictory();
            }
            else if (!choice.isBadEnd && !string.IsNullOrEmpty(choice.nextStageId))
            {
                List<string> reactionFlow = new List<string>();
                if (!string.IsNullOrEmpty(choice.outcomeText))
                {
                    reactionFlow.Add(choice.outcomeText);
                }
                if (choice.reactionLines != null)
                {
                    for (int i = 0; i < choice.reactionLines.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(choice.reactionLines[i]))
                        {
                            reactionFlow.Add(choice.reactionLines[i]);
                        }
                    }
                }
                if (reactionFlow.Count == 0)
                {
                    reactionFlow.Add("...");
                }

                for (int i = 0; i < reactionFlow.Count; i++)
                {
                    HUDManager.Instance?.ShowDialogueOutcome(reactionFlow[i], em, false);
                    yield return StartCoroutine(WaitForDialogueAdvance(-1f));
                    yield return null;
                }

                DialogueStage nextStage = currentScenario != null ? currentScenario.GetStage(choice.nextStageId) : null;
                if (nextStage != null)
                {
                    currentStage = nextStage;
                    ShuffleStageChoices(currentStage);
                    HUDManager.Instance?.ShowDialogueStage(currentScenario, currentStage);
                    isWaitingForChoice = true;
                    yield break;
                }

                HUDManager.Instance?.HideDialogueBox();
                GameManager.Instance?.OnStageVictory();
            }
            else
            {
                HUDManager.Instance?.ShowDialogueOutcome(choice.outcomeText, em, false);
                yield return StartCoroutine(WaitForDialogueAdvance(3.8f));
                yield return null;
                HUDManager.Instance?.HideDialogueBox();

                AudioManager.Instance?.PlayDialogueBadEnd();
                AchievementManager.Instance?.RecordBadEnding();
                GameManager.Instance?.SetBossQuizFailed(true);
                if (GridManager.Instance.Player != null)
                {
                    GridManager.Instance.Player.Die(PlayerController.DeathType.SmittenByBoss);
                }
                else
                {
                    GameManager.Instance?.SetState(GameState.GameOver);
                }
            }
        }

        private IEnumerator ShowMarkRevealAndWaitRoutine(SinType sin, string title, string subtitle)
        {
            if (HUDManager.Instance == null) yield break;
            HUDManager.Instance.ShowMarkUnlockReveal(sin, title, subtitle);

            float elapsed = 0f;
            while (elapsed < 10.0f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (elapsed >= 0.40f && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
                {
                    AudioManager.Instance?.PlayDialogueConfirm();
                    break;
                }
                yield return null;
            }
            HUDManager.Instance.HideMarkUnlockReveal();
        }
    }
}
