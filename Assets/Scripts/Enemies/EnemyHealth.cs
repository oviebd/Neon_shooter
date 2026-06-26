using UnityEngine;

namespace NeonSurvivor
{
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 30f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField] private float hitFlashDuration = 0.08f;

        private float _currentHealth;
        private Color _originalColor;
        private float _hitFlashTimer;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                _originalColor = spriteRenderer.color;
            }

            _currentHealth = maxHealth;
        }

        private void Update()
        {
            if (_hitFlashTimer <= 0f || spriteRenderer == null)
            {
                return;
            }

            _hitFlashTimer -= Time.deltaTime;
            if (_hitFlashTimer <= 0f)
            {
                spriteRenderer.color = _originalColor;
            }
        }

        public void TakeDamage(float damage)
        {
            _currentHealth -= damage;
            FlashHit();

            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        private void FlashHit()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            spriteRenderer.color = hitFlashColor;
            _hitFlashTimer = hitFlashDuration;
        }

        private void Die()
        {
            gameObject.SetActive(false);
        }
    }
}
