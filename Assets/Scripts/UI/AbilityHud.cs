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

            var iconObject = new GameObject("Label");
            iconObject.transform.SetParent(buttonObject.transform, false);
            RectTransform iconRect = iconObject.AddComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = new Vector2(8f, 8f);
            iconRect.offsetMax = new Vector2(-8f, -8f);
            Text labelText = iconObject.AddComponent<Text>();
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
            chargeText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            chargeText.fontSize = 22;
            chargeText.alignment = TextAnchor.MiddleCenter;
            chargeText.color = Color.white;
            chargeText.raycastTarget = false;
            chargeText.gameObject.SetActive(false);

            return new AbilityButtonWidget(button, cooldownFill, chargeText);
        }

        private void BindExistingWidgets()
        {
            Transform shieldTransform = transform.Find("AbilityButtons/ShieldButton");
            Transform dashTransform = transform.Find("AbilityButtons/DashButton");

            if (shieldTransform != null)
            {
                _shieldButton = AbilityButtonWidget.FromExisting(shieldTransform);
            }

            if (dashTransform != null)
            {
                _dashButton = AbilityButtonWidget.FromExisting(dashTransform);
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
            _dashButton.Button.interactable = remaining <= 0f;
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
            private readonly Image _cooldownFill;

            public AbilityButtonWidget(Button button, Image cooldownFill, Text chargeText)
            {
                Button = button;
                _cooldownFill = cooldownFill;
                ChargeText = chargeText;
            }

            public static AbilityButtonWidget FromExisting(Transform root)
            {
                Button button = root.GetComponent<Button>();
                Image cooldownFill = root.Find("CooldownFill")?.GetComponent<Image>();
                Text chargeText = root.Find("ChargeText")?.GetComponent<Text>();
                return new AbilityButtonWidget(button, cooldownFill, chargeText);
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
