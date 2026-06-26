using UnityEngine;

namespace NeonSurvivor
{
    public abstract class Weapon : MonoBehaviour
    {
        [Header("Weapon")]
        [SerializeField] protected float fireRate = 2.5f;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected Transform firePoint;

        private float _cooldown;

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
    }
}
