using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Collider2D))]
    public class XpOrb : MonoBehaviour, IPooledObject
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private string playerTag = "Player";

        private ObjectPool _pool;
        private int _xpValue;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            Collider2D collider = GetComponent<Collider2D>();
            collider.isTrigger = true;
        }

        public void Activate(Vector3 position, int xpValue, ObjectPool pool)
        {
            transform.position = position;
            _xpValue = xpValue;
            _pool = pool;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
            {
                return;
            }

            Collect();
        }

        private void Collect()
        {
            if (_pool != null)
            {
                _pool.Release(gameObject);
                return;
            }

            gameObject.SetActive(false);
        }

        public void OnSpawnedFromPool()
        {
        }

        public void OnReturnedToPool()
        {
            _xpValue = 0;
            _pool = null;
        }
    }
}
