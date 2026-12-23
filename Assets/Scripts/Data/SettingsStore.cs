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

        public static readonly string[] AgeLabels = { "0–3 月", "3–6 月", "6–12 月", "12 月+" };

        public static int AgeGroup
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyAge, 0), 0, 3); }
            set { PlayerPrefs.SetInt(KeyAge, Mathf.Clamp(value, 0, 3)); PlayerPrefs.Save(); }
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