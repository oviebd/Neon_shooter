using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Collider2D))]
    public class Bullet : MonoBehaviour, IPooledObject
    {
        [SerializeField] private float speed = 14f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private float maxLifetime = 3f;
        [SerializeField] private string enemyTag = "Enemy";

        private ObjectPool _pool;
        private Vector2 _direction;
        private float _lifetime;
        private bool _isCrit;
        private TrailRenderer _trail;

        private void Awake()
        {
            _trail = GetComponent<TrailRenderer>();
            bool addedTrail = false;

            if (_trail == null)
            {
                _trail = gameObject.AddComponent<TrailRenderer>();
                addedTrail = true;
            }

            if (addedTrail)
            {
                ConfigureTrail();
            }
            else
            {
                _trail.emitting = false;
            }
        }

        public void Launch(Vector2 direction, ShotDamage shotDamage, ObjectPool pool)
        {
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.up;
            damage = shotDamage.Amount;
            _isCrit = shotDamage.IsCrit;
            _pool = pool;
            _lifetime = 0f;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * speed * Time.deltaTime);

            _lifetime += Time.deltaTime;
            if (_lifetime >= maxLifetime)
            {
                Release();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(enemyTag))
            {
                return;
            }

            if (other.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damage, _isCrit);
            }

            Release();
        }

        public void OnSpawnedFromPool()
        {
            _lifetime = 0f;

            if (_trail != null)
            {
                _trail.Clear();
                _trail.emitting = true;
            }
        }

        public void OnReturnedToPool()
        {
            if (_trail != null)
            {
                _trail.emitting = false;
                _trail.Clear();
            }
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

        private void ConfigureTrail()
        {
            _trail.time = 0.12f;
            _trail.startWidth = 0.08f;
            _trail.endWidth = 0.01f;
            _trail.minVertexDistance = 0.02f;
            _trail.numCapVertices = 2;
            _trail.sortingOrder = 5;
            _trail.startColor = new Color(0.2f, 1f, 1f, 0.9f);
            _trail.endColor = new Color(0.2f, 1f, 1f, 0f);
            _trail.material = new Material(Shader.Find("Sprites/Default"));
            _trail.emitting = false;
        }
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class ProjectileShapeVisual : MonoBehaviour
    {
        [SerializeField] private ProceduralSpriteShape shape = ProceduralSpriteShape.Circle;
        [SerializeField] private int spriteResolution = 32;
        [SerializeField] private Vector2 targetScale = new Vector2(0.15f, 0.15f);

        private SpriteRenderer _renderer;

        private void Awake()
        {
            ApplyShape();
        }

        public void Configure(ProceduralSpriteShape newShape, Vector2 scale, int resolution = 32)
        {
            shape = newShape;
            targetScale = scale;
            spriteResolution = resolution;
            ApplyShape();
        }

        public void ApplyShape()
        {
            _renderer ??= GetComponent<SpriteRenderer>();
            _renderer.sprite = ProceduralSpriteFactory.GetShape(shape, spriteResolution);
            transform.localScale = new Vector3(targetScale.x, targetScale.y, 1f);
        }
    }
}
