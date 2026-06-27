using UnityEngine;

namespace NeonSurvivor
{
    public abstract class Weapon : MonoBehaviour
    {
        public const int MaxLevel = 3;

        [Header("Weapon")]
        [SerializeField] protected float fireRate = 2.5f;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected int level = 1;
        [SerializeField] protected Transform firePoint;

        [Header("Targeting")]
        [SerializeField] protected float targetingRange = 8.5f;
        [SerializeField] protected string enemyTag = "Enemy";

        private float _cooldown;

        public int Level => level;
        public bool CanLevelUp => level < MaxLevel;
        public float TargetingRange => targetingRange;
        public virtual Color LoadoutIconColor => new Color(0.2f, 1f, 1f, 1f);

        protected Transform FirePoint => firePoint != null ? firePoint : transform.root;

        protected virtual void Awake()
        {
            _cooldown = 0f;
        }

        protected virtual void Update()
        {
            if (!GameManager.IsGameplayActive)
            {
                return;
            }

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            if (!TryFire())
            {
                return;
            }

            AudioManager.Instance?.PlayGunfire();
            _cooldown = 1f / Mathf.Max(GetEffectiveFireRate(), 0.01f);
        }

        protected abstract bool TryFire();

        public virtual void RefreshFromPlayerStats()
        {
        }

        public void SetLevel(int newLevel)
        {
            level = Mathf.Clamp(newLevel, 1, MaxLevel);
            ApplyLevelScaling();
        }

        public void LevelUp()
        {
            if (!CanLevelUp)
            {
                return;
            }

            level++;
            ApplyLevelScaling();
        }

        protected virtual void ApplyLevelScaling()
        {
        }

        protected float GetEffectiveFireRate()
        {
            float multiplier = PlayerStats.Instance != null ? PlayerStats.Instance.FireRateMultiplier : 1f;
            return fireRate * multiplier;
        }

        protected ShotDamage GetShotDamage()
        {
            float totalDamage = damage;
            bool isCrit = false;

            if (PlayerStats.Instance != null)
            {
                totalDamage *= PlayerStats.Instance.DamageMultiplier;

                if (Random.value < PlayerStats.Instance.CritChance)
                {
                    totalDamage *= 2f;
                    isCrit = true;
                }
            }

            return new ShotDamage(totalDamage, isCrit);
        }

        protected Transform FindNearestEnemyInRange(Vector3 searchOrigin)
        {
            if (EnemyManager.Instance != null)
            {
                Transform registeredTarget = EnemyManager.Instance.GetNearest(searchOrigin, targetingRange);
                if (registeredTarget != null)
                {
                    return registeredTarget;
                }
            }

            return FindNearestEnemyByTag(searchOrigin);
        }

        protected bool HasEnemyInRange(Vector3 searchOrigin)
        {
            return FindNearestEnemyInRange(searchOrigin) != null;
        }

        private Transform FindNearestEnemyByTag(Vector3 searchOrigin)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
            Transform nearest = null;
            float nearestSqrDistance = targetingRange * targetingRange;

            foreach (GameObject enemy in enemies)
            {
                if (!enemy.activeInHierarchy)
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.transform.position - (Vector2)searchOrigin).sqrMagnitude;
                if (sqrDistance > nearestSqrDistance)
                {
                    continue;
                }

                nearestSqrDistance = sqrDistance;
                nearest = enemy.transform;
            }

            return nearest;
        }
    }
}
