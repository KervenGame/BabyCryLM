using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BabyCryLM
{
    public static class BabyCryPhrasebook
    {
        private class Info
        {
            public string[] phrases;
            public string tip;
        }

        private static readonly Info[] Book =
        {
            new Info {
                phrases = new[] {
                    "肚子有点空，我想喝奶了。",
                    "我可能饿了，给我一点奶好吗？",
                    "我现在很饿，想马上喝奶。"
                },
                tip = "先看上次喂奶时间，按需喂养；不要只凭这一次判断。"
            },
            new Info {
                phrases = new[] {
                    "我有些困了，想安静地睡一会儿。",
                    "眼皮好重，我想被轻轻拍着睡。",
                    "我太困了，快帮我安静下来吧。"
                },
                tip = "调暗灯光、减少说话，试试包裹和轻拍。"
            },
            new Info {
                phrases = new[] {
                    "衣服或尿布让我有点不舒服。",
                    "帮我检查一下尿布和衣服好吗？",
                    "我身上很不舒服，快帮我看看。"
                },
                tip = "检查尿布、衣物标签、体温和睡姿。"
            },
            new Info {
                phrases = new[] {
                    "我有点不舒服，想让你检查一下。",
                    "我可能有点疼，请轻轻检查我的身体。",
                    "我很疼！请马上检查我，必要时联系医生。"
                },
                tip = "检查发热、腹胀、皮疹或受伤；持续尖锐哭闹请及时就医。"
            },
            new Info {
                phrases = new[] {
                    "我想靠近你一点。",
                    "我想要抱抱，抱紧我会安心。",
                    "我现在只想要你抱紧我！"
                },
                tip = "试试肌肤接触和轻拍，同时确认不是饿了或尿布湿了。"
            },
            new Info {
                phrases = new[] {
                    "肚子里好像有一口气。",
                    "帮我拍拍嗝吧，肚子有点胀。",
                    "我肚子胀得难受，快帮我拍嗝。"
                },
                tip = "竖抱拍嗝 5 到 10 分钟，注意口鼻不要被遮住。"
            },
            new Info {
                phrases = new[] {
                    "这里有点吵，我想安静一下。",
                    "灯光和声音让我烦躁，带我去安静的地方吧。",
                    "太多声音和光了，我想躲开！"
                },
                tip = "带到安静、光线柔和的地方，减少刺激。"
            },
            new Info {
                phrases = new[] {
                    "我还说不准，再听一次好吗？",
                    "这次听不太清，先检查尿布和姿势吧。",
                    "哭声太混了，我暂时不知道原因。"
                },
                tip = "换个姿势、检查尿布，再录一次；不要反复摇晃宝宝。"
            }
        };

        // Age priors gently shift the on-device model. They are not diagnostic.
        private static readonly float[][] AgePriors =
        {
            // hunger sleepy discomfort pain cuddle burp overstim unclear
            new[] { 1.24f, 1.10f, 1.00f, 0.98f, 0.86f, 1.18f, 0.90f, 0.92f },
            new[] { 1.12f, 1.08f, 1.04f, 0.98f, 0.98f, 1.08f, 0.96f, 0.96f },
            new[] { 1.00f, 1.02f, 1.05f, 1.00f, 1.08f, 0.94f, 1.06f, 1.00f },
            new[] { 0.94f, 0.90f, 1.06f, 1.00f, 1.12f, 0.78f, 1.10f, 1.02f }
        };

        public static BabyCryResult Build(float[] probabilities, AcousticFeatures f, int ageGroup, string engine)
        {
            int n = BabyCryIntents.Ids.Length;
            float[] adjusted = new float[n];
            ageGroup = Mathf.Clamp(ageGroup, 0, AgePriors.Length - 1);
            float sum = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = i < probabilities.Length ? Mathf.Max(0f, probabilities[i]) : 0f;
                adjusted[i] = p * AgePriors[ageGroup][i];
                sum += adjusted[i];
            }
            if (sum < 1e-8f)
            {
                for (int i = 0; i < n; i++) adjusted[i] = 1f / n;
            }
            else
            {
                for (int i = 0; i < n; i++) adjusted[i] /= sum;
            }

            int best = 0;
            for (int i = 1; i < n; i++)
                if (adjusted[i] > adjusted[best]) best = i;

            float arousal = f.Arousal();
            int intensity = arousal < 0.38f ? 0 : (arousal < 0.67f ? 1 : 2);
            bool uncertain = best == BabyCryIntents.Index("unclear") || adjusted[best] < 0.43f;
            string intentId = uncertain ? "unclear" : BabyCryIntents.Ids[best];
            int infoIndex = BabyCryIntents.Index(intentId);
            int phraseIndex = Mathf.Abs(Hash(f) + intentId.GetHashCode()) % 3;
            if (uncertain && adjusted[best] < 0.28f) phraseIndex = 0;

            var result = BabyCryResult.CreateEmpty();
            result.intent = intentId;
            result.label = BabyCryIntents.Label(intentId);
            result.glyph = BabyCryIntents.Glyph(intentId);
            result.phrase = Book[infoIndex].phrases[intensity];
            if (intensity == 0 && phraseIndex == 2) result.phrase = Book[infoIndex].phrases[1];
            if (intensity == 2 && phraseIndex == 0) result.phrase = Book[infoIndex].phrases[1];
            result.tip = Book[infoIndex].tip;
            result.confidence = adjusted[best];
            result.arousal = arousal;
            result.intensity = intensity;
            result.uncertain = uncertain;
            result.urgent = intentId == "pain" && (adjusted[best] > 0.34f || (adjusted[best] > 0.20f && intensity == 2));
            result.cues = ComposeCues(f, uncertain);
            result.engine = string.IsNullOrEmpty(engine) ? "babycrylm-edge" : engine;

            var order = new List<int>();
            for (int i = 0; i < n; i++) order.Add(i);
            order.Sort((a, b) => adjusted[b].CompareTo(adjusted[a]));
            for (int i = 0; i < Mathf.Min(3, order.Count); i++)
            {
                int idx = order[i];
                result.top3.Add(new CryCandidate
                {
                    intent = BabyCryIntents.Ids[idx],
                    label = BabyCryIntents.Labels[idx],
                    probability = adjusted[idx]
                });
            }
            return result;
        }

        private static int Hash(AcousticFeatures f)
        {
            unchecked
            {
                int h = 17;
                h = h * 31 + Mathf.RoundToInt(f.pitch * 7f);
                h = h * 31 + Mathf.RoundToInt(f.rms * 1000f);
                h = h * 31 + Mathf.RoundToInt(f.burstRate * 100f);
                h = h * 31 + Mathf.RoundToInt(f.centroid);
                return h == int.MinValue ? 0 : Math.Abs(h);
            }
        }

        private static string ComposeCues(AcousticFeatures f, bool uncertain)
        {
            var cues = new List<string>();
            if (uncertain) cues.Add("信号不够稳定");
            if (f.burstRate >= 0.95f) cues.Add("一阵一阵、节奏明显");
            else if (f.duration < 0.85f) cues.Add("哭声较短");
            if (f.pauseRatio >= 0.43f) cues.Add("中间停顿较多");
            if (f.pitch >= 610f) cues.Add("音调偏高且尖");
            else if (f.pitch > 40f && f.pitch <= 325f) cues.Add("音调偏低");
            if (f.rms >= 0.12f) cues.Add("声音很有力");
            else if (f.rms > 0f && f.rms <= 0.035f) cues.Add("声音较轻");
            if (f.flatness >= 0.24f) cues.Add("混有呼吸或杂音");
            if (f.centroid >= 2500f) cues.Add("高频成分多");
            if (cues.Count == 0) cues.Add("声纹比较平稳");

            int take = Mathf.Min(4, cues.Count);
            var sb = new StringBuilder();
            for (int i = 0; i < take; i++)
            {
                if (i > 0) sb.Append(" · ");
                sb.Append(cues[i]);
            }
            return sb.ToString();
        }

        public static string IntensityLabel(int intensity)
        {
            return intensity <= 0 ? "轻声" : (intensity == 1 ? "明显" : "强烈");
        }
    }
}