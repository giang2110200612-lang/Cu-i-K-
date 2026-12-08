using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SoulOfTheRelic.Editor
{
    public class SinTamerBuildPostProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string IconAssetPath = "Assets/Sprites/UI/sin_tamer_app_icon.png";
        private const string MainScenePath = "Assets/Scenes/SampleScene.unity";

        private static readonly HashSet<string> RuntimeMediaExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".wav", ".ogg", ".mp3"
        };

        public int callbackOrder => 0;

        [MenuItem("Sin Tamer/1. Cài Đặt Logo & Build Settings", false, 100)]
        public static void ConfigureLogoAndBuildSettingsMenu()
        {
            ConfigureBuildSettingsAndIcon();
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog(
                "SIN TAMER",
                "Đã cài đặt Logo game (sin_tamer_app_icon.png), tên sản phẩm 'SIN TAMER' và đưa SampleScene.unity vào Build Settings thành công!",
                "OK");
        }

        [MenuItem("Sin Tamer/2. Build Game Windows (x64)...", false, 101)]
        public static void BuildWindows64Menu()
        {
            ConfigureBuildSettingsAndIcon();
            AssetDatabase.SaveAssets();

            string exePath = EditorUtility.SaveFilePanel(
                "Chọn nơi lưu file build SIN TAMER (.exe)",
                "",
                "SIN TAMER",
                "exe");

            if (string.IsNullOrEmpty(exePath))
            {
                return;
            }

            string[] scenes = new string[] { MainScenePath };
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                string buildDir = Path.GetDirectoryName(exePath);
                int spriteCount = CountMediaFiles(Path.Combine(buildDir, "Assets", "Sprites"));
                int audioCount = CountMediaFiles(Path.Combine(buildDir, "Assets", "Audio"));

                if (spriteCount == 0 || audioCount == 0)
                {
                    CopyRuntimeAssetsForOutputPath(exePath, out spriteCount, out audioCount);
                }

                Debug.Log($"[SinTamerBuild] Build thành công tại: {exePath} ({report.summary.totalSize / (1024f * 1024f):F1} MB) — Sprites: {spriteCount}, Audio: {audioCount}");
                EditorUtility.DisplayDialog(
                    "SIN TAMER — Build Thành Công",
                    $"Đã build xong tại:\n{exePath}\n\n" +
                    $"Dung lượng bản build: {report.summary.totalSize / (1024f * 1024f):F1} MB\n" +
                    $"Đã kèm đầy đủ dữ liệu:\n" +
                    $"• {spriteCount} file hình ảnh (Assets/Sprites)\n" +
                    $"• {audioCount} file âm thanh (Assets/Audio)\n\n" +
                    $"Lưu ý: Khi nén .zip gửi đi, hãy giữ nguyên thư mục Assets đi kèm file SIN TAMER.exe.",
                    "OK");
                EditorUtility.RevealInFinder(exePath);
            }
            else
            {
                Debug.LogError($"[SinTamerBuild] Build thất bại: {report.summary.result} (Errors: {report.summary.totalErrors})");
            }
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            ConfigureBuildSettingsAndIcon();
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report == null ||
                report.summary.result == BuildResult.Failed ||
                report.summary.result == BuildResult.Cancelled)
            {
                return;
            }

            CopyRuntimeAssetsForOutputPath(report.summary.outputPath, out _, out _);
        }

        private static void CopyRuntimeAssetsForOutputPath(string outputPath, out int copiedSprites, out int copiedAudio)
        {
            copiedSprites = 0;
            copiedAudio = 0;
            if (string.IsNullOrEmpty(outputPath)) return;

            string buildDir = Directory.Exists(outputPath) ? outputPath : Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(buildDir)) return;

            // Handle macOS .app bundle where Application.dataPath is Foo.app/Contents
            string targetAssetsParent = buildDir;
            if (outputPath.EndsWith(".app", StringComparison.OrdinalIgnoreCase))
            {
                targetAssetsParent = outputPath;
            }

            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            copiedSprites = CopyMediaDirectory(
                Path.Combine(projectRoot, "Assets", "Sprites"),
                Path.Combine(targetAssetsParent, "Assets", "Sprites"));
            copiedAudio = CopyMediaDirectory(
                Path.Combine(projectRoot, "Assets", "Audio"),
                Path.Combine(targetAssetsParent, "Assets", "Audio"));

            Debug.Log($"[SinTamerBuild] Đã sao chép {copiedSprites} file Sprites và {copiedAudio} file Audio sang thư mục build: {Path.Combine(targetAssetsParent, "Assets")}");
        }

        private static int CountMediaFiles(string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return 0;
            int count = 0;
            string[] files = Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories);
            for (int i = 0; i < files.Length; i++)
            {
                if (RuntimeMediaExtensions.Contains(Path.GetExtension(files[i]))) count++;
            }
            return count;
        }

        public static void ConfigureBuildSettingsAndIcon()
        {
            EnsureSceneInBuildSettings();
            PlayerSettings.productName = "SIN TAMER";
            ApplyGameIcon();
            EnsureUiAndCutsceneTexturesKeepNativeAspect();
        }

        private static void EnsureUiAndCutsceneTexturesKeepNativeAspect()
        {
            if (!Directory.Exists("Assets/Sprites")) return;

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new string[] { "Assets/Sprites" });
            int updatedCount = 0;
            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer != null && importer.npotScale != TextureImporterNPOTScale.None)
                {
                    importer.npotScale = TextureImporterNPOTScale.None;
                    importer.SaveAndReimport();
                    updatedCount++;
                }
            }
            if (updatedCount > 0)
            {
                Debug.Log($"[SinTamerBuild] Đã giữ nguyên tỷ lệ gốc (NPOTScale.None) cho {updatedCount} ảnh trong Assets/Sprites.");
            }
        }

        private static void EnsureSceneInBuildSettings()
        {
            if (!File.Exists(MainScenePath))
            {
                Debug.LogWarning($"[SinTamerBuild] Không tìm thấy scene chính: {MainScenePath}");
                return;
            }

            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool found = false;
            for (int i = 0; i < scenes.Count; i++)
            {
                if (string.Equals(scenes[i].path, MainScenePath, StringComparison.OrdinalIgnoreCase))
                {
                    scenes[i].enabled = true;
                    found = true;
                }
            }

            if (!found)
            {
                scenes.Insert(0, new EditorBuildSettingsScene(MainScenePath, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void ApplyGameIcon()
        {
            if (!File.Exists(IconAssetPath))
            {
                Debug.LogWarning($"[SinTamerBuild] Không tìm thấy icon: {IconAssetPath}");
                return;
            }

            TextureImporter importer = AssetImporter.GetAtPath(IconAssetPath) as TextureImporter;
            if (importer != null)
            {
                bool changed = false;
                if (importer.textureType != TextureImporterType.Default)
                {
                    importer.textureType = TextureImporterType.Default;
                    changed = true;
                }
                if (importer.npotScale != TextureImporterNPOTScale.None)
                {
                    importer.npotScale = TextureImporterNPOTScale.None;
                    changed = true;
                }
                if (importer.mipmapEnabled)
                {
                    importer.mipmapEnabled = false;
                    changed = true;
                }
                if (!importer.alphaIsTransparency)
                {
                    importer.alphaIsTransparency = true;
                    changed = true;
                }
                if (importer.maxTextureSize < 1024)
                {
                    importer.maxTextureSize = 1024;
                    changed = true;
                }
                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }

            Texture2D iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(IconAssetPath);
            if (iconTex == null)
            {
                Debug.LogWarning($"[SinTamerBuild] Không load được Texture2D từ: {IconAssetPath}");
                return;
            }

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new Texture2D[] { iconTex }, IconKind.Application);

            int[] standaloneSizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
            if (standaloneSizes != null && standaloneSizes.Length > 0)
            {
                Texture2D[] standaloneIcons = new Texture2D[standaloneSizes.Length];
                for (int i = 0; i < standaloneIcons.Length; i++)
                {
                    standaloneIcons[i] = iconTex;
                }
                PlayerSettings.SetIcons(NamedBuildTarget.Standalone, standaloneIcons, IconKind.Application);
            }
        }

        private static int CopyMediaDirectory(string srcDir, string dstDir)
        {
            if (!Directory.Exists(srcDir))
            {
                Debug.LogWarning($"[SinTamerBuild] Thư mục nguồn không tồn tại: {srcDir}");
                return 0;
            }

            int count = 0;
            string[] files = Directory.GetFiles(srcDir, "*.*", SearchOption.AllDirectories);
            for (int i = 0; i < files.Length; i++)
            {
                string srcFile = files[i];
                string ext = Path.GetExtension(srcFile);
                if (!RuntimeMediaExtensions.Contains(ext)) continue;

                string relPath = srcFile.Substring(srcDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string dstFile = Path.Combine(dstDir, relPath);
                string parentDir = Path.GetDirectoryName(dstFile);
                if (!string.IsNullOrEmpty(parentDir) && !Directory.Exists(parentDir))
                {
                    Directory.CreateDirectory(parentDir);
                }

                File.Copy(srcFile, dstFile, true);
                count++;
            }
            return count;
        }
    }
}
