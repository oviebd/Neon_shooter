using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class MainMenuAmbientMotes : MonoBehaviour
    {
        private const int MoteCount = 18;
        private static readonly Color MoteTint = new Color(0.4f, 0.95f, 1f, 1f);

        private struct MoteState
        {
            public RectTransform Rect;
            public Vector2 Velocity;
            public float WobblePhase;
            public float WobbleSpeed;
        }

        private MoteState[] _motes;
        private RectTransform _bounds;
        private Sprite[] _moteSprites;

        public void Configure(RectTransform bounds, Sprite primarySprite, Sprite secondarySprite)
        {
            _bounds = bounds;
            _moteSprites = new[] { primarySprite, secondarySprite };
            BuildMotes();
        }

        private void BuildMotes()
        {
            if (_bounds == null || _moteSprites == null || _moteSprites.Length == 0)
            {
                return;
            }

            ClearMotes();
            _motes = new MoteState[MoteCount];
            Vector2 size = _bounds.rect.size;

            for (int i = 0; i < MoteCount; i++)
            {
                var moteObject = new GameObject($"Mote_{i:00}");
                moteObject.transform.SetParent(_bounds, false);
                RectTransform moteRect = moteObject.AddComponent<RectTransform>();
                moteRect.anchorMin = new Vector2(0.5f, 0.5f);
                moteRect.anchorMax = new Vector2(0.5f, 0.5f);
                moteRect.pivot = new Vector2(0.5f, 0.5f);

                float scale = Random.Range(10f, 22f);
                moteRect.sizeDelta = new Vector2(scale, scale);
                moteRect.anchoredPosition = new Vector2(
                    Random.Range(-size.x * 0.48f, size.x * 0.48f),
                    Random.Range(-size.y * 0.48f, size.y * 0.48f));

                Image moteImage = moteObject.AddComponent<Image>();
                moteImage.sprite = _moteSprites[i % _moteSprites.Length];
                moteImage.raycastTarget = false;
                float alpha = Random.Range(0.12f, 0.28f);
                moteImage.color = new Color(MoteTint.r, MoteTint.g, MoteTint.b, alpha);

                _motes[i] = new MoteState
                {
                    Rect = moteRect,
                    Velocity = new Vector2(Random.Range(-8f, 8f), Random.Range(-14f, 6f)),
                    WobblePhase = Random.Range(0f, Mathf.PI * 2f),
                    WobbleSpeed = Random.Range(0.4f, 1.1f)
                };
            }
        }

        private void Update()
        {
            if (_motes == null || _bounds == null)
            {
                return;
            }

            Vector2 half = _bounds.rect.size * 0.52f;
            float delta = Time.unscaledDeltaTime;

            for (int i = 0; i < _motes.Length; i++)
            {
                MoteState mote = _motes[i];
                if (mote.Rect == null)
                {
                    continue;
                }

                Vector2 position = mote.Rect.anchoredPosition + mote.Velocity * delta;
                float wobble = Mathf.Sin((Time.unscaledTime + mote.WobblePhase) * mote.WobbleSpeed) * 4f;
                position.x += wobble * delta;

                if (position.x < -half.x)
                {
                    position.x = half.x;
                }
                else if (position.x > half.x)
                {
                    position.x = -half.x;
                }

                if (position.y < -half.y)
                {
                    position.y = half.y;
                }
                else if (position.y > half.y)
                {
                    position.y = -half.y;
                }

                mote.Rect.anchoredPosition = position;
                _motes[i] = mote;
            }
        }

        private void ClearMotes()
        {
            if (_motes == null)
            {
                return;
            }

            for (int i = 0; i < _motes.Length; i++)
            {
                if (_motes[i].Rect != null)
                {
                    Destroy(_motes[i].Rect.gameObject);
                }
            }

            _motes = null;
        }

        private void OnDestroy()
        {
            ClearMotes();
        }
    }
}
