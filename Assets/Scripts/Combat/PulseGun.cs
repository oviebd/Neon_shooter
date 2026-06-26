using UnityEngine;

namespace NeonSurvivor
{
    public class PulseGun : Weapon
    {
        [Header("Pulse Gun")]
        [SerializeField] private ObjectPool bulletPool;
        [SerializeField] private float targetingRange = 20f;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private MuzzleFlash muzzleFlashEffect;
        [SerializeField] private string enemyTag = "Enemy";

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

        private void Awake()
        {
            if (muzzleFlashEffect == null)
            {
                muzzleFlashEffect = GetComponentInChildren<MuzzleFlash>();
            }

            if (muzzleFlash == null && muzzleFlashEffect != null)
            {
                muzzleFlash = muzzleFlashEffect.Particles;
            }

            if (muzzleFlash == null)
            {
                muzzleFlash = GetComponentInChildren<ParticleSystem>();
            }
        }

        protected override bool TryFire()
        {
            Transform target = FindNearestEnemy();
            Vector2 origin = FirePoint.position;
            Vector2 direction;

            if (target != null)
            {
                direction = ((Vector2)target.position - origin).normalized;
            }
            else
            {
                direction = GetFallbackDirection();
                if (direction.sqrMagnitude < 0.001f)
                {
                    return false;
                }
            }

            if (bulletPool == null)
            {
                Debug.LogWarning($"{nameof(PulseGun)} on {name} has no bullet pool assigned.");
                return false;
            }

            Bullet bullet = bulletPool.Get<Bullet>();
            if (bullet == null)
            {
                return false;
            }

            bullet.transform.SetParent(null, true);
            bullet.transform.position = origin;
            bullet.Launch(direction, GetShotDamage(), bulletPool);

            PlayMuzzleFlash();

            return true;
        }

        private Vector2 GetFallbackDirection()
        {
            PlayerMovement movement = transform.root.GetComponent<PlayerMovement>();
            return movement != null ? movement.LastFacingDirection : Vector2.up;
        }

        private Transform FindNearestEnemy()
        {
            Vector3 searchOrigin = transform.root.position;

            if (EnemyManager.Instance != null)
            {
                Transform registeredTarget = EnemyManager.Instance.GetNearest(
                    searchOrigin,
                    targetingRange);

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
