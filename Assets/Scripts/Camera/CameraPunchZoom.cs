using System.Collections;
using UnityEngine;

namespace NeonSurvivor
{
    public class CameraPunchZoom : MonoBehaviour
    {
        public static CameraPunchZoom Instance { get; private set; }

        [SerializeField] private float punchIntensity = 0.35f;
        [SerializeField] private float punchDuration = 0.18f;

        private Camera _camera;
        private float _baseOrthographicSize;
        private Coroutine _punchRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            _camera = GetComponent<Camera>();

            if (_camera != null && _camera.orthographic)
            {
                _baseOrthographicSize = _camera.orthographicSize;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Punch(float intensity = -1f, float duration = -1f)
        {
            if (_camera == null || !_camera.orthographic)
            {
                return;
            }

            if (intensity < 0f)
            {
                intensity = punchIntensity;
            }

            if (duration < 0f)
            {
                duration = punchDuration;
            }

            if (_punchRoutine != null)
            {
                StopCoroutine(_punchRoutine);
            }

            _punchRoutine = StartCoroutine(PunchRoutine(intensity, duration));
        }

        private IEnumerator PunchRoutine(float intensity, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                float wave = Mathf.Sin(t * Mathf.PI);
                _camera.orthographicSize = _baseOrthographicSize - intensity * wave;
                yield return null;
            }

            _camera.orthographicSize = _baseOrthographicSize;
            _punchRoutine = null;
        }
    }
}
