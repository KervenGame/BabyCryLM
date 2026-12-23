using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BabyCryLM
{
    /// <summary>
    /// Reports pointer down/up on the listen orb. A short stillness check keeps swipes
    /// over the scrollable page from starting a recording, while still reacting fast
    /// enough to feel like a direct press. Button.onClick alone is unreliable inside
    /// a ScrollRect once the finger moves a few pixels.
    /// </summary>
    public class OrbPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float CommitDelay = 0.12f;
        private const float DragTolerance = 22f;

        public event Action Pressed;
        public event Action Released;

        public bool IsPressed { get; private set; }

        private bool _committed;
        private bool _aborted;
        private Vector2 _downPosition;
        private Coroutine _commit;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsPressed) return;
            IsPressed = true;
            _committed = false;
            _aborted = false;
            _downPosition = eventData.position;
            _commit = StartCoroutine(CommitWhenStill());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!IsPressed) return;
            IsPressed = false;
            if (_commit != null)
            {
                StopCoroutine(_commit);
                _commit = null;
            }
            if (_committed)
            {
                _committed = false;
                var released = Released;
                if (released != null) released();
            }
            else if (!_aborted)
            {
                // Quick tap that ended before the stillness check: treat it as a
                // normal press and release so tap-to-record still works.
                var pressed = Pressed;
                if (pressed != null) pressed();
                var released = Released;
                if (released != null) released();
            }
        }

        private IEnumerator CommitWhenStill()
        {
            float waited = 0f;
            while (waited < CommitDelay)
            {
                if (!IsPressed || !Input.GetMouseButton(0))
                {
                    _aborted = true;
                    yield break;
                }
                if (((Vector2)Input.mousePosition - _downPosition).sqrMagnitude > DragTolerance * DragTolerance)
                {
                    // The gesture is a scroll, not a press.
                    _aborted = true;
                    yield break;
                }
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            _commit = null;
            if (!IsPressed)
            {
                _aborted = true;
                yield break;
            }
            _committed = true;
            var pressed = Pressed;
            if (pressed != null) pressed();
        }

        private void OnDisable()
        {
            if (_commit != null)
            {
                StopCoroutine(_commit);
                _commit = null;
            }
            if (!IsPressed) return;
            IsPressed = false;
            if (!_committed) return;
            _committed = false;
            var released = Released;
            if (released != null) released();
        }
    }
}
