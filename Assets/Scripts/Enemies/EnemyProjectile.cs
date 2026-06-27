using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyProjectile : MonoBehaviour, IPooledObject
    {
        [SerializeField] private float maxLifetime = 5f;
        [SerializeField] private string playerTag = "Player";

        private ObjectPool _pool;
        private Vector2 _direction;
        private float _speed;
        private float _damage;
        private float _lifetime;

        public void Launch(Vector2 direction, float damage, float speed, ObjectPool pool)
        {
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.down;
            _damage = damage;
            _speed = speed;
            _pool = pool;
            _lifetime = 0f;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * _speed * Time.deltaTime);

            _lifetime += Time.deltaTime;
            if (_lifetime >= maxLifetime)
            {
                Release();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
            {
                return;
            }

            if (other.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
            {
                playerHealth.TakeDamage(_damage);
            }

            Release();
        }

        public void OnSpawnedFromPool()
        {
            _lifetime = 0f;
        }

        public void OnReturnedToPool()
        {
            _direction = Vector2.zero;
        }

        private void Release()
        {
            if (_pool != null)
            {
                _pool.Release(gameObject);
                return;
            }

            gameObject.SetActive(false);
        }
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class EnemyProjectileVisual : MonoBehaviour
    {
        [SerializeField] private Color projectileColor = new Color(1f, 0.15f, 0.2f, 1f);
        [SerializeField] private Vector2 projectileScale = new Vector2(0.18f, 0.18f);
        [SerializeField] private Color glowColor = new Color(1f, 0.1f, 0.15f, 0.55f);
        [SerializeField] private Vector2 glowScale = new Vector2(0.3f, 0.3f);
        [SerializeField] private int glowSortingOrderOffset = -1;

        private SpriteRenderer _coreRenderer;
        private SpriteRenderer _glowRenderer;

        private void Awake()
        {
            ApplyVisual();
        }

        public void ApplyVisual()
        {
            _coreRenderer ??= GetComponent<SpriteRenderer>();
            EnsureGlowRenderer();

            Sprite circle = ProceduralSpriteFactory.GetCircle(32);
            _coreRenderer.sprite = circle;
            _coreRenderer.color = projectileColor;
            transform.localScale = new Vector3(projectileScale.x, projectileScale.y, 1f);

            _glowRenderer.sprite = circle;
            _glowRenderer.color = glowColor;
            _glowRenderer.transform.localScale = new Vector3(
                glowScale.x / Mathf.Max(projectileScale.x, 0.001f),
                glowScale.y / Mathf.Max(projectileScale.y, 0.001f),
                1f);
            _glowRenderer.sortingOrder = _coreRenderer.sortingOrder + glowSortingOrderOffset;
        }

        private void EnsureGlowRenderer()
        {
            if (_glowRenderer != null)
            {
                return;
            }

            Transform existing = transform.Find("Glow");
            if (existing != null)
            {
                _glowRenderer = existing.GetComponent<SpriteRenderer>();
                return;
            }

            var glowObject = new GameObject("Glow");
            glowObject.transform.SetParent(transform, false);
            _glowRenderer = glowObject.AddComponent<SpriteRenderer>();
        }
    }
}
