using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class MainMenuUI : MonoBehaviour
    {
        private const float ButtonPressedScale = 0.95f;
        private const float ButtonPressDuration = 0.08f;

        private Text _bestTimeText;
        private Text _bestKillsText;

        private void Awake()
        {
            EnsureCanvasScale();
            EnsureEventSystem();
            EnsureUiBuilt();
        }

        private void OnEnable()
        {
            RefreshHighScores();
        }

        private void EnsureCanvasScale()
        {
            RectTransform canvasRect = transform as RectTransform;
            if (canvasRect != null && canvasRect.localScale == Vector3.zero)
            {
                canvasRect.localScale = Vector3.one;
            }
        }

        private void EnsureUiBuilt()
        {
            Transform panelTransform = transform.Find("MainMenuPanel");
            if (panelTransform == null)
            {
                BuildMainMenuPanel();
                panelTransform = transform.Find("MainMenuPanel");
            }

            EnsureVisualDecorations(panelTransform);
            EnsureHighScoreDisplay(panelTransform);
            EnsureSettingsButton(panelTransform);
            EnsureSettingsUi();
            RefreshHighScores();
        }

        private static void EnsureVisualDecorations(Transform panelTransform)
        {
            if (panelTransform == null)
            {
                return;
            }

            MainMenuVisuals.EnsureAmbientParticles(panelTransform);
            MainMenuVisuals.EnsureRobotShowcase(panelTransform);
            MainMenuVisuals.EnsureSciFiButtonStyle(panelTransform.Find("PlayButton"));
            MainMenuVisuals.EnsureSciFiButtonStyle(panelTransform.Find("SubscribeButton"));
            MainMenuVisuals.EnsureSciFiButtonStyle(panelTransform.Find("SettingsButton"));
            WireMenuButtonPressTweens(panelTransform);
        }

        private static void WireMenuButtonPressTweens(Transform panelTransform)
        {
            if (panelTransform == null)
            {
                return;
            }

            WireButtonPressTween(panelTransform.Find("PlayButton"));
            WireButtonPressTween(panelTransform.Find("SubscribeButton"));
            WireButtonPressTween(panelTransform.Find("SettingsButton"));
        }

        private static void WireButtonPressTween(Transform buttonTransform)
        {
            if (buttonTransform == null)
            {
                return;
            }

            UiButtonPressTween.Ensure(buttonTransform.gameObject, ButtonPressedScale, ButtonPressDuration);
        }

        private void EnsureSettingsUi()
        {
            if (SettingsUI.Instance != null || GetComponentInChildren<SettingsUI>(true) != null)
            {
                return;
            }

            var settingsObject = new GameObject("SettingsUI");
            settingsObject.transform.SetParent(transform, false);
            settingsObject.AddComponent<SettingsUI>();
        }

        private void BuildMainMenuPanel()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080f, 1920f);
                gameObject.AddComponent<GraphicRaycaster>();
            }

            var panel = new GameObject("MainMenuPanel");
            panel.transform.SetParent(transform, false);
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelBackground = panel.AddComponent<Image>();
            panelBackground.color = new Color(0.04f, 0.06f, 0.12f, 1f);

            MainMenuVisuals.EnsureAmbientParticles(panel.transform);
            MainMenuVisuals.EnsureRobotShowcase(panel.transform);
            CreateTitle(panel.transform);
            CreateButton(panel.transform, "PlayButton", "Play", 80f, OnPlayPressed);
            CreateButton(panel.transform, "SubscribeButton", "Subscribe", -60f, OnSubscribePressed);

            var subtitleObject = new GameObject("Subtitle");
            subtitleObject.transform.SetParent(panel.transform, false);
            RectTransform subtitleRect = subtitleObject.AddComponent<RectTransform>();
            subtitleRect.anchorMin = new Vector2(0.5f, 0.5f);
            subtitleRect.anchorMax = new Vector2(0.5f, 0.5f);
            subtitleRect.pivot = new Vector2(0.5f, 0.5f);
            subtitleRect.anchoredPosition = new Vector2(0f, 280f);
            subtitleRect.sizeDelta = new Vector2(900f, 60f);
            Text subtitleText = subtitleObject.AddComponent<Text>();
            subtitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            subtitleText.text = "Survive. Level up. Repeat.";
            subtitleText.fontSize = 28;
            subtitleText.alignment = TextAnchor.MiddleCenter;
            subtitleText.color = new Color(0.65f, 0.75f, 0.9f, 1f);
        }

        private void EnsureHighScoreDisplay(Transform panelTransform)
        {
            if (panelTransform == null)
            {
                return;
            }

            _bestTimeText = EnsureStatText(panelTransform, "BestTimeStat", 200f, _bestTimeText);
            _bestKillsText = EnsureStatText(panelTransform, "BestKillsStat", 150f, _bestKillsText);
        }

        private static Text EnsureStatText(Transform parent, string name, float y, Text existing)
        {
            if (existing != null)
            {
                return existing;
            }

            Transform statTransform = parent.Find(name);
            if (statTransform != null)
            {
                return statTransform.GetComponent<Text>();
            }

            var statObject = new GameObject(name);
            statObject.transform.SetParent(parent, false);
            RectTransform statRect = statObject.AddComponent<RectTransform>();
            statRect.anchorMin = new Vector2(0.5f, 0.5f);
            statRect.anchorMax = new Vector2(0.5f, 0.5f);
            statRect.pivot = new Vector2(0.5f, 0.5f);
            statRect.anchoredPosition = new Vector2(0f, y);
            statRect.sizeDelta = new Vector2(800f, 48f);

            Text statText = statObject.AddComponent<Text>();
            statText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            statText.fontSize = 30;
            statText.alignment = TextAnchor.MiddleCenter;
            statText.color = new Color(0.8f, 0.88f, 1f, 1f);
            return statText;
        }

        private void EnsureSettingsButton(Transform panelTransform)
        {
            if (panelTransform == null || panelTransform.Find("SettingsButton") != null)
            {
                return;
            }

            var buttonObject = new GameObject("SettingsButton");
            buttonObject.transform.SetParent(panelTransform, false);
            RectTransform buttonRect = buttonObject.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(1f, 1f);
            buttonRect.anchorMax = new Vector2(1f, 1f);
            buttonRect.pivot = new Vector2(1f, 1f);
            buttonRect.anchoredPosition = new Vector2(-32f, -32f);
            buttonRect.sizeDelta = new Vector2(160f, 72f);

            Image buttonImage = buttonObject.AddComponent<Image>();
            buttonImage.color = new Color(0.12f, 0.18f, 0.32f, 0.98f);

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.2f, 0.28f, 0.45f, 1f);
            colors.pressedColor = new Color(0.28f, 0.38f, 0.58f, 1f);
            button.colors = colors;
            button.onClick.AddListener(OnSettingsPressed);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text labelText = labelObject.AddComponent<Text>();
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelText.text = "Settings";
            labelText.fontSize = 26;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = Color.white;

            MainMenuVisuals.EnsureSciFiButtonStyle(buttonObject.transform);
            WireButtonPressTween(buttonObject.transform);
        }

        private void RefreshHighScores()
        {
            float bestTime = HighScoreManager.GetBestSurvivalTime();
            int bestKills = HighScoreManager.GetBestKillCount();

            if (_bestTimeText != null)
            {
                _bestTimeText.text = bestTime > 0f
                    ? $"Best Time: {GameManager.FormatTime(bestTime)}"
                    : "Best Time: --:--";
            }

            if (_bestKillsText != null)
            {
                _bestKillsText.text = bestKills > 0
                    ? $"Best Kills: {bestKills}"
                    : "Best Kills: 0";
            }
        }

        private static void CreateTitle(Transform parent)
        {
            var titleObject = new GameObject("Title");
            titleObject.transform.SetParent(parent, false);
            RectTransform titleRect = titleObject.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.5f);
            titleRect.anchorMax = new Vector2(0.5f, 0.5f);
            titleRect.pivot = new Vector2(0.5f, 0.5f);
            titleRect.anchoredPosition = new Vector2(0f, 420f);
            titleRect.sizeDelta = new Vector2(900f, 120f);

            Text titleText = titleObject.AddComponent<Text>();
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.text = "Neon Survivor";
            titleText.fontSize = 72;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = new Color(0.4f, 0.95f, 1f, 1f);
        }

        private static void CreateButton(
            Transform parent,
            string name,
            string label,
            float y,
            UnityEngine.Events.UnityAction onClick)
        {
            var buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            RectTransform buttonRect = buttonObject.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = new Vector2(0f, y);
            buttonRect.sizeDelta = new Vector2(560f, 96f);

            Image buttonImage = buttonObject.AddComponent<Image>();
            buttonImage.color = new Color(0.12f, 0.18f, 0.32f, 0.98f);

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.2f, 0.28f, 0.45f, 1f);
            colors.pressedColor = new Color(0.28f, 0.38f, 0.58f, 1f);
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
            labelText.fontSize = 36;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = Color.white;

            MainMenuVisuals.EnsureSciFiButtonStyle(buttonObject.transform);
            WireButtonPressTween(buttonObject.transform);
        }

        private static void OnPlayPressed()
        {
            AudioManager.Instance?.PlayUiClick();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartNewRun();
                return;
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene(GameManager.ArenaSceneName);
        }

        private static void OnSettingsPressed()
        {
            AudioManager.Instance?.PlayUiClick();
            SettingsUI.Instance?.Show();
        }

        private static void OnSubscribePressed()
        {
            AudioManager.Instance?.PlayUiClick();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSubscribeButtonPressed();
                return;
            }

            Debug.Log(
                $"{nameof(MainMenuUI)} — no {nameof(GameManager)} in scene. " +
                $"Wire {nameof(GameManager.OnSubscribeButtonPressed)} when integrating IAP.");
        }

        private static void EnsureEventSystem()
        {
            EventSystemUtility.EnsureEventSystem();
        }
    }
}
