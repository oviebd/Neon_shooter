using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class OrbitBlade : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private string enemyTag = "Enemy";
        [SerializeField] private float hitCooldown = 0.35f;

        private OrbitBlades _owner;
        private readonly Dictionary<int, float> _hitTimers = new();

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            CircleCollider2D collider = GetComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.2f;
        }

        public void Initialize(OrbitBlades owner, Sprite bladeSprite, Color bladeColor)
        {
            _owner = owner;

            if (spriteRenderer != null)
            {
                if (bladeSprite != null)
                {
                    spriteRenderer.sprite = bladeSprite;
                }

                spriteRenderer.color = bladeColor;
                spriteRenderer.sortingOrder = 6;
            }
        }

        private void Update()
        {
            PruneHitTimers();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag(enemyTag))
            {
                return;
            }

            int enemyId = other.GetInstanceID();
            if (_hitTimers.TryGetValue(enemyId, out float timer) && timer > 0f)
            {
                return;
            }

            if (!other.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                return;
            }

            ShotDamage shotDamage = _owner != null ? _owner.GetBladeDamage() : default;
            if (shotDamage.Amount <= 0f)
            {
                return;
            }

            damageable.TakeDamage(shotDamage.Amount, shotDamage.IsCrit);
            _hitTimers[enemyId] = hitCooldown;
        }

        private void PruneHitTimers()
        {
            if (_hitTimers.Count == 0)
            {
                return;
            }

            List<int> expired = null;
            var keys = new List<int>(_hitTimers.Keys);

            foreach (int enemyId in keys)
            {
                if (!_hitTimers.TryGetValue(enemyId, out float timer))
                {
                    continue;
                }

                float remaining = timer - Time.deltaTime;
                if (remaining <= 0f)
                {
                    expired ??= new List<int>();
                    expired.Add(enemyId);
                    continue;
                }

                _hitTimers[enemyId] = remaining;
            }

            if (expired == null)
            {
                return;
            }

            foreach (int id in expired)
            {
                _hitTimers.Remove(id);
            }
        }
    }
}
