using UnityEngine;

namespace NeonSurvivor
{
    public class Shotgun : Weapon
    {
        [Header("Shotgun")]
        [SerializeField] private ObjectPool bulletPool;
        [SerializeField] private int basePelletCount = 5;
        [SerializeField] private float baseDamage = 7f;
        [SerializeField] private float spreadAngle = 35f;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private MuzzleFlash muzzleFlashEffect;

        private int _pelletCount;

        public override Color LoadoutIconColor => new Color(1f, 0.55f, 0.15f, 1f);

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
            targetingRange = 5.5f;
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
            Vector3 searchOrigin = transform.root.position;
            Transform target = FindNearestEnemyInRange(searchOrigin);
            if (target == null)
            {
                return false;
            }

            Vector2 baseDirection = ((Vector2)target.position - origin).normalized;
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
