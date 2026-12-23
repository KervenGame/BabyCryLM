using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BabyCryLM
{
    public partial class BabyCryLMApp : MonoBehaviour
    {
        private enum Mode { Idle, Listening, Analyzing, Result }

        private Canvas _canvas;
        private RectTransform _safe;
        private BabyCryRecorder _recorder;
        private RemoteNarrator _narrator;

        private Mode _mode = Mode.Idle;
        private BabyCryResult _lastResult;
        private AcousticFeatures _lastFeatures;
        private float _recordEndsAt;
        private float _phase;
        private float[] _barHeights;
        private Coroutine _toastRoutine;

        private RectTransform _homePage;
        private RectTransform _historyPage;
        private RectTransform _historyContent;
        private GameObject _settingsOverlay;

        private Text _statusText;
        private Text _orbLabel;
        private Text _countdownText;
        private Text _ageChipText;
        private Image _orbImage;
        private Image _orbRing;
        private Image _orbHalo;
        private RectTransform _orbRoot;
        private Button _demoButton;
        private List<RectTransform> _bars = new List<RectTransform>();

        private GameObject _emptyGroup;
        private GameObject _resultGroup;
        private GameObject _urgentBanner;
        private Image _glyphBadge;
        private Text _glyphText;
        private Text _resultLabel;
        private Text _resultPhrase;
        private Text _resultMeta;
        private Text _resultCues;
        private Text _resultTip;
        private Text _feedbackNote;
        private Button _likeButton;
        private Button _dislikeButton;
        private Image _navHomeBg;
        private Image _navHistoryBg;
        private Text _navHomeText;
        private Text _navHistoryText;
        private Text _historySummary;

        private Text _toastText;
        private CanvasGroup _toastGroup;
        private Text _cloudToggleText;
        private Button[] _ageButtons;
        private Text[] _ageButtonLabels;
        private InputField _endpointInput;
        private InputField _modelInput;
        private InputField _keyInput;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            UiTheme.Init();
            BabyCryClassifier.Load();
            HistoryStore.Items.ToString();
            _recorder = gameObject.AddComponent<BabyCryRecorder>();
            _narrator = new RemoteNarrator();
            BuildUi();
            SetMode(Mode.Idle);
            RefreshHistorySummary();
        }

        private void Update()
        {
            _phase += Time.unscaledDeltaTime * 2.2f;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_settingsOverlay != null && _settingsOverlay.activeSelf) CloseSettings();
                else if (_historyPage != null && _historyPage.gameObject.activeSelf) ShowPage(false);
            }

            if (_mode == Mode.Listening)
            {
                float remain = Mathf.Max(0f, _recordEndsAt - Time.realtimeSinceStartup);
                if (_countdownText != null) _countdownText.text = "还剩 " + Mathf.CeilToInt(remain) + " 秒";
            }

            AnimateOrb();
        }

        private void AnimateOrb()
        {
            if (_orbRoot == null) return;
            float dt = Time.unscaledDeltaTime;
            float level = _mode == Mode.Listening ? Mathf.Max(0.04f, _recorder.Level) : 0f;
            float pulse = 0.5f + 0.5f * Mathf.Sin(_phase);
            _orbRoot.localScale = Vector3.one * (1f + (_mode == Mode.Listening ? level * 0.035f : 0.008f * pulse));
            if (_orbRing != null)
            {
                _orbRing.transform.localScale = Vector3.one * (1f + 0.025f * pulse + level * 0.03f);
                var c = _orbRing.color;
                c.a = _mode == Mode.Analyzing ? 0.25f + 0.35f * pulse : 0.28f + 0.1f * pulse;
                _orbRing.color = c;
            }
            if (_orbHalo != null)
            {
                var c = _orbHalo.color;
                c.a = _mode == Mode.Listening ? 0.18f + level * 0.30f : (_mode == Mode.Analyzing ? 0.26f : 0.14f);
                _orbHalo.color = c;
            }

            for (int i = 0; i < _bars.Count; i++)
            {
                float idle = 0.16f + 0.10f * Mathf.Sin(_phase * 1.6f + i * 0.63f);
                float active = 0.12f + 0.88f * Mathf.Abs(Mathf.Sin(_phase * 2.1f + i * 0.47f));
                float target = _mode == Mode.Listening
                    ? Mathf.Clamp01(active * (0.35f + _recorder.Level * 1.7f))
                    : (_mode == Mode.Analyzing ? 0.20f + 0.16f * Mathf.Sin(_phase * 3f + i) : idle);
                _barHeights[i] = Mathf.Lerp(_barHeights[i], target, Mathf.Clamp01(dt * 12f));
                float h = Mathf.Lerp(14f, 92f, _barHeights[i]);
                _bars[i].sizeDelta = new Vector2(10f, h);
                var img = _bars[i].GetComponent<Image>();
                if (img != null)
                    img.color = _mode == Mode.Listening ? UiTheme.AccentDeep : UiTheme.Alpha(UiTheme.Ink, 0.48f);
            }
        }

        private void SetMode(Mode mode)
        {
            _mode = mode;
            if (_orbImage == null) return;
            switch (mode)
            {
                case Mode.Idle:
                    _orbImage.color = UiTheme.Accent;
                    _orbLabel.text = "轻触\n开始倾听";
                    _statusText.text = "录 6 秒，我会把哭声翻译成一句人话";
                    _countdownText.text = "";
                    break;
                case Mode.Listening:
                    _orbImage.color = UiTheme.AccentDeep;
                    _orbLabel.text = "正在\n听…";
                    _statusText.text = "保持安静，把手机靠近宝宝";
                    break;
                case Mode.Analyzing:
                    _orbImage.color = UiTheme.MintDeep;
                    _orbLabel.text = "分析\n声纹";
                    _statusText.text = "正在离线提取节奏、音调和频谱";
                    _countdownText.text = "";
                    break;
                case Mode.Result:
                    _orbImage.color = UiTheme.Accent;
                    _orbLabel.text = "再听\n一次";
                    _statusText.text = "结果只是可能性，请结合宝宝状态判断";
                    _countdownText.text = "";
                    break;
            }
            if (_demoButton != null) _demoButton.interactable = mode != Mode.Analyzing && mode != Mode.Listening;
        }

        public void OnOrbPressed()
        {
            if (_mode == Mode.Listening)
            {
                if (_recorder != null) _recorder.Cancel();
                return;
            }
            if (_mode == Mode.Analyzing) return;
            StartCoroutine(RecordRoutine());
        }

        private IEnumerator RecordRoutine()
        {
            int age = SettingsStore.AgeGroup;
            if (_ageChipText != null) _ageChipText.text = "宝宝 " + SettingsStore.AgeLabels[age];
            SetMode(Mode.Listening);
            _recordEndsAt = Time.realtimeSinceStartup + 6f;

            AudioClip clip = null;
            string error = null;
            yield return _recorder.Record(6f, delegate(AudioClip c, string e) { clip = c; error = e; });

            if (!string.IsNullOrEmpty(error))
            {
                SetMode(Mode.Idle);
                ShowToast(error);
                yield break;
            }
            if (clip == null)
            {
                SetMode(_lastResult == null ? Mode.Idle : Mode.Result);
                yield break;
            }

            SetMode(Mode.Analyzing);
            yield return new WaitForSecondsRealtime(0.18f);
            yield return StartCoroutine(AnalyzeClip(clip, false));
        }

        public void OnDemoPressed()
        {
            if (_mode == Mode.Analyzing || _mode == Mode.Listening) return;
            StartCoroutine(DemoRoutine());
        }

        private IEnumerator DemoRoutine()
        {
            SetMode(Mode.Analyzing);
            yield return new WaitForSecondsRealtime(0.25f);
            var clip = BabyCryDemoGenerator.Create();
            yield return StartCoroutine(AnalyzeClip(clip, true));
        }

        private IEnumerator AnalyzeClip(AudioClip clip, bool demo)
        {
            float[] samples = null;
            if (clip != null)
            {
                samples = new float[clip.samples * clip.channels];
                clip.GetData(samples, 0);
            }
            int rate = clip != null ? clip.frequency : BabyCryAnalyzer.TargetRate;
            if (clip != null) Destroy(clip);

            yield return null;
            AcousticFeatures f;
            string error;
            if (!BabyCryAnalyzer.TryAnalyze(samples, rate, out f, out error))
            {
                SetMode(_lastResult == null ? Mode.Idle : Mode.Result);
                ShowToast(error);
                yield break;
            }

            float[] probs = BabyCryClassifier.Predict(f);
            string engine = BabyCryClassifier.IsLoaded ? "babycrylm-edge" : "babycrylm-fallback";
            var result = BabyCryPhrasebook.Build(probs, f, SettingsStore.AgeGroup, engine);
            if (demo) result.engine = engine;
            _lastFeatures = f;
            _lastResult = result;
            HistoryStore.Add(result);
            DisplayResult(result);
            SetMode(Mode.Result);
            RefreshHistorySummary();

            if (SettingsStore.CanUseCloud)
            {
                StartCoroutine(EnhanceInCloud(result, f));
            }
        }

        private IEnumerator EnhanceInCloud(BabyCryResult local, AcousticFeatures f)
        {
            if (_statusText != null) _statusText.text = "云端正在润色这一句话…";
            BabyCryResult enriched = local;
            string error = null;
            yield return _narrator.Enhance(local, f, delegate(BabyCryResult r, string e) { enriched = r; error = e; });
            if (error != null) ShowToast(error);
            if (enriched != null && _lastResult != null && enriched.id == _lastResult.id && enriched.engine == "babycrylm-cloud")
            {
                HistoryStore.Replace(enriched);
                _lastResult = enriched;
                DisplayResult(enriched);
            }
            if (_statusText != null) _statusText.text = "结果只是可能性，请结合宝宝状态判断";
        }

        public void OnFeedback(bool positive)
        {
            if (_lastResult == null) return;
            _lastResult.feedback = positive ? 1 : -1;
            HistoryStore.SetFeedback(_lastResult.id, _lastResult.feedback);
            if (_feedbackNote != null)
                _feedbackNote.text = positive ? "谢谢你，已记在本机。" : "收到，已记在本机，不会上传。";
            UpdateFeedbackButtons(_lastResult.feedback);
            RefreshHistorySummary();
        }

        private void UpdateFeedbackButtons(int feedback)
        {
            if (_likeButton == null || _dislikeButton == null) return;
            var likeImage = _likeButton.GetComponent<Image>();
            var dislikeImage = _dislikeButton.GetComponent<Image>();
            likeImage.color = feedback > 0 ? UiTheme.MintDeep : UiTheme.Card;
            dislikeImage.color = feedback < 0 ? UiTheme.AccentDeep : UiTheme.Card;
        }

        public void ShowPage(bool history)
        {
            _homePage.gameObject.SetActive(!history);
            _historyPage.gameObject.SetActive(history);
            _navHomeBg.color = history ? UiTheme.Card : UiTheme.Accent;
            _navHistoryBg.color = history ? UiTheme.Accent : UiTheme.Card;
            _navHomeText.color = history ? UiTheme.InkDim : UiTheme.Hex("#2B1B0D");
            _navHistoryText.color = history ? UiTheme.Hex("#2B1B0D") : UiTheme.InkDim;
            if (history) RefreshHistory();
        }

        private void ShowToast(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            if (_toastRoutine != null) StopCoroutine(_toastRoutine);
            _toastRoutine = StartCoroutine(ToastRoutine(message));
        }

        private IEnumerator ToastRoutine(string message)
        {
            _toastText.text = message;
            _toastGroup.alpha = 0f;
            for (float t = 0f; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                _toastGroup.alpha = Mathf.Clamp01(t / 0.18f);
                yield return null;
            }
            _toastGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.6f);
            for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
            {
                _toastGroup.alpha = 1f - Mathf.Clamp01(t / 0.25f);
                yield return null;
            }
            _toastGroup.alpha = 0f;
            _toastRoutine = null;
        }

        private void OnDestroy()
        {
            if (_recorder != null && _recorder.IsRecording) _recorder.Cancel();
        }
    }
}