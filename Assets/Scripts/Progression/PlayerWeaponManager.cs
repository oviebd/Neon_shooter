using UnityEngine;

namespace NeonSurvivor
{
    public class PlayerWeaponManager : MonoBehaviour
    {
        public static PlayerWeaponManager Instance { get; private set; }

        [SerializeField] private PulseGun pulseGun;
        [SerializeField] private Shotgun shotgun;
        [SerializeField] private OrbitBlades orbitBlades;
        [SerializeField] private HomingMissile homingMissile;
        [SerializeField] private ChainLightning chainLightning;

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
            OrbitBlades orbitWeapon,
            HomingMissile homingMissileWeapon,
            ChainLightning chainLightningWeapon)
        {
            pulseGun = pulse;
            shotgun = shotgunWeapon;
            orbitBlades = orbitWeapon;
            homingMissile = homingMissileWeapon;
            chainLightning = chainLightningWeapon;

            SetWeaponEnabled(shotgun, false);
            SetWeaponEnabled(orbitBlades, false);
            SetWeaponEnabled(homingMissile, false);
            SetWeaponEnabled(chainLightning, false);

            RefreshWeaponStats();
        }

        public void SetShotgunLevel(int level)
        {
            if (shotgun == null)
            {
                return;
            }

            shotgun.enabled = true;
            shotgun.SetLevel(level);
            RefreshWeaponStats();
        }

        public void SetOrbitBladesLevel(int level)
        {
            if (orbitBlades == null)
            {
                return;
            }

            orbitBlades.enabled = true;
            orbitBlades.SetLevel(level);
            RefreshWeaponStats();
        }

        public void UnlockHomingMissiles()
        {
            SetWeaponEnabled(homingMissile, true);
            RefreshWeaponStats();
        }

        public void UnlockChainLightning()
        {
            SetWeaponEnabled(chainLightning, true);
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

        private static void SetWeaponEnabled(Weapon weapon, bool enabled)
        {
            if (weapon != null)
            {
                weapon.enabled = enabled;
            }
        }
    }
}
