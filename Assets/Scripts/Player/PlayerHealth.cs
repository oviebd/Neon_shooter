using UnityEngine;

namespace NeonSurvivor
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float invincibilityDuration = 0.5f;

        private float _currentHealth;
        private float _invincibilityTimer;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsInvincible => _invincibilityTimer > 0f;

        private void Awake()
        {
            _currentHealth = maxHealth;
        }

        private void Update()
        {
            if (_invincibilityTimer <= 0f)
            {
                return;
            }

            _invincibilityTimer -= Time.deltaTime;
        }

        public void TakeDamage(float damage)
        {
            if (IsInvincible || damage <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - damage);
            _invincibilityTimer = invincibilityDuration;

            if (_currentHealth <= 0f)
            {
                HandleDeath();
            }
        }

        private void HandleDeath()
        {
            SurvivalTimer.Instance?.SetRunning(false);
        }
    }
}
