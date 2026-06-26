using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NeonSurvivor
{
    public class GameManager : MonoBehaviour
    {
        public const string ArenaSceneName = "Arena";
        public const string MainMenuSceneName = "MainMenu";

        public static GameManager Instance { get; private set; }

        [SerializeField] private bool pauseTimeOnGameOver = true;

        private int _killCount;
        private bool _isPlaying = true;
        private bool _hasRevivedThisRun;
        private bool _gameOverTriggered;

        public event Action OnKillCountChanged;
        public event Action OnGameOver;

        public int KillCount => _killCount;
        public bool IsPlaying => _isPlaying;
        public bool HasRevivedThisRun => _hasRevivedThisRun;

        public static bool IsGameplayActive =>
            Instance == null || Instance._isPlaying;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            SubscribeToPlayerStats();
            SubscribeToPlayerHealth();
        }

        private void OnDestroy()
        {
            UnsubscribeFromPlayerStats();
            UnsubscribeFromPlayerHealth();

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void RegisterKill(bool isElite)
        {
            if (!_isPlaying)
            {
                return;
            }

            _killCount++;
            OnKillCountChanged?.Invoke();

            if (isElite)
            {
                ScreenShake.Instance?.Shake(0.22f, 0.15f);
            }
        }

        public void HandlePlayerDamaged()
        {
            if (!_isPlaying)
            {
                return;
            }

            ScreenShake.Instance?.Shake();
            HapticsManager.Instance?.VibrateOnPlayerHit();
        }

        public void HandlePlayerLevelUp()
        {
            ScreenFlash.Instance?.PlayLevelUpFlash();
            HapticsManager.Instance?.VibrateOnLevelUp();
            AudioManager.Instance?.PlayLevelUp();
            CameraPunchZoom.Instance?.Punch();
        }

        public void TriggerGameOver()
        {
            if (_gameOverTriggered)
            {
                return;
            }

            _gameOverTriggered = true;
            _isPlaying = false;
            SurvivalTimer.Instance?.SetRunning(false);

            if (pauseTimeOnGameOver)
            {
                Time.timeScale = 0f;
            }

            OnGameOver?.Invoke();
            GameOverUI.Instance?.Show();
        }

        public void RetryRun()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(ArenaSceneName);
        }

        public void StartNewRun()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(ArenaSceneName);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuSceneName);
        }

        /// <summary>
        /// Monetization hook — wire your rewarded-ad SDK callback to <see cref="CompleteAdRevive"/>.
        /// </summary>
        public void OnWatchAdRevive()
        {
            Debug.Log(
                $"{nameof(GameManager)}.{nameof(OnWatchAdRevive)} — hook rewarded ad SDK here, " +
                "then call CompleteAdRevive() on success.");
        }

        /// <summary>
        /// Call from your ad SDK when the rewarded video completes successfully.
        /// </summary>
        public void CompleteAdRevive()
        {
            if (_hasRevivedThisRun || _isPlaying)
            {
                return;
            }

            _hasRevivedThisRun = true;
            _gameOverTriggered = false;
            _isPlaying = true;
            Time.timeScale = 1f;
            SurvivalTimer.Instance?.SetRunning(true);

            PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
            if (health != null)
            {
                health.Revive(0.5f);
            }

            GameOverUI.Instance?.Hide();
        }

        /// <summary>
        /// Monetization hook — wire Unity IAP / RevenueCat subscription flow here.
        /// </summary>
        public void OnSubscribeButtonPressed()
        {
            Debug.Log(
                $"{nameof(GameManager)}.{nameof(OnSubscribeButtonPressed)} — hook IAP / RevenueCat here.");
        }

        public float GetSurvivalTime()
        {
            return SurvivalTimer.Instance != null ? SurvivalTimer.Instance.ElapsedTime : 0f;
        }

        public static string FormatTime(float seconds)
        {
            int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int minutes = totalSeconds / 60;
            int secs = totalSeconds % 60;
            return $"{minutes:00}:{secs:00}";
        }

        private void SubscribeToPlayerStats()
        {
            if (PlayerStats.Instance == null)
            {
                return;
            }

            PlayerStats.Instance.OnLevelUp -= HandlePlayerLevelUp;
            PlayerStats.Instance.OnLevelUp += HandlePlayerLevelUp;
        }

        private void UnsubscribeFromPlayerStats()
        {
            if (PlayerStats.Instance == null)
            {
                return;
            }

            PlayerStats.Instance.OnLevelUp -= HandlePlayerLevelUp;
        }

        private void SubscribeToPlayerHealth()
        {
            PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
            if (health == null)
            {
                return;
            }

            health.OnDamaged -= HandlePlayerDamaged;
            health.OnDeath -= TriggerGameOver;
            health.OnDamaged += HandlePlayerDamaged;
            health.OnDeath += TriggerGameOver;
        }

        private void UnsubscribeFromPlayerHealth()
        {
            PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
            if (health == null)
            {
                return;
            }

            health.OnDamaged -= HandlePlayerDamaged;
            health.OnDeath -= TriggerGameOver;
        }
    }
}
