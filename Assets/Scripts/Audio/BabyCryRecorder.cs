using System;
using System.Collections;
using UnityEngine;

namespace BabyCryLM
{
    /// <summary>
    /// Wraps Unity's Microphone API with explicit start/stop control so the UI can
    /// offer either a fixed tap-to-record window or press-and-hold recording.
    /// </summary>
    public class BabyCryRecorder : MonoBehaviour
    {
        public const float MinSeconds = 0.45f;
        private const int SampleRate = 44100;

        public bool IsRecording { get; private set; }
        public bool IsStarting { get; private set; }
        public float Elapsed { get; private set; }
        public float Level { get; private set; }
        public string MicrophoneName { get; private set; }
        public string Status { get; private set; }

        private bool _cancel;
        private bool _stopRequested;
        private AudioClip _liveClip;

        /// <summary>Stop and throw the captured audio away.</summary>
        public void Cancel()
        {
            _cancel = true;
            _stopRequested = true;
        }

        /// <summary>Finish gracefully and keep the audio captured so far.</summary>
        public void Stop()
        {
            if (IsRecording) _stopRequested = true;
        }

        public IEnumerator Record(float maxSeconds, Action<AudioClip, string> completed)
        {
            maxSeconds = Mathf.Clamp(maxSeconds, 1f, 12f);
            IsRecording = true;
            IsStarting = true;
            _cancel = false;
            _stopRequested = false;
            Level = 0f;
            Elapsed = 0f;
            Status = "正在启动麦克风…";

#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                Status = "请允许麦克风权限…";
                yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
            }
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                Finish();
                completed(null, "需要麦克风权限才能听见宝宝。请在系统设置中允许录音。");
                yield break;
            }
#endif

            if (_cancel)
            {
                Finish();
                completed(null, null);
                yield break;
            }

            if (Microphone.devices == null || Microphone.devices.Length == 0)
            {
                Finish();
                completed(null, "没有找到麦克风。请检查设备后再试。");
                yield break;
            }

            MicrophoneName = Microphone.devices[0];
            int length = Mathf.CeilToInt(maxSeconds) + 1;
            _liveClip = Microphone.Start(MicrophoneName, false, length, SampleRate);
            if (_liveClip == null)
            {
                Finish();
                completed(null, "麦克风启动失败。请检查权限后重试。");
                yield break;
            }
            Status = "正在连接麦克风…";

            float readyDeadline = Time.realtimeSinceStartup + 2.5f;
            while (Microphone.GetPosition(MicrophoneName) <= 0 && Time.realtimeSinceStartup < readyDeadline)
            {
                if (_cancel)
                {
                    Microphone.End(MicrophoneName);
                    Finish();
                    completed(null, null);
                    yield break;
                }
                yield return null;
            }
            if (Microphone.GetPosition(MicrophoneName) <= 0)
            {
                Microphone.End(MicrophoneName);
                Finish();
                completed(null, "麦克风没有返回声音，请重新打开应用再试。");
                yield break;
            }

            IsStarting = false;
            Status = "录音中";
            float startedAt = Time.realtimeSinceStartup;
            var buf = new float[1024];
            while (!_cancel && !_stopRequested)
            {
                Elapsed = Time.realtimeSinceStartup - startedAt;
                if (Elapsed >= maxSeconds) break;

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
            Elapsed = Mathf.Min(maxSeconds, Time.realtimeSinceStartup - startedAt);

            int recorded = Mathf.Min(Microphone.GetPosition(MicrophoneName) - 64, _liveClip.samples);
            Microphone.End(MicrophoneName);
            Finish();

            if (_cancel)
            {
                _cancel = false;
                completed(null, null);
                yield break;
            }
            if (recorded < Mathf.CeilToInt(SampleRate * MinSeconds))
            {
                completed(null, "录音太短了，请连续录 2 到 3 秒。");
                yield break;
            }

            var all = new float[_liveClip.samples];
            _liveClip.GetData(all, 0);
            var trimmed = new float[recorded];
            Array.Copy(all, trimmed, recorded);
            var clip = AudioClip.Create("BabyCryLM_recording", recorded, 1, SampleRate, false);
            clip.SetData(trimmed, 0);
            completed(clip, null);
        }

        private void Finish()
        {
            IsRecording = false;
            IsStarting = false;
            Level = 0f;
            Status = null;
        }

        private void OnDestroy()
        {
            if (!string.IsNullOrEmpty(MicrophoneName) && Microphone.IsRecording(MicrophoneName))
                Microphone.End(MicrophoneName);
        }
    }
}
