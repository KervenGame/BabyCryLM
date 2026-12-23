using System;
using UnityEngine;

namespace BabyCryLM
{
    /// <summary>
    /// Dependency-free acoustic front end. It deliberately produces a small,
    /// explainable feature vector instead of pretending a phone can diagnose a baby.
    /// </summary>
    public static class BabyCryAnalyzer
    {
        public const int TargetRate = 16000;
        private const int FftSize = 1024;
        private const int FftHop = 512;

        public static bool TryAnalyze(float[] input, int sampleRate, out AcousticFeatures features, out string error)
        {
            features = new AcousticFeatures();
            error = null;

            if (input == null || input.Length < 1200 || sampleRate <= 0)
            {
                error = "没有录到足够的声音，请靠近一点再试一次。";
                return false;
            }

            float[] x = sampleRate == TargetRate ? (float[])input.Clone() : Resample(input, sampleRate, TargetRate);

            int start, end;
            if (!FindActive(x, out start, out end))
            {
                error = "这次几乎没有声音。请把手机放在宝宝附近，再录一次。";
                return false;
            }

            float activeSeconds = (end - start) / (float)TargetRate;
            if (activeSeconds < 0.45f)
            {
                error = "有效哭声太短了，请连续录 2 到 3 秒。";
                return false;
            }
            if (activeSeconds > 8f)
            {
                end = start + TargetRate * 8;
                activeSeconds = 8f;
            }

            int count = end - start;
            double mean = 0.0;
            for (int i = start; i < end; i++) mean += x[i];
            mean /= count;

            double sumSq = 0.0;
            float peak = 0f;
            int zc = 0;
            float prev = 0f;
            for (int i = start; i < end; i++)
            {
                float s = (float)(x[i] - mean);
                x[i] = s;
                sumSq += s * s;
                float a = Mathf.Abs(s);
                if (a > peak) peak = a;
                if (i > start && (s >= 0f) != (prev >= 0f)) zc++;
                prev = s;
            }

            features.duration = activeSeconds;
            features.rms = Mathf.Sqrt((float)(sumSq / count));
            features.peak = peak;
            features.zcr = zc / (2f * activeSeconds);

            var window = new float[FftSize];
            for (int i = 0; i < FftSize; i++)
                window[i] = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * i / (FftSize - 1));

            float sumCentroid = 0f, sumCentroidSq = 0f, sumRolloff = 0f, sumFlatness = 0f;
            float low = 0f, mid = 0f, high = 0f, totalBand = 0f;
            double sumFlux = 0.0;
            float[] prevMag = null;
            int frames = 0;

            for (int offset = 0; offset + FftSize <= count; offset += FftHop)
            {
                var re = new float[FftSize];
                var im = new float[FftSize];
                for (int i = 0; i < FftSize; i++)
                    re[i] = x[start + offset + i] * window[i];
                Fft(re, im);

                var mag = new float[FftSize / 2];
                float magSum = 0f, weighted = 0f, logSum = 0f;
                for (int k = 1; k < FftSize / 2; k++)
                {
                    float m = Mathf.Sqrt(re[k] * re[k] + im[k] * im[k]);
                    mag[k] = m;
                    float hz = k * TargetRate / (float)FftSize;
                    magSum += m;
                    weighted += m * hz;
                    logSum += Mathf.Log(m + 1e-8f);
                    float p = m * m;
                    if (hz >= 100f && hz < 600f) low += p;
                    else if (hz >= 600f && hz < 2000f) mid += p;
                    else if (hz >= 2000f && hz < 6000f) high += p;
                    if (hz >= 100f && hz < 6000f) totalBand += p;
                }

                float centroid = magSum > 1e-9f ? weighted / magSum : 0f;
                sumCentroid += centroid;
                sumCentroidSq += centroid * centroid;

                float target = magSum * 0.85f;
                float acc = 0f;
                float rolloff = 0f;
                for (int k = 1; k < FftSize / 2; k++)
                {
                    acc += mag[k];
                    if (acc >= target) { rolloff = k * TargetRate / (float)FftSize; break; }
                }
                sumRolloff += rolloff;

                float arithmetic = magSum / (FftSize / 2f - 1f);
                float geometric = Mathf.Exp(logSum / (FftSize / 2f - 1f));
                sumFlatness += arithmetic > 1e-9f ? Mathf.Clamp01(geometric / arithmetic) : 0f;

                if (prevMag != null)
                {
                    double flux = 0.0;
                    for (int k = 1; k < FftSize / 2; k++)
                    {
                        float d = mag[k] - prevMag[k];
                        flux += d * d;
                    }
                    sumFlux += Math.Sqrt(flux);
                }
                prevMag = mag;
                frames++;
            }

            if (frames == 0)
            {
                error = "声音太短，无法分析。请录 2 到 3 秒。";
                return false;
            }

            features.centroid = sumCentroid / frames;
            float varCentroid = Mathf.Max(0f, sumCentroidSq / frames - features.centroid * features.centroid);
            features.centroidStd = Mathf.Sqrt(varCentroid);
            features.rolloff = sumRolloff / frames;
            features.flatness = sumFlatness / frames;
            features.flux = frames > 1 ? (float)(sumFlux / ((frames - 1) * Mathf.Sqrt(FftSize / 2f - 1f))) : 0f;
            float bands = Mathf.Max(1e-9f, totalBand);
            features.lowBand = low / bands;
            features.midBand = mid / bands;
            features.highBand = high / bands;

            EstimatePitch(x, start, count, features);
            EstimateBursts(x, start, count, features);
            if (features.lowBand + features.midBand + features.highBand < 1e-6f)
                features.midBand = 1f;

            return true;
        }

        private static float[] Resample(float[] input, int from, int to)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(input.Length * (float)to / from));
            var output = new float[n];
            float ratio = (input.Length - 1f) / Mathf.Max(1, n - 1);
            for (int i = 0; i < n; i++)
            {
                float p = i * ratio;
                int i0 = Mathf.FloorToInt(p);
                int i1 = Mathf.Min(input.Length - 1, i0 + 1);
                output[i] = Mathf.Lerp(input[i0], input[i1], p - i0);
            }
            return output;
        }

        private static bool FindActive(float[] x, out int start, out int end)
        {
            int frame = 320; // 20 ms
            int hop = 160;
            int frames = Mathf.Max(1, (x.Length - frame) / hop + 1);
            var rms = new float[frames];
            float max = 0f;
            for (int f = 0; f < frames; f++)
            {
                double sum = 0.0;
                int baseIndex = f * hop;
                for (int i = 0; i < frame && baseIndex + i < x.Length; i++)
                    sum += x[baseIndex + i] * x[baseIndex + i];
                rms[f] = Mathf.Sqrt((float)(sum / frame));
                if (rms[f] > max) max = rms[f];
            }

            float threshold = Mathf.Max(0.008f, max * 0.22f);
            int first = -1, last = -1;
            for (int f = 0; f < frames; f++)
            {
                if (rms[f] >= threshold)
                {
                    if (first < 0) first = f;
                    last = f;
                }
            }
            if (first < 0) { start = end = 0; return false; }

            int pad = TargetRate / 8;
            start = Mathf.Max(0, first * hop - pad);
            end = Mathf.Min(x.Length, (last + 1) * hop + pad);
            return end - start >= 800;
        }

        private static void EstimatePitch(float[] x, int start, int count, AcousticFeatures f)
        {
            int frame = 640;   // 40 ms
            int hop = 320;     // 20 ms
            int minLag = TargetRate / 1000; // 1000 Hz
            int maxLag = TargetRate / 80;   // 80 Hz
            int totalFrames = Mathf.Max(1, (count - frame) / hop + 1);
            var values = new float[totalFrames];
            int voiced = 0;
            double sum = 0.0, sumSq = 0.0, sumH = 0.0;
            int countPitch = 0;

            for (int off = 0; off + frame <= count; off += hop)
            {
                int b = start + off;
                double frameMean = 0.0;
                for (int i = 0; i < frame; i++) frameMean += x[b + i];
                frameMean /= frame;

                double energy = 0.0;
                for (int i = 0; i < frame; i++)
                {
                    float s = (float)(x[b + i] - frameMean);
                    energy += s * s;
                }
                if (energy < frame * 8e-5) continue;

                float best = 0f;
                int bestLag = 0;
                for (int lag = minLag; lag <= maxLag; lag++)
                {
                    double corr = 0.0;
                    for (int i = 0; i < frame - lag; i++)
                    {
                        float a = (float)(x[b + i] - frameMean);
                        float c = (float)(x[b + i + lag] - frameMean);
                        corr += a * c;
                    }
                    float normalized = (float)(corr / energy);
                    if (normalized > best)
                    {
                        best = normalized;
                        bestLag = lag;
                    }
                }

                if (best > 0.30f && bestLag > 0)
                {
                    // Prefer the shortest strong periodicity to limit octave jumps.
                    int chosen = bestLag;
                    for (int lag = minLag; lag <= bestLag; lag++)
                    {
                        double corr = 0.0;
                        for (int i = 0; i < frame - lag; i++)
                        {
                            float a = (float)(x[b + i] - frameMean);
                            float c = (float)(x[b + i + lag] - frameMean);
                            corr += a * c;
                        }
                        float normalized = (float)(corr / energy);
                        if (normalized > best * 0.92f && normalized > 0.30f)
                        {
                            chosen = lag;
                            break;
                        }
                    }
                    float pitch = TargetRate / (float)chosen;
                    values[countPitch++] = pitch;
                    sum += pitch;
                    sumSq += pitch * pitch;
                    sumH += best;
                    voiced++;
                }
            }

            if (countPitch == 0)
            {
                f.pitch = 0f;
                f.pitchStd = 0f;
                f.voicedRatio = 0f;
                f.harmonicity = 0f;
                return;
            }

            if (countPitch < values.Length) Array.Resize(ref values, countPitch);
            f.pitch = (float)(sum / countPitch);
            float variance = Mathf.Max(0f, (float)(sumSq / countPitch) - f.pitch * f.pitch);
            f.pitchStd = Mathf.Sqrt(variance);
            f.voicedRatio = voiced / (float)totalFrames;
            f.harmonicity = (float)(sumH / countPitch);
        }

        private static void EstimateBursts(float[] x, int start, int count, AcousticFeatures f)
        {
            int frame = 320;
            int hop = 160;
            int frames = Mathf.Max(1, (count - frame) / hop + 1);
            var env = new float[frames];
            float max = 0f;
            for (int k = 0; k < frames; k++)
            {
                double sum = 0.0;
                int b = start + k * hop;
                for (int i = 0; i < frame && b + i < x.Length; i++)
                    sum += x[b + i] * x[b + i];
                env[k] = Mathf.Sqrt((float)(sum / frame));
                if (env[k] > max) max = env[k];
            }
            float threshold = Mathf.Max(0.009f, max * 0.28f);
            int bursts = 0;
            int quiet = 0;
            bool above = false;
            for (int k = 0; k < frames; k++)
            {
                bool now = env[k] >= threshold;
                if (now && !above) bursts++;
                if (!now) quiet++;
                above = now;
            }
            f.burstRate = bursts / Mathf.Max(0.1f, f.duration);
            f.pauseRatio = quiet / (float)frames;
        }

        private static void Fft(float[] re, float[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j)
                {
                    float t = re[i]; re[i] = re[j]; re[j] = t;
                    t = im[i]; im[i] = im[j]; im[j] = t;
                }
            }

            for (int len = 2; len <= n; len <<= 1)
            {
                float angle = -2f * Mathf.PI / len;
                float wlenRe = Mathf.Cos(angle);
                float wlenIm = Mathf.Sin(angle);
                for (int i = 0; i < n; i += len)
                {
                    float wRe = 1f, wIm = 0f;
                    for (int j = 0; j < len / 2; j++)
                    {
                        int u = i + j;
                        int v = i + j + len / 2;
                        float vr = re[v] * wRe - im[v] * wIm;
                        float vi = re[v] * wIm + im[v] * wRe;
                        re[v] = re[u] - vr;
                        im[v] = im[u] - vi;
                        re[u] += vr;
                        im[u] += vi;
                        float nwRe = wRe * wlenRe - wIm * wlenIm;
                        wIm = wRe * wlenIm + wIm * wlenRe;
                        wRe = nwRe;
                    }
                }
            }
        }
    }
}