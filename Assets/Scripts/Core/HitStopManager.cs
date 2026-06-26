using System.Collections;
using UnityEngine;

namespace NeonSurvivor
{
    public class HitStopManager : MonoBehaviour
    {
        public static HitStopManager Instance { get; private set; }

        [SerializeField] private float hitStopTimeScale = 0.05f;
        [SerializeField] private int frameCount = 3;

        private Coroutine _hitStopRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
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

        public void RequestHitStop()
        {
            if (_hitStopRoutine != null)
            {
                return;
            }

            _hitStopRoutine = StartCoroutine(HitStopRoutine());
        }

        private IEnumerator HitStopRoutine()
        {
            if (Time.timeScale <= 0f)
            {
                _hitStopRoutine = null;
                yield break;
            }

            Time.timeScale = hitStopTimeScale;

            for (int i = 0; i < frameCount; i++)
            {
                yield return new WaitForEndOfFrame();
            }

            if (Mathf.Approximately(Time.timeScale, hitStopTimeScale))
            {
                Time.timeScale = 1f;
            }

            _hitStopRoutine = null;
        }
    }
}
