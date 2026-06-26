using System.Collections;
using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Enemy : MonoBehaviour, IPooledObject, IDamageable
    {
        [SerializeField] private EnemyType enemyType = EnemyType.Chaser;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private ChaserBehavior chaserBehavior;
        [SerializeField] private ShooterBehavior shooterBehavior;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField] private float hitFlashDuration = 0.08f;
        [SerializeField] private string playerTag = "Player";

        private Rigidbody2D _body;
        private ObjectPool _pool;
        private ObjectPool _xpOrbPool;
        private EnemyBehavior _activeBehavior;
        private float _currentHealth;
        private float _contactDamage;
        private int _xpValue;
        private bool _isElite;
        private float _baseScale = 1f;
        private Color _originalColor;
        private Coroutine _hitFlashCoroutine;

        public EnemyType Type => enemyType;
        public bool IsElite => _isElite;
        public Rigidbody2D Body => _body;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.gravityScale = 0f;
            _body.constraints = RigidbodyConstraints2D.FreezeRotation;

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (chaserBehavior == null)
            {
                chaserBehavior = GetComponent<ChaserBehavior>();
            }

            if (shooterBehavior == null)
            {
                shooterBehavior = GetComponent<ShooterBehavior>();
            }

            CircleCollider2D collider = GetComponent<CircleCollider2D>();
            collider.isTrigger = true;
        }

        public void Configure(
            EnemyType type,
            EnemyRuntimeStats stats,
            Color tint,
            ObjectPool pool,
            ObjectPool xpOrbPool,
            Transform player,
            ObjectPool projectilePool,
            bool isElite = false)
        {
            enemyType = type;
            _pool = pool;
            _xpOrbPool = xpOrbPool;
            _isElite = isElite;
            _currentHealth = stats.MaxHealth;
            _contactDamage = stats.ContactDamage;
            _xpValue = stats.XpValue;

            if (spriteRenderer != null)
            {
                _originalColor = isElite ? Brighten(tint, 1.35f) : tint;
                spriteRenderer.color = _originalColor;
            }

            ApplyEliteScale(isElite);
            SetActiveBehavior(type, player, stats, projectilePool);
        }

        private void FixedUpdate()
        {
            _activeBehavior?.TickMovement();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
            {
                return;
            }

            if (other.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
            {
                playerHealth.TakeDamage(_contactDamage);
            }
        }

        public void TakeDamage(float damage)
        {
            _currentHealth -= damage;
            PlayHitFlash();

            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        public void OnSpawnedFromPool()
        {
            EnemyManager.Instance?.Register(transform);
        }

        public void OnReturnedToPool()
        {
            StopHitFlash();
            _body.linearVelocity = Vector2.zero;
            _isElite = false;
            transform.localScale = Vector3.one * _baseScale;
            EnemyManager.Instance?.Unregister(transform);
        }

        private void SetActiveBehavior(
            EnemyType type,
            Transform player,
            EnemyRuntimeStats stats,
            ObjectPool projectilePool)
        {
            if (chaserBehavior != null)
            {
                chaserBehavior.enabled = type == EnemyType.Chaser;
            }

            if (shooterBehavior != null)
            {
                shooterBehavior.enabled = type == EnemyType.Shooter;
            }

            _activeBehavior = type switch
            {
                EnemyType.Chaser => chaserBehavior,
                EnemyType.Shooter => shooterBehavior,
                _ => chaserBehavior
            };

            if (_activeBehavior == null)
            {
                Debug.LogWarning($"{nameof(Enemy)} on {name} has no behavior for {type}.");
                return;
            }

            if (_activeBehavior is ShooterBehavior shooter)
            {
                shooter.SetProjectilePool(projectilePool);
            }

            _activeBehavior.Initialize(this, player, stats);
        }

        private void PlayHitFlash()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            if (_hitFlashCoroutine != null)
            {
                StopCoroutine(_hitFlashCoroutine);
            }

            _hitFlashCoroutine = StartCoroutine(HitFlashCoroutine());
        }

        private IEnumerator HitFlashCoroutine()
        {
            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(hitFlashDuration);
            spriteRenderer.color = _originalColor;
            _hitFlashCoroutine = null;
        }

        private void StopHitFlash()
        {
            if (_hitFlashCoroutine != null)
            {
                StopCoroutine(_hitFlashCoroutine);
                _hitFlashCoroutine = null;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = _originalColor;
            }
        }

        private void Die()
        {
            Vector3 deathPosition = transform.position;
            VfxManager.Instance?.PlayKillBurst(deathPosition, _isElite);
            GameManager.Instance?.RegisterKill(_isElite);
            DropXpOrb();

            if (_pool != null)
            {
                _pool.Release(gameObject);
                return;
            }

            gameObject.SetActive(false);
        }

        private void DropXpOrb()
        {
            if (_xpOrbPool == null)
            {
                return;
            }

            XpOrb orb = _xpOrbPool.Get<XpOrb>();
            if (orb == null)
            {
                return;
            }

            orb.transform.SetParent(null, true);
            orb.Activate(transform.position, _xpValue, _xpOrbPool);
        }

        private void ApplyEliteScale(bool isElite)
        {
            if (_baseScale <= 0f)
            {
                _baseScale = transform.localScale.x;
            }

            float scale = isElite ? _baseScale * 1.45f : _baseScale;
            transform.localScale = Vector3.one * scale;
        }

        private static Color Brighten(Color color, float multiplier)
        {
            return new Color(
                Mathf.Clamp01(color.r * multiplier),
                Mathf.Clamp01(color.g * multiplier),
                Mathf.Clamp01(color.b * multiplier),
                color.a);
        }
    }
}
