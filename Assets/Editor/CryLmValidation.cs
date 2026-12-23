using UnityEditor;
using UnityEngine;

namespace CryLM.Editor
{
    public static class CryLmValidation
    {
        [MenuItem("CryLM/Validate Pipeline")]
        public static void Validate()
        {
            if (!CryClassifier.Load())
            {
                Debug.LogError("VALIDATION_FAIL: model not loaded");
                EditorApplication.Exit(4);
                return;
            }

            var clip = DemoCryGenerator.Create();
            var samples = new float[clip.samples];
            clip.GetData(samples, 0);
            AcousticFeatures f;
            string error;
            if (!CryAnalyzer.TryAnalyze(samples, clip.frequency, out f, out error))
            {
                Debug.LogError("VALIDATION_FAIL: " + error);
                EditorApplication.Exit(5);
                return;
            }

            var probs = CryClassifier.Predict(f);
            var result = CryPhrasebook.Build(probs, f, 0, "crylm-edge");
            Debug.Log("VALIDATION_FEATURES=" + string.Join(",", f.ToVector()));
            Debug.Log("VALIDATION_INTENT=" + result.intent + " p=" + result.confidence + " phrase=" + result.phrase);
            Debug.Log("VALIDATION_CUES=" + result.cues);

            var silence = new float[16000 * 2];
            AcousticFeatures ignored;
            string silenceError;
            bool silenceRejected = !CryAnalyzer.TryAnalyze(silence, 16000, out ignored, out silenceError);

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