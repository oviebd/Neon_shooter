using UnityEngine;

namespace NeonSurvivor
{
    public class SurvivalTimer : MonoBehaviour
    {
        public static SurvivalTimer Instance { get; private set; }

        [SerializeField] private bool startOnAwake = true;

        private bool _isRunning;

        public float ElapsedTime { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _isRunning = startOnAwake;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (!_isRunning)
            {
                return;
            }

            ElapsedTime += Time.deltaTime;
        }

        public void ResetTimer()
        {
            ElapsedTime = 0f;
        }

        public void SetRunning(bool isRunning)
        {
            _isRunning = isRunning;
        }
    }
}
