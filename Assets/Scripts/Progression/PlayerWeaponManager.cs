using System;
using System.Collections.Generic;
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

        public event Action OnLoadoutChanged;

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
            NotifyLoadoutChanged();
        }

        public void CollectEquippedWeapons(List<Weapon> results)
        {
            results.Clear();

            if (pulseGun != null && pulseGun.isActiveAndEnabled)
            {
                results.Add(pulseGun);
            }

            if (shotgun != null && shotgun.enabled)
            {
                results.Add(shotgun);
            }

            if (orbitBlades != null && orbitBlades.enabled)
            {
                results.Add(orbitBlades);
            }

            if (homingMissile != null && homingMissile.enabled)
            {
                results.Add(homingMissile);
            }

            if (chainLightning != null && chainLightning.enabled)
            {
                results.Add(chainLightning);
            }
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
            NotifyLoadoutChanged();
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
            NotifyLoadoutChanged();
        }

        public void UnlockHomingMissiles()
        {
            SetWeaponEnabled(homingMissile, true);
            RefreshWeaponStats();
            NotifyLoadoutChanged();
        }

        public void UnlockChainLightning()
        {
            SetWeaponEnabled(chainLightning, true);
            RefreshWeaponStats();
            NotifyLoadoutChanged();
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

        private void NotifyLoadoutChanged()
        {
            OnLoadoutChanged?.Invoke();
        }
    }
}
