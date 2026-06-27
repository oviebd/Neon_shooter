using UnityEngine;

namespace NeonSurvivor
{
    public class MainMenuShowcaseAnimator : MonoBehaviour
    {
        private RectTransform _bobTarget;
        private RectTransform _swayTarget;
        private float _bobAmplitude = 10f;
        private float _bobPeriod = 2f;
        private float _swayAngle = 3f;
        private float _swayPeriod = 4f;
        private Vector2 _bobOrigin;
        private float _phaseOffset;

        public void Configure(RectTransform bobTarget, RectTransform swayTarget)
        {
            _bobTarget = bobTarget != null ? bobTarget : transform as RectTransform;
            _swayTarget = swayTarget != null ? swayTarget : _bobTarget;

            if (_bobTarget != null)
            {
                _bobOrigin = _bobTarget.anchoredPosition;
            }

            _phaseOffset = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Awake()
        {
            if (_bobTarget == null)
            {
                Configure(transform as RectTransform, transform as RectTransform);
            }
        }

        private void Update()
        {
            float time = Time.unscaledTime + _phaseOffset;

            if (_bobTarget != null)
            {
                float bobOffset = Mathf.Sin(time * (Mathf.PI * 2f / _bobPeriod)) * _bobAmplitude;
                _bobTarget.anchoredPosition = _bobOrigin + new Vector2(0f, bobOffset);
            }

            if (_swayTarget != null)
            {
                float sway = Mathf.Sin(time * (Mathf.PI * 2f / _swayPeriod)) * _swayAngle;
                _swayTarget.localRotation = Quaternion.Euler(0f, 0f, sway);
            }
        }
    }
}
