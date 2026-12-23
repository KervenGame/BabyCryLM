using System;
using System.Collections;
using UnityEngine;

namespace BabyCryLM
{
    public class BabyCryRecorder : MonoBehaviour
    {
        public bool IsRecording { get; private set; }
        public float Level { get; private set; }
        public string MicrophoneName { get; private set; }

        private bool _cancel;
        private AudioClip _liveClip;

        public void Cancel()
        {
            _cancel = true;
        }

        public IEnumerator Record(float seconds, Action<AudioClip, string> completed)
        {
            IsRecording = true;
            _cancel = false;
            Level = 0f;

#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
            }
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                IsRecording = false;
                completed(null, "需要麦克风权限才能听见宝宝。请在系统设置中允许录音。");
                yield break;
            }
#endif

            if (Microphone.devices == null || Microphone.devices.Length == 0)
            {
                IsRecording = false;
                completed(null, "没有找到麦克风。请检查设备后再试。");
                yield break;
            }

            MicrophoneName = Microphone.devices[0];
            int rate = 44100;
            int length = Mathf.CeilToInt(seconds) + 1;
            _liveClip = Microphone.Start(MicrophoneName, false, length, rate);
            if (_liveClip == null)
            {
                IsRecording = false;
                completed(null, "麦克风启动失败。请检查权限后重试。");
                yield break;
            }

            float readyDeadline = Time.realtimeSinceStartup + 2f;
            while (Microphone.GetPosition(MicrophoneName) <= 0 && Time.realtimeSinceStartup < readyDeadline)
                yield return null;
            if (Microphone.GetPosition(MicrophoneName) <= 0)
            {
                Microphone.End(MicrophoneName);
                IsRecording = false;
                completed(null, "麦克风没有返回声音，请重新打开应用再试。");
                yield break;
            }

            float endAt = Time.realtimeSinceStartup + seconds;
            var buf = new float[1024];
            while (Time.realtimeSinceStartup < endAt && !_cancel)
            {
                int pos = Microphone.GetPosition(MicrophoneName);
                int offset = Mathf.Max(0, pos - buf.Length);
                if (pos > 0 && _liveClip.GetData(buf, offset))
                {
                    double sum = 0.0;
                    for (int i = 0; i < buf.Length; i++) sum += buf[i] * buf[i];
                    float rms = Mathf.Sqrt((float)(sum / buf.Length));
                    Level = Mathf.Clamp01(rms * 7.5f);
                }
                yield return null;
            }

            int recorded = Mathf.Min(Microphone.GetPosition(MicrophoneName) - 64, _liveClip.samples);
            Microphone.End(MicrophoneName);
            IsRecording = false;
            Level = 0f;

            if (_cancel)
            {
                _cancel = false;
                completed(null, null);
                yield break;
            }
            if (recorded < rate / 3)
            {
                completed(null, "录音太短了，请保持 2 到 3 秒。");
                yield break;
            }

            var all = new float[_liveClip.samples];
            _liveClip.GetData(all, 0);
            var trimmed = new float[recorded];
            Array.Copy(all, trimmed, recorded);
            var clip = AudioClip.Create("BabyCryLM_recording", recorded, 1, rate, false);
            clip.SetData(trimmed, 0);
            completed(clip, null);
        }
    }
}