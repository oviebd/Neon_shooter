using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class GameHud : MonoBehaviour
    {
        private const float BarFillDuration = 0.15f;

        [SerializeField] private Text levelText;
        [SerializeField] private Text xpText;
        [SerializeField] private Image xpFill;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text healthText;
        [SerializeField] private Text timerText;
        [SerializeField] private Text killsText;

        private static ThemeConfig Theme => ThemeConfig.Instance;

        private PlayerHealth _playerHealth;
        private float _lastXpFillTarget = -1f;
        private float _lastHpFillTarget = -1f;
        private Tween _xpFillTween;
        private Tween _hpFillTween;

        private void OnEnable()
        {
            ApplyTheme();
            Subscribe();
            Refresh();
        }

        private void Start()
        {
            ApplyTheme();
            CachePlayerHealth();
            Subscribe();
            Refresh();
        }

        private void OnDisable()
        {
            KillBarTweens();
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
            ApplyTheme();
            Refresh();
        }

        private void ApplyTheme()
        {
            if (Theme == null)
            {
                return;
            }

            if (healthFill != null)
            {
                healthFill.color = Theme.HpRed;
            }

            if (xpFill != null)
            {
                xpFill.color = Theme.XpGreen;
            }

            ApplyHudTextTheme(levelText, 28);
            ApplyHudTextTheme(timerText, 30);
            ApplyHudTextTheme(killsText, 28);
            ApplyHudTextTheme(healthText, 22);

            if (xpText != null)
            {
                xpText.font = Theme.BodyFont;
                xpText.color = Theme.TextSecondary;
            }
        }

        private static void ApplyHudTextTheme(Text text, int fontSize)
        {
            if (text == null || Theme == null)
            {
                return;
            }

            text.font = Theme.BodyFont;
            text.fontSize = fontSize;
            text.color = Theme.TextPrimary;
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

            AnimateBarFill(xpFill, fill, ref _lastXpFillTarget, ref _xpFillTween);
        }

        private void RefreshHealth()
        {
            if (_playerHealth == null)
            {
                return;
            }

            float maxHealth = Mathf.Max(1f, _playerHealth.MaxHealth);
            float fill = _playerHealth.CurrentHealth / maxHealth;

            AnimateBarFill(healthFill, fill, ref _lastHpFillTarget, ref _hpFillTween);

            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(_playerHealth.CurrentHealth)}/{Mathf.CeilToInt(maxHealth)}";
            }
        }

        private static void AnimateBarFill(Image bar, float targetFill, ref float lastTarget, ref Tween tween)
        {
            if (bar == null)
            {
                return;
            }

            targetFill = Mathf.Clamp01(targetFill);

            if (lastTarget < 0f)
            {
                bar.fillAmount = targetFill;
                lastTarget = targetFill;
                return;
            }

            if (Mathf.Approximately(lastTarget, targetFill))
            {
                return;
            }

            lastTarget = targetFill;
            tween?.Kill();
            tween = bar
                .DOFillAmount(targetFill, BarFillDuration)
                .SetEase(Ease.OutQuad);
        }

        private void KillBarTweens()
        {
            _xpFillTween?.Kill();
            _xpFillTween = null;
            _hpFillTween?.Kill();
            _hpFillTween = null;
            _lastXpFillTarget = -1f;
            _lastHpFillTarget = -1f;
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
