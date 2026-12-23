using UnityEngine;
using UnityEngine.UI;

namespace BabyCryLM
{
    public partial class BabyCryLMApp
    {
        private void BuildSettings()
        {
            var overlay = Ui.Rect("SettingsOverlay", _canvas.transform);
            Ui.Stretch(overlay);
            var dim = overlay.gameObject.AddComponent<Image>();
            dim.color = new Color(0.01f, 0.02f, 0.04f, 0.82f);
            dim.raycastTarget = true;
            var dimButton = overlay.gameObject.AddComponent<Button>();
            dimButton.targetGraphic = dim;
            dimButton.transition = Selectable.Transition.None;
            dimButton.onClick.AddListener(CloseSettings);

            var panel = Ui.Panel(overlay, UiTheme.Hex("#111D2D"), true);
            var pr = panel.rectTransform;
            pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f);
            pr.pivot = new Vector2(0.5f, 0.5f);
            pr.anchoredPosition = Vector2.zero;
#if BABYCRYLM_PLAY_STORE
            pr.sizeDelta = new Vector2(966f, 1280f);
#else
            pr.sizeDelta = new Vector2(966f, 1560f);
#endif

            var title = Ui.Text("Title", pr, "设置与隐私", 42, UiTheme.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            var tr = title.rectTransform;
            tr.anchorMin = new Vector2(0f, 1f);
            tr.anchorMax = new Vector2(1f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.offsetMin = new Vector2(42f, -84f);
            tr.offsetMax = new Vector2(-180f, -30f);

            var closeTop = Ui.TextButton(pr, "关闭", UiTheme.InkDim, 22);
            var ctr = closeTop.GetComponent<RectTransform>();
            ctr.anchorMin = new Vector2(1f, 1f);
            ctr.anchorMax = new Vector2(1f, 1f);
            ctr.pivot = new Vector2(1f, 1f);
            ctr.anchoredPosition = new Vector2(-34f, -30f);
            ctr.sizeDelta = new Vector2(112f, 52f);
            closeTop.onClick.AddListener(CloseSettings);

            RectTransform content;
            var scroll = Ui.Scroll(pr, out content);
            var srt = (RectTransform)scroll.transform;
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = new Vector2(0f, 24f);
            srt.offsetMax = new Vector2(0f, -98f);
            Ui.Vertical(content.gameObject, 12f, new RectOffset(42, 42, 12, 46), TextAnchor.UpperLeft);

            AddLabel(content, "宝宝月龄", 30, UiTheme.Ink, FontStyle.Bold);
            var hint = AddLabel(content, "月龄只用于轻微调整先验，不会替代观察。", 21, UiTheme.Muted);
            Ui.Size(hint.gameObject, 32f);

            var ageRow = Ui.Rect("AgeRow", content);
            Ui.Size(ageRow.gameObject, 70f);
            var h = ageRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 10f;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = false;
            _ageButtons = new Button[4];
            _ageButtonLabels = new Text[4];
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var b = Ui.Button(ageRow, SettingsStore.AgeLabels[i], UiTheme.Card, UiTheme.InkDim, 20);
                Ui.Size(b.gameObject, 64f, 200f);
                b.onClick.AddListener(delegate { SelectAge(idx); });
                _ageButtons[i] = b;
                _ageButtonLabels[i] = b.GetComponentInChildren<Text>();
            }

            Ui.Spacer(content, 4f);
            AddLabel(content, "录音方式", 30, UiTheme.Ink, FontStyle.Bold);
            var modeHint = AddLabel(content, "点按：录满固定时长自动结束。按住：松手时结束。", 21, UiTheme.Muted);
            Ui.Size(modeHint.gameObject, 34f);

            var modeRow = Ui.Rect("RecordModeRow", content);
            Ui.Size(modeRow.gameObject, 66f);
            var modeLayout = modeRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            modeLayout.spacing = 10f;
            modeLayout.childAlignment = TextAnchor.MiddleCenter;
            modeLayout.childControlWidth = true;
            modeLayout.childControlHeight = true;
            modeLayout.childForceExpandWidth = true;
            modeLayout.childForceExpandHeight = false;
            string[] modeNames = { "点按 · 固定时长", "按住 · 松手结束" };
            _recordModeButtons = new Button[modeNames.Length];
            _recordModeLabels = new Text[modeNames.Length];
            for (int i = 0; i < modeNames.Length; i++)
            {
                int idx = i;
                var b = Ui.Button(modeRow, modeNames[i], UiTheme.Card, UiTheme.InkDim, 20);
                Ui.Size(b.gameObject, 62f);
                b.onClick.AddListener(delegate { SelectRecordMode(idx == 1); });
                _recordModeButtons[i] = b;
                _recordModeLabels[i] = b.GetComponentInChildren<Text>();
            }

            AddLabel(content, "固定时长", 26, UiTheme.Ink, FontStyle.Bold);
            var durationHint = AddLabel(content, "点按模式的录音长度，也是按住模式的最长时间。", 21, UiTheme.Muted);
            Ui.Size(durationHint.gameObject, 30f);

            var durationRow = Ui.Rect("RecordDurationRow", content);
            Ui.Size(durationRow.gameObject, 62f);
            var durationLayout = durationRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            durationLayout.spacing = 8f;
            durationLayout.childAlignment = TextAnchor.MiddleCenter;
            durationLayout.childControlWidth = true;
            durationLayout.childControlHeight = true;
            durationLayout.childForceExpandWidth = true;
            durationLayout.childForceExpandHeight = false;
            _durationButtons = new Button[SettingsStore.RecordSecondOptions.Length];
            _durationLabels = new Text[SettingsStore.RecordSecondOptions.Length];
            for (int i = 0; i < SettingsStore.RecordSecondOptions.Length; i++)
            {
                int seconds = SettingsStore.RecordSecondOptions[i];
                var b = Ui.Button(durationRow, seconds + " 秒", UiTheme.Card, UiTheme.InkDim, 20);
                Ui.Size(b.gameObject, 58f);
                b.onClick.AddListener(delegate { SelectRecordSeconds(seconds); });
                _durationButtons[i] = b;
                _durationLabels[i] = b.GetComponentInChildren<Text>();
            }

            Ui.Spacer(content, 10f);
#if BABYCRYLM_PLAY_STORE
            AddLabel(content, "完全离线", 30, UiTheme.Ink, FontStyle.Bold);
            var offline = Ui.Panel(content, UiTheme.Alpha(UiTheme.MintDeep, 0.16f), false);
            Ui.Size(offline.gameObject, 150f);
            var offlineText = Ui.Text("Text", offline.transform,
                "Google Play 版本不包含云端润色，也不会发起任何网络请求。\n录音只在内存中分析，分析后立即丢弃。",
                22, UiTheme.Mint, TextAnchor.MiddleLeft);
            Ui.Stretch((RectTransform)offlineText.transform, 24f, 16f, 24f, 16f);
#else
            AddLabel(content, "云端润色（可选）", 30, UiTheme.Ink, FontStyle.Bold);
            var cloudHint = AddLabel(content,
                "默认完全离线。开启后只发送声学摘要与本地判断，不发送录音。\n需要 OpenAI 兼容的 Chat Completions 接口。",
                21, UiTheme.Muted);
            Ui.Size(cloudHint.gameObject, 72f);

            var cloudToggle = Ui.Button(content, "云端润色：关闭", UiTheme.Card, UiTheme.Ink, 24);
            Ui.Size(cloudToggle.gameObject, 66f);
            _cloudToggleText = cloudToggle.GetComponentInChildren<Text>();
            cloudToggle.onClick.AddListener(ToggleCloud);

            AddLabel(content, "Endpoint", 21, UiTheme.Muted);
            _endpointInput = Ui.Input(content, "https://…/v1/chat/completions", SettingsStore.Endpoint, false);
            Ui.Size(_endpointInput.gameObject, 76f);

            AddLabel(content, "Model", 21, UiTheme.Muted);
            _modelInput = Ui.Input(content, "gpt-4o-mini", SettingsStore.Model, false);
            Ui.Size(_modelInput.gameObject, 76f);

            AddLabel(content, "API Key", 21, UiTheme.Muted);
            _keyInput = Ui.Input(content, "只在个人测试中使用", SettingsStore.ApiKey, true);
            Ui.Size(_keyInput.gameObject, 76f);

            var warning = Ui.Panel(content, UiTheme.Alpha(UiTheme.Accent, 0.10f), false);
            Ui.Size(warning.gameObject, 124f);
            var warn = Ui.Text("Text", warning.transform,
                "不要把带密钥的安装包公开分发。正式上线时，请把请求放到自己的后端，手机端只持有短期令牌。",
                21, UiTheme.Accent, TextAnchor.MiddleLeft);
            Ui.Stretch((RectTransform)warn.transform, 24f, 12f, 24f, 12f);
#endif

            Ui.Spacer(content, 8f);
            AddLabel(content, "本地数据", 28, UiTheme.Ink, FontStyle.Bold);
            var privacy = Ui.Panel(content, UiTheme.Card, false);
            Ui.Size(privacy.gameObject, 190f);
            var ptext = Ui.Text("Text", privacy.transform,
                "录音只在本机内存中分析，分析后立即丢弃。\n历史记录只保存翻译文字、置信度和你点的反馈。\n没有任何训练数据会自动上传。",
                22, UiTheme.InkDim, TextAnchor.MiddleLeft);
            Ui.Stretch((RectTransform)ptext.transform, 24f, 18f, 24f, 18f);

            var policy = Ui.Button(content, "打开在线隐私政策", UiTheme.Card, UiTheme.Mint, 22);
            Ui.Size(policy.gameObject, 62f);
            policy.onClick.AddListener(delegate { Application.OpenURL("https://kervengame.github.io/BabyCryLM/privacy-policy.html"); });

            var clear = Ui.Button(content, "清空本机历史记录", UiTheme.Alpha(UiTheme.Danger, 0.16f), UiTheme.Danger, 22);
            Ui.Size(clear.gameObject, 64f);
            clear.onClick.AddListener(ClearFromSettings);

            var save = Ui.Button(content, "保存并关闭", UiTheme.Accent, UiTheme.Hex("#2B1B0D"), 25);
            Ui.Size(save.gameObject, 72f);
            save.onClick.AddListener(CloseSettings);

            _settingsOverlay = overlay.gameObject;
            RefreshSettingsUi();
        }

        private Text AddLabel(RectTransform parent, string value, int size, Color color, FontStyle style = FontStyle.Normal)
        {
            var text = Ui.Text("Label", parent, value, size, color, TextAnchor.MiddleLeft, style);
            Ui.Size(text.gameObject, 38f);
            return text;
        }

        private void OpenSettings()
        {
            if (_settingsOverlay == null) return;
#if !BABYCRYLM_PLAY_STORE
            if (_endpointInput != null) _endpointInput.text = SettingsStore.Endpoint;
            if (_modelInput != null) _modelInput.text = SettingsStore.Model;
            if (_keyInput != null) _keyInput.text = SettingsStore.ApiKey;
#endif
            RefreshSettingsUi();
            _settingsOverlay.SetActive(true);
        }

        private void CloseSettings()
        {
            if (_settingsOverlay == null || !_settingsOverlay.activeSelf) return;
#if !BABYCRYLM_PLAY_STORE
            if (_endpointInput != null) SettingsStore.Endpoint = CleanInput(_endpointInput.text, "https://api.openai.com/v1/chat/completions");
            if (_modelInput != null) SettingsStore.Model = CleanInput(_modelInput.text, "gpt-4o-mini");
            if (_keyInput != null) SettingsStore.ApiKey = (_keyInput.text ?? "").Trim();
#endif
            _settingsOverlay.SetActive(false);
            ShowToast("设置已保存在本机。");
        }

        private string CleanInput(string value, string fallback)
        {
            value = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
            return value;
        }

        private void ToggleCloud()
        {
            SettingsStore.CloudEnabled = !SettingsStore.CloudEnabled;
            RefreshSettingsUi();
        }

        private void SelectAge(int index)
        {
            SettingsStore.AgeGroup = index;
            _ageChipText.text = "宝宝 " + SettingsStore.AgeLabels[index];
            RefreshSettingsUi();
        }

        private void SelectRecordMode(bool hold)
        {
            SettingsStore.HoldToRecord = hold;
            RefreshSettingsUi();
            RefreshRecordingHint();
        }

        private void SelectRecordSeconds(int seconds)
        {
            SettingsStore.RecordSeconds = seconds;
            RefreshSettingsUi();
            RefreshRecordingHint();
        }

        private void RefreshSettingsUi()
        {
            if (_cloudToggleText != null)
            {
                bool on = SettingsStore.CloudEnabled;
                _cloudToggleText.text = "云端润色：" + (on ? "已开启" : "关闭");
                var img = _cloudToggleText.transform.parent.GetComponent<Image>();
                if (img != null) img.color = on ? UiTheme.Alpha(UiTheme.MintDeep, 0.35f) : UiTheme.Card;
            }
            if (_ageButtons != null)
            {
                int age = SettingsStore.AgeGroup;
                for (int i = 0; i < _ageButtons.Length; i++)
                {
                    bool on = i == age;
                    var img = _ageButtons[i].GetComponent<Image>();
                    if (img != null) img.color = on ? UiTheme.Accent : UiTheme.Card;
                    if (_ageButtonLabels[i] != null)
                        _ageButtonLabels[i].color = on ? UiTheme.Hex("#2B1B0D") : UiTheme.InkDim;
                }
            }
            if (_ageChipText != null)
                _ageChipText.text = "宝宝 " + SettingsStore.AgeLabels[SettingsStore.AgeGroup];

            if (_recordModeButtons != null)
            {
                bool hold = SettingsStore.HoldToRecord;
                for (int i = 0; i < _recordModeButtons.Length; i++)
                {
                    bool on = (i == 1) == hold;
                    var img = _recordModeButtons[i].GetComponent<Image>();
                    if (img != null) img.color = on ? UiTheme.Accent : UiTheme.Card;
                    if (_recordModeLabels[i] != null)
                        _recordModeLabels[i].color = on ? UiTheme.Hex("#2B1B0D") : UiTheme.InkDim;
                }
            }

            if (_durationButtons != null)
            {
                int seconds = SettingsStore.RecordSeconds;
                for (int i = 0; i < _durationButtons.Length; i++)
                {
                    bool on = SettingsStore.RecordSecondOptions[i] == seconds;
                    var img = _durationButtons[i].GetComponent<Image>();
                    if (img != null) img.color = on ? UiTheme.Accent : UiTheme.Card;
                    if (_durationLabels[i] != null)
                        _durationLabels[i].color = on ? UiTheme.Hex("#2B1B0D") : UiTheme.InkDim;
                }
            }
        }

        private void ClearFromSettings()
        {
            HistoryStore.Clear();
            _lastResult = null;
            RefreshHistorySummary();
            if (_emptyGroup != null) _emptyGroup.SetActive(true);
            if (_resultGroup != null) _resultGroup.SetActive(false);
            ShowToast("本机历史记录已清空。");
        }
    }
}