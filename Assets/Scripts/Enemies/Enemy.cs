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
        [SerializeField] private SwarmlingBehavior swarmlingBehavior;
        [SerializeField] private TankBehavior tankBehavior;
        [SerializeField] private SplitterBehavior splitterBehavior;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField] private float hitFlashDuration = 0.08f;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private EnemyVisualIdentity visualIdentity;

        private Rigidbody2D _body;
        private ObjectPool _pool;
        private ObjectPool _xpOrbPool;
        private SpawnDirector _spawnDirector;
        private EnemyBehavior _activeBehavior;
        private EnemyRuntimeStats _runtimeStats;
        private float _currentHealth;
        private float _contactDamage;
        private int _xpValue;
        private float _scaleMultiplier = 1f;
        private bool _isElite;
        private bool _canSplit;
        private float _baseScale = 1f;
        private Color _originalColor;
        private Coroutine _hitFlashCoroutine;

        public EnemyType Type => enemyType;
        public bool IsElite => _isElite;
        public float CurrentDamage => _contactDamage;
        public float CurrentMaxHP => _runtimeStats.MaxHealth;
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

            ResolveBehaviorReferences();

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
            SpawnDirector spawnDirector,
            bool isElite = false,
            bool canSplit = false)
        {
            enemyType = type;
            _pool = pool;
            _xpOrbPool = xpOrbPool;
            _spawnDirector = spawnDirector;
            _isElite = isElite;
            _canSplit = canSplit;
            _runtimeStats = stats;
            _currentHealth = stats.MaxHealth;
            _contactDamage = stats.ContactDamage;
            _xpValue = stats.XpValue;
            _scaleMultiplier = stats.ScaleMultiplier;

            if (spriteRenderer != null)
            {
                _originalColor = isElite ? Brighten(tint, 1.35f) : tint;
                spriteRenderer.color = _originalColor;
            }

            ApplyScale(isElite);
            SetActiveBehavior(type, player, stats, projectilePool);
            ApplyVisualIdentity(type, isElite);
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

        public void TakeDamage(float damage, bool isCrit = false)
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            _currentHealth -= damage;
            DamageNumberManager.Instance?.Spawn(transform.position, damage, isCrit);

            if (_currentHealth <= 0f)
            {
                Die(isCrit);
                return;
            }

            PlayHitFlash();
            AudioManager.Instance?.PlayEnemyHit();

            if (isCrit)
            {
                HitStopManager.Instance?.RequestHitStop();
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
            _canSplit = false;
            _spawnDirector = null;
            transform.localScale = Vector3.one * _baseScale;
            visualIdentity?.ResetVisual();
            EnemyManager.Instance?.Unregister(transform);
        }

        private void ResolveBehaviorReferences()
        {
            if (chaserBehavior == null)
            {
                chaserBehavior = GetComponent<ChaserBehavior>();
            }

            if (shooterBehavior == null)
            {
                shooterBehavior = GetComponent<ShooterBehavior>();
            }

            if (swarmlingBehavior == null)
            {
                swarmlingBehavior = GetComponent<SwarmlingBehavior>();
            }

            if (tankBehavior == null)
            {
                tankBehavior = GetComponent<TankBehavior>();
            }

            if (splitterBehavior == null)
            {
                splitterBehavior = GetComponent<SplitterBehavior>();
            }

            if (visualIdentity == null)
            {
                visualIdentity = GetComponent<EnemyVisualIdentity>();
            }
        }

        private void SetActiveBehavior(
            EnemyType type,
            Transform player,
            EnemyRuntimeStats stats,
            ObjectPool projectilePool)
        {
            if (chaserBehavior != null)
            {
                chaserBehavior.enabled = type == EnemyType.Chaser || type == EnemyType.Splitling;
            }

            if (shooterBehavior != null)
            {
                shooterBehavior.enabled = type == EnemyType.Shooter;
            }

            if (swarmlingBehavior != null)
            {
                swarmlingBehavior.enabled = type == EnemyType.Swarmling;
            }

            if (tankBehavior != null)
            {
                tankBehavior.enabled = type == EnemyType.Tank;
            }

            if (splitterBehavior != null)
            {
                splitterBehavior.enabled = type == EnemyType.Splitter;
            }

            _activeBehavior = type switch
            {
                EnemyType.Chaser => chaserBehavior,
                EnemyType.Shooter => shooterBehavior,
                EnemyType.Swarmling => swarmlingBehavior,
                EnemyType.Tank => tankBehavior,
                EnemyType.Splitter => splitterBehavior,
                EnemyType.Splitling => chaserBehavior,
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
            if (spriteRenderer == null || !isActiveAndEnabled)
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

        private void Die(bool lastHitWasCrit = false)
        {
            StopHitFlash();
            Vector3 deathPosition = transform.position;

            if (_canSplit && _spawnDirector != null)
            {
                _spawnDirector.TrySpawnSplitlings(deathPosition, _runtimeStats);
            }

            AudioManager.Instance?.PlayEnemyDeath(_isElite);
            VfxManager.Instance?.PlayKillBurst(deathPosition, _isElite);
            GameManager.Instance?.RegisterKill(_isElite);

            if (_isElite)
            {
                HitStopManager.Instance?.RequestHitStop();
                CameraPunchZoom.Instance?.Punch();
            }
            else if (lastHitWasCrit)
            {
                HitStopManager.Instance?.RequestHitStop();
            }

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

        private void ApplyScale(bool isElite)
        {
            if (_baseScale <= 0f)
            {
                _baseScale = transform.localScale.x;
            }

            float scale = _baseScale * _scaleMultiplier;
            if (isElite)
            {
                scale *= 1.45f;
            }

            transform.localScale = Vector3.one * scale;
        }

        private void ApplyVisualIdentity(EnemyType type, bool isElite)
        {
            if (visualIdentity == null)
            {
                visualIdentity = GetComponent<EnemyVisualIdentity>();
            }

            if (visualIdentity == null)
            {
                visualIdentity = gameObject.AddComponent<EnemyVisualIdentity>();
            }

            visualIdentity.Apply(type, isElite, _originalColor);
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
