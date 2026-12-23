using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BabyCryLM
{
    [Serializable]
    public class HistoryData
    {
        public List<BabyCryResult> items = new List<BabyCryResult>();
    }

    public static class HistoryStore
    {
        private static HistoryData _data;
        private static string PathFile
        {
            get { return Path.Combine(Application.persistentDataPath, "babycrylm_history.json"); }
        }

        public static IReadOnlyList<BabyCryResult> Items
        {
            get { EnsureLoaded(); return _data.items; }
        }

        private static void EnsureLoaded()
        {
            if (_data != null) return;
            try
            {
                if (File.Exists(PathFile))
                {
                    _data = JsonUtility.FromJson<HistoryData>(File.ReadAllText(PathFile));
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("History read failed: " + ex.Message);
            }
            if (_data == null) _data = new HistoryData();
            if (_data.items == null) _data.items = new List<BabyCryResult>();
        }

        public static void Add(BabyCryResult result)
        {
            EnsureLoaded();
            _data.items.Insert(0, result);
            if (_data.items.Count > 60)
                _data.items.RemoveRange(60, _data.items.Count - 60);
            Save();
        }

        public static void SetFeedback(string id, int value)
        {
            EnsureLoaded();
            for (int i = 0; i < _data.items.Count; i++)
            {
                if (_data.items[i].id == id)
                {
                    _data.items[i].feedback = value;
                    Save();
                    return;
                }
            }
        }

        public static void Replace(BabyCryResult result)
        {
            EnsureLoaded();
            for (int i = 0; i < _data.items.Count; i++)
            {
                if (_data.items[i].id == result.id)
                {
                    _data.items[i] = result;
                    Save();
                    return;
                }
            }
        }
        public static void Clear()
        {
            _data = new HistoryData();
            try { if (File.Exists(PathFile)) File.Delete(PathFile); }
            catch (Exception ex) { Debug.LogWarning("History clear failed: " + ex.Message); }
        }

        public static int PositiveCount
        {
            get
            {
                EnsureLoaded();
                int n = 0;
                for (int i = 0; i < _data.items.Count; i++)
                    if (_data.items[i].feedback > 0) n++;
                return n;
            }
        }

        private static void Save()
        {
            try
            {
                File.WriteAllText(PathFile, JsonUtility.ToJson(_data, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("History save failed: " + ex.Message);
            }
        }
    }
}