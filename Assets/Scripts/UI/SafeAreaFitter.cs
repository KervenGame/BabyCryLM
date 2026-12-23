using UnityEngine;

namespace BabyCryLM
{
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rt;
        private Rect _last;

        private void Awake() { _rt = (RectTransform)transform; Apply(); }
        private void Update()
        {
            if (_last != Screen.safeArea) Apply();
        }

        private void Apply()
        {
            Rect safe = Screen.safeArea;
            _last = safe;
            Vector2 min = safe.position;
            Vector2 max = safe.position + safe.size;
            min.x /= Screen.width;
            min.y /= Screen.height;
            max.x /= Screen.width;
            max.y /= Screen.height;
            _rt.anchorMin = min;
            _rt.anchorMax = max;
            _rt.offsetMin = Vector2.zero;
            _rt.offsetMax = Vector2.zero;
        }
    }
}