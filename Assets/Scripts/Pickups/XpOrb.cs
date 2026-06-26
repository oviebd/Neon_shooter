using UnityEngine;

namespace NeonSurvivor
{
    [RequireComponent(typeof(Collider2D))]
    public class XpOrb : MonoBehaviour, IPooledObject
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private float magnetMoveSpeed = 10f;
        [SerializeField] private float collectDistance = 0.25f;

        private ObjectPool _pool;
        private int _xpValue;
        private Transform _player;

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
            _player = null;
        }

        private void Update()
        {
            if (_player == null)
            {
                ResolvePlayer();
            }

            if (_player == null)
            {
                return;
            }

            Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
            float distance = toPlayer.magnitude;
            float magnetRadius = PlayerStats.Instance != null
                ? PlayerStats.Instance.PickupRadius
                : 1.5f;

            if (distance <= collectDistance)
            {
                Collect();
                return;
            }

            if (distance > magnetRadius)
            {
                return;
            }

            float speed = Mathf.Lerp(magnetMoveSpeed * 0.4f, magnetMoveSpeed, 1f - distance / magnetRadius);
            transform.position += (Vector3)(toPlayer.normalized * speed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(playerTag))
            {
                return;
            }

            Collect();
        }

        private void ResolvePlayer()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);
            _player = playerObject != null ? playerObject.transform : null;
        }

        private void Collect()
        {
            if (_xpValue > 0)
            {
                PlayerStats.Instance?.AddXp(_xpValue);
            }

            if (_pool != null)
            {
                _pool.Release(gameObject);
                return;
            }

            gameObject.SetActive(false);
        }

        public void OnSpawnedFromPool()
        {
            _player = null;
        }

        public void OnReturnedToPool()
        {
            _xpValue = 0;
            _pool = null;
            _player = null;
        }
    }
}
