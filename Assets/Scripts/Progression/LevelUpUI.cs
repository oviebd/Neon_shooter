using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class LevelUpUI : MonoBehaviour
    {
        private const float PanelOpenDuration = 0.2f;
        private const float PanelOpenStartScale = 0.9f;
        private const float CardOpenDuration = 0.2f;
        private const float CardStaggerDelay = 0.05f;
        private const float ButtonPressedScale = 0.95f;
        private const float ButtonPressDuration = 0.08f;

        [SerializeField] private UpgradeCard[] upgradePool;
        [SerializeField] private Canvas targetCanvas;
        [SerializeField] private int choicesPerLevel = 3;

#if UNITY_EDITOR
        [Header("Debug (Editor Only)")]
        [SerializeField] private bool debugAlwaysOfferNewWeapons;
#endif

        private readonly List<UpgradeCard> _currentChoices = new();
        private GameObject _panelRoot;
        private readonly List<Button> _cardButtons = new();
        private int _pendingLevelUps;
        private bool _isOpen;
        private CanvasGroup _panelCanvasGroup;
        private Sequence _openSequence;

        private void Awake()
        {
            EnsureUiBuilt();
            HidePanel();
        }

        private void OnEnable()
        {
            SubscribeToPlayerStats();
        }

        private void Start()
        {
            SubscribeToPlayerStats();
            EnsureUiBuilt();
            HidePanel();
        }

        private void OnDisable()
        {
            UnsubscribeFromPlayerStats();
        }

        public void Configure(UpgradeCard[] pool, Canvas canvas = null, bool forceNewWeaponCards = false)
        {
            upgradePool = pool;

            if (canvas != null)
            {
                targetCanvas = canvas;
            }

#if UNITY_EDITOR
            debugAlwaysOfferNewWeapons = forceNewWeaponCards;
#endif

            SubscribeToPlayerStats();
        }

        private void SubscribeToPlayerStats()
        {
            if (PlayerStats.Instance == null)
            {
                return;
            }

            PlayerStats.Instance.OnLevelUp -= HandleLevelUp;
            PlayerStats.Instance.OnLevelUp += HandleLevelUp;
        }

        private void UnsubscribeFromPlayerStats()
        {
            if (PlayerStats.Instance == null)
            {
                return;
            }

            PlayerStats.Instance.OnLevelUp -= HandleLevelUp;
        }

        private void HandleLevelUp()
        {
            _pendingLevelUps++;
            if (!_isOpen)
            {
                OpenPanel();
            }
        }

        private void OpenPanel()
        {
            EnsureUiBuilt();
            _isOpen = true;
            Time.timeScale = 0f;
            _panelRoot.SetActive(true);
            _panelRoot.transform.SetAsLastSibling();
            PopulateChoices();
            PlayPanelOpenAnimation(includePanelReveal: true);
        }

        private void HidePanel()
        {
            KillOpenTweens();

            if (_panelRoot != null)
            {
                _panelRoot.SetActive(false);
            }

            _isOpen = false;
        }

        private void PopulateChoices()
        {
            _currentChoices.Clear();
            _currentChoices.AddRange(PickRandomUpgrades(choicesPerLevel));

            if (_currentChoices.Count == 0)
            {
                Debug.LogWarning(
                    $"{nameof(LevelUpUI)} has no available upgrade cards. " +
                    "Assign Upgrade Cards on Arena Bootstrap.");
            }

            for (int i = 0; i < _cardButtons.Count; i++)
            {
                bool hasChoice = i < _currentChoices.Count;
                _cardButtons[i].gameObject.SetActive(hasChoice);

                if (!hasChoice)
                {
                    continue;
                }

                BindCardButton(_cardButtons[i], _currentChoices[i]);
            }
        }

        private List<UpgradeCard> PickRandomUpgrades(int count)
        {
            var available = new List<UpgradeCard>();

            if (upgradePool != null)
            {
                foreach (UpgradeCard card in upgradePool)
                {
                    if (card != null && card.IsAvailable(PlayerStats.Instance))
                    {
                        available.Add(card);
                    }
                }
            }

            var picks = new List<UpgradeCard>();

#if UNITY_EDITOR
            if (debugAlwaysOfferNewWeapons)
            {
                AddForcedNewWeaponCards(picks, available);
            }
#endif

            int remaining = count - picks.Count;
            for (int i = 0; i < remaining && available.Count > 0; i++)
            {
                int index = Random.Range(0, available.Count);
                picks.Add(available[index]);
                available.RemoveAt(index);
            }

            return picks;
        }

#if UNITY_EDITOR
        private static void AddForcedNewWeaponCards(List<UpgradeCard> picks, List<UpgradeCard> available)
        {
            TryAddCard(picks, available, UpgradeEffectType.UnlockHomingMissiles);
            TryAddCard(picks, available, UpgradeEffectType.UnlockChainLightning);
        }

        private static void TryAddCard(
            List<UpgradeCard> picks,
            List<UpgradeCard> available,
            UpgradeEffectType effectType)
        {
            for (int i = 0; i < available.Count; i++)
            {
                UpgradeCard card = available[i];
                if (card == null || card.EffectType != effectType)
                {
                    continue;
                }

                picks.Add(card);
                available.RemoveAt(i);
                return;
            }
        }
#endif

        private void BindCardButton(Button button, UpgradeCard card)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectCard(card));

            Transform cardRoot = button.transform;
            Text title = cardRoot.Find("Title")?.GetComponent<Text>();
            Text body = cardRoot.Find("Description")?.GetComponent<Text>();
            Image icon = cardRoot.Find("Icon")?.GetComponent<Image>();

            if (title != null)
            {
                title.text = card.DisplayName;
            }

            if (body != null)
            {
                body.text = card.Description;
            }

            if (icon != null)
            {
                icon.sprite = card.Icon;
                icon.enabled = card.Icon != null;
            }
        }

        private void SelectCard(UpgradeCard card)
        {
            AudioManager.Instance?.PlayUiClick();
            PlayerStats.Instance?.ApplyUpgrade(card);

            _pendingLevelUps = Mathf.Max(0, _pendingLevelUps - 1);
            if (_pendingLevelUps > 0)
            {
                PopulateChoices();
                PlayPanelOpenAnimation(includePanelReveal: false);
                return;
            }

            HidePanel();
            Time.timeScale = 1f;
        }

        public void EnsureUiBuilt()
        {
            if (_panelRoot != null)
            {
                return;
            }

            Transform existingPanel = transform.Find("LevelUpPanel");
            if (existingPanel != null)
            {
                _panelRoot = existingPanel.gameObject;
                CacheExistingButtons();
                return;
            }

            EnsureEventSystem();

            Transform uiParent = transform;
            RectTransform selfRect = transform as RectTransform;
            if (selfRect == null)
            {
                selfRect = gameObject.AddComponent<RectTransform>();
            }

            selfRect.anchorMin = Vector2.zero;
            selfRect.anchorMax = Vector2.one;
            selfRect.offsetMin = Vector2.zero;
            selfRect.offsetMax = Vector2.zero;

            if (GetComponentInParent<Canvas>() == null)
            {
                uiParent = ResolveFallbackCanvasRoot();
            }

            _panelRoot = new GameObject("LevelUpPanel");
            _panelRoot.transform.SetParent(uiParent, false);

            RectTransform panelRect = _panelRoot.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelBackground = _panelRoot.AddComponent<Image>();
            panelBackground.color = new Color(0.04f, 0.06f, 0.12f, 0.88f);
            panelBackground.raycastTarget = true;

            var titleObject = new GameObject("Header");
            titleObject.transform.SetParent(_panelRoot.transform, false);
            RectTransform titleRect = titleObject.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -48f);
            titleRect.sizeDelta = new Vector2(900f, 80f);

            Text headerText = titleObject.AddComponent<Text>();
            headerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            headerText.text = "Level Up — Choose One";
            headerText.alignment = TextAnchor.MiddleCenter;
            headerText.fontSize = 42;
            headerText.color = Color.white;

            var cardsRow = new GameObject("Cards");
            cardsRow.transform.SetParent(_panelRoot.transform, false);
            RectTransform cardsRect = cardsRow.AddComponent<RectTransform>();
            cardsRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardsRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardsRect.pivot = new Vector2(0.5f, 0.5f);
            cardsRect.sizeDelta = new Vector2(980f, 420f);

            HorizontalLayoutGroup layout = cardsRow.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 24f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
            layout.padding = new RectOffset(8, 8, 8, 8);

            _cardButtons.Clear();
            for (int i = 0; i < choicesPerLevel; i++)
            {
                _cardButtons.Add(CreateCardButton(cardsRow.transform, i));
            }
        }

        private Transform ResolveFallbackCanvasRoot()
        {
            if (targetCanvas != null)
            {
                return targetCanvas.transform;
            }

            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                targetCanvas = canvas;
                return canvas.transform;
            }

            var canvasObject = new GameObject("LevelUpCanvas");
            canvasObject.transform.SetParent(transform, false);
            targetCanvas = canvasObject.AddComponent<Canvas>();
            targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            targetCanvas.sortingOrder = 100;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvasObject.transform;
        }

        private void CacheExistingButtons()
        {
            _cardButtons.Clear();
            Transform cardsRow = _panelRoot.transform.Find("Cards");
            if (cardsRow == null)
            {
                return;
            }

            foreach (Transform child in cardsRow)
            {
                Button button = child.GetComponent<Button>();
                if (button != null)
                {
                    _cardButtons.Add(button);
                    WireCardButtonPressTween(button.gameObject);
                }
            }
        }

        private void PlayPanelOpenAnimation(bool includePanelReveal)
        {
            KillOpenTweens();
            EnsurePanelCanvasGroup();

            if (includePanelReveal)
            {
                Transform panelTransform = _panelRoot.transform;
                panelTransform.localScale = Vector3.one * PanelOpenStartScale;
                _panelCanvasGroup.alpha = 0f;

                _openSequence = DOTween.Sequence().SetUpdate(true);
                _openSequence.Append(panelTransform.DOScale(1f, PanelOpenDuration).SetEase(Ease.OutQuad));
                _openSequence.Join(_panelCanvasGroup.DOFade(1f, PanelOpenDuration));
            }

            AppendCardStaggerAnimation(includePanelReveal ? PanelOpenDuration * 0.35f : 0f);
        }

        private void AppendCardStaggerAnimation(float initialDelay)
        {
            int visibleIndex = 0;

            for (int i = 0; i < _cardButtons.Count; i++)
            {
                Button cardButton = _cardButtons[i];
                if (cardButton == null || !cardButton.gameObject.activeSelf)
                {
                    continue;
                }

                Transform cardTransform = cardButton.transform;
                CanvasGroup cardGroup = EnsureCanvasGroup(cardTransform.gameObject);
                cardTransform.localScale = Vector3.one * 0.85f;
                cardGroup.alpha = 0f;

                float delay = initialDelay + visibleIndex * CardStaggerDelay;
                visibleIndex++;

                if (_openSequence == null)
                {
                    _openSequence = DOTween.Sequence().SetUpdate(true);
                }

                _openSequence.Insert(
                    delay,
                    cardTransform.DOScale(1f, CardOpenDuration).SetEase(Ease.OutBack));
                _openSequence.Insert(delay, cardGroup.DOFade(1f, CardOpenDuration));
            }
        }

        private void KillOpenTweens()
        {
            _openSequence?.Kill();
            _openSequence = null;

            if (_panelRoot == null)
            {
                return;
            }

            _panelRoot.transform.DOKill();
            EnsurePanelCanvasGroup();
            _panelCanvasGroup.DOKill();

            foreach (Button cardButton in _cardButtons)
            {
                if (cardButton == null)
                {
                    continue;
                }

                cardButton.transform.DOKill();
                CanvasGroup cardGroup = cardButton.GetComponent<CanvasGroup>();
                if (cardGroup != null)
                {
                    cardGroup.DOKill();
                }
            }
        }

        private void EnsurePanelCanvasGroup()
        {
            if (_panelRoot == null)
            {
                return;
            }

            _panelCanvasGroup = EnsureCanvasGroup(_panelRoot);
        }

        private static CanvasGroup EnsureCanvasGroup(GameObject target)
        {
            CanvasGroup group = target.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = target.AddComponent<CanvasGroup>();
            }

            return group;
        }

        private static void WireCardButtonPressTween(GameObject cardObject)
        {
            UiButtonPressTween.Ensure(cardObject, ButtonPressedScale, ButtonPressDuration);
        }

        private Button CreateCardButton(Transform parent, int index)
        {
            var cardObject = new GameObject($"UpgradeCard_{index}");
            cardObject.transform.SetParent(parent, false);

            RectTransform cardRect = cardObject.AddComponent<RectTransform>();
            cardRect.sizeDelta = new Vector2(300f, 380f);

            LayoutElement layoutElement = cardObject.AddComponent<LayoutElement>();
            layoutElement.minWidth = 280f;
            layoutElement.minHeight = 360f;
            layoutElement.preferredWidth = 300f;
            layoutElement.preferredHeight = 380f;
            layoutElement.flexibleWidth = 1f;
            layoutElement.flexibleHeight = 1f;

            Image cardBackground = cardObject.AddComponent<Image>();
            cardBackground.color = new Color(0.12f, 0.16f, 0.28f, 0.95f);

            Button button = cardObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.2f, 0.28f, 0.45f, 1f);
            colors.pressedColor = new Color(0.28f, 0.38f, 0.58f, 1f);
            button.colors = colors;

            var iconObject = new GameObject("Icon");
            iconObject.transform.SetParent(cardObject.transform, false);
            RectTransform iconRect = iconObject.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 1f);
            iconRect.anchorMax = new Vector2(0.5f, 1f);
            iconRect.pivot = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = new Vector2(0f, -24f);
            iconRect.sizeDelta = new Vector2(96f, 96f);
            Image iconImage = iconObject.AddComponent<Image>();
            iconImage.preserveAspect = true;

            var titleObject = new GameObject("Title");
            titleObject.transform.SetParent(cardObject.transform, false);
            RectTransform titleRect = titleObject.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.05f, 0.42f);
            titleRect.anchorMax = new Vector2(0.95f, 0.78f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            Text titleText = titleObject.AddComponent<Text>();
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.alignment = TextAnchor.UpperCenter;
            titleText.fontSize = 30;
            titleText.color = Color.white;

            var descriptionObject = new GameObject("Description");
            descriptionObject.transform.SetParent(cardObject.transform, false);
            RectTransform descriptionRect = descriptionObject.AddComponent<RectTransform>();
            descriptionRect.anchorMin = new Vector2(0.08f, 0.08f);
            descriptionRect.anchorMax = new Vector2(0.92f, 0.4f);
            descriptionRect.offsetMin = Vector2.zero;
            descriptionRect.offsetMax = Vector2.zero;
            Text descriptionText = descriptionObject.AddComponent<Text>();
            descriptionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descriptionText.alignment = TextAnchor.UpperCenter;
            descriptionText.fontSize = 22;
            descriptionText.color = new Color(0.82f, 0.88f, 1f, 1f);
            descriptionText.horizontalOverflow = HorizontalWrapMode.Wrap;
            descriptionText.verticalOverflow = VerticalWrapMode.Overflow;

            WireCardButtonPressTween(cardObject);

            return button;
        }

        private static void EnsureEventSystem()
        {
            EventSystemUtility.EnsureEventSystem();
        }
    }
}
