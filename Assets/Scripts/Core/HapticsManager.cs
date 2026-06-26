using UnityEngine;

namespace NeonSurvivor
{
    /// <summary>
    /// Thin wrapper around device vibration. Swap implementation when integrating Nice Vibrations or similar.
    /// </summary>
    public class HapticsManager : MonoBehaviour
    {
        public const string HapticsEnabledKey = "NeonSurvivor_HapticsEnabled";

        public static HapticsManager Instance { get; private set; }

        [SerializeField] private bool hapticsEnabled = true;

        public bool IsEnabled => hapticsEnabled;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            hapticsEnabled = PlayerPrefs.GetInt(HapticsEnabledKey, hapticsEnabled ? 1 : 0) == 1;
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
            PlayerPrefs.SetInt(HapticsEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private static void Vibrate()
        {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
