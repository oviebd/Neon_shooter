using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class WeaponLoadoutUI : MonoBehaviour
    {
        private const float IconSize = 56f;
        private const float IconSpacing = 12f;
        private const float EdgeMargin = 24f;
        private const float PipSize = 8f;
        private const float PipSpacing = 4f;
        private const float PopDuration = 0.28f;

        private static Sprite _iconSprite;

        private readonly List<Weapon> _equippedWeapons = new();
        private readonly Dictionary<Weapon, LoadoutSlot> _slots = new();

        private RectTransform _rowRoot;
        private HorizontalLayoutGroup _layout;
        private PlayerWeaponManager _weaponManager;

        private void OnEnable()
        {
            Subscribe();
            RefreshLoadout(animateChanges: false);
        }

        private void Start()
        {
            Subscribe();
            RefreshLoadout(animateChanges: false);
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        public void Build(Canvas canvas)
        {
            if (transform.Find("WeaponLoadoutRow") != null)
            {
                BindExistingRow();
                return;
            }

            var rowObject = new GameObject("WeaponLoadoutRow");
            rowObject.transform.SetParent(transform, false);
            _rowRoot = rowObject.AddComponent<RectTransform>();
            _rowRoot.anchorMin = new Vector2(0f, 0f);
            _rowRoot.anchorMax = new Vector2(0f, 0f);
            _rowRoot.pivot = new Vector2(0f, 0f);
            _rowRoot.anchoredPosition = new Vector2(EdgeMargin, EdgeMargin);

            _layout = rowObject.AddComponent<HorizontalLayoutGroup>();
            _layout.spacing = IconSpacing;
            _layout.childAlignment = TextAnchor.LowerLeft;
            _layout.childControlWidth = false;
            _layout.childControlHeight = false;
            _layout.childForceExpandWidth = false;
            _layout.childForceExpandHeight = false;
        }

        private void BindExistingRow()
        {
            Transform row = transform.Find("WeaponLoadoutRow");
            if (row == null)
            {
                return;
            }

            _rowRoot = row.GetComponent<RectTransform>();
            _layout = row.GetComponent<HorizontalLayoutGroup>();
        }

        private void Subscribe()
        {
            if (_weaponManager == null)
            {
                _weaponManager = PlayerWeaponManager.Instance;
            }

            if (_weaponManager != null)
            {
                _weaponManager.OnLoadoutChanged -= HandleLoadoutChanged;
                _weaponManager.OnLoadoutChanged += HandleLoadoutChanged;
            }
        }

        private void Unsubscribe()
        {
            if (_weaponManager != null)
            {
                _weaponManager.OnLoadoutChanged -= HandleLoadoutChanged;
            }
        }

        private void HandleLoadoutChanged()
        {
            RefreshLoadout(animateChanges: true);
        }

        private void RefreshLoadout(bool animateChanges)
        {
            if (_rowRoot == null)
            {
                return;
            }

            if (_weaponManager == null)
            {
                _weaponManager = PlayerWeaponManager.Instance;
            }

            if (_weaponManager == null)
            {
                return;
            }

            _weaponManager.CollectEquippedWeapons(_equippedWeapons);
            var activeWeapons = new HashSet<Weapon>(_equippedWeapons);

            var removed = new List<Weapon>();
            foreach (Weapon weapon in _slots.Keys)
            {
                if (!activeWeapons.Contains(weapon))
                {
                    removed.Add(weapon);
                }
            }

            foreach (Weapon weapon in removed)
            {
                if (_slots.TryGetValue(weapon, out LoadoutSlot slot))
                {
                    Destroy(slot.Root.gameObject);
                    _slots.Remove(weapon);
                }
            }

            foreach (Weapon weapon in _equippedWeapons)
            {
                if (!_slots.TryGetValue(weapon, out LoadoutSlot slot))
                {
                    slot = CreateSlot(weapon);
                    _slots[weapon] = slot;
                    if (animateChanges)
                    {
                        StartCoroutine(PlayPopIn(slot.Root));
                    }
                }
                else
                {
                    int previousLevel = slot.Level;
                    slot.SetLevel(weapon.Level);
                    if (animateChanges && weapon.Level > previousLevel)
                    {
                        StartCoroutine(PlayPopIn(slot.Root));
                    }
                }
            }
        }

        private LoadoutSlot CreateSlot(Weapon weapon)
        {
            var slotObject = new GameObject(weapon.GetType().Name);
            slotObject.transform.SetParent(_rowRoot, false);
            RectTransform slotRect = slotObject.AddComponent<RectTransform>();
            slotRect.sizeDelta = new Vector2(IconSize, IconSize + PipSize + PipSpacing + 4f);

            var iconObject = new GameObject("Icon");
            iconObject.transform.SetParent(slotObject.transform, false);
            RectTransform iconRect = iconObject.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 1f);
            iconRect.anchorMax = new Vector2(0.5f, 1f);
            iconRect.pivot = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = Vector2.zero;
            iconRect.sizeDelta = new Vector2(IconSize, IconSize);

            Image iconImage = iconObject.AddComponent<Image>();
            iconImage.sprite = GetIconSprite();
            iconImage.type = Image.Type.Simple;
            iconImage.preserveAspect = true;
            iconImage.color = weapon.LoadoutIconColor;
            iconImage.raycastTarget = false;

            var pipRowObject = new GameObject("LevelPips");
            pipRowObject.transform.SetParent(slotObject.transform, false);
            RectTransform pipRowRect = pipRowObject.AddComponent<RectTransform>();
            pipRowRect.anchorMin = new Vector2(0.5f, 0f);
            pipRowRect.anchorMax = new Vector2(0.5f, 0f);
            pipRowRect.pivot = new Vector2(0.5f, 0f);
            pipRowRect.anchoredPosition = Vector2.zero;
            pipRowRect.sizeDelta = new Vector2(
                Weapon.MaxLevel * PipSize + (Weapon.MaxLevel - 1) * PipSpacing,
                PipSize);

            HorizontalLayoutGroup pipLayout = pipRowObject.AddComponent<HorizontalLayoutGroup>();
            pipLayout.spacing = PipSpacing;
            pipLayout.childAlignment = TextAnchor.MiddleCenter;
            pipLayout.childControlWidth = false;
            pipLayout.childControlHeight = false;
            pipLayout.childForceExpandWidth = false;
            pipLayout.childForceExpandHeight = false;

            var pips = new Image[Weapon.MaxLevel];
            for (int i = 0; i < Weapon.MaxLevel; i++)
            {
                var pipObject = new GameObject($"Pip_{i + 1}");
                pipObject.transform.SetParent(pipRowObject.transform, false);
                RectTransform pipRect = pipObject.AddComponent<RectTransform>();
                pipRect.sizeDelta = new Vector2(PipSize, PipSize);

                Image pipImage = pipObject.AddComponent<Image>();
                pipImage.sprite = GetIconSprite();
                pipImage.raycastTarget = false;
                pips[i] = pipImage;
            }

            var slot = new LoadoutSlot(slotRect, pips, weapon.LoadoutIconColor);
            slot.SetLevel(weapon.Level);
            return slot;
        }

        private static IEnumerator PlayPopIn(RectTransform target)
        {
            if (target == null)
            {
                yield break;
            }

            float elapsed = 0f;
            target.localScale = Vector3.zero;

            while (elapsed < PopDuration)
            {
                float t = elapsed / PopDuration;
                float scale = Mathf.Lerp(0.2f, 1f, t);
                target.localScale = Vector3.one * scale;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            target.localScale = Vector3.one;
        }

        private static Sprite GetIconSprite()
        {
            if (_iconSprite != null)
            {
                return _iconSprite;
            }

            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            float center = size * 0.5f;
            float radius = center - 1f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float alpha = distance <= radius ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            _iconSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
            return _iconSprite;
        }

        private sealed class LoadoutSlot
        {
            public RectTransform Root { get; }
            public int Level { get; private set; }

            private readonly Image[] _pips;
            private readonly Color _accentColor;

            public LoadoutSlot(RectTransform root, Image[] pips, Color accentColor)
            {
                Root = root;
                _pips = pips;
                _accentColor = accentColor;
            }

            public void SetLevel(int level)
            {
                Level = level;

                for (int i = 0; i < _pips.Length; i++)
                {
                    bool filled = i < level;
                    _pips[i].color = filled
                        ? _accentColor
                        : new Color(_accentColor.r, _accentColor.g, _accentColor.b, 0.22f);
                }
            }
        }
    }
}
