namespace BabyCryLM
{
    public static class BabyCryIntents
    {
        public static readonly string[] Ids =
        {
            "hunger", "sleepy", "discomfort", "pain",
            "cuddle", "burp", "overstimulated", "unclear"
        };

        public static readonly string[] Labels =
        {
            "可能饿了", "困了想睡", "身体不舒服", "可能疼痛",
            "想要抱抱", "需要拍嗝", "过度刺激", "暂时说不准"
        };

        public static readonly string[] Glyphs =
        {
            "奶", "睡", "换", "痛", "抱", "嗝", "静", "?"
        };

        public static int Index(string id)
        {
            for (int i = 0; i < Ids.Length; i++)
                if (Ids[i] == id) return i;
            return Ids.Length - 1;
        }

        public static string Label(string id)
        {
            return Labels[Index(id)];
        }

        public static string Glyph(string id)
        {
            return Glyphs[Index(id)];
        }
    }
}