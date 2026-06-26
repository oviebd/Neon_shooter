using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class DamageNumberManager : MonoBehaviour
    {
        public static DamageNumberManager Instance { get; private set; }

        private const int PoolSize = 24;

        private readonly Queue<DamageNumber> _pool = new();
        private Transform _poolRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            BuildPool();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Spawn(Vector3 worldPosition, float damage, bool isCrit)
        {
            if (damage <= 0f)
            {
                return;
            }

            DamageNumber popup = Rent();
            if (popup == null)
            {
                return;
            }

            popup.transform.position = worldPosition + Vector3.up * 0.15f;
            popup.gameObject.SetActive(true);
            popup.Play(damage, isCrit, ReturnToPool);
        }

        private void BuildPool()
        {
            _poolRoot = new GameObject("DamageNumberPool").transform;
            _poolRoot.SetParent(transform, false);

            for (int i = 0; i < PoolSize; i++)
            {
                var popupObject = new GameObject($"DamageNumber_{i}");
                popupObject.transform.SetParent(_poolRoot, false);
                DamageNumber popup = popupObject.AddComponent<DamageNumber>();
                popupObject.SetActive(false);
                _pool.Enqueue(popup);
            }
        }

        private DamageNumber Rent()
        {
            if (_pool.Count == 0)
            {
                return null;
            }

            return _pool.Dequeue();
        }

        private void ReturnToPool(DamageNumber popup)
        {
            popup.ResetForPool();
            popup.gameObject.SetActive(false);
            popup.transform.SetParent(_poolRoot, false);
            _pool.Enqueue(popup);
        }
    }
}
