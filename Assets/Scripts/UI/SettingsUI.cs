using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class SettingsUI : MonoBehaviour
    {
        private const float ButtonPressedScale = 0.95f;
        private const float ButtonPressDuration = 0.08f;

        private static ThemeConfig Theme => ThemeConfig.Instance;

        public static SettingsUI Instance { get; private set; }

        private GameObject _panelRoot;
        private Slider _sfxSlider;
        private Toggle _vibrationToggle;
        private Toggle _vfxQualityToggle;
        private Text _vfxQualityLabel;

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
            RefreshControls();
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

        private void RefreshControls()
        {
            if (_sfxSlider != null)
            {
                _sfxSlider.SetValueWithoutNotify(
                    AudioManager.Instance != null
                        ? AudioManager.Instance.SfxVolume
                        : PlayerPrefs.GetFloat(AudioManager.SfxVolumeKey, 1f));
            }

            if (_vibrationToggle != null)
            {
                bool enabled = HapticsManager.Instance != null
                    ? HapticsManager.Instance.IsEnabled
                    : PlayerPrefs.GetInt(HapticsManager.HapticsEnabledKey, 1) == 1;
                _vibrationToggle.SetIsOnWithoutNotify(enabled);
            }

            if (_vfxQualityToggle != null)
            {
                bool isHigh = VfxManager.Instance != null
                    ? VfxManager.Instance.Quality == VfxQualityLevel.High
                    : PlayerPrefs.GetInt(VfxManager.VfxQualityKey, (int)VfxQualityLevel.High) == (int)VfxQualityLevel.High;
                _vfxQualityToggle.SetIsOnWithoutNotify(isHigh);
                UpdateVfxQualityLabel(isHigh);
            }
        }

        private void EnsureUiBuilt()
        {
            if (_panelRoot != null)
            {
                return;
            }

            Transform existing = transform.Find("SettingsPanel");
            if (existing != null)
            {
                _panelRoot = existing.gameObject;
                CacheReferences();
                WireControls();
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
            Transform parent = canvas != null ? canvas.transform : transform;

            _panelRoot = new GameObject("SettingsPanel");
            _panelRoot.transform.SetParent(parent, false);

            RectTransform panelRect = _panelRoot.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelBackground = _panelRoot.AddComponent<Image>();
            panelBackground.color = Theme.BgOverlayDark;
            panelBackground.raycastTarget = true;

            CreateHeader(_panelRoot.transform, "Settings", 360f);
            _sfxSlider = CreateSliderRow(_panelRoot.transform, "SfxVolumeRow", "SFX Volume", 220f);
            _vibrationToggle = CreateToggleRow(_panelRoot.transform, "VibrationRow", "Vibration", 100f);
            _vfxQualityToggle = CreateToggleRow(_panelRoot.transform, "VfxQualityRow", "VFX Quality", -20f);
            _vfxQualityLabel = _panelRoot.transform.Find("VfxQualityRow/ValueLabel")?.GetComponent<Text>();

            CreateButton(_panelRoot.transform, "CloseButton", "Close", -280f, OnClosePressed);
            WireControls();
        }

        private void CacheReferences()
        {
            Transform panel = _panelRoot.transform;
            _sfxSlider = panel.Find("SfxVolumeRow/Slider")?.GetComponent<Slider>();
            _vibrationToggle = panel.Find("VibrationRow/Toggle")?.GetComponent<Toggle>();
            _vfxQualityToggle = panel.Find("VfxQualityRow/Toggle")?.GetComponent<Toggle>();
            _vfxQualityLabel = panel.Find("VfxQualityRow/ValueLabel")?.GetComponent<Text>();
        }

        private void WireControls()
        {
            if (_sfxSlider != null)
            {
                _sfxSlider.onValueChanged.RemoveListener(HandleSfxVolumeChanged);
                _sfxSlider.onValueChanged.AddListener(HandleSfxVolumeChanged);
            }

            if (_vibrationToggle != null)
            {
                _vibrationToggle.onValueChanged.RemoveListener(HandleVibrationChanged);
                _vibrationToggle.onValueChanged.AddListener(HandleVibrationChanged);
            }

            if (_vfxQualityToggle != null)
            {
                _vfxQualityToggle.onValueChanged.RemoveListener(HandleVfxQualityChanged);
                _vfxQualityToggle.onValueChanged.AddListener(HandleVfxQualityChanged);
            }

            Transform closeButton = _panelRoot != null ? _panelRoot.transform.Find("CloseButton") : null;
            if (closeButton != null)
            {
                UiButtonPressTween.Ensure(closeButton.gameObject, ButtonPressedScale, ButtonPressDuration);
            }
        }

        private static void CreateHeader(Transform parent, string text, float y)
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
            headerText.font = Theme.HeaderFont;
            headerText.text = text;
            headerText.fontSize = 60;
            headerText.alignment = TextAnchor.MiddleCenter;
            headerText.color = Theme.TextPrimary;
        }

        private static Slider CreateSliderRow(Transform parent, string name, string label, float y)
        {
            var rowObject = new GameObject(name);
            rowObject.transform.SetParent(parent, false);
            RectTransform rowRect = rowObject.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.5f, 0.5f);
            rowRect.anchorMax = new Vector2(0.5f, 0.5f);
            rowRect.pivot = new Vector2(0.5f, 0.5f);
            rowRect.anchoredPosition = new Vector2(0f, y);
            rowRect.sizeDelta = new Vector2(760f, 96f);

            CreateRowLabel(rowObject.transform, label, 0f);

            var sliderObject = new GameObject("Slider");
            sliderObject.transform.SetParent(rowObject.transform, false);
            RectTransform sliderRect = sliderObject.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
            sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRect.pivot = new Vector2(0.5f, 0.5f);
            sliderRect.anchoredPosition = new Vector2(120f, 0f);
            sliderRect.sizeDelta = new Vector2(480f, 40f);

            Image background = sliderObject.AddComponent<Image>();
            background.color = Theme.BarTrack;

            Slider slider = sliderObject.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;

            var fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObject.transform, false);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(12f, 10f);
            fillAreaRect.offsetMax = new Vector2(-12f, -10f);

            var fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = Theme.NeonCyanBright;

            var handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderObject.transform, false);
            RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.offsetMin = new Vector2(12f, 0f);
            handleAreaRect.offsetMax = new Vector2(-12f, 0f);

            var handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform handleRect = handle.AddComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(36f, 36f);
            Image handleImage = handle.AddComponent<Image>();
            handleImage.color = Theme.TextSecondary;

            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImage;

            return slider;
        }

        private static Toggle CreateToggleRow(Transform parent, string name, string label, float y)
        {
            var rowObject = new GameObject(name);
            rowObject.transform.SetParent(parent, false);
            RectTransform rowRect = rowObject.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.5f, 0.5f);
            rowRect.anchorMax = new Vector2(0.5f, 0.5f);
            rowRect.pivot = new Vector2(0.5f, 0.5f);
            rowRect.anchoredPosition = new Vector2(0f, y);
            rowRect.sizeDelta = new Vector2(760f, 96f);

            CreateRowLabel(rowObject.transform, label, -140f);

            var valueLabelObject = new GameObject("ValueLabel");
            valueLabelObject.transform.SetParent(rowObject.transform, false);
            RectTransform valueRect = valueLabelObject.AddComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(0.5f, 0.5f);
            valueRect.anchorMax = new Vector2(0.5f, 0.5f);
            valueRect.pivot = new Vector2(0.5f, 0.5f);
            valueRect.anchoredPosition = new Vector2(200f, 0f);
            valueRect.sizeDelta = new Vector2(200f, 48f);
            Text valueText = valueLabelObject.AddComponent<Text>();
            valueText.font = Theme.BodyFont;
            valueText.fontSize = 28;
            valueText.alignment = TextAnchor.MiddleLeft;
            valueText.color = Theme.TextSecondary;

            var toggleObject = new GameObject("Toggle");
            toggleObject.transform.SetParent(rowObject.transform, false);
            RectTransform toggleRect = toggleObject.AddComponent<RectTransform>();
            toggleRect.anchorMin = new Vector2(0.5f, 0.5f);
            toggleRect.anchorMax = new Vector2(0.5f, 0.5f);
            toggleRect.pivot = new Vector2(0.5f, 0.5f);
            toggleRect.anchoredPosition = new Vector2(120f, 0f);
            toggleRect.sizeDelta = new Vector2(96f, 48f);

            Image background = toggleObject.AddComponent<Image>();
            background.color = Theme.ButtonNormal;

            Toggle toggle = toggleObject.AddComponent<Toggle>();
            toggle.targetGraphic = background;

            var checkmarkObject = new GameObject("Checkmark");
            checkmarkObject.transform.SetParent(toggleObject.transform, false);
            RectTransform checkRect = checkmarkObject.AddComponent<RectTransform>();
            checkRect.anchorMin = Vector2.zero;
            checkRect.anchorMax = Vector2.one;
            checkRect.offsetMin = new Vector2(8f, 8f);
            checkRect.offsetMax = new Vector2(-8f, -8f);
            Image checkmark = checkmarkObject.AddComponent<Image>();
            checkmark.color = Theme.ToggleOn;
            toggle.graphic = checkmark;

            toggle.colors = Theme.CreateButtonColors();

            return toggle;
        }

        private static void CreateRowLabel(Transform parent, string text, float x)
        {
            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(parent, false);
            RectTransform labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.5f, 0.5f);
            labelRect.anchorMax = new Vector2(0.5f, 0.5f);
            labelRect.pivot = new Vector2(0.5f, 0.5f);
            labelRect.anchoredPosition = new Vector2(x, 0f);
            labelRect.sizeDelta = new Vector2(280f, 48f);

            Text labelText = labelObject.AddComponent<Text>();
            labelText.font = Theme.BodyFont;
            labelText.text = text;
            labelText.fontSize = 30;
            labelText.alignment = TextAnchor.MiddleRight;
            labelText.color = Theme.TextSecondary;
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
            buttonRect.sizeDelta = new Vector2(480f, 88f);

            Image buttonImage = buttonObject.AddComponent<Image>();
            buttonImage.color = Theme.ButtonNormal;

            Button button = buttonObject.AddComponent<Button>();
            button.colors = Theme.CreateButtonColors();
            button.onClick.AddListener(onClick);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text labelText = labelObject.AddComponent<Text>();
            labelText.font = Theme.BodyFont;
            labelText.text = label;
            labelText.fontSize = 32;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = Theme.TextPrimary;

            UiButtonPressTween.Ensure(buttonObject, ButtonPressedScale, ButtonPressDuration);
        }

        private void HandleSfxVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSfxVolume(value);
                return;
            }

            PlayerPrefs.SetFloat(AudioManager.SfxVolumeKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }

        private void HandleVibrationChanged(bool enabled)
        {
            if (HapticsManager.Instance != null)
            {
                HapticsManager.Instance.SetEnabled(enabled);
                return;
            }

            PlayerPrefs.SetInt(HapticsManager.HapticsEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void HandleVfxQualityChanged(bool isHigh)
        {
            var quality = isHigh ? VfxQualityLevel.High : VfxQualityLevel.Low;
            if (VfxManager.Instance != null)
            {
                VfxManager.Instance.SetQuality(quality);
            }
            else
            {
                PlayerPrefs.SetInt(VfxManager.VfxQualityKey, (int)quality);
                PlayerPrefs.Save();
            }

            UpdateVfxQualityLabel(isHigh);
        }

        private void UpdateVfxQualityLabel(bool isHigh)
        {
            if (_vfxQualityLabel != null)
            {
                _vfxQualityLabel.text = isHigh ? "High" : "Low";
            }
        }

        private static void OnClosePressed()
        {
            AudioManager.Instance?.PlayUiClick();
            Instance?.Hide();
        }
    }
}
