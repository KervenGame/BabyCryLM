using UnityEngine;
using UnityEngine.UI;

namespace BabyCryLM
{
    public static class Ui
    {
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.localScale = Vector3.one;
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static void Anchor(RectTransform rt, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        public static Image Image(string name, Transform parent, Color color, Sprite sprite = null, UnityEngine.UI.Image.Type type = UnityEngine.UI.Image.Type.Sliced)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = type;
            img.raycastTarget = false;
            return img;
        }

        public static Image Panel(Transform parent, Color color, bool strong = false)
        {
            var img = Image("Panel", parent, color, UiTheme.Rounded, UnityEngine.UI.Image.Type.Sliced);
            img.raycastTarget = strong;
            return img;
        }

        public static Text Text(string name, Transform parent, string value, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleLeft, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect(name, parent);
            var text = rt.gameObject.AddComponent<Text>();
            text.font = UiTheme.Font;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.fontStyle = style;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            text.lineSpacing = 1.12f;
            text.raycastTarget = false;
            return text;
        }

        public static Button Button(Transform parent, string label, Color fill, Color textColor, int fontSize = 30, float radius = 28f)
        {
            var img = Panel(parent, fill, true);
            var button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.07f, 1.07f, 1.07f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            var txt = Text("Label", img.transform, label, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch((RectTransform)txt.transform, 18f, 4f, 18f, 4f);
            return button;
        }

        public static Button TextButton(Transform parent, string label, Color color, int fontSize = 26)
        {
            var rt = Rect("TextButton", parent);
            var hit = rt.gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            hit.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            var colors = button.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 0.86f);
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            button.colors = colors;
            var txt = Text("Label", rt, label, fontSize, color, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch((RectTransform)txt.transform);
            return button;
        }

        public static InputField Input(Transform parent, string placeholder, string value, bool password = false)
        {
            var bg = Panel(parent, new Color(1f, 1f, 1f, 0.075f), true);
            var field = bg.gameObject.AddComponent<InputField>();
            field.targetGraphic = bg;
            field.lineType = InputField.LineType.SingleLine;

            var text = Text("Text", bg.transform, "", 24, UiTheme.Ink, TextAnchor.MiddleLeft);
            Stretch((RectTransform)text.transform, 22f, 8f, 22f, 8f);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.supportRichText = false;

            var ph = Text("Placeholder", bg.transform, placeholder, 24, UiTheme.Alpha(UiTheme.Muted, 0.8f), TextAnchor.MiddleLeft);
            Stretch((RectTransform)ph.transform, 22f, 8f, 22f, 8f);
            ph.horizontalOverflow = HorizontalWrapMode.Overflow;
            ph.verticalOverflow = VerticalWrapMode.Truncate;
            ph.supportRichText = false;

            field.textComponent = text;
            field.placeholder = ph;
            field.text = value ?? "";
            field.characterLimit = 180;
            field.contentType = password ? InputField.ContentType.Password : InputField.ContentType.Standard;
            if (password) field.asteriskChar = '•';
            return field;
        }

        public static VerticalLayoutGroup Vertical(GameObject go, float spacing, RectOffset padding, TextAnchor align = TextAnchor.UpperCenter)
        {
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = padding;
            v.childAlignment = align;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static LayoutElement Size(GameObject go, float height, float width = -1f, bool flexible = false)
        {
            var e = go.GetComponent<LayoutElement>();
            if (e == null) e = go.AddComponent<LayoutElement>();
            if (height >= 0f) e.preferredHeight = height;
            if (width >= 0f) e.preferredWidth = width;
            e.flexibleHeight = flexible ? 1f : 0f;
            return e;
        }

        public static CanvasGroup Group(GameObject go, float alpha = 1f)
        {
            var g = go.GetComponent<CanvasGroup>();
            if (g == null) g = go.AddComponent<CanvasGroup>();
            g.alpha = alpha;
            return g;
        }

        public static ScrollRect Scroll(Transform parent, out RectTransform content)
        {
            var root = Rect("Scroll", parent);
            var scroll = root.gameObject.AddComponent<ScrollRect>();

            var viewport = Rect("Viewport", root);
            Stretch(viewport, 0f, 0f, 0f, 0f);
            var mask = viewport.gameObject.AddComponent<Image>();
            mask.color = new Color(1f, 1f, 1f, 0.001f);
            mask.raycastTarget = true;
            viewport.gameObject.AddComponent<RectMask2D>();

            content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = new Vector2(0f, 0f);
            content.offsetMax = new Vector2(0f, 0f);
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 24f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.12f;
            return scroll;
        }

        public static void Spacer(Transform parent, float height)
        {
            var rt = Rect("Spacer", parent);
            Size(rt.gameObject, height);
        }
    }
}