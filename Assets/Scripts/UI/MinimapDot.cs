using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class MinimapDot : MonoBehaviour
    {
        private static readonly Color GlowColor = new Color(1f, 0.75f, 0.2f, 0.85f);

        [SerializeField] private float pulseSpeed = 2.5f;
        [SerializeField] private float pulseAmount = 0.12f;

        private Image _dotImage;
        private Image _glowRing;
        private RectTransform _glowRect;
        private float _pulseTimer;
        private bool _glowActive;

        private static Sprite _circleSprite;
        private static Sprite _ringSprite;

        public void EnsureBuilt(Transform parent)
        {
            if (_dotImage != null)
            {
                return;
            }

            transform.SetParent(parent, false);
            RectTransform rect = gameObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(8f, 8f);

            _dotImage = gameObject.AddComponent<Image>();
            _dotImage.raycastTarget = false;
            _dotImage.sprite = GetCircleSprite();

            var glowObject = new GameObject("EliteGlow");
            glowObject.transform.SetParent(transform, false);
            _glowRect = glowObject.AddComponent<RectTransform>();
            _glowRect.anchorMin = new Vector2(0.5f, 0.5f);
            _glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            _glowRect.pivot = new Vector2(0.5f, 0.5f);
            _glowRect.sizeDelta = new Vector2(16f, 16f);
            _glowRing = glowObject.AddComponent<Image>();
            _glowRing.raycastTarget = false;
            _glowRing.sprite = GetRingSprite();
            _glowRing.color = GlowColor;
            _glowRing.enabled = false;
        }

        public void Show(Vector2 anchoredPosition, Color color, bool showEliteGlow)
        {
            gameObject.SetActive(true);
            RectTransform rect = (RectTransform)transform;
            rect.anchoredPosition = anchoredPosition;

            _dotImage.color = color;
            _glowActive = showEliteGlow;
            _glowRing.enabled = showEliteGlow;

            if (showEliteGlow)
            {
                AnimateGlow();
            }
        }

        public void Hide()
        {
            _glowActive = false;
            _glowRing.enabled = false;
            gameObject.SetActive(false);
        }

        public void ResetForPool()
        {
            _glowActive = false;
            _pulseTimer = 0f;
            if (_glowRing != null)
            {
                _glowRing.enabled = false;
            }
        }

        private void Update()
        {
            if (!_glowActive || _glowRect == null)
            {
                return;
            }

            AnimateGlow();
        }

        private void AnimateGlow()
        {
            _pulseTimer += Time.unscaledDeltaTime * pulseSpeed;
            float pulse = 1f + Mathf.Sin(_pulseTimer) * pulseAmount;
            _glowRect.localScale = Vector3.one * pulse;

            Color color = GlowColor;
            color.a = GlowColor.a * (0.75f + 0.25f * (0.5f + 0.5f * Mathf.Sin(_pulseTimer)));
            _glowRing.color = color;
        }

        private static Sprite GetCircleSprite()
        {
            if (_circleSprite != null)
            {
                return _circleSprite;
            }

            _circleSprite = CreateCircleSprite(16);
            return _circleSprite;
        }

        private static Sprite GetRingSprite()
        {
            if (_ringSprite != null)
            {
                return _ringSprite;
            }

            _ringSprite = CreateRingSprite(32);
            return _ringSprite;
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.45f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = distance <= radius ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateRingSprite(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float outerRadius = size * 0.48f;
            float innerRadius = size * 0.34f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = 0f;

                    if (distance <= outerRadius && distance >= innerRadius)
                    {
                        float ringT = (distance - innerRadius) / (outerRadius - innerRadius);
                        alpha = Mathf.Lerp(0.85f, 0.2f, ringT);
                    }

                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
