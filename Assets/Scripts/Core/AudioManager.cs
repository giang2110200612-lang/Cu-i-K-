using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SoulOfTheRelic
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource bgmSource;
        private AudioSource sfxSource;
        private AudioSource dialogueSource;
        private AudioSource uiSource;
        private AudioSource machineLoopSource;

        private Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("AudioManager");
                go.transform.position = new Vector3(0f, 60f, 120f);
                Instance = go.AddComponent<AudioManager>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.position = new Vector3(0f, 60f, 120f);
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            BgmMasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PREF_BGM_VOL, 0.75f));
            SfxMasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PREF_SFX_VOL, 0.85f));

            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.spatialBlend = 0f;
            bgmSource.volume = currentBgmBaseVol * BgmMasterVolume;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            dialogueSource = gameObject.AddComponent<AudioSource>();
            dialogueSource.loop = false;
            dialogueSource.playOnAwake = false;
            dialogueSource.spatialBlend = 0f;

            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.loop = false;
            uiSource.playOnAwake = false;
            uiSource.spatialBlend = 0f;

            machineLoopSource = gameObject.AddComponent<AudioSource>();
            machineLoopSource.loop = true;
            machineLoopSource.playOnAwake = false;
            machineLoopSource.spatialBlend = 0f;

            ApplySfxVolume();
            ScanAndLoadAudioFiles();
            PlayMenuBGM();
        }

        private const string PREF_BGM_VOL = "SOR_BgmVol";
        private const string PREF_SFX_VOL = "SOR_SfxVol";
        public float BgmMasterVolume { get; private set; } = 0.75f;
        public float SfxMasterVolume { get; private set; } = 0.85f;
        private float currentBgmBaseVol = 0.35f;
        private float currentBgmDuckFactor = 1.0f;
        private float currentMachineLoopBaseVol = 0.40f;

        public void SetBgmMasterVolume(float volume)
        {
            BgmMasterVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(PREF_BGM_VOL, BgmMasterVolume);
            PlayerPrefs.Save();
            if (bgmSource != null) bgmSource.volume = currentBgmBaseVol * currentBgmDuckFactor * BgmMasterVolume;
        }

        public void SetBgmDuckFactor(float factor)
        {
            currentBgmDuckFactor = Mathf.Clamp01(factor);
            if (bgmSource != null) bgmSource.volume = currentBgmBaseVol * currentBgmDuckFactor * BgmMasterVolume;
        }

        public void SetSfxMasterVolume(float volume)
        {
            SfxMasterVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(PREF_SFX_VOL, SfxMasterVolume);
            PlayerPrefs.Save();
            ApplySfxVolume();
        }

        private void ApplySfxVolume()
        {
            if (sfxSource != null) sfxSource.volume = 0.85f * SfxMasterVolume;
            if (dialogueSource != null) dialogueSource.volume = 0.75f * SfxMasterVolume;
            if (uiSource != null) uiSource.volume = 0.80f * SfxMasterVolume;
            if (machineLoopSource != null) machineLoopSource.volume = currentMachineLoopBaseVol * SfxMasterVolume;
        }

        public void ScanAndLoadAudioFiles()
        {
            clips.Clear();
            string audioRoot = Path.Combine(Application.dataPath, "Audio");
            if (!Directory.Exists(audioRoot))
            {
                audioRoot = Path.Combine(Application.dataPath, "..", "Assets/Audio");
            }
            if (!Directory.Exists(audioRoot))
            {
                audioRoot = Path.GetFullPath("Assets/Audio");
            }

            if (Directory.Exists(audioRoot))
            {
                string[] wavFiles = Directory.GetFiles(audioRoot, "*.wav", SearchOption.AllDirectories);
                foreach (var file in wavFiles)
                {
                    string filenameNoExt = Path.GetFileNameWithoutExtension(file);
                    LoadClipFromFullPath(file, filenameNoExt);
                }
            }
            Debug.Log($"[AudioManager] Loaded {clips.Count} audio clips from Assets/Audio.");
        }

        private void LoadClipFromFullPath(string fullPath, string clipName)
        {
            try
            {
                if (!File.Exists(fullPath)) return;
                AudioClip clip = LoadPcmWav(fullPath, clipName);
                if (clip != null)
                {
                    clips[clipName] = clip;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[AudioManager] Failed to load {fullPath}: {ex.Message}");
            }
        }

        public static AudioClip LoadPcmWav(string filePath, string clipName)
        {
            byte[] bytes = File.ReadAllBytes(filePath);
            if (bytes.Length < 44) return null;

            int channels = BitConverter.ToInt16(bytes, 22);
            int sampleRate = BitConverter.ToInt32(bytes, 24);
            int bitsPerSample = BitConverter.ToInt16(bytes, 34);

            int pos = 12;
            while (pos + 8 <= bytes.Length)
            {
                string chunkId = System.Text.Encoding.ASCII.GetString(bytes, pos, 4);
                int chunkSize = BitConverter.ToInt32(bytes, pos + 4);
                if (chunkId == "data")
                {
                    pos += 8;
                    int bytesPerSample = bitsPerSample / 8;
                    int totalSamples = chunkSize / bytesPerSample;
                    float[] samples = new float[totalSamples];
                    int sIdx = 0;

                    for (int i = pos; i < pos + chunkSize && i + 1 < bytes.Length; i += bytesPerSample)
                    {
                        short val = BitConverter.ToInt16(bytes, i);
                        samples[sIdx++] = val / 32768f;
                        if (sIdx >= totalSamples) break;
                    }

                    AudioClip clip = AudioClip.Create(clipName, totalSamples / channels, channels, sampleRate, false);
                    clip.SetData(samples, 0);
                    return clip;
                }
                pos += 8 + chunkSize;
            }
            return null;
        }

        private List<AudioClip> FindClipsByKeywords(params string[] keywords)
        {
            List<AudioClip> matches = new List<AudioClip>();
            foreach (var kw in keywords)
            {
                foreach (var pair in clips)
                {
                    if (pair.Key.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        if (!matches.Contains(pair.Value))
                        {
                            matches.Add(pair.Value);
                        }
                    }
                }
                if (matches.Count > 0) return matches;
            }
            return matches;
        }

        private AudioClip FindClipByKeywords(params string[] keywords)
        {
            List<AudioClip> matches = FindClipsByKeywords(keywords);
            if (matches.Count == 0) return null;
            if (matches.Count == 1) return matches[0];
            return matches[UnityEngine.Random.Range(0, matches.Count)];
        }

        private List<AudioClip> FindClipsMatchingAllKeywords(params string[] requiredKeywords)
        {
            List<AudioClip> matches = new List<AudioClip>();
            if (requiredKeywords == null || requiredKeywords.Length == 0) return matches;

            foreach (var pair in clips)
            {
                bool allMatch = true;
                for (int i = 0; i < requiredKeywords.Length; i++)
                {
                    if (string.IsNullOrEmpty(requiredKeywords[i]) ||
                        pair.Key.IndexOf(requiredKeywords[i], StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        allMatch = false;
                        break;
                    }
                }
                if (allMatch && !matches.Contains(pair.Value))
                {
                    matches.Add(pair.Value);
                }
            }
            return matches;
        }

        private AudioClip FindClipMatchingAll(params string[] requiredKeywords)
        {
            List<AudioClip> matches = FindClipsMatchingAllKeywords(requiredKeywords);
            if (matches.Count == 0) return null;
            if (matches.Count == 1) return matches[0];
            return matches[UnityEngine.Random.Range(0, matches.Count)];
        }

        public void PlayBGM(string clipName, float volume = 0.35f, bool loop = true)
        {
            currentBgmBaseVol = volume;
            AudioClip clip = FindClipByKeywords(clipName, "vitality", "bgm", "music", "theme");
            if (clip != null && bgmSource != null)
            {
                bgmSource.volume = currentBgmBaseVol * currentBgmDuckFactor * BgmMasterVolume;
                if (bgmSource.clip == clip && bgmSource.isPlaying) return;
                bgmSource.clip = clip;
                bgmSource.loop = loop;
                bgmSource.Play();
            }
        }

        public void PlayGameplayBGM()
        {
            StopMachineLoop();
            PlayBGM("vitality", 0.32f, true);
        }
        public void PlayIntroBGM() => PlayBGM("apropos", 0.36f, true);
        public void PlayDialogueBGM() => PlayBGM("epitomize", 0.38f, true);
        public void PlaySinMachineBGM() => PlayBGM("epitomize", 0.44f, true);
        public void PlaySinMachineTensionBGM() => PlayBGM("alchemy", 0.34f, true);
        public void PlayMenuBGM()
        {
            StopMachineLoop();
            PlayBGM("apropos", 0.36f, true);
        }
        public void StopBGM()
        {
            StopMachineLoop();
            bgmSource?.Stop();
        }

        public void PlayIntroCrashSFX()
        {
            PlaySFXByKeywords(0.88f, false, "gen_glass_break", "abyss_portal_opening");
            PlaySFXByKeywords(0.75f, false, "abyss_portal_opening");
        }

        public void PlayIntroPortalRevealSFX() => PlaySFXByKeywords(0.80f, false, "abyss_start", "dialogue_start");

        public void PlaySFXByKeywords(float volume, bool randomizePitch, params string[] keywords)
        {
            AudioClip clip = FindClipByKeywords(keywords);
            if (clip != null && sfxSource != null)
            {
                if (randomizePitch)
                {
                    sfxSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                }
                else
                {
                    sfxSource.pitch = 1.0f;
                }
                sfxSource.PlayOneShot(clip, volume);
            }
        }

        public void PlaySFXByKeywords(float volume, params string[] keywords) => PlaySFXByKeywords(volume, true, keywords);

        // Gameplay SFX Helpers
        public void PlayStep() => PlaySFXByKeywords(0.65f, false, "character_move_01", "character_move");
        public void PlayBump() => PlaySFXByKeywords(0.75f, true, "door_closed_kick", "sfx_bump", "bump", "wall", "thud");
        public void PlayKickRock() => PlaySFXByKeywords(0.85f, true, "stone_kick", "stone_move", "sfx_kick_rock", "kick_rock", "rock_kick", "kick");
        public void PlayKickEnemy() => PlaySFXByKeywords(0.90f, true, "enemy_kick", "sfx_kick_enemy", "kick_enemy", "skeleton_kick", "kick");
        public void PlaySkeletonSmash() => PlaySFXByKeywords(1.0f, false, "enemy_die", "gen_glass_break", "sfx_skeleton_smash", "skeleton_smash", "smash", "bone");
        public void PlaySpikesToggle() => PlaySFXByKeywords(0.75f, true, "chainMove", "spikes_damage", "spikes_toggle", "spike");
        public void PlaySpikesDamage() => PlaySFXByKeywords(0.95f, true, "spikes_damage", "sfx_spikes_damage", "spike_damage", "damage", "hurt");
        public void PlayKeyPickup() => PlaySFXByKeywords(1.0f, false, "key_pick_up", "sfx_key_pickup", "key", "pickup", "item");
        public void PlayStoneShatter()
        {
            PlaySFXByKeywords(1.0f, false, "gen_glass_break", "door_opening", "stone_shatter", "shatter");
            PlaySFXByKeywords(0.85f, false, "door_opening", "stone_move");
        }
        public void PlayLevelClear() => PlaySFXByKeywords(0.95f, false, "dialogue_success", "dialogue_start", "level_clear", "victory", "success");
        public void PlayAchievementUnlock() => PlaySFXByKeywords(0.92f, false, "ancient_inscription_pickup_01", "ancient_inscription_pickup", "dialogue_success");
        
        public void PlayDialogueBlip()
        {
            AudioClip clip = FindClipByKeywords("dialogue_text_end", "button_dialogue_highlight", "button_menu_highlight", "dialogue_blip", "blip", "talk");
            if (clip != null && dialogueSource != null)
            {
                dialogueSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                dialogueSource.PlayOneShot(clip, 0.70f);
            }
        }

        public void PlayDialogueSelect() => PlaySFXByKeywords(0.85f, false, "button_dialogue_confirm", "button_menu_confirm", "select");
        public void PlayDialogueHighlight() => PlaySFXByKeywords(0.85f, false, "button_dialogue_highlight", "button_menu_highlight");
        public void PlayDialogueConfirm() => PlaySFXByKeywords(0.90f, false, "button_dialogue_confirm", "button_menu_confirm");
        public void PlayDialogueStart() => PlaySFXByKeywords(0.90f, false, "dialogue_start_01", "dialogue_start");
        public void PlayDialogueTextEnd() => PlaySFXByKeywords(0.80f, false, "dialogue_text_end_01", "dialogue_text_end");
        public void PlayDialogueSuccessBanner() => PlaySFXByKeywords(0.98f, false, "dialogue_success_01", "dialogue_success");
        public void PlayDemonCaptureSFX() => PlaySFXByKeywords(0.88f, false, "succub_capture_01", "succub_capture");
        public void PlayDialogueSuccess()
        {
            PlayDialogueSuccessBanner();
            PlayDemonCaptureSFX();
        }
        public void PlayDialogueBadEnd() => PlaySFXByKeywords(0.95f, false, "bad_end_screen_01", "bad_end", "player_death");
        public void PlayScreenChangerPart1() => PlaySFXByKeywords(0.90f, false, "screen_changer_part1_01", "screen_changer_part1", "transition");
        public void PlayScreenChangerPart2() => PlaySFXByKeywords(0.90f, false, "screen_changer_part2_01", "screen_changer_part2", "whoosh");
        public void PlayLevelTransition() => PlayScreenChangerPart1();
        public void PlayRestart() => PlaySFXByKeywords(0.80f, false, "player_death", "bad_end_screen", "restart", "reset");

        // Sin Machine Boss Battle SFX Helpers (authentic Helltaker clips)
        public void PlayMachineStart() => PlaySFXByKeywords(0.92f, false, "boss_machine_start_01", "boss_machine_start");

        public void StartMachineLoop(float volume = 0.40f)
        {
            currentMachineLoopBaseVol = volume;
            if (machineLoopSource == null) return;
            AudioClip clip = FindClipByKeywords("boss_machine_loop_01", "boss_machine_loop");
            if (clip == null) return;

            machineLoopSource.volume = currentMachineLoopBaseVol * SfxMasterVolume;
            if (machineLoopSource.clip != clip)
            {
                machineLoopSource.clip = clip;
                machineLoopSource.loop = true;
                machineLoopSource.Play();
            }
            else if (!machineLoopSource.isPlaying)
            {
                if (machineLoopSource.time > 0f) machineLoopSource.UnPause();
                else machineLoopSource.Play();
            }
        }

        public void StopMachineLoop()
        {
            if (machineLoopSource != null)
            {
                machineLoopSource.Stop();
                machineLoopSource.time = 0f;
            }
        }

        public void SetMachineLoopPaused(bool paused)
        {
            if (machineLoopSource == null) return;
            if (paused)
            {
                if (machineLoopSource.isPlaying) machineLoopSource.Pause();
            }
            else
            {
                if (machineLoopSource.clip != null && !machineLoopSource.isPlaying && machineLoopSource.time > 0f)
                {
                    machineLoopSource.UnPause();
                }
            }
        }

        public void PlayMachineLoopTick() => StartMachineLoop(0.40f);
        public void PlayMachineOff() => PlaySFXByKeywords(0.95f, false, "boss_machine_off_01", "boss_machine_off");
        public void PlayChainBlink() => PlaySFXByKeywords(1.55f, false, "boss_chain_blink");
        public void PlayChainShow() => PlaySFXByKeywords(0.90f, false, "boss_big_chain_show");
        public void PlayChainMove() => PlaySFXByKeywords(0.85f, false, "chainMove");

        public void PlayChainKick(bool rightSide)
        {
            AudioClip clip = FindClipMatchingAll("boss_chain_kick", rightSide ? "R" : "L")
                          ?? FindClipByKeywords("boss_chain_kick");
            if (clip != null && sfxSource != null)
            {
                sfxSource.pitch = 1.0f;
                sfxSource.PlayOneShot(clip, 0.95f);
            }
        }

        public void PlayPlayerChainDamage() => PlaySFXByKeywords(1.0f, false, "boss_chain_damage");
        public void PlayChainDamage() => PlayPlayerChainDamage();
        public void PlayChainBreak(bool rightSide) => PlaySFXByKeywords(1.0f, false, rightSide ? "boss_chain_break_01R" : "boss_chain_break_01L", "boss_chain_break_01", "boss_chain_break");
        public void PlayJudgementIntro() => PlaySFXByKeywords(0.92f, false, "judgement_intro_start_01", "judgement_intro_anim_01", "judgement_intro");
        public void PlayJudgementSpell() => PlaySFXByKeywords(0.92f, false, "judgement_spell_cast_01", "judgement_spell_cast");
        public void PlayJudgementBind() => PlaySFXByKeywords(0.92f, false, "judgement_chain_bind_01", "judgement_chain_summon_01");
        public void PlayJudgementChainSummon() => PlaySFXByKeywords(0.92f, false, "judgement_chain_summon_01", "judgement_chain_bind_01");
        public void PlayJudgementLand() => PlaySFXByKeywords(0.95f, false, "boss_judgement_land_01", "boss_judgement_land");
        public void PlaySpikeDamage() => PlaySFXByKeywords(0.92f, false, "spikes_damage");
        public void PlayPlayerDeath() => PlaySFXByKeywords(0.95f, false, "player_death_01", "player_death");
        
        public void PlayUIClick()
        {
            AudioClip clip = FindClipByKeywords("button_menu_confirm", "button_chapter_confirm", "ui_click", "click", "button");
            if (clip != null && uiSource != null)
            {
                uiSource.PlayOneShot(clip, 0.80f);
            }
        }
    }
}