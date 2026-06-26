using UnityEngine;

namespace NeonSurvivor
{
    public class PlayerWeaponManager : MonoBehaviour
    {
        public static PlayerWeaponManager Instance { get; private set; }

        [SerializeField] private PulseGun pulseGun;
        [SerializeField] private Shotgun shotgun;
        [SerializeField] private OrbitBlades orbitBlades;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Configure(
            PulseGun pulse,
            Shotgun shotgunWeapon,
            OrbitBlades orbitWeapon)
        {
            pulseGun = pulse;
            shotgun = shotgunWeapon;
            orbitBlades = orbitWeapon;

            if (shotgun != null)
            {
                shotgun.enabled = false;
            }

            if (orbitBlades != null)
            {
                orbitBlades.enabled = false;
            }

            RefreshWeaponStats();
        }

        public void UnlockShotgun()
        {
            if (shotgun == null)
            {
                return;
            }

            shotgun.enabled = true;
            RefreshWeaponStats();
        }

        public void UnlockOrbitBlades()
        {
            if (orbitBlades == null)
            {
                return;
            }

            orbitBlades.enabled = true;
            RefreshWeaponStats();
        }

        public void RefreshWeaponStats()
        {
            foreach (Weapon weapon in GetComponentsInChildren<Weapon>(true))
            {
                if (weapon == null || !weapon.enabled)
                {
                    continue;
                }

                weapon.RefreshFromPlayerStats();
            }
        }
    }
}
