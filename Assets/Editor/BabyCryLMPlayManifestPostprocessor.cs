using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEngine;

namespace BabyCryLM.Editor
{
    /// <summary>
    /// The Google Play build is offline-only. Unity still emits an INTERNET permission
    /// because the optional cloud class exists in the assembly, so remove it after
    /// Gradle generates the launcher manifest.
    /// </summary>
    public class BabyCryLMPlayManifestPostprocessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder { get { return 100; } }

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android);
            if (!defines.Contains("BABYCRYLM_PLAY_STORE"))
                return;

            string manifest = Path.Combine(path, "src", "main", "AndroidManifest.xml");
            if (!File.Exists(manifest))
                return;

            var lines = File.ReadAllLines(manifest);
            int before = lines.Length;
            var filtered = lines.Where(l =>
                !l.Contains("android.permission.INTERNET") &&
                !l.Contains("android.permission.BLUETOOTH")).ToArray();
            if (filtered.Length != before)
            {
                File.WriteAllLines(manifest, filtered);
                Debug.Log("Play manifest: removed INTERNET/BLUETOOTH permissions.");
            }
        }
    }
}