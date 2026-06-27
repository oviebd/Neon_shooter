using System.Collections;
using UnityEngine;

namespace NeonSurvivor
{
    public class DamageNumber : MonoBehaviour
    {
        private const float Lifetime = 0.6f;
        private const float FloatDistance = 0.55f;

        private static readonly Color NormalColor = Color.white;
        private static readonly Color CritColor = new Color(1f, 0.92f, 0.2f, 1f);

        private static Font DamageFont =>
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        private TextMesh _textMesh;
        private MeshRenderer _meshRenderer;
        private Coroutine _animateRoutine;

        public void Play(float damage, bool isCrit, System.Action<DamageNumber> onComplete)
        {
            EnsureTextMesh();
            _textMesh.font = DamageFont;
            _textMesh.text = Mathf.RoundToInt(damage).ToString();
            _textMesh.color = isCrit ? CritColor : NormalColor;

            if (_animateRoutine != null)
            {
                StopCoroutine(_animateRoutine);
            }

            _animateRoutine = StartCoroutine(AnimateRoutine(onComplete));
        }

        public void ResetForPool()
        {
            if (_animateRoutine != null)
            {
                StopCoroutine(_animateRoutine);
                _animateRoutine = null;
            }

            if (_textMesh != null)
            {
                Color color = _textMesh.color;
                color.a = 1f;
                _textMesh.color = color;
            }
        }

        private void EnsureTextMesh()
        {
            if (_textMesh != null)
            {
                return;
            }

            _textMesh = GetComponent<TextMesh>();
            if (_textMesh == null)
            {
                _textMesh = gameObject.AddComponent<TextMesh>();
            }

            _textMesh.font = DamageFont;
            _textMesh.anchor = TextAnchor.MiddleCenter;
            _textMesh.alignment = TextAlignment.Center;
            _textMesh.characterSize = 0.12f;
            _textMesh.fontSize = 48;
            _textMesh.fontStyle = FontStyle.Bold;

            _meshRenderer = GetComponent<MeshRenderer>();
            if (_meshRenderer != null)
            {
                _meshRenderer.sortingOrder = 20;
            }
        }

        private IEnumerator AnimateRoutine(System.Action<DamageNumber> onComplete)
        {
            Vector3 startPosition = transform.position;
            Color startColor = _textMesh.color;
            float elapsed = 0f;

            while (elapsed < Lifetime)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / Lifetime);
                transform.position = startPosition + Vector3.up * (FloatDistance * t);

                Color color = startColor;
                color.a = 1f - t;
                _textMesh.color = color;

                yield return null;
            }

            _animateRoutine = null;
            onComplete?.Invoke(this);
        }
    }
}
