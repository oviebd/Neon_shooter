using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class GameOverUI : MonoBehaviour
    {
        public static GameOverUI Instance { get; private set; }

        private GameObject _panelRoot;
        private Text _timeText;
        private Text _killsText;
        private Text _bestTimeText;
        private Text _bestKillsText;
        private Button _retryButton;
        private Button _reviveButton;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            EnsureUiBuilt();
            Hide();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Show()
        {
            EnsureUiBuilt();
            RefreshStats();
            _panelRoot.SetActive(true);
            _panelRoot.transform.SetAsLastSibling();
        }

        public void Hide()
        {
            if (_panelRoot != null)
            {
                _panelRoot.SetActive(false);
            }
        }

        private static readonly Color StatColor = new Color(0.85f, 0.92f, 1f, 1f);
        private static readonly Color NewBestColor = new Color(1f, 0.85f, 0.25f, 1f);

        private void RefreshStats()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            float survivalTime = manager.GetSurvivalTime();
            int killCount = manager.KillCount;
            HighScoreManager.RunRecordResult recordResult = HighScoreManager.Instance != null
                ? HighScoreManager.Instance.RecordRun(survivalTime, killCount)
                : default;

            if (_timeText != null)
            {
                _timeText.text = FormatRunStat(
                    "Survived",
                    GameManager.FormatTime(survivalTime),
                    recordResult.NewBestTime);
                _timeText.color = recordResult.NewBestTime ? NewBestColor : StatColor;
            }

            if (_killsText != null)
            {
                _killsText.text = FormatRunStat(
                    "Kills",
                    killCount.ToString(),
                    recordResult.NewBestKills);
                _killsText.color = recordResult.NewBestKills ? NewBestColor : StatColor;
            }

            float bestTime = HighScoreManager.GetBestSurvivalTime();
            int bestKills = HighScoreManager.GetBestKillCount();

            if (_bestTimeText != null)
            {
                _bestTimeText.text = bestTime > 0f
                    ? $"Best Time: {GameManager.FormatTime(bestTime)}"
                    : "Best Time: --:--";
                _bestTimeText.color = StatColor;
            }

            if (_bestKillsText != null)
            {
                _bestKillsText.text = bestKills > 0
                    ? $"Best Kills: {bestKills}"
                    : "Best Kills: 0";
                _bestKillsText.color = StatColor;
            }

            if (_reviveButton != null)
            {
                _reviveButton.interactable = !manager.HasRevivedThisRun;
            }
        }

        private static string FormatRunStat(string label, string value, bool isNewBest)
        {
            return isNewBest ? $"{label}: {value}  New Best!" : $"{label}: {value}";
        }

        private void EnsureUiBuilt()
        {
            if (_panelRoot != null)
            {
                return;
            }

            Transform existing = transform.Find("GameOverPanel");
            if (existing != null)
            {
                _panelRoot = existing.gameObject;
                CacheReferences();
                WireButtons();
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
            Transform parent = canvas != null ? canvas.transform : transform;

            _panelRoot = new GameObject("GameOverPanel");
            _panelRoot.transform.SetParent(parent, false);

            RectTransform panelRect = _panelRoot.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelBackground = _panelRoot.AddComponent<Image>();
            panelBackground.color = new Color(0.03f, 0.05f, 0.1f, 0.92f);
            panelBackground.raycastTarget = true;

            CreateHeader(_panelRoot.transform, "Game Over", -120f, 64);
            _timeText = CreateStatText(_panelRoot.transform, "TimeStat", "Survived: 00:00", -60f);
            _killsText = CreateStatText(_panelRoot.transform, "KillsStat", "Kills: 0", 0f);
            _bestTimeText = CreateStatText(_panelRoot.transform, "BestTimeStat", "Best Time: --:--", 60f);
            _bestKillsText = CreateStatText(_panelRoot.transform, "BestKillsStat", "Best Kills: 0", 120f);

            _retryButton = CreateButton(_panelRoot.transform, "RetryButton", "Retry", -200f, OnRetryPressed);
            _reviveButton = CreateButton(_panelRoot.transform, "ReviveButton", "Revive (Watch Ad)", -320f, OnRevivePressed);

            var reviveHint = new GameObject("ReviveHint");
            reviveHint.transform.SetParent(_panelRoot.transform, false);
            RectTransform hintRect = reviveHint.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0.5f, 0.5f);
            hintRect.anchorMax = new Vector2(0.5f, 0.5f);
            hintRect.pivot = new Vector2(0.5f, 0.5f);
            hintRect.anchoredPosition = new Vector2(0f, -400f);
            hintRect.sizeDelta = new Vector2(800f, 48f);
            Text hintText = reviveHint.AddComponent<Text>();
            hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hintText.fontSize = 22;
            hintText.alignment = TextAnchor.MiddleCenter;
            hintText.color = new Color(0.7f, 0.75f, 0.85f, 1f);
            hintText.text = "One revive per run via rewarded ad";
        }

        private void CacheReferences()
        {
            Transform panel = _panelRoot.transform;
            _timeText = panel.Find("TimeStat")?.GetComponent<Text>();
            _killsText = panel.Find("KillsStat")?.GetComponent<Text>();
            _bestTimeText = panel.Find("BestTimeStat")?.GetComponent<Text>();
            _bestKillsText = panel.Find("BestKillsStat")?.GetComponent<Text>();
            _retryButton = panel.Find("RetryButton")?.GetComponent<Button>();
            _reviveButton = panel.Find("ReviveButton")?.GetComponent<Button>();
            EnsureLegacyBestStats();
        }

        private void EnsureLegacyBestStats()
        {
            if (_panelRoot == null)
            {
                return;
            }

            if (_bestTimeText == null)
            {
                _bestTimeText = CreateStatText(_panelRoot.transform, "BestTimeStat", "Best Time: --:--", 60f);
            }

            if (_bestKillsText == null)
            {
                _bestKillsText = CreateStatText(_panelRoot.transform, "BestKillsStat", "Best Kills: 0", 120f);
            }
        }

        private void WireButtons()
        {
            if (_retryButton != null)
            {
                _retryButton.onClick.RemoveAllListeners();
                _retryButton.onClick.AddListener(OnRetryPressed);
            }

            if (_reviveButton != null)
            {
                _reviveButton.onClick.RemoveAllListeners();
                _reviveButton.onClick.AddListener(OnRevivePressed);
            }
        }

        private static void CreateHeader(Transform parent, string text, float y, int fontSize)
        {
            var headerObject = new GameObject("Header");
            headerObject.transform.SetParent(parent, false);
            RectTransform headerRect = headerObject.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0.5f, 0.5f);
            headerRect.anchorMax = new Vector2(0.5f, 0.5f);
            headerRect.pivot = new Vector2(0.5f, 0.5f);
            headerRect.anchoredPosition = new Vector2(0f, y);
            headerRect.sizeDelta = new Vector2(900f, 100f);

            Text headerText = headerObject.AddComponent<Text>();
            headerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            headerText.text = text;
            headerText.fontSize = fontSize;
            headerText.alignment = TextAnchor.MiddleCenter;
            headerText.color = Color.white;
        }

        private static Text CreateStatText(Transform parent, string name, string text, float y)
        {
            var statObject = new GameObject(name);
            statObject.transform.SetParent(parent, false);
            RectTransform statRect = statObject.AddComponent<RectTransform>();
            statRect.anchorMin = new Vector2(0.5f, 0.5f);
            statRect.anchorMax = new Vector2(0.5f, 0.5f);
            statRect.pivot = new Vector2(0.5f, 0.5f);
            statRect.anchoredPosition = new Vector2(0f, y);
            statRect.sizeDelta = new Vector2(800f, 64f);

            Text statText = statObject.AddComponent<Text>();
            statText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            statText.text = text;
            statText.fontSize = 36;
            statText.alignment = TextAnchor.MiddleCenter;
            statText.color = new Color(0.85f, 0.92f, 1f, 1f);
            return statText;
        }

        private static Button CreateButton(Transform parent, string name, string label, float y, UnityEngine.Events.UnityAction onClick)
        {
            var buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            RectTransform buttonRect = buttonObject.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = new Vector2(0f, y);
            buttonRect.sizeDelta = new Vector2(520f, 88f);

            Image buttonImage = buttonObject.AddComponent<Image>();
            buttonImage.color = new Color(0.14f, 0.2f, 0.34f, 0.98f);

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.22f, 0.3f, 0.48f, 1f);
            colors.pressedColor = new Color(0.3f, 0.4f, 0.58f, 1f);
            button.colors = colors;
            button.onClick.AddListener(onClick);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text labelText = labelObject.AddComponent<Text>();
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelText.text = label;
            labelText.fontSize = 32;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = Color.white;

            return button;
        }

        private static void OnRetryPressed()
        {
            AudioManager.Instance?.PlayUiClick();
            GameManager.Instance?.RetryRun();
        }

        private static void OnRevivePressed()
        {
            AudioManager.Instance?.PlayUiClick();
            GameManager.Instance?.OnWatchAdRevive();
        }
    }
}
