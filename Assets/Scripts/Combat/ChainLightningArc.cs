using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(LineRenderer))]
    public class ChainLightningArc : MonoBehaviour, IPooledObject
    {
        [SerializeField] private float fadeDuration = 0.15f;
        [SerializeField] private float lineWidth = 0.08f;
        [SerializeField] private Color lineColor = new(0.55f, 0.85f, 1f, 1f);

        private LineRenderer _line;
        private ObjectPool _pool;
        private float _fadeTimer;
        private Color _startColor;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            ConfigureLineRenderer();
        }

        public void Show(Vector3[] points, ObjectPool pool)
        {
            _pool = pool;
            _fadeTimer = fadeDuration;
            _startColor = lineColor;

            _line.positionCount = points.Length;
            for (int i = 0; i < points.Length; i++)
            {
                _line.SetPosition(i, points[i]);
            }

            ApplyAlpha(1f);
        }

        private void Update()
        {
            if (_fadeTimer <= 0f)
            {
                return;
            }

            _fadeTimer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(_fadeTimer / fadeDuration);
            ApplyAlpha(alpha);

            if (_fadeTimer <= 0f)
            {
                Release();
            }
        }

        public void OnSpawnedFromPool()
        {
            _fadeTimer = fadeDuration;
            ApplyAlpha(1f);
        }

        public void OnReturnedToPool()
        {
            _line.positionCount = 0;
        }

        private void ApplyAlpha(float alpha)
        {
            Color color = _startColor;
            color.a = alpha;
            _line.startColor = color;
            _line.endColor = color;
        }

        private void Release()
        {
            if (_pool != null)
            {
                _pool.Release(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void ConfigureLineRenderer()
        {
            _line.useWorldSpace = true;
            _line.startWidth = lineWidth;
            _line.endWidth = lineWidth * 0.35f;
            _line.numCapVertices = 4;
            _line.sortingOrder = 8;
            _line.material = new Material(Shader.Find("Sprites/Default"));
            _line.textureMode = LineTextureMode.Stretch;
            _line.startColor = lineColor;
            _line.endColor = lineColor;
        }
    }
}
