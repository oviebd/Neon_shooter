using UnityEngine;

namespace NeonSurvivor
{
    public class Shotgun : Weapon
    {
        [Header("Shotgun")]
        [SerializeField] private ObjectPool bulletPool;
        [SerializeField] private float targetingRange = 12f;
        [SerializeField] private int basePelletCount = 5;
        [SerializeField] private float baseDamage = 7f;
        [SerializeField] private float spreadAngle = 35f;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private MuzzleFlash muzzleFlashEffect;
        [SerializeField] private string enemyTag = "Enemy";

        private int _pelletCount;

        public void Configure(ObjectPool pool, Transform firePointTransform, MuzzleFlash flashEffect)
        {
            bulletPool = pool;
            firePoint = firePointTransform;
            muzzleFlashEffect = flashEffect;

            if (muzzleFlashEffect != null)
            {
                muzzleFlash = muzzleFlashEffect.Particles;
            }
        }

        protected override void Awake()
        {
            fireRate = 1.1f;
            level = 1;
            _pelletCount = basePelletCount;
            damage = baseDamage;

            if (muzzleFlashEffect == null)
            {
                muzzleFlashEffect = GetComponentInChildren<MuzzleFlash>();
            }

            if (muzzleFlash == null && muzzleFlashEffect != null)
            {
                muzzleFlash = muzzleFlashEffect.Particles;
            }

            base.Awake();
            ApplyLevelScaling();
        }

        protected override void ApplyLevelScaling()
        {
            damage = baseDamage + (level - 1) * 2f;
            _pelletCount = basePelletCount + (level - 1) * 2;
        }

        protected override bool TryFire()
        {
            if (bulletPool == null)
            {
                Debug.LogWarning($"{nameof(Shotgun)} on {name} has no bullet pool assigned.");
                return false;
            }

            Vector2 origin = FirePoint.position;
            Vector2 baseDirection = GetAimDirection(origin);
            if (baseDirection.sqrMagnitude < 0.001f)
            {
                return false;
            }

            ShotDamage shotDamage = GetShotDamage();
            float halfSpread = spreadAngle * 0.5f;
            float startAngle = -halfSpread;
            float step = _pelletCount > 1 ? spreadAngle / (_pelletCount - 1) : 0f;

            for (int i = 0; i < _pelletCount; i++)
            {
                float angle = _pelletCount > 1 ? startAngle + step * i : 0f;
                Vector2 direction = Rotate(baseDirection, angle);

                Bullet bullet = bulletPool.Get<Bullet>();
                if (bullet == null)
                {
                    continue;
                }

                bullet.transform.SetParent(null, true);
                bullet.transform.position = origin;
                bullet.Launch(direction, shotDamage, bulletPool);
            }

            PlayMuzzleFlash();
            return true;
        }

        private Vector2 GetAimDirection(Vector2 origin)
        {
            Transform target = FindNearestEnemy(origin);
            if (target != null)
            {
                return ((Vector2)target.position - origin).normalized;
            }

            PlayerMovement movement = transform.root.GetComponent<PlayerMovement>();
            return movement != null ? movement.LastFacingDirection : Vector2.up;
        }

        private Transform FindNearestEnemy(Vector3 searchOrigin)
        {
            if (EnemyManager.Instance != null)
            {
                Transform registeredTarget = EnemyManager.Instance.GetNearest(searchOrigin, targetingRange);
                if (registeredTarget != null)
                {
                    return registeredTarget;
                }
            }

            return FindNearestByTag(searchOrigin);
        }

        private Transform FindNearestByTag(Vector3 searchOrigin)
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

        private static Vector2 Rotate(Vector2 direction, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(
                direction.x * cos - direction.y * sin,
                direction.x * sin + direction.y * cos);
        }

        private void PlayMuzzleFlash()
        {
            if (muzzleFlash == null && muzzleFlashEffect != null)
            {
                muzzleFlash = muzzleFlashEffect.Particles;
            }

            if (muzzleFlash == null)
            {
                return;
            }

            muzzleFlash.transform.position = FirePoint.position;
            muzzleFlash.Play(true);
        }
    }
}
