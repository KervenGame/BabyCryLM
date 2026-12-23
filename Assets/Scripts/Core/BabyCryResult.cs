using System;
using System.Collections.Generic;

namespace BabyCryLM
{
    [Serializable]
    public class CryCandidate
    {
        public string intent;
        public string label;
        public float probability;
    }

    [Serializable]
    public class BabyCryResult
    {
        public string id;
        public string createdAt;
        public string intent;
        public string label;
        public string glyph;
        public string phrase;
        public string tip;
        public string cues;
        public string engine;
        public float confidence;
        public float arousal;
        public int intensity;
        public bool uncertain;
        public bool urgent;
        public int feedback;
        public List<CryCandidate> top3 = new List<CryCandidate>();

        public static BabyCryResult CreateEmpty()
        {
            return new BabyCryResult
            {
                id = Guid.NewGuid().ToString("N"),
                createdAt = DateTime.UtcNow.ToString("o"),
                top3 = new List<CryCandidate>()
            };
        }
    }
}