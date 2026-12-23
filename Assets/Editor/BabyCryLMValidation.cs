using UnityEditor;
using UnityEngine;

namespace BabyCryLM.Editor
{
    public static class BabyCryLMValidation
    {
        [MenuItem("BabyCryLM/Validate Pipeline")]
        public static void Validate()
        {
            if (!BabyCryClassifier.Load())
            {
                Debug.LogError("VALIDATION_FAIL: model not loaded");
                EditorApplication.Exit(4);
                return;
            }

            var clip = BabyCryDemoGenerator.Create();
            var samples = new float[clip.samples];
            clip.GetData(samples, 0);
            AcousticFeatures f;
            string error;
            if (!BabyCryAnalyzer.TryAnalyze(samples, clip.frequency, out f, out error))
            {
                Debug.LogError("VALIDATION_FAIL: " + error);
                EditorApplication.Exit(5);
                return;
            }

            var probs = BabyCryClassifier.Predict(f);
            var result = BabyCryPhrasebook.Build(probs, f, 0, "babycrylm-edge");
            Debug.Log("VALIDATION_FEATURES=" + string.Join(",", f.ToVector()));
            Debug.Log("VALIDATION_INTENT=" + result.intent + " p=" + result.confidence + " phrase=" + result.phrase);
            Debug.Log("VALIDATION_CUES=" + result.cues);

            var silence = new float[16000 * 2];
            AcousticFeatures ignored;
            string silenceError;
            bool silenceRejected = !BabyCryAnalyzer.TryAnalyze(silence, 16000, out ignored, out silenceError);

            if (result.intent != "hunger" || result.confidence < 0.5f || !silenceRejected)
            {
                Debug.LogError("VALIDATION_FAIL: expected hunger demo and silence rejection");
                EditorApplication.Exit(6);
                return;
            }

            Debug.Log("VALIDATION_OK");
            EditorApplication.Exit(0);
        }
    }
}