using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace BabyCryLM
{
    [Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    public class ChatRequest
    {
        public string model;
        public float temperature;
        public ChatMessage[] messages;
    }

    [Serializable]
    public class ChatChoice
    {
        public ChatMessage message;
    }

    [Serializable]
    public class ChatResponse
    {
        public ChatChoice[] choices;
    }

    [Serializable]
    public class Narration
    {
        public string phrase;
        public string tip;
    }

    /// <summary>
    /// Optional cloud polish. Only a short acoustic summary is sent, never the recording.
    /// The API key is supplied by the user and stored in local PlayerPrefs for this prototype.
    /// </summary>
    public class RemoteNarrator
    {
        public IEnumerator Enhance(BabyCryResult local, AcousticFeatures f, Action<BabyCryResult, string> done)
        {
            if (!SettingsStore.CanUseCloud || local == null)
            {
                done(local, null);
                yield break;
            }

            string prompt =
                "你是 BabyCryLM 的措辞助手，不是医生。下面是一段婴儿哭声的本地声学分析结果。" +
                "请把判断改写成一句温柔、简短、不制造恐慌的中文第一人称话语，并给一个可执行的照护提示。" +
                "必须明确这是可能性，不能诊断疾病；若涉及疼痛，提醒必要时就医。" +
                "只返回 JSON：{\"phrase\":\"...\",\"tip\":\"...\"}。\n" +
                "本地判断：" + local.label + "；置信度：" + Mathf.RoundToInt(local.confidence * 100) + "%；" +
                "强度：" + BabyCryPhrasebook.IntensityLabel(local.intensity) + "；" +
                "特征：时长 " + f.duration.ToString("0.0") + " 秒，RMS " + f.rms.ToString("0.000") +
                "，基频 " + f.pitch.ToString("0") + " Hz，爆发率 " + f.burstRate.ToString("0.0") +
                " 次/秒，停顿比 " + f.pauseRatio.ToString("0.00") + "，频谱质心 " + f.centroid.ToString("0") + " Hz。";

            var request = new ChatRequest
            {
                model = SettingsStore.Model,
                temperature = 0.35f,
                messages = new[]
                {
                    new ChatMessage { role = "system", content = "你只输出合法 JSON，不输出 Markdown。" },
                    new ChatMessage { role = "user", content = prompt }
                }
            };

            byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(request));
            using (var web = new UnityWebRequest(SettingsStore.Endpoint, "POST"))
            {
                web.uploadHandler = new UploadHandlerRaw(body);
                web.downloadHandler = new DownloadHandlerBuffer();
                web.timeout = 18;
                web.SetRequestHeader("Content-Type", "application/json");
                web.SetRequestHeader("Authorization", "Bearer " + SettingsStore.ApiKey);
                yield return web.SendWebRequest();

                if (web.result != UnityWebRequest.Result.Success)
                {
                    done(local, "云端润色失败（" + web.responseCode + "），已保留离线结果。");
                    yield break;
                }

                try
                {
                    var reply = JsonUtility.FromJson<ChatResponse>(web.downloadHandler.text);
                    if (reply == null || reply.choices == null || reply.choices.Length == 0 ||
                        reply.choices[0].message == null)
                        throw new Exception("empty response");

                    string content = reply.choices[0].message.content ?? "";
                    int a = content.IndexOf('{');
                    int b = content.LastIndexOf('}');
                    if (a < 0 || b <= a) throw new Exception("no JSON object");

                    var narration = JsonUtility.FromJson<Narration>(content.Substring(a, b - a + 1));
                    if (narration == null || string.IsNullOrWhiteSpace(narration.phrase))
                        throw new Exception("no phrase");

                    var enriched = local;
                    enriched.phrase = Clean(narration.phrase, 70);
                    if (!string.IsNullOrWhiteSpace(narration.tip))
                        enriched.tip = Clean(narration.tip, 140);
                    enriched.engine = "babycrylm-cloud";
                    done(enriched, null);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("Cloud narration parse failed: " + ex.Message);
                    done(local, "云端返回格式不正确，已保留离线结果。");
                }
            }
        }

        private static string Clean(string s, int max)
        {
            s = s.Replace("\r", " ").Replace("\n", " ").Replace("<", "").Replace(">", "").Trim();
            if (s.Length > max) s = s.Substring(0, max);
            return s;
        }
    }
}