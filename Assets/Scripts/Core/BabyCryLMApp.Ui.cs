using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BabyCryLM
{
    public partial class BabyCryLMApp
    {
        private void BuildUi()
        {
            var canvasGo = new GameObject("BabyCryLM Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                es.transform.SetParent(transform, false);
            }

            var bgGo = Ui.Rect("Background", canvasGo.transform);
            Ui.Stretch(bgGo);
            bgGo.gameObject.AddComponent<GradientBackground>();

            AddGlow(canvasGo.transform, new Vector2(0f, 1f), new Vector2(-70f, -330f), 900f, UiTheme.Alpha(UiTheme.Accent, 0.11f));
            AddGlow(canvasGo.transform, new Vector2(1f, 0f), new Vector2(110f, 260f), 980f, UiTheme.Alpha(UiTheme.Mint, 0.10f));
            AddGlow(canvasGo.transform, new Vector2(1f, 1f), new Vector2(260f, -40f), 560f, UiTheme.Alpha(UiTheme.Violet, 0.09f));

            var safeGo = Ui.Rect("SafeArea", canvasGo.transform);
            Ui.Stretch(safeGo);
            safeGo.gameObject.AddComponent<SafeAreaFitter>();
            _safe = safeGo;

            BuildHeader();

            var body = Ui.Rect("Body", _safe);
            body.anchorMin = new Vector2(0f, 0f);
            body.anchorMax = new Vector2(1f, 1f);
            body.offsetMin = new Vector2(30f, 126f);
            body.offsetMax = new Vector2(-30f, -150f);

            _homePage = Ui.Rect("HomePage", body);
            Ui.Stretch(_homePage);
            _historyPage = Ui.Rect("HistoryPage", body);
            Ui.Stretch(_historyPage);
            BuildHome();
            BuildHistory();
            BuildNav();
            BuildToast();
            BuildSettings();

            _homePage.gameObject.SetActive(true);
            _historyPage.gameObject.SetActive(false);
            _settingsOverlay.SetActive(false);
        }

        private void AddGlow(Transform parent, Vector2 anchor, Vector2 pos, float size, Color color)
        {
            var img = Ui.Image("Glow", parent, color, UiTheme.Glow, Image.Type.Simple);
            var rt = img.rectTransform;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size, size);
            img.preserveAspect = true;
        }

        private void BuildHeader()
        {
            var header = Ui.Rect("Header", _safe);
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(-60f, 132f);
            header.anchoredPosition = new Vector2(0f, -24f);

            var title = Ui.Text("Title", header, "Baby<color=#FFB56B>CryLM</color>", 56, UiTheme.Ink,
                TextAnchor.MiddleLeft, FontStyle.Bold);
            title.rectTransform.anchorMin = new Vector2(0f, 0.44f);
            title.rectTransform.anchorMax = new Vector2(0.72f, 1f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var sub = Ui.Text("Subtitle", header, "把哭声，翻译成一句人话", 24, UiTheme.Muted, TextAnchor.UpperLeft);
            sub.rectTransform.anchorMin = new Vector2(0f, 0.05f);
            sub.rectTransform.anchorMax = new Vector2(0.72f, 0.46f);
            sub.rectTransform.offsetMin = Vector2.zero;
            sub.rectTransform.offsetMax = Vector2.zero;

            var settings = Ui.Button(header, "设置", UiTheme.Card, UiTheme.Ink, 24);
            var srt = settings.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(1f, 0.5f);
            srt.anchorMax = new Vector2(1f, 0.5f);
            srt.pivot = new Vector2(1f, 0.5f);
            srt.sizeDelta = new Vector2(112f, 58f);
            srt.anchoredPosition = new Vector2(0f, 0f);
            settings.onClick.AddListener(OpenSettings);
        }

        private void BuildHome()
        {
            RectTransform content;
            var scroll = Ui.Scroll(_homePage, out content);
            Ui.Stretch((RectTransform)scroll.transform);
            Ui.Vertical(content.gameObject, 18f, new RectOffset(6, 6, 4, 40));

            var topRow = Ui.Rect("TopRow", content);
            Ui.Size(topRow.gameObject, 52f);
            BuildChip(topRow, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0f),
                new Vector2(470f, 44f), UiTheme.Alpha(UiTheme.MintDeep, 0.20f), "●  离线分析 · 音频留在本机", UiTheme.Mint, 20);
            var ageChip = BuildChip(topRow, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0f),
                new Vector2(240f, 44f), UiTheme.Card, "宝宝 0–3 月", UiTheme.InkDim, 20);
            _ageChipText = ageChip.GetComponentInChildren<Text>();

            var orbCard = Ui.Panel(content, UiTheme.Card, true);
            Ui.Size(orbCard.gameObject, 680f);
            BuildOrbCard(orbCard);

            var resultCard = Ui.Panel(content, UiTheme.CardStrong, true);
            Ui.Size(resultCard.gameObject, 640f);
            BuildResultCard(resultCard);

            var disclaimer = Ui.Text("Disclaimer", content,
                "BabyCryLM 不是医疗设备，也不会诊断疾病。\n持续尖锐哭闹、发热或呼吸困难时，请及时联系医生。",
                20, UiTheme.Muted, TextAnchor.MiddleCenter);
            Ui.Size(disclaimer.gameObject, 84f);
        }

        private RectTransform BuildChip(RectTransform parent, Vector2 min, Vector2 max, Vector2 pos, Vector2 size,
            Color bg, string label, Color textColor, int fontSize)
        {
            var img = Ui.Panel(parent, bg, false);
            var rt = img.rectTransform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.pivot = new Vector2(min.x, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var text = Ui.Text("Label", rt, label, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            Ui.Stretch((RectTransform)text.transform, 14f, 2f, 14f, 2f);
            return rt;
        }

        private void BuildOrbCard(Image card)
        {
            var t = card.transform;

            _orbHalo = Ui.Image("Halo", t, UiTheme.Alpha(UiTheme.Accent, 0.14f), UiTheme.Glow, Image.Type.Simple);
            var h = _orbHalo.rectTransform;
            h.anchorMin = h.anchorMax = new Vector2(0.5f, 0.5f);
            h.anchoredPosition = new Vector2(0f, 40f);
            h.sizeDelta = new Vector2(780f, 780f);

            _orbRing = Ui.Image("Ring", t, UiTheme.Alpha(UiTheme.Accent, 0.30f), UiTheme.Ring, Image.Type.Simple);
            var rr = _orbRing.rectTransform;
            rr.anchorMin = rr.anchorMax = new Vector2(0.5f, 0.5f);
            rr.anchoredPosition = new Vector2(0f, 40f);
            rr.sizeDelta = new Vector2(410f, 410f);

            _orbImage = Ui.Image("ListenOrb", t, UiTheme.Accent, UiTheme.Circle, Image.Type.Simple);
            // Ui.Image disables raycasts by default; without this the orb never receives touches.
            _orbImage.raycastTarget = true;
            _orbRoot = _orbImage.rectTransform;
            _orbRoot.anchorMin = _orbRoot.anchorMax = new Vector2(0.5f, 0.5f);
            _orbRoot.anchoredPosition = new Vector2(0f, 40f);
            _orbRoot.sizeDelta = new Vector2(350f, 350f);
            var button = _orbImage.gameObject.AddComponent<Button>();
            button.targetGraphic = _orbImage;
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.04f, 1.04f, 1.04f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            button.colors = colors;
            var press = _orbImage.gameObject.AddComponent<OrbPress>();
            press.Pressed += OnOrbDown;
            press.Released += OnOrbUp;

            _orbLabel = Ui.Text("OrbLabel", _orbRoot, "轻触\n开始倾听", 42, UiTheme.Hex("#2B1B0D"),
                TextAnchor.MiddleCenter, FontStyle.Bold);
            var ol = _orbLabel.rectTransform;
            ol.anchorMin = new Vector2(0f, 0.48f);
            ol.anchorMax = new Vector2(1f, 0.92f);
            ol.offsetMin = Vector2.zero;
            ol.offsetMax = Vector2.zero;

            var bars = Ui.Rect("Bars", _orbRoot);
            bars.anchorMin = new Vector2(0f, 0.11f);
            bars.anchorMax = new Vector2(1f, 0.46f);
            bars.offsetMin = new Vector2(44f, 0f);
            bars.offsetMax = new Vector2(-44f, 0f);
            int barCount = 15;
            _barHeights = new float[barCount];
            for (int i = 0; i < barCount; i++)
            {
                var bar = Ui.Image("Bar" + i, bars, UiTheme.Alpha(UiTheme.Ink, 0.48f), UiTheme.Rounded, Image.Type.Sliced);
                var brt = bar.rectTransform;
                brt.anchorMin = new Vector2(0.5f, 0f);
                brt.anchorMax = new Vector2(0.5f, 0f);
                brt.pivot = new Vector2(0.5f, 0f);
                brt.anchoredPosition = new Vector2((i - (barCount - 1) * 0.5f) * 18f, 4f);
                brt.sizeDelta = new Vector2(10f, 14f);
                _bars.Add(brt);
                _barHeights[i] = 0.2f;
            }

            _countdownText = Ui.Text("Countdown", t, "", 25, UiTheme.Accent, TextAnchor.MiddleCenter, FontStyle.Bold);
            var crt = _countdownText.rectTransform;
            crt.anchorMin = new Vector2(0f, 0f);
            crt.anchorMax = new Vector2(1f, 0f);
            crt.pivot = new Vector2(0.5f, 0f);
            crt.anchoredPosition = new Vector2(0f, 122f);
            crt.sizeDelta = new Vector2(-80f, 34f);

            _statusText = Ui.Text("Status", t, "", 23, UiTheme.InkDim, TextAnchor.MiddleCenter);
            var srt = _statusText.rectTransform;
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 0f);
            srt.pivot = new Vector2(0.5f, 0f);
            srt.anchoredPosition = new Vector2(0f, 78f);
            srt.sizeDelta = new Vector2(-100f, 38f);

            _demoButton = Ui.TextButton(t, "没有哭声？试试示例", UiTheme.Mint, 22);
            var drt = _demoButton.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.5f, 0f);
            drt.anchorMax = new Vector2(0.5f, 0f);
            drt.pivot = new Vector2(0.5f, 0f);
            drt.anchoredPosition = new Vector2(0f, 20f);
            drt.sizeDelta = new Vector2(300f, 44f);
            _demoButton.onClick.AddListener(OnDemoPressed);
        }
    }
}