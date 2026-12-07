using UnityEngine;

namespace SoulOfTheRelic
{
    [CreateAssetMenu(fileName = "SinTamer_AudioLibrary", menuName = "Sin Tamer/Audio Library")]
    public class AudioLibrarySO : ScriptableObject
    {
        [Header("BGM Tracks (Helltaker OST)")]
        public AudioClip bgmMenu;
        public AudioClip bgmGameplay;
        public AudioClip bgmBossTension;
        public AudioClip bgmBossBattle;
        public AudioClip bgmLuminescent;
        public AudioClip bgmTitanium;

        [Header("Gameplay SFX (Levels 1-9)")]
        public AudioClip sfxStep;
        public AudioClip[] sfxBump;
        public AudioClip[] sfxRockKick;
        public AudioClip[] sfxEnemyKick;
        public AudioClip[] sfxEnemyDie;
        public AudioClip[] sfxSpikesDamage;
        public AudioClip sfxKeyPickup;
        public AudioClip sfxDoorOpen;
        public AudioClip sfxPlayerDeath;

        [Header("Level 10 Sin Machine Boss SFX")]
        public AudioClip sfxMachineStart;
        public AudioClip sfxMachineLoop;
        public AudioClip sfxMachineOff;
        public AudioClip[] sfxChainBlink;
        public AudioClip[] sfxChainShow;
        public AudioClip[] sfxChainMove;
        public AudioClip[] sfxChainKickLeft;
        public AudioClip[] sfxChainKickRight;
        public AudioClip[] sfxChainHitsPlayer;
        public AudioClip[] sfxChainBreak;
        public AudioClip sfxJudgementBind;
        public AudioClip sfxJudgementSummon;
        public AudioClip sfxJudgementSpell;

        [Header("UI & Dialogue SFX")]
        public AudioClip sfxUiConfirm;
        public AudioClip sfxUiHighlight;
        public AudioClip sfxDialogueSuccess;
        public AudioClip sfxAchievementUnlock;
    }
}
