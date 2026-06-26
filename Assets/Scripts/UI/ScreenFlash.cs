using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class ScreenFlash : MonoBehaviour
    {
        public static ScreenFlash Instance { get; private set; }

        [SerializeField] private Color flashColor = new Color(0.4f, 0.9f, 1f, 0.55f);
        [SerializeField] private float flashDuration = 0.28f;

        private Image _flashImage;
        private Coroutine _flashCoroutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            EnsureUiBuilt();
            HideFlash();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void PlayLevelUpFlash()
        {
            EnsureUiBuilt();
            if (_flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
            }

            _flashCoroutine = StartCoroutine(FlashCoroutine());
        }

        private IEnumerator FlashCoroutine()
        {
            _flashImage.gameObject.SetActive(true);
            RectTransform rect = _flashImage.rectTransform;
            rect.localScale = Vector3.zero;

            float elapsed = 0f;
            while (elapsed < flashDuration)
            {
                float t = elapsed / flashDuration;
                float scale = Mathf.Lerp(0.2f, 2.5f, t);
                float alpha = Mathf.Lerp(flashColor.a, 0f, t);
                rect.localScale = Vector3.one * scale;

                Color color = flashColor;
                color.a = alpha;
                _flashImage.color = color;

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            HideFlash();
            _flashCoroutine = null;
        }

        private void HideFlash()
        {
            if (_flashImage != null)
            {
                _flashImage.gameObject.SetActive(false);
            }
        }

        private void EnsureUiBuilt()
        {
            if (_flashImage != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                canvas = FindFirstObjectByType<Canvas>();
            }

            Transform parent = canvas != null ? canvas.transform : transform;
            var flashObject = new GameObject("LevelUpFlash");
            flashObject.transform.SetParent(parent, false);
            flashObject.transform.SetAsLastSibling();

            RectTransform rect = flashObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(2200f, 2200f);

            _flashImage = flashObject.AddComponent<Image>();
            _flashImage.sprite = CreateRadialSprite();
            _flashImage.type = Image.Type.Simple;
            _flashImage.raycastTarget = false;
            _flashImage.color = flashColor;
        }

        private static Sprite CreateRadialSprite()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            float center = size * 0.5f;
            float maxRadius = center;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float alpha = Mathf.Clamp01(1f - distance / maxRadius);
                    alpha *= alpha;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
