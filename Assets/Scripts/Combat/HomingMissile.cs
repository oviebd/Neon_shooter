using UnityEngine;

namespace NeonSurvivor
{
    public class HomingMissile : Weapon
    {
        [Header("Homing Missile")]
        [SerializeField] private ObjectPool missilePool;
        [SerializeField] private float targetingRange = 18f;
        [SerializeField] private string enemyTag = "Enemy";

        public void Configure(ObjectPool pool, Transform firePointTransform)
        {
            missilePool = pool;
            firePoint = firePointTransform;
        }

        protected override void Awake()
        {
            fireRate = 0.6f;
            damage = 22f;
            level = 1;
            base.Awake();
        }

        protected override bool TryFire()
        {
            if (missilePool == null)
            {
                Debug.LogWarning($"{nameof(HomingMissile)} on {name} has no missile pool assigned.");
                return false;
            }

            Vector2 origin = FirePoint.position;
            Vector2 direction = GetAimDirection(origin);
            if (direction.sqrMagnitude < 0.001f)
            {
                return false;
            }

            HomingMissileProjectile missile = missilePool.Get<HomingMissileProjectile>();
            if (missile == null)
            {
                return false;
            }

            missile.transform.SetParent(null, true);
            missile.transform.position = origin;
            missile.Launch(direction, GetShotDamage(), missilePool, targetingRange);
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
    }
}
