using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Collider2D))]
    public class HomingMissileProjectile : MonoBehaviour, IPooledObject
    {
        [SerializeField] private float speed = 9f;
        [SerializeField] private float maxLifetime = 4f;
        [SerializeField] private float homingStrength = 6f;
        [SerializeField] private float explosionRadius = 1.6f;
        [SerializeField] private string enemyTag = "Enemy";

        private static readonly List<Transform> SharedTargets = new();

        private ObjectPool _pool;
        private Vector2 _direction;
        private float _damage;
        private bool _isCrit;
        private float _lifetime;
        private float _targetingRange = 18f;
        private TrailRenderer _trail;

        private void Awake()
        {
            _trail = GetComponent<TrailRenderer>();
            if (_trail == null)
            {
                _trail = gameObject.AddComponent<TrailRenderer>();
                ConfigureTrail();
            }
            else
            {
                _trail.emitting = false;
            }
        }

        public void Launch(
            Vector2 direction,
            ShotDamage shotDamage,
            ObjectPool pool,
            float range)
        {
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.up;
            _damage = shotDamage.Amount;
            _isCrit = shotDamage.IsCrit;
            _pool = pool;
            _targetingRange = range;
            _lifetime = 0f;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Update()
        {
            UpdateHoming();
            transform.position += (Vector3)(_direction * speed * Time.deltaTime);

            _lifetime += Time.deltaTime;
            if (_lifetime >= maxLifetime)
            {
                Explode();
            }
        }

        private void UpdateHoming()
        {
            Transform target = FindNearestEnemy();
            if (target == null)
            {
                return;
            }

            Vector2 toTarget = ((Vector2)target.position - (Vector2)transform.position).normalized;
            _direction = Vector2.Lerp(_direction, toTarget, homingStrength * Time.deltaTime).normalized;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(enemyTag))
            {
                return;
            }

            Explode();
        }

        private void Explode()
        {
            Vector2 center = transform.position;
            ApplyAreaDamage(center);
            PlayExplosionBurst(center);
            Release();
        }

        private void ApplyAreaDamage(Vector2 center)
        {
            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.CollectWithinRadius(center, explosionRadius, SharedTargets);
                foreach (Transform enemy in SharedTargets)
                {
                    if (enemy != null && enemy.TryGetComponent<IDamageable>(out IDamageable damageable))
                    {
                        damageable.TakeDamage(_damage, _isCrit);
                    }
                }

                return;
            }

            GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
            float sqrRadius = explosionRadius * explosionRadius;

            foreach (GameObject enemy in enemies)
            {
                if (!enemy.activeInHierarchy)
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.transform.position - center).sqrMagnitude;
                if (sqrDistance > sqrRadius)
                {
                    continue;
                }

                if (enemy.TryGetComponent<IDamageable>(out IDamageable damageable))
                {
                    damageable.TakeDamage(_damage, _isCrit);
                }
            }
        }

        private void PlayExplosionBurst(Vector2 center)
        {
            var burstObject = new GameObject("MissileExplosionBurst");
            burstObject.transform.position = center;

            ParticleSystem burst = burstObject.AddComponent<ParticleSystem>();
            burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = burst.main;
            main.playOnAwake = false;
            main.duration = 0.15f;
            main.loop = false;
            main.startLifetime = 0.25f;
            main.startSpeed = 2.5f;
            main.startSize = 0.35f;
            main.startColor = new Color(1f, 0.55f, 0.15f, 1f);
            main.maxParticles = 24;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = burst.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)14, (short)20) });

            var shape = burst.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;

            var renderer = burst.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 7;
            renderer.material = new Material(Shader.Find("Sprites/Default"));

            burst.Play(true);
            Destroy(burstObject, 0.45f);
        }

        public void OnSpawnedFromPool()
        {
            _lifetime = 0f;

            if (_trail != null)
            {
                _trail.Clear();
                _trail.emitting = true;
            }
        }

        public void OnReturnedToPool()
        {
            if (_trail != null)
            {
                _trail.emitting = false;
                _trail.Clear();
            }
        }

        private void Release()
        {
            if (_pool != null)
            {
                _pool.Release(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private Transform FindNearestEnemy()
        {
            if (EnemyManager.Instance != null)
            {
                return EnemyManager.Instance.GetNearest(transform.position, _targetingRange);
            }

            GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
            Transform nearest = null;
            float nearestSqrDistance = _targetingRange * _targetingRange;

            foreach (GameObject enemy in enemies)
            {
                if (!enemy.activeInHierarchy)
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (sqrDistance > nearestSqrDistance)
                {
                    continue;
                }

                nearestSqrDistance = sqrDistance;
                nearest = enemy.transform;
            }

            return nearest;
        }

        private void ConfigureTrail()
        {
            _trail.time = 0.18f;
            _trail.startWidth = 0.1f;
            _trail.endWidth = 0.02f;
            _trail.minVertexDistance = 0.02f;
            _trail.sortingOrder = 5;
            _trail.startColor = new Color(1f, 0.65f, 0.2f, 0.9f);
            _trail.endColor = new Color(1f, 0.35f, 0.1f, 0f);
            _trail.material = new Material(Shader.Find("Sprites/Default"));
            _trail.emitting = false;
        }
    }
}
