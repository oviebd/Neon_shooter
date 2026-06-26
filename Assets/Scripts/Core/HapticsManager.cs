using UnityEngine;

namespace NeonSurvivor
{
    /// <summary>
    /// Thin wrapper around device vibration. Swap implementation when integrating Nice Vibrations or similar.
    /// </summary>
    public class HapticsManager : MonoBehaviour
    {
        public static HapticsManager Instance { get; private set; }

        [SerializeField] private bool hapticsEnabled = true;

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

        public void VibrateOnPlayerHit()
        {
            if (!hapticsEnabled)
            {
                return;
            }

            Vibrate();
        }

        public void VibrateOnLevelUp()
        {
            if (!hapticsEnabled)
            {
                return;
            }

            Vibrate();
        }

        public void SetEnabled(bool enabled)
        {
            hapticsEnabled = enabled;
        }

        private static void Vibrate()
        {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
