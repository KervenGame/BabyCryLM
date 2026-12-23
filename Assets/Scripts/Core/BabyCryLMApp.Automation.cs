using System.Collections;
using System.IO;
using UnityEngine;

namespace BabyCryLM
{
    public partial class BabyCryLMApp
    {
        private string _screenshotPath;
        private string _screenshotPage;

        private void Start()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            bool demo = false;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--babycrylm-demo") demo = true;
                if (args[i].StartsWith("--babycrylm-screenshot="))
                    _screenshotPath = args[i].Substring("--babycrylm-screenshot=".Length);
                if (args[i].StartsWith("--babycrylm-screenshot-page="))
                    _screenshotPage = args[i].Substring("--babycrylm-screenshot-page=".Length);
            }
            if (demo || !string.IsNullOrEmpty(_screenshotPath)) Application.runInBackground = true;
            if (demo) StartCoroutine(DemoRoutine());
            if (!string.IsNullOrEmpty(_screenshotPath)) StartCoroutine(ScreenshotRoutine());
        }

        private IEnumerator ScreenshotRoutine()
        {
            yield return new WaitForSecondsRealtime(1.35f);
            if (_screenshotPage == "history") ShowPage(true);
            else if (_screenshotPage == "settings") OpenSettings();
            yield return new WaitForSecondsRealtime(1.6f);
            string path = _screenshotPath;
            if (string.IsNullOrEmpty(path)) path = Path.Combine(Application.persistentDataPath, "babycrylm.png");
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(path, 1);
            yield return new WaitForSecondsRealtime(0.8f);
            Debug.Log("SCREENSHOT=" + Path.GetFullPath(path));
            Application.Quit();
        }
    }
}