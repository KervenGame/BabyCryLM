using System;
using UnityEngine;

namespace BabyCryLM
{
    [Serializable]
    public class ModelLayer
    {
        public int inSize;
        public int outSize;
        public string activation;
        public float[] weights;
        public float[] bias;
    }

    [Serializable]
    public class CryModelData
    {
        public int version;
        public string createdAt;
        public string[] classes;
        public string[] featureNames;
        public float[] mean;
        public float[] scale;
        public float temperature;
        public ModelLayer[] layers;
        public string trainingNote;
    }

    /// <summary>
    /// Small on-device MLP. The model is trained on synthetic cry-like signals only;
    /// see docs/MODEL_CARD.md for the limits of that claim.
    /// </summary>
    public static class BabyCryClassifier
    {
        private static CryModelData _model;
        private static bool _loaded;

        public static bool IsLoaded { get { return _loaded; } }
        public static string[] Classes { get { return _model != null ? _model.classes : BabyCryIntents.Ids; } }

        public static bool Load()
        {
            if (_loaded) return _model != null;
            _loaded = true;
            var asset = Resources.Load<TextAsset>("Models/babycrylm_model");
            if (asset == null)
            {
                Debug.LogError("BabyCryLM model asset missing: Resources/Models/babycrylm_model.json");
                return false;
            }

            try
            {
                _model = JsonUtility.FromJson<CryModelData>(asset.text);
                if (_model == null || _model.layers == null || _model.layers.Length == 0)
                    throw new Exception("Model JSON has no layers.");
                _loaded = true;
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError("Could not parse BabyCryLM model: " + ex.Message);
                _model = null;
                return false;
            }
        }

        public static float[] Predict(AcousticFeatures f)
        {
            if (_model == null) Load();
            if (_model == null) return Fallback(f);

            float[] x = f.ToVector();
            for (int i = 0; i < x.Length; i++)
            {
                float scale = _model.scale[i];
                x[i] = (x[i] - _model.mean[i]) / (Mathf.Abs(scale) < 1e-6f ? 1f : scale);
            }

            for (int l = 0; l < _model.layers.Length; l++)
            {
                var layer = _model.layers[l];
                float[] y = new float[layer.outSize];
                for (int o = 0; o < layer.outSize; o++)
                {
                    float sum = layer.bias[o];
                    int row = o * layer.inSize;
                    for (int i = 0; i < layer.inSize; i++)
                        sum += x[i] * layer.weights[row + i];
                    y[o] = layer.activation == "relu" ? Mathf.Max(0f, sum) : sum;
                }
                x = y;
            }

            float temperature = _model.temperature < 0.25f ? 1f : _model.temperature;
            float max = float.NegativeInfinity;
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = x[i] / temperature;
                if (x[i] > max) max = x[i];
            }

            float sumExp = 0f;
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = Mathf.Exp(x[i] - max);
                sumExp += x[i];
            }
            for (int i = 0; i < x.Length; i++)
                x[i] = sumExp > 1e-8f ? x[i] / sumExp : 1f / x.Length;
            return x;
        }

        private static float[] Fallback(AcousticFeatures f)
        {
            float[] p = new float[BabyCryIntents.Ids.Length];
            float noise = Mathf.Clamp01(f.flatness * 2f);
            p[BabyCryIntents.Index("unclear")] = 0.20f + 0.55f * noise;
            p[BabyCryIntents.Index("hunger")] = 0.36f + Mathf.InverseLerp(0.5f, 1.5f, f.burstRate) * 0.25f;
            p[BabyCryIntents.Index("sleepy")] = 0.20f + Mathf.InverseLerp(600f, 250f, f.pitch) * 0.22f;
            p[BabyCryIntents.Index("pain")] = 0.18f + Mathf.InverseLerp(0.15f, 0.4f, f.rms) * 0.26f;
            p[BabyCryIntents.Index("cuddle")] = 0.16f;
            p[BabyCryIntents.Index("discomfort")] = 0.12f;
            p[BabyCryIntents.Index("burp")] = 0.10f;
            p[BabyCryIntents.Index("overstimulated")] = 0.08f;
            float sum = 0f;
            for (int i = 0; i < p.Length; i++) sum += p[i];
            for (int i = 0; i < p.Length; i++) p[i] /= sum;
            return p;
        }
    }
}