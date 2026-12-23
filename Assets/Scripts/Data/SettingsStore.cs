using UnityEngine;

namespace BabyCryLM
{
    public static class SettingsStore
    {
        private const string KeyAge = "babycrylm.age";
        private const string KeyCloud = "babycrylm.cloud.enabled";
        private const string KeyEndpoint = "babycrylm.cloud.endpoint";
        private const string KeyModel = "babycrylm.cloud.model";
        private const string KeyApi = "babycrylm.cloud.key";
        private const string KeyHoldToRecord = "babycrylm.record.hold";
        private const string KeyRecordSeconds = "babycrylm.record.seconds";

        public static readonly string[] AgeLabels = { "0–3 月", "3–6 月", "6–12 月", "12 月+" };
        public static readonly int[] RecordSecondOptions = { 3, 5, 6, 8, 10 };

        public static int AgeGroup
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyAge, 0), 0, 3); }
            set { PlayerPrefs.SetInt(KeyAge, Mathf.Clamp(value, 0, 3)); PlayerPrefs.Save(); }
        }

        /// <summary>False: tap once and record a fixed window. True: record while held.</summary>
        public static bool HoldToRecord
        {
            get { return PlayerPrefs.GetInt(KeyHoldToRecord, 0) == 1; }
            set { PlayerPrefs.SetInt(KeyHoldToRecord, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int RecordSeconds
        {
            get { return NearestRecordSeconds(PlayerPrefs.GetInt(KeyRecordSeconds, 6)); }
            set { PlayerPrefs.SetInt(KeyRecordSeconds, NearestRecordSeconds(value)); PlayerPrefs.Save(); }
        }

        private static int NearestRecordSeconds(int value)
        {
            int best = RecordSecondOptions[0];
            int bestDistance = int.MaxValue;
            for (int i = 0; i < RecordSecondOptions.Length; i++)
            {
                int distance = Mathf.Abs(RecordSecondOptions[i] - value);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = RecordSecondOptions[i];
                }
            }
            return best;
        }

        public static bool CloudEnabled
        {
            get { return PlayerPrefs.GetInt(KeyCloud, 0) == 1; }
            set { PlayerPrefs.SetInt(KeyCloud, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static string Endpoint
        {
            get { return PlayerPrefs.GetString(KeyEndpoint, "https://api.openai.com/v1/chat/completions"); }
            set { PlayerPrefs.SetString(KeyEndpoint, value); PlayerPrefs.Save(); }
        }

        public static string Model
        {
            get { return PlayerPrefs.GetString(KeyModel, "gpt-4o-mini"); }
            set { PlayerPrefs.SetString(KeyModel, value); PlayerPrefs.Save(); }
        }

        public static string ApiKey
        {
            get { return PlayerPrefs.GetString(KeyApi, ""); }
            set { PlayerPrefs.SetString(KeyApi, value); PlayerPrefs.Save(); }
        }

        public static bool CanUseCloud
        {
            get
            {
#if BABYCRYLM_PLAY_STORE
                return false;
#else
                return CloudEnabled && !string.IsNullOrWhiteSpace(ApiKey) &&
                       Endpoint.StartsWith("https://");
#endif
            }
        }
    }
}
