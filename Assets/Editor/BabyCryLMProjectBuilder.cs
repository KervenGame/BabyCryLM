using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BabyCryLM.Editor
{
    public static class BabyCryLMProjectBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string VersionName = "1.0.1";
        private const int VersionCode = 2;
        private const string ArtifactBase = "BabyCryLM-" + VersionName;

        [MenuItem("BabyCryLM/Setup Project")]
        public static void SetupProject()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var app = new GameObject("BabyCryLM");
            app.AddComponent<BabyCryLMApp>();
            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.companyName = "KervenGame";
            PlayerSettings.productName = "BabyCryLM";
            PlayerSettings.bundleVersion = VersionName;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.use32BitDisplayBuffer = true;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kervengame.babycrylm");
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.Android.forceSDCardPermission = false;
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.Android, Il2CppCompilerConfiguration.Release);
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;

            ConfigureIcon();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("BabyCryLM project configured.");
        }

        private static void ConfigureIcon()
        {
            const string iconPath = "Assets/Resources/AppIcon.png";
            if (!File.Exists(iconPath)) return;
            var importer = AssetImporter.GetAtPath(iconPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 1024;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            if (icon != null)
            {
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { icon });
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
            }
        }

        [MenuItem("BabyCryLM/Build Windows Screenshot Build")]
        public static void BuildWindowsScreenshotBuild()
        {
            SetupProject();
            Directory.CreateDirectory("Builds/Windows");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Windows/BabyCryLM.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log("WINDOWS_BUILD=" + report.summary.result + " path=" + Path.GetFullPath("Builds/Windows/BabyCryLM.exe"));
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 7);
        }
        [MenuItem("BabyCryLM/Build Windows Play Screenshot Build")]
        public static void BuildWindowsPlayScreenshotBuild()
        {
            string old = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Standalone);
            try
            {
                PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Standalone,
                    string.IsNullOrEmpty(old) ? "BABYCRYLM_PLAY_STORE" : old + ";BABYCRYLM_PLAY_STORE");
                SetupProject();
                Directory.CreateDirectory("Builds/Windows");
                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = "Builds/Windows/BabyCryLM.exe",
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                };
                var report = BuildPipeline.BuildPlayer(options);
                Debug.Log("WINDOWS_PLAY_BUILD=" + report.summary.result);
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 7);
            }
            finally
            {
                PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Standalone, old);
            }
        }

        [MenuItem("BabyCryLM/Build Play AAB")]
        public static void BuildPlayBundle()
        {
            BuildAndroidRelease(true);
        }

        [MenuItem("BabyCryLM/Build Signed Release APK")]
        public static void BuildSignedReleaseApk()
        {
            BuildAndroidRelease(false);
        }

        private static void BuildAndroidRelease(bool appBundle)
        {
            string previousDefines = null;
            try
            {
                SetupProject();
                previousDefines = SetPlayStoreDefine(appBundle);
                ApplyReleaseSigning();
                PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
                PlayerSettings.Android.forceInternetPermission = !appBundle;
                PlayerSettings.Android.bundleVersionCode = VersionCode;
                PlayerSettings.bundleVersion = VersionName;
                PlayerSettings.Android.targetArchitectures = appBundle
                    ? AndroidArchitecture.ARM64
                    : (AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64);
                EditorUserBuildSettings.buildAppBundle = appBundle;

                Directory.CreateDirectory("dist");
                string output = appBundle
                    ? "dist/" + ArtifactBase + ".aab"
                    : "dist/" + ArtifactBase + "-release.apk";
                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = output,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };
                var report = BuildPipeline.BuildPlayer(options);
                RestoreDefines(previousDefines);
                if (report.summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError("Signed Android build failed: " + report.summary.result);
                    EditorApplication.Exit(2);
                    return;
                }
                Debug.Log(appBundle ? "PLAY_AAB=" : "RELEASE_APK=");
                Debug.Log(Path.GetFullPath(output));
                Debug.Log("SIGNED_BYTES=" + new FileInfo(output).Length);
                EditorApplication.Exit(0);
            }
            catch (Exception ex)
            {
                RestoreDefines(previousDefines);
                Debug.LogException(ex);
                EditorApplication.Exit(3);
            }
        }

        private static string SetPlayStoreDefine(bool enabled)
        {
            string old = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android);
            var list = new List<string>(old.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
            list.Remove("BABYCRYLM_PLAY_STORE");
            if (enabled) list.Add("BABYCRYLM_PLAY_STORE");
            PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android, string.Join(";", list));
            return old;
        }

        private static void RestoreDefines(string defines)
        {
            if (defines != null)
                PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android, defines);
        }

        private static void ApplyReleaseSigning()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string propsPath = Path.Combine(root, ".signing", "keystore.properties");
            if (!File.Exists(propsPath))
                throw new FileNotFoundException("Missing release signing properties. See docs/RELEASE_SIGNING.md.", propsPath);

            var values = new System.Collections.Generic.Dictionary<string, string>();
            foreach (string raw in File.ReadAllLines(propsPath))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                values[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
            }

            string storeFile;
            string storePass;
            string keyAlias;
            string keyPass;
            if (!values.TryGetValue("storeFile", out storeFile) ||
                !values.TryGetValue("storePassword", out storePass) ||
                !values.TryGetValue("keyAlias", out keyAlias) ||
                !values.TryGetValue("keyPassword", out keyPass))
                throw new InvalidDataException("Release signing properties are incomplete.");

            string keystore = Path.GetFullPath(Path.Combine(root, storeFile));
            if (!File.Exists(keystore))
                throw new FileNotFoundException("Release keystore not found.", keystore);

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = keyAlias;
            PlayerSettings.Android.keyaliasPass = keyPass;
            Debug.Log("Release signing configured for alias " + keyAlias + ".");
        }

        [MenuItem("BabyCryLM/Build Android APK")]
        public static void BuildAndroid()
        {
            try
            {
                SetupProject();
                SetPlayStoreDefine(false);
                PlayerSettings.Android.forceInternetPermission = true;
                Directory.CreateDirectory("Builds/Android");
                string output = "Builds/Android/" + ArtifactBase + ".apk";
                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = output,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };
                var report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError("Android build failed: " + report.summary.result);
                    EditorApplication.Exit(2);
                    return;
                }
                Debug.Log("ANDROID_APK=" + Path.GetFullPath(output));
                Debug.Log("APK_BYTES=" + new FileInfo(output).Length);
                EditorApplication.Exit(0);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                EditorApplication.Exit(3);
            }
        }
    }
}