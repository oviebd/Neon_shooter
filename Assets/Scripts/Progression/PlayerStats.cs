using System;
using UnityEngine;

namespace NeonSurvivor
{
    public class PlayerStats : MonoBehaviour
    {
        public static PlayerStats Instance { get; private set; }

        [Header("Leveling")]
        [SerializeField] private int baseXpToLevel = 10;
        [SerializeField] private int xpGrowthPerLevel = 5;

        [Header("Pickup")]
        [SerializeField] private float basePickupRadius = 1.5f;

        private int _currentXp;
        private int _level = 1;
        private float _moveSpeedMultiplier = 1f;
        private float _fireRateMultiplier = 1f;
        private float _damageMultiplier = 1f;
        private float _maxHealthBonus;
        private float _pickupRadiusBonus;
        private float _critChance;
        private float _damageReduction;
        private int _shotgunLevel;
        private int _orbitBladesLevel;
        private bool _hasHomingMissiles;
        private bool _hasChainLightning;

        private PlayerMovement _movement;
        private PlayerHealth _health;

        public event Action OnLevelUp;
        public event Action OnStatsChanged;

        public int Level => _level;
        public int CurrentXp => _currentXp;
        public int XpToNextLevel => baseXpToLevel + (_level - 1) * xpGrowthPerLevel;
        public float MoveSpeedMultiplier => _moveSpeedMultiplier;
        public float FireRateMultiplier => _fireRateMultiplier;
        public float DamageMultiplier => _damageMultiplier;
        public float MaxHealthBonus => _maxHealthBonus;
        public float PickupRadius => basePickupRadius + _pickupRadiusBonus;
        public float CritChance => _critChance;
        public float DamageReduction => _damageReduction;
        public int ShotgunLevel => _shotgunLevel;
        public int OrbitBladesLevel => _orbitBladesLevel;
        public bool HasShotgun => _shotgunLevel > 0;
        public bool HasOrbitBlades => _orbitBladesLevel > 0;
        public bool HasHomingMissiles => _hasHomingMissiles;
        public bool HasChainLightning => _hasChainLightning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            CachePlayerComponents();
            ApplyStatsToPlayer();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Configure(PlayerMovement movement, PlayerHealth health)
        {
            _movement = movement;
            _health = health;
            ApplyStatsToPlayer();
        }

        public void AddXp(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _currentXp += amount;

            while (_currentXp >= XpToNextLevel)
            {
                _currentXp -= XpToNextLevel;
                _level++;
                OnLevelUp?.Invoke();
            }
        }

        public void ApplyUpgrade(UpgradeCard card)
        {
            if (card == null)
            {
                return;
            }

            switch (card.EffectType)
            {
                case UpgradeEffectType.MoveSpeed:
                    _moveSpeedMultiplier += card.Value;
                    break;
                case UpgradeEffectType.FireRate:
                    _fireRateMultiplier += card.Value;
                    break;
                case UpgradeEffectType.Damage:
                    _damageMultiplier += card.Value;
                    break;
                case UpgradeEffectType.MaxHealth:
                    _maxHealthBonus += card.Value;
                    break;
                case UpgradeEffectType.PickupRadius:
                    _pickupRadiusBonus += card.Value;
                    break;
                case UpgradeEffectType.CritChance:
                    _critChance = Mathf.Clamp01(_critChance + card.Value);
                    break;
                case UpgradeEffectType.UnlockShotgun:
                    _shotgunLevel = Mathf.Min(_shotgunLevel + 1, Weapon.MaxLevel);
                    PlayerWeaponManager.Instance?.SetShotgunLevel(_shotgunLevel);
                    break;
                case UpgradeEffectType.UnlockOrbitBlades:
                    _orbitBladesLevel = Mathf.Min(_orbitBladesLevel + 1, Weapon.MaxLevel);
                    PlayerWeaponManager.Instance?.SetOrbitBladesLevel(_orbitBladesLevel);
                    break;
                case UpgradeEffectType.UnlockHomingMissiles:
                    _hasHomingMissiles = true;
                    PlayerWeaponManager.Instance?.UnlockHomingMissiles();
                    break;
                case UpgradeEffectType.UnlockChainLightning:
                    _hasChainLightning = true;
                    PlayerWeaponManager.Instance?.UnlockChainLightning();
                    break;
                case UpgradeEffectType.DamageReduction:
                    _damageReduction += card.Value;
                    break;
            }

            OnStatsChanged?.Invoke();
            ApplyStatsToPlayer();
        }

        public void ApplyStatsToPlayer()
        {
            CachePlayerComponents();

            if (_movement != null)
            {
                _movement.SetSpeedMultiplier(_moveSpeedMultiplier);
            }

            if (_health != null)
            {
                _health.SetMaxHealthBonus(_maxHealthBonus);
            }

            PlayerWeaponManager.Instance?.RefreshWeaponStats();
        }

        private void CachePlayerComponents()
        {
            if (_movement != null && _health != null)
            {
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            if (_movement == null)
            {
                _movement = player.GetComponent<PlayerMovement>();
            }

            if (_health == null)
            {
                _health = player.GetComponent<PlayerHealth>();
            }
        }
    }
}
