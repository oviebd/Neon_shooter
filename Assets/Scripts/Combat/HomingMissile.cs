using UnityEngine;

namespace NeonSurvivor
{
    public class HomingMissile : Weapon
    {
        [Header("Homing Missile")]
        [SerializeField] private ObjectPool missilePool;

        public override Color LoadoutIconColor => new Color(1f, 0.55f, 0.15f, 1f);

        public void Configure(ObjectPool pool, Transform firePointTransform)
        {
            missilePool = pool;
            firePoint = firePointTransform;
        }

        protected override void Awake()
        {
            fireRate = 0.6f;
            damage = 22f;
            targetingRange = 10.5f;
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
            Vector3 searchOrigin = transform.root.position;
            Transform target = FindNearestEnemyInRange(searchOrigin);
            if (target == null)
            {
                return false;
            }

            Vector2 direction = ((Vector2)target.position - origin).normalized;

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
    }
}
