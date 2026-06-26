using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyProjectile : MonoBehaviour, IPooledObject
    {
        [SerializeField] private float maxLifetime = 5f;
        [SerializeField] private string playerTag = "Player";

        private ObjectPool _pool;
        private Vector2 _direction;
        private float _speed;
        private float _damage;
        private float _lifetime;

        public void Launch(Vector2 direction, float damage, float speed, ObjectPool pool)
        {
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.down;
            _damage = damage;
            _speed = speed;
            _pool = pool;
            _lifetime = 0f;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * _speed * Time.deltaTime);

            _lifetime += Time.deltaTime;
            if (_lifetime >= maxLifetime)
            {
                Release();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
            {
                return;
            }

            if (other.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
            {
                playerHealth.TakeDamage(_damage);
            }

            Release();
        }

        public void OnSpawnedFromPool()
        {
            _lifetime = 0f;
        }

        public void OnReturnedToPool()
        {
            _direction = Vector2.zero;
        }

        private void Release()
        {
            if (_pool != null)
            {
                _pool.Release(gameObject);
                return;
            }

            gameObject.SetActive(false);
        }
    }
}
