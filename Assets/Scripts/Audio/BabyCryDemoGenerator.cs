using System;
using UnityEngine;

namespace BabyCryLM
{
    /// <summary>
    /// A deterministic synthetic 3-second hunger-like cry used by the in-app demo.
    /// It exists so reviewers can exercise the full pipeline without a real recording.
    /// </summary>
    public static class BabyCryDemoGenerator
    {
        public static AudioClip Create()
        {
            const int rate = BabyCryAnalyzer.TargetRate;
            const int n = rate * 3;
            var data = new float[n];
            var rng = new System.Random(20260323);
            float[] starts = { 0.25f, 0.95f, 1.67f, 2.38f };
            float[] lengths = { 0.48f, 0.50f, 0.47f, 0.43f };

            for (int b = 0; b < starts.Length; b++)
            {
                int s0 = Mathf.RoundToInt(starts[b] * rate);
                int len = Mathf.RoundToInt(lengths[b] * rate);
                float phase = 0f;
                for (int i = 0; i < len && s0 + i < n; i++)
                {
                    float t = i / (float)rate;
                    float u = i / (float)len;
                    float env = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f));
                    env *= 0.88f + 0.12f * Mathf.Sin(2f * Mathf.PI * 4.2f * t);
                    float f0 = 420f + 78f * u + 18f * Mathf.Sin(2f * Mathf.PI * 5.5f * t);
                    phase += 2f * Mathf.PI * f0 / rate;
                    float harmonic =
                        Mathf.Sin(phase) +
                        0.46f * Mathf.Sin(2f * phase + 0.4f) +
                        0.23f * Mathf.Sin(3f * phase + 1.1f) +
                        0.10f * Mathf.Sin(5f * phase);
                    float breath = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.012f;
                    data[s0 + i] += (harmonic * 0.62f + breath) * env;
                }
            }

            float low = 0f;
            float peak = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                low = 0.78f * low + 0.22f * data[i];
                data[i] = low + 0.006f * Mathf.Sin(2f * Mathf.PI * 50f * t);
                data[i] += (float)(rng.NextDouble() * 2.0 - 1.0) * 0.0018f;
                peak = Mathf.Max(peak, Mathf.Abs(data[i]));
            }
            float gain = peak > 1e-6f ? 0.76f / peak : 1f;
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(data[i] * gain, -0.95f, 0.95f);

            var clip = AudioClip.Create("BabyCryLM_demo", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}