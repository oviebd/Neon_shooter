using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class AbilityHud : MonoBehaviour
    {
        private const float ButtonSize = 100f;
        private const float ButtonSpacing = 16f;
        private const float EdgeMargin = 24f;

        private DashAbility _dashAbility;
        private ShieldBubbleAbility _shieldAbility;
        private AbilityButtonWidget _dashButton;
        private AbilityButtonWidget _shieldButton;

        private void OnEnable()
        {
            CacheAbilities();
            Subscribe();
            RefreshAll();
        }

        private void Start()
        {
            CacheAbilities();
            Subscribe();
            RefreshAll();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        public void Build(Canvas canvas)
        {
            if (transform.Find("AbilityButtons") != null)
            {
                BindExistingWidgets();
                return;
            }

            var rootObject = new GameObject("AbilityButtons");
            rootObject.transform.SetParent(transform, false);
            RectTransform rootRect = rootObject.AddComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(1f, 0f);
            rootRect.anchorMax = new Vector2(1f, 0f);
            rootRect.pivot = new Vector2(1f, 0f);
            rootRect.anchoredPosition = new Vector2(-EdgeMargin, EdgeMargin);
            rootRect.sizeDelta = new Vector2(ButtonSize * 2f + ButtonSpacing, ButtonSize);

            _shieldButton = CreateAbilityButton(
                rootObject.transform,
                "ShieldButton",
                "SHIELD",
                new Vector2(-(ButtonSize + ButtonSpacing), 0f),
                interactable: false);

            _dashButton = CreateAbilityButton(
                rootObject.transform,
                "DashButton",
                "DASH",
                Vector2.zero,
                interactable: true);

            _dashButton.Button.onClick.AddListener(HandleDashPressed);
        }

        private AbilityButtonWidget CreateAbilityButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPosition,
            bool interactable)
        {
            var buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);

            Image background = buttonObject.AddComponent<Image>();
            background.color = new Color(0.08f, 0.12f, 0.2f, 0.92f);
            background.raycastTarget = interactable;

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.interactable = interactable;
            ApplyAbilityButtonColors(button, interactable);

            var pressedOverlayObject = new GameObject("PressedOverlay");
            pressedOverlayObject.transform.SetParent(buttonObject.transform, false);
            RectTransform pressedRect = pressedOverlayObject.AddComponent<RectTransform>();
            pressedRect.anchorMin = Vector2.zero;
            pressedRect.anchorMax = Vector2.one;
            pressedRect.offsetMin = Vector2.zero;
            pressedRect.offsetMax = Vector2.zero;
            Image pressedOverlay = pressedOverlayObject.AddComponent<Image>();
            pressedOverlay.color = new Color(0.45f, 0.85f, 1f, 0.35f);
            pressedOverlay.raycastTarget = false;
            pressedOverlay.gameObject.SetActive(false);

            var iconObject = new GameObject("Label");
            iconObject.transform.SetParent(buttonObject.transform, false);
            RectTransform iconRect = iconObject.AddComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = new Vector2(8f, 8f);
            iconRect.offsetMax = new Vector2(-8f, -8f);
            Text labelText = iconObject.AddComponent<Text>();
            labelText.font = ThemeConfig.Instance != null ? ThemeConfig.Instance.BodyFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelText.fontSize = 20;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = new Color(0.75f, 0.95f, 1f, 1f);
            labelText.text = label;
            labelText.raycastTarget = false;

            var cooldownObject = new GameObject("CooldownFill");
            cooldownObject.transform.SetParent(buttonObject.transform, false);
            RectTransform cooldownRect = cooldownObject.AddComponent<RectTransform>();
            cooldownRect.anchorMin = Vector2.zero;
            cooldownRect.anchorMax = Vector2.one;
            cooldownRect.offsetMin = Vector2.zero;
            cooldownRect.offsetMax = Vector2.zero;
            Image cooldownFill = cooldownObject.AddComponent<Image>();
            cooldownFill.color = new Color(0.02f, 0.04f, 0.08f, 0.78f);
            cooldownFill.type = Image.Type.Filled;
            cooldownFill.fillMethod = Image.FillMethod.Radial360;
            cooldownFill.fillOrigin = (int)Image.Origin360.Top;
            cooldownFill.fillClockwise = false;
            cooldownFill.fillAmount = 0f;
            cooldownFill.raycastTarget = false;

            var chargeObject = new GameObject("ChargeText");
            chargeObject.transform.SetParent(buttonObject.transform, false);
            RectTransform chargeRect = chargeObject.AddComponent<RectTransform>();
            chargeRect.anchorMin = new Vector2(1f, 1f);
            chargeRect.anchorMax = new Vector2(1f, 1f);
            chargeRect.pivot = new Vector2(1f, 1f);
            chargeRect.anchoredPosition = new Vector2(-6f, -6f);
            chargeRect.sizeDelta = new Vector2(36f, 28f);
            Text chargeText = chargeObject.AddComponent<Text>();
            chargeText.font = ThemeConfig.Instance != null ? ThemeConfig.Instance.BodyFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            chargeText.fontSize = 22;
            chargeText.alignment = TextAnchor.MiddleCenter;
            chargeText.color = Color.white;
            chargeText.raycastTarget = false;
            chargeText.gameObject.SetActive(false);

            return new AbilityButtonWidget(button, background, cooldownFill, chargeText, pressedOverlay);
        }

        private static void ApplyAbilityButtonColors(Button button, bool interactable)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.08f, 0.12f, 0.2f, 0.92f);
            colors.highlightedColor = new Color(0.14f, 0.2f, 0.32f, 0.98f);
            colors.pressedColor = new Color(0.22f, 0.42f, 0.58f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.06f, 0.08f, 0.14f, 0.72f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.transition = Selectable.Transition.ColorTint;
        }

        private static void EnsureTouchTargetSize(Transform buttonTransform)
        {
            if (buttonTransform is not RectTransform rect)
            {
                return;
            }

            rect.sizeDelta = new Vector2(
                Mathf.Max(rect.sizeDelta.x, ButtonSize),
                Mathf.Max(rect.sizeDelta.y, ButtonSize));
        }

        private void BindExistingWidgets()
        {
            Transform shieldTransform = transform.Find("AbilityButtons/ShieldButton");
            Transform dashTransform = transform.Find("AbilityButtons/DashButton");

            if (shieldTransform != null)
            {
                EnsureTouchTargetSize(shieldTransform);
                _shieldButton = AbilityButtonWidget.FromExisting(shieldTransform);
            }

            if (dashTransform != null)
            {
                EnsureTouchTargetSize(dashTransform);
                _dashButton = AbilityButtonWidget.FromExisting(dashTransform);
                ApplyAbilityButtonColors(_dashButton.Button, _dashButton.Button.interactable);
                _dashButton.Button.onClick.RemoveListener(HandleDashPressed);
                _dashButton.Button.onClick.AddListener(HandleDashPressed);
            }
        }

        private void CacheAbilities()
        {
            if (_dashAbility != null && _shieldAbility != null)
            {
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            _dashAbility ??= player.GetComponent<DashAbility>();
            _shieldAbility ??= player.GetComponent<ShieldBubbleAbility>();
        }

        private void Subscribe()
        {
            if (_dashAbility != null)
            {
                _dashAbility.OnCooldownChanged -= HandleDashCooldownChanged;
                _dashAbility.OnCooldownChanged += HandleDashCooldownChanged;
            }

            if (_shieldAbility != null)
            {
                _shieldAbility.OnChargesChanged -= HandleShieldChargesChanged;
                _shieldAbility.OnRechargeChanged -= HandleShieldRechargeChanged;
                _shieldAbility.OnChargesChanged += HandleShieldChargesChanged;
                _shieldAbility.OnRechargeChanged += HandleShieldRechargeChanged;
            }
        }

        private void Unsubscribe()
        {
            if (_dashAbility != null)
            {
                _dashAbility.OnCooldownChanged -= HandleDashCooldownChanged;
            }

            if (_shieldAbility != null)
            {
                _shieldAbility.OnChargesChanged -= HandleShieldChargesChanged;
                _shieldAbility.OnRechargeChanged -= HandleShieldRechargeChanged;
            }
        }

        private void HandleDashPressed()
        {
            AudioManager.Instance?.PlayUiClick();
            _dashAbility?.TryActivate();
        }

        private void HandleDashCooldownChanged(float remaining, float total)
        {
            if (_dashButton == null)
            {
                return;
            }

            float normalized = total > 0f ? remaining / total : 0f;
            _dashButton.SetCooldownFill(normalized);
            bool ready = remaining <= 0f;
            _dashButton.Button.interactable = ready;
            _dashButton.SetReadyVisual(ready);
        }

        private void HandleShieldChargesChanged(int charges, int maxCharges)
        {
            if (_shieldButton == null)
            {
                return;
            }

            bool hasCharges = charges > 0;
            _shieldButton.SetChargeText(hasCharges ? charges.ToString() : string.Empty);
            _shieldButton.ChargeText.gameObject.SetActive(hasCharges);
            _shieldButton.SetReadyVisual(hasCharges);

            if (hasCharges)
            {
                _shieldButton.SetCooldownFill(0f);
            }
        }

        private void HandleShieldRechargeChanged(float remaining, float total)
        {
            if (_shieldButton == null || _shieldAbility == null)
            {
                return;
            }

            if (_shieldAbility.IsCharged)
            {
                _shieldButton.SetCooldownFill(0f);
                return;
            }

            float normalized = total > 0f ? remaining / total : 0f;
            _shieldButton.SetCooldownFill(normalized);
            _shieldButton.ChargeText.gameObject.SetActive(false);
        }

        private void RefreshAll()
        {
            if (_dashAbility != null)
            {
                HandleDashCooldownChanged(_dashAbility.CooldownRemaining, _dashAbility.CooldownDuration);
            }

            if (_shieldAbility != null)
            {
                HandleShieldChargesChanged(_shieldAbility.Charges, _shieldAbility.MaxCharges);
                HandleShieldRechargeChanged(_shieldAbility.RechargeRemaining, _shieldAbility.RechargeDuration);
            }
        }

        private sealed class AbilityButtonWidget
        {
            public Button Button { get; }
            public Text ChargeText { get; }
            private readonly Image _background;
            private readonly Image _cooldownFill;
            private readonly Image _pressedOverlay;

            public AbilityButtonWidget(
                Button button,
                Image background,
                Image cooldownFill,
                Text chargeText,
                Image pressedOverlay)
            {
                Button = button;
                _background = background;
                _cooldownFill = cooldownFill;
                ChargeText = chargeText;
                _pressedOverlay = pressedOverlay;

                if (Button != null)
                {
                    Button.onClick.AddListener(HandlePressedVisual);
                }
            }

            public static AbilityButtonWidget FromExisting(Transform root)
            {
                Button button = root.GetComponent<Button>();
                Image background = root.GetComponent<Image>();
                Image cooldownFill = root.Find("CooldownFill")?.GetComponent<Image>();
                Text chargeText = root.Find("ChargeText")?.GetComponent<Text>();
                Image pressedOverlay = root.Find("PressedOverlay")?.GetComponent<Image>();
                return new AbilityButtonWidget(button, background, cooldownFill, chargeText, pressedOverlay);
            }

            public void SetReadyVisual(bool ready)
            {
                if (_background == null)
                {
                    return;
                }

                _background.color = ready
                    ? new Color(0.1f, 0.16f, 0.26f, 0.96f)
                    : new Color(0.06f, 0.08f, 0.14f, 0.72f);
            }

            private void HandlePressedVisual()
            {
                if (_pressedOverlay == null || !Button.interactable)
                {
                    return;
                }

                _pressedOverlay.gameObject.SetActive(true);
                Button.StartCoroutine(HidePressedOverlayAfterDelay(0.12f));
            }

            private System.Collections.IEnumerator HidePressedOverlayAfterDelay(float delay)
            {
                yield return new WaitForSecondsRealtime(delay);
                if (_pressedOverlay != null)
                {
                    _pressedOverlay.gameObject.SetActive(false);
                }
            }

            public void SetCooldownFill(float normalizedRemaining)
            {
                if (_cooldownFill != null)
                {
                    _cooldownFill.fillAmount = Mathf.Clamp01(normalizedRemaining);
                }
            }

            public void SetChargeText(string value)
            {
                if (ChargeText != null)
                {
                    ChargeText.text = value;
                }
            }
        }
    }
}
