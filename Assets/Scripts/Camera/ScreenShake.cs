using System.Collections;
using UnityEngine;

namespace NeonSurvivor
{
    public class ScreenShake : MonoBehaviour
    {
        public static ScreenShake Instance { get; private set; }

        [SerializeField] private float defaultIntensity = 0.18f;
        [SerializeField] private float defaultDuration = 0.12f;

        private Coroutine _shakeCoroutine;

        public Vector3 Offset { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Shake(float intensity = -1f, float duration = -1f)
        {
            if (intensity < 0f)
            {
                intensity = defaultIntensity;
            }

            if (duration < 0f)
            {
                duration = defaultDuration;
            }

            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
            }

            _shakeCoroutine = StartCoroutine(ShakeCoroutine(intensity, duration));
        }

        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float falloff = 1f - elapsed / duration;
                float x = Random.Range(-1f, 1f) * intensity * falloff;
                float y = Random.Range(-1f, 1f) * intensity * falloff;
                Offset = new Vector3(x, y, 0f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Offset = Vector3.zero;
            _shakeCoroutine = null;
        }
    }
}
