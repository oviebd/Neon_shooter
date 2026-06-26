using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class GameHud : MonoBehaviour
    {
        [SerializeField] private Text levelText;
        [SerializeField] private Text xpText;
        [SerializeField] private Image xpFill;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text healthText;
        [SerializeField] private Text timerText;
        [SerializeField] private Text killsText;

        private PlayerHealth _playerHealth;

        private void OnEnable()
        {
            Subscribe();
            Refresh();
        }

        private void Start()
        {
            CachePlayerHealth();
            Subscribe();
            Refresh();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Update()
        {
            Refresh();
        }

        public void Bind(
            Text level,
            Text xp,
            Image xpBar,
            Image hpBar = null,
            Text hpLabel = null,
            Text timer = null,
            Text kills = null)
        {
            levelText = level;
            xpText = xp;
            xpFill = xpBar;
            healthFill = hpBar;
            healthText = hpLabel;
            timerText = timer;
            killsText = kills;
            Refresh();
        }

        private void CachePlayerHealth()
        {
            if (_playerHealth != null)
            {
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerHealth = player.GetComponent<PlayerHealth>();
            }
        }

        private void Subscribe()
        {
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.OnLevelUp -= Refresh;
                PlayerStats.Instance.OnStatsChanged -= Refresh;
                PlayerStats.Instance.OnLevelUp += Refresh;
                PlayerStats.Instance.OnStatsChanged += Refresh;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnKillCountChanged -= RefreshKills;
                GameManager.Instance.OnKillCountChanged += RefreshKills;
            }
        }

        private void Unsubscribe()
        {
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.OnLevelUp -= Refresh;
                PlayerStats.Instance.OnStatsChanged -= Refresh;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnKillCountChanged -= RefreshKills;
            }
        }

        private void Refresh()
        {
            CachePlayerHealth();
            RefreshStats();
            RefreshHealth();
            RefreshTimer();
            RefreshKills();
        }

        private void RefreshStats()
        {
            if (PlayerStats.Instance == null)
            {
                return;
            }

            int xpNeeded = Mathf.Max(1, PlayerStats.Instance.XpToNextLevel);
            float fill = (float)PlayerStats.Instance.CurrentXp / xpNeeded;

            if (levelText != null)
            {
                levelText.text = $"Lv {PlayerStats.Instance.Level}";
            }

            if (xpText != null)
            {
                xpText.text = $"XP {PlayerStats.Instance.CurrentXp}/{xpNeeded}";
            }

            if (xpFill != null)
            {
                xpFill.fillAmount = fill;
            }
        }

        private void RefreshHealth()
        {
            if (_playerHealth == null)
            {
                return;
            }

            float maxHealth = Mathf.Max(1f, _playerHealth.MaxHealth);
            float fill = _playerHealth.CurrentHealth / maxHealth;

            if (healthFill != null)
            {
                healthFill.fillAmount = fill;
            }

            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(_playerHealth.CurrentHealth)}/{Mathf.CeilToInt(maxHealth)}";
            }
        }

        private void RefreshTimer()
        {
            if (timerText == null)
            {
                return;
            }

            float elapsed = SurvivalTimer.Instance != null ? SurvivalTimer.Instance.ElapsedTime : 0f;
            timerText.text = GameManager.FormatTime(elapsed);
        }

        private void RefreshKills()
        {
            if (killsText == null)
            {
                return;
            }

            int kills = GameManager.Instance != null ? GameManager.Instance.KillCount : 0;
            killsText.text = $"Kills {kills}";
        }
    }
}
