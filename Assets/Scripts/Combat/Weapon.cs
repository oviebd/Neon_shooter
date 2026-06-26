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
        private float _fireRateMultiplier = 1f;

        protected Transform FirePoint => firePoint != null ? firePoint : transform.root;

        protected virtual void Awake()
        {
            _cooldown = 0f;
        }

        protected virtual void Update()
        {
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            if (!TryFire())
            {
                return;
            }

            float effectiveFireRate = fireRate * _fireRateMultiplier;
            _cooldown = 1f / Mathf.Max(effectiveFireRate, 0.01f);
        }

        protected abstract bool TryFire();

        public void SetFireRateMultiplier(float multiplier)
        {
            _fireRateMultiplier = Mathf.Max(multiplier, 0.01f);
        }

        public void SetDamageMultiplier(float multiplier)
        {
            damage *= Mathf.Max(multiplier, 0.01f);
        }
    }
}
