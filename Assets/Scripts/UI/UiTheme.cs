using UnityEngine;

namespace BabyCryLM
{
    public static class UiTheme
    {
        public static readonly Color BgTop = Hex("#09111F");
        public static readonly Color BgBottom = Hex("#15283D");
        public static readonly Color Ink = Hex("#F7F2EA");
        public static readonly Color InkDim = Hex("#B9C6D4");
        public static readonly Color Muted = Hex("#7F91A5");
        public static readonly Color Accent = Hex("#FFB56B");
        public static readonly Color AccentDeep = Hex("#F28C5B");
        public static readonly Color Mint = Hex("#7BE0C3");
        public static readonly Color MintDeep = Hex("#34B996");
        public static readonly Color Violet = Hex("#A7A4FF");
        public static readonly Color Danger = Hex("#FF8585");
        public static readonly Color Card = new Color(1f, 1f, 1f, 0.075f);
        public static readonly Color CardStrong = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color CardBorder = new Color(1f, 1f, 1f, 0.10f);
        public static readonly Color BlackGlass = new Color(0.02f, 0.045f, 0.08f, 0.80f);

        public static Font Font { get; private set; }
        public static Sprite Rounded { get; private set; }
        public static Sprite Circle { get; private set; }
        public static Sprite Glow { get; private set; }
        public static Sprite Ring { get; private set; }
        public static bool Ready { get; private set; }

        public static void Init()
        {
            if (Ready) return;
            Ready = true;
            Font = Resources.Load<Font>("Fonts/BabyCryLMSans");
            if (Font == null)
            {
                Font = Font.CreateDynamicFontFromOSFont(
                    new[] { "Noto Sans CJK SC", "Noto Sans SC", "Microsoft YaHei", "PingFang SC", "sans-serif" }, 36);
            }
            if (Font == null) Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            Rounded = MakeRounded(96, 30, true);
            Circle = MakeRounded(128, 64, false);
            Glow = MakeGlow(256);
            Ring = MakeRing(192, 7f);
        }

        public static Color Hex(string hex)
        {
            Color c;
            return ColorUtility.TryParseHtmlString(hex, out c) ? c : Color.white;
        }

        public static Color Alpha(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private static Sprite MakeRounded(int size, int radius, bool sliced)
        {
            var tex = NewTex(size);
            var pixels = new Color32[size * size];
            float r = radius;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f - half;
                    float py = y + 0.5f - half;
                    float qx = Mathf.Abs(px) - (half - r);
                    float qy = Mathf.Abs(py) - (half - r);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
                    float sd = outside + inside - r;
                    float a = Mathf.Clamp01(0.5f - sd);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            var border = sliced ? new Vector4(radius + 1, radius + 1, radius + 1, radius + 1) : Vector4.zero;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, border);
        }

        private static Sprite MakeGlow(int size)
        {
            var tex = NewTex(size);
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) / half;
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * a;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite MakeRing(int size, float width)
        {
            var tex = NewTex(size);
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                    float edge = Mathf.Abs(d - (half - width));
                    float a = Mathf.Clamp01(width * 0.5f + 0.5f - edge);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Texture2D NewTex(int size)
        {
            return new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = "BabyCryLM_UI_Sprite"
            };
        }
    }
}