using UnityEngine;

namespace NeonSurvivor
{
    public class PulseGun : Weapon
    {
        [Header("Pulse Gun")]
        [SerializeField] private ObjectPool bulletPool;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private MuzzleFlash muzzleFlashEffect;

        public override Color LoadoutIconColor => new Color(0.2f, 1f, 1f, 1f);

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
            targetingRange = 8.5f;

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
            Vector2 origin = FirePoint.position;
            Vector3 searchOrigin = transform.root.position;
            Transform target = FindNearestEnemyInRange(searchOrigin);
            if (target == null)
            {
                return false;
            }

            Vector2 direction = ((Vector2)target.position - origin).normalized;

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
