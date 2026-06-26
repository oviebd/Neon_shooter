using System;
using UnityEngine;

namespace NeonSurvivor
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float invincibilityDuration = 0.5f;

        private float _currentHealth;
        private float _invincibilityTimer;
        private float _maxHealthBonus;

        public event Action OnDamaged;
        public event Action OnDeath;
        public event Func<float, bool> OnDamageIntercepted;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => maxHealth + _maxHealthBonus;
        public bool IsInvincible => _invincibilityTimer > 0f;
        public bool IsDead => _currentHealth <= 0f;

        private void Awake()
        {
            _currentHealth = MaxHealth;
        }

        public void SetMaxHealthBonus(float bonus)
        {
            float previousMax = MaxHealth;
            _maxHealthBonus = Mathf.Max(0f, bonus);
            float newMax = MaxHealth;

            if (newMax > previousMax)
            {
                _currentHealth += newMax - previousMax;
            }

            _currentHealth = Mathf.Min(_currentHealth, newMax);
        }

        private void Update()
        {
            if (_invincibilityTimer <= 0f)
            {
                return;
            }

            _invincibilityTimer -= Time.deltaTime;
        }

        public void GrantInvincibility(float duration)
        {
            if (duration <= 0f)
            {
                return;
            }

            _invincibilityTimer = Mathf.Max(_invincibilityTimer, duration);
        }

        public void TakeDamage(float damage, bool isCrit = false)
        {
            if (IsInvincible || IsDead || damage <= 0f || !GameManager.IsGameplayActive)
            {
                return;
            }

            if (TryInterceptDamage(damage))
            {
                return;
            }

            float reduction = PlayerStats.Instance != null ? PlayerStats.Instance.DamageReduction : 0f;
            float finalDamage = Mathf.Max(0f, damage - reduction);
            if (finalDamage <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - finalDamage);
            _invincibilityTimer = invincibilityDuration;
            OnDamaged?.Invoke();

            if (_currentHealth <= 0f)
            {
                HandleDeath();
            }
        }

        private bool TryInterceptDamage(float damage)
        {
            if (OnDamageIntercepted == null)
            {
                return false;
            }

            foreach (Delegate handler in OnDamageIntercepted.GetInvocationList())
            {
                if (handler is Func<float, bool> intercept && intercept(damage))
                {
                    return true;
                }
            }

            return false;
        }

        public void Revive(float healthFraction = 0.5f)
        {
            _currentHealth = MaxHealth * Mathf.Clamp01(healthFraction);
            _invincibilityTimer = invincibilityDuration;
        }

        private void HandleDeath()
        {
            OnDeath?.Invoke();
        }
    }
}
