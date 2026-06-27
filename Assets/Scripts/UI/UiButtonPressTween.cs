using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NeonSurvivor
{
    [DisallowMultipleComponent]
    public sealed class UiButtonPressTween : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.95f;
        [SerializeField] private float tweenDuration = 0.08f;

        private Transform _targetTransform;
        private Vector3 _normalScale;
        private bool _isPressed;

        public void Configure(float scale, float duration)
        {
            pressedScale = scale;
            tweenDuration = duration;
        }

        private void Awake()
        {
            _targetTransform = transform;
            _normalScale = _targetTransform.localScale;
        }

        private void OnDisable()
        {
            _isPressed = false;
            RestoreScaleImmediate();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Button button = GetComponent<Button>();
            if (button != null && !button.interactable)
            {
                return;
            }

            _isPressed = true;
            TweenToScale(_normalScale * pressedScale);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_isPressed)
            {
                return;
            }

            _isPressed = false;
            TweenToScale(_normalScale);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_isPressed)
            {
                return;
            }

            _isPressed = false;
            TweenToScale(_normalScale);
        }

        private void TweenToScale(Vector3 targetScale)
        {
            _targetTransform.DOKill();
            _targetTransform
                .DOScale(targetScale, tweenDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        private void RestoreScaleImmediate()
        {
            if (_targetTransform == null)
            {
                return;
            }

            _targetTransform.DOKill();
            _targetTransform.localScale = _normalScale;
        }

        public static void Ensure(GameObject target, float pressedScale, float duration)
        {
            if (target == null)
            {
                return;
            }

            UiButtonPressTween pressTween = target.GetComponent<UiButtonPressTween>();
            if (pressTween == null)
            {
                pressTween = target.AddComponent<UiButtonPressTween>();
            }

            pressTween.Configure(pressedScale, duration);
        }
    }
}
