using System;
using UnityEngine;
using UnityEngine.UI;

namespace BabyCryLM
{
    public partial class BabyCryLMApp
    {
        private void BuildResultCard(Image card)
        {
            var t = card.transform;
            _emptyGroup = Ui.Rect("Empty", t).gameObject;
            var ert = (RectTransform)_emptyGroup.transform;
            Ui.Stretch(ert);
            var emptyCircle = Ui.Image("Circle", ert, UiTheme.Alpha(UiTheme.Ink, 0.06f), UiTheme.Circle, Image.Type.Simple);
            var ec = emptyCircle.rectTransform;
            ec.anchorMin = ec.anchorMax = new Vector2(0.5f, 0.5f);
            ec.anchoredPosition = new Vector2(0f, 52f);
            ec.sizeDelta = new Vector2(108f, 108f);
            var emptyGlyph = Ui.Text("Glyph", ec, "听", 42, UiTheme.Accent, TextAnchor.MiddleCenter, FontStyle.Bold);
            Ui.Stretch((RectTransform)emptyGlyph.transform);
            var emptyTitle = Ui.Text("Title", ert, "等你把宝宝的声音带过来", 32, UiTheme.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            var et = emptyTitle.rectTransform;
            et.anchorMin = new Vector2(0f, 0.28f);
            et.anchorMax = new Vector2(1f, 0.42f);
            et.offsetMin = Vector2.zero;
            et.offsetMax = Vector2.zero;
            var emptySub = Ui.Text("Sub", ert, "录 6 秒，或点上面的示例先看看效果。", 22, UiTheme.Muted, TextAnchor.MiddleCenter);
            var es = emptySub.rectTransform;
            es.anchorMin = new Vector2(0f, 0.18f);
            es.anchorMax = new Vector2(1f, 0.28f);
            es.offsetMin = new Vector2(30f, 0f);
            es.offsetMax = new Vector2(-30f, 0f);

            _resultGroup = Ui.Rect("Result", t).gameObject;
            var rt = (RectTransform)_resultGroup.transform;
            Ui.Stretch(rt);

            _glyphBadge = Ui.Image("Badge", rt, UiTheme.Accent, UiTheme.Circle, Image.Type.Simple);
            var b = _glyphBadge.rectTransform;
            b.anchorMin = b.anchorMax = new Vector2(0f, 1f);
            b.pivot = new Vector2(0f, 1f);
            b.anchoredPosition = new Vector2(36f, -30f);
            b.sizeDelta = new Vector2(94f, 94f);
            _glyphText = Ui.Text("Glyph", b, "奶", 40, UiTheme.Hex("#2B1B0D"), TextAnchor.MiddleCenter, FontStyle.Bold);
            Ui.Stretch((RectTransform)_glyphText.transform);

            _resultLabel = Ui.Text("Label", rt, "可能饿了", 30, UiTheme.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            var lr = _resultLabel.rectTransform;
            lr.anchorMin = new Vector2(0f, 1f);
            lr.anchorMax = new Vector2(1f, 1f);
            lr.pivot = new Vector2(0.5f, 1f);
            lr.offsetMin = new Vector2(154f, -62f);
            lr.offsetMax = new Vector2(-36f, -28f);

            _resultMeta = Ui.Text("Meta", rt, "把握 76% · 强度 明显 · 离线模型", 21, UiTheme.Muted, TextAnchor.MiddleLeft);
            var mr = _resultMeta.rectTransform;
            mr.anchorMin = new Vector2(0f, 1f);
            mr.anchorMax = new Vector2(1f, 1f);
            mr.pivot = new Vector2(0.5f, 1f);
            mr.offsetMin = new Vector2(154f, -106f);
            mr.offsetMax = new Vector2(-36f, -68f);

            _resultPhrase = Ui.Text("Phrase", rt, "", 39, UiTheme.Ink, TextAnchor.UpperLeft, FontStyle.Bold);
            _resultPhrase.resizeTextForBestFit = true;
            _resultPhrase.resizeTextMinSize = 22;
            _resultPhrase.resizeTextMaxSize = 39;
            var pr = _resultPhrase.rectTransform;
            pr.anchorMin = new Vector2(0f, 1f);
            pr.anchorMax = new Vector2(1f, 1f);
            pr.pivot = new Vector2(0.5f, 1f);
            pr.offsetMin = new Vector2(38f, -246f);
            pr.offsetMax = new Vector2(-38f, -124f);

            _resultCues = Ui.Text("Cues", rt, "", 23, UiTheme.InkDim, TextAnchor.UpperLeft);
            var cr = _resultCues.rectTransform;
            cr.anchorMin = new Vector2(0f, 1f);
            cr.anchorMax = new Vector2(1f, 1f);
            cr.pivot = new Vector2(0.5f, 1f);
            cr.offsetMin = new Vector2(38f, -330f);
            cr.offsetMax = new Vector2(-38f, -260f);

            var divider = Ui.Image("Divider", rt, UiTheme.Alpha(UiTheme.Ink, 0.09f), UiTheme.Rounded, Image.Type.Sliced);
            var dr = divider.rectTransform;
            dr.anchorMin = new Vector2(0f, 1f);
            dr.anchorMax = new Vector2(1f, 1f);
            dr.pivot = new Vector2(0.5f, 1f);
            dr.offsetMin = new Vector2(38f, -348f);
            dr.offsetMax = new Vector2(-38f, -346f);

            _resultTip = Ui.Text("Tip", rt, "", 25, UiTheme.InkDim, TextAnchor.UpperLeft);
            _resultTip.resizeTextForBestFit = true;
            _resultTip.resizeTextMinSize = 18;
            _resultTip.resizeTextMaxSize = 25;
            var tr = _resultTip.rectTransform;
            tr.anchorMin = new Vector2(0f, 1f);
            tr.anchorMax = new Vector2(1f, 1f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.offsetMin = new Vector2(38f, -455f);
            tr.offsetMax = new Vector2(-38f, -365f);

            _feedbackNote = Ui.Text("FeedbackNote", rt, "这句像吗？", 20, UiTheme.Muted, TextAnchor.MiddleLeft);
            var fr = _feedbackNote.rectTransform;
            fr.anchorMin = new Vector2(0f, 0f);
            fr.anchorMax = new Vector2(1f, 0f);
            fr.pivot = new Vector2(0.5f, 0f);
            fr.offsetMin = new Vector2(38f, 30f);
            fr.offsetMax = new Vector2(-390f, 94f);

            _likeButton = Ui.Button(rt, "像", UiTheme.Card, UiTheme.Mint, 23);
            var lbr = _likeButton.GetComponent<RectTransform>();
            lbr.anchorMin = new Vector2(1f, 0f);
            lbr.anchorMax = new Vector2(1f, 0f);
            lbr.pivot = new Vector2(1f, 0f);
            lbr.anchoredPosition = new Vector2(-226f, 28f);
            lbr.sizeDelta = new Vector2(174f, 62f);
            _likeButton.onClick.AddListener(delegate { OnFeedback(true); });

            _dislikeButton = Ui.Button(rt, "不太像", UiTheme.Card, UiTheme.InkDim, 23);
            var dbr = _dislikeButton.GetComponent<RectTransform>();
            dbr.anchorMin = new Vector2(1f, 0f);
            dbr.anchorMax = new Vector2(1f, 0f);
            dbr.pivot = new Vector2(1f, 0f);
            dbr.anchoredPosition = new Vector2(-38f, 28f);
            dbr.sizeDelta = new Vector2(174f, 62f);
            _dislikeButton.onClick.AddListener(delegate { OnFeedback(false); });

            _emptyGroup.SetActive(true);
            _resultGroup.SetActive(false);
        }

        private void DisplayResult(BabyCryResult result)
        {
            if (result == null) return;
            _emptyGroup.SetActive(false);
            _resultGroup.SetActive(true);
            _glyphText.text = result.glyph;
            _resultLabel.text = result.label;
            _resultPhrase.text = result.phrase;
            _resultCues.text = "我听见：" + result.cues;
            _resultTip.text = "可以试试：" + result.tip;
            _resultTip.color = result.urgent ? UiTheme.Danger : UiTheme.InkDim;
            string engine = result.engine == "babycrylm-cloud"
                ? "云端润色 · 仅发送声学摘要"
                : "离线模型 · 音频未离开设备";
            _resultMeta.text = "把握 " + Mathf.RoundToInt(result.confidence * 100f) + "%  ·  强度 " +
                               BabyCryPhrasebook.IntensityLabel(result.intensity) + "  ·  " + engine;

            Color c = IntentColor(result.intent);
            _glyphBadge.color = result.urgent ? UiTheme.Danger : c;
            _feedbackNote.text = result.feedback > 0 ? "谢谢，你标记为“像”。" :
                (result.feedback < 0 ? "已记录“不太像”，不会上传。" : "这句像吗？");
            UpdateFeedbackButtons(result.feedback);
        }

        private Color IntentColor(string intent)
        {
            switch (intent)
            {
                case "hunger": return UiTheme.Accent;
                case "sleepy": return UiTheme.Violet;
                case "discomfort": return UiTheme.Mint;
                case "pain": return UiTheme.Danger;
                case "cuddle": return UiTheme.Hex("#FFB1C8");
                case "burp": return UiTheme.Hex("#C7D48A");
                case "overstimulated": return UiTheme.Hex("#8EC9FF");
                default: return UiTheme.Alpha(UiTheme.Ink, 0.9f);
            }
        }

        private void BuildHistory()
        {
            var head = Ui.Rect("HistoryHead", _historyPage);
            head.anchorMin = new Vector2(0f, 1f);
            head.anchorMax = new Vector2(1f, 1f);
            head.pivot = new Vector2(0.5f, 1f);
            head.sizeDelta = new Vector2(0f, 66f);
            head.anchoredPosition = Vector2.zero;

            _historySummary = Ui.Text("Summary", head, "0 条记录", 24, UiTheme.Muted, TextAnchor.MiddleLeft);
            var sr = _historySummary.rectTransform;
            sr.anchorMin = new Vector2(0f, 0f);
            sr.anchorMax = new Vector2(0.7f, 1f);
            sr.offsetMin = new Vector2(8f, 0f);
            sr.offsetMax = Vector2.zero;

            var clear = Ui.TextButton(head, "清空记录", UiTheme.Danger, 22);
            var crt = clear.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1f, 0.5f);
            crt.anchorMax = new Vector2(1f, 0.5f);
            crt.pivot = new Vector2(1f, 0.5f);
            crt.anchoredPosition = Vector2.zero;
            crt.sizeDelta = new Vector2(160f, 48f);
            clear.onClick.AddListener(ClearHistory);

            RectTransform content;
            var scroll = Ui.Scroll(_historyPage, out content);
            var srt = (RectTransform)scroll.transform;
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = new Vector2(0f, 0f);
            srt.offsetMax = new Vector2(0f, -78f);
            Ui.Vertical(content.gameObject, 14f, new RectOffset(6, 6, 4, 30));
            _historyContent = content;
            RefreshHistory();
        }

        private void RefreshHistory()
        {
            if (_historyContent == null) return;
            for (int i = _historyContent.childCount - 1; i >= 0; i--)
            {
                var child = _historyContent.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }

            var items = HistoryStore.Items;
            if (items.Count == 0)
            {
                var empty = Ui.Text("Empty", _historyContent, "还没有记录。\n录下一次哭声，它会出现在这里。", 24,
                    UiTheme.Muted, TextAnchor.MiddleCenter);
                Ui.Size(empty.gameObject, 260f);
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var card = Ui.Panel(_historyContent, i == 0 ? UiTheme.CardStrong : UiTheme.Card, false);
                Ui.Size(card.gameObject, 152f);
                var t = card.transform;

                var dot = Ui.Image("Dot", t, IntentColor(item.intent), UiTheme.Circle, Image.Type.Simple);
                var dr = dot.rectTransform;
                dr.anchorMin = dr.anchorMax = new Vector2(0f, 1f);
                dr.pivot = new Vector2(0f, 1f);
                dr.anchoredPosition = new Vector2(22f, -22f);
                dr.sizeDelta = new Vector2(48f, 48f);
                var glyph = Ui.Text("Glyph", dr, item.glyph, 22, UiTheme.Hex("#20242A"), TextAnchor.MiddleCenter, FontStyle.Bold);
                Ui.Stretch((RectTransform)glyph.transform, 2f, 2f, 2f, 2f);

                var label = Ui.Text("Label", t, item.label, 23, UiTheme.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
                var lr = label.rectTransform;
                lr.anchorMin = new Vector2(0f, 1f);
                lr.anchorMax = new Vector2(0.6f, 1f);
                lr.pivot = new Vector2(0.5f, 1f);
                lr.offsetMin = new Vector2(86f, -60f);
                lr.offsetMax = new Vector2(0f, -18f);

                var time = Ui.Text("Time", t, FormatTime(item.createdAt), 19, UiTheme.Muted, TextAnchor.MiddleRight);
                var tr = time.rectTransform;
                tr.anchorMin = new Vector2(0.55f, 1f);
                tr.anchorMax = new Vector2(1f, 1f);
                tr.pivot = new Vector2(0.5f, 1f);
                tr.offsetMin = new Vector2(0f, -54f);
                tr.offsetMax = new Vector2(-24f, -18f);

                var phrase = Ui.Text("Phrase", t, item.phrase, 24, UiTheme.InkDim, TextAnchor.UpperLeft);
                var pr = phrase.rectTransform;
                pr.anchorMin = new Vector2(0f, 0f);
                pr.anchorMax = new Vector2(1f, 1f);
                pr.offsetMin = new Vector2(86f, 30f);
                pr.offsetMax = new Vector2(-150f, -64f);

                var fb = Ui.Text("Feedback", t, item.feedback > 0 ? "像" : (item.feedback < 0 ? "不太像" : "未反馈"), 19,
                    item.feedback > 0 ? UiTheme.Mint : (item.feedback < 0 ? UiTheme.Accent : UiTheme.Muted),
                    TextAnchor.MiddleRight, FontStyle.Bold);
                var fr = fb.rectTransform;
                fr.anchorMin = new Vector2(0.75f, 0f);
                fr.anchorMax = new Vector2(1f, 1f);
                fr.offsetMin = new Vector2(0f, 12f);
                fr.offsetMax = new Vector2(-24f, -72f);
            }
        }

        private string FormatTime(string iso)
        {
            DateTime dt;
            if (DateTime.TryParse(iso, out dt))
                return dt.ToLocalTime().ToString("MM-dd HH:mm");
            return iso;
        }

        private void RefreshHistorySummary()
        {
            if (_historySummary == null) return;
            int n = HistoryStore.Items.Count;
            int yes = HistoryStore.PositiveCount;
            _historySummary.text = n + " 条记录" + (n > 0 ? " · " + yes + " 条被认可" : "");
        }

        private void ClearHistory()
        {
            HistoryStore.Clear();
            _lastResult = null;
            RefreshHistory();
            RefreshHistorySummary();
            _emptyGroup.SetActive(true);
            _resultGroup.SetActive(false);
            ShowToast("本机记录已清空。");
        }

        private void BuildNav()
        {
            var bar = Ui.Panel(_safe, UiTheme.Alpha(UiTheme.CardStrong, 0.96f), true);
            var rt = bar.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 14f);
            rt.sizeDelta = new Vector2(680f, 94f);

            var home = Ui.Button(rt, "翻译", UiTheme.Accent, UiTheme.Hex("#2B1B0D"), 25);
            var hr = home.GetComponent<RectTransform>();
            hr.anchorMin = new Vector2(0.5f, 0.5f);
            hr.anchorMax = new Vector2(0.5f, 0.5f);
            hr.anchoredPosition = new Vector2(-162f, 0f);
            hr.sizeDelta = new Vector2(292f, 68f);
            home.onClick.AddListener(delegate { ShowPage(false); });
            _navHomeBg = home.GetComponent<Image>();
            _navHomeText = home.GetComponentInChildren<Text>();

            var history = Ui.Button(rt, "记录", UiTheme.Card, UiTheme.InkDim, 25);
            var xr = history.GetComponent<RectTransform>();
            xr.anchorMin = new Vector2(0.5f, 0.5f);
            xr.anchorMax = new Vector2(0.5f, 0.5f);
            xr.anchoredPosition = new Vector2(162f, 0f);
            xr.sizeDelta = new Vector2(292f, 68f);
            history.onClick.AddListener(delegate { ShowPage(true); });
            _navHistoryBg = history.GetComponent<Image>();
            _navHistoryText = history.GetComponentInChildren<Text>();
        }

        private void BuildToast()
        {
            var panel = Ui.Panel(_safe, UiTheme.BlackGlass, true);
            var rt = panel.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 128f);
            rt.sizeDelta = new Vector2(820f, 76f);
            _toastGroup = Ui.Group(panel.gameObject, 0f);
            _toastGroup.blocksRaycasts = false;
            _toastGroup.interactable = false;
            _toastText = Ui.Text("Text", rt, "", 22, UiTheme.Ink, TextAnchor.MiddleCenter);
            Ui.Stretch((RectTransform)_toastText.transform, 24f, 4f, 24f, 4f);
        }
    }
}