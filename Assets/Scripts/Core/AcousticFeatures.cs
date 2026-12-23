using UnityEngine;

namespace BabyCryLM
{
    /// <summary>
    /// The compact acoustic contract shared by the Unity runtime and Tools/train_synthetic.py.
    /// Keep this order in sync with FEATURE_NAMES in the training script and the exported model.
    /// </summary>
    public class AcousticFeatures
    {
        public const int Count = 18;

        public float duration;
        public float rms;
        public float peak;
        public float zcr;
        public float centroid;
        public float centroidStd;
        public float rolloff;
        public float flatness;
        public float flux;
        public float pitch;
        public float pitchStd;
        public float voicedRatio;
        public float burstRate;
        public float pauseRatio;
        public float lowBand;
        public float midBand;
        public float highBand;
        public float harmonicity;

        public static readonly string[] Names =
        {
            "duration", "rms", "peak", "zcr", "centroid", "centroid_std",
            "rolloff", "flatness", "flux", "pitch", "pitch_std", "voiced_ratio",
            "burst_rate", "pause_ratio", "low_band", "mid_band", "high_band", "harmonicity"
        };

        public float[] ToVector()
        {
            return new[]
            {
                duration, rms, peak, zcr, centroid, centroidStd, rolloff, flatness, flux,
                pitch, pitchStd, voicedRatio, burstRate, pauseRatio, lowBand, midBand,
                highBand, harmonicity
            };
        }

        public float Arousal()
        {
            float loudness = Mathf.InverseLerp(0.018f, 0.24f, rms);
            float pitchLevel = Mathf.InverseLerp(220f, 900f, pitch);
            float activity = Mathf.InverseLerp(0.05f, 1.4f, burstRate);
            return Mathf.Clamp01(0.62f * loudness + 0.20f * pitchLevel + 0.18f * activity);
        }
    }
}