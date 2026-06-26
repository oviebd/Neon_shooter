using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int prewarmCount = 32;
        [SerializeField] private bool allowGrowth = true;
        [SerializeField] private Transform poolRoot;

        private readonly Queue<GameObject> _available = new();
        private bool _initialized;

        public GameObject Prefab => prefab;

        private void Awake()
        {
            if (poolRoot == null)
            {
                poolRoot = transform;
            }

            InitializeIfNeeded();
        }

        public void Configure(GameObject poolPrefab, int count, Transform root = null)
        {
            prefab = poolPrefab;
            prewarmCount = count;

            if (root != null)
            {
                poolRoot = root;
            }

            ClearPool();
            _initialized = false;
            InitializeIfNeeded();
        }

        public GameObject Get()
        {
            InitializeIfNeeded();

            if (prefab == null)
            {
                Debug.LogWarning($"{nameof(ObjectPool)} on {name} has no prefab assigned.");
                return null;
            }

            GameObject instance = _available.Count > 0
                ? _available.Dequeue()
                : allowGrowth ? CreateInstance() : null;

            if (instance == null)
            {
                return null;
            }

            instance.SetActive(true);

            if (instance.TryGetComponent<IPooledObject>(out IPooledObject pooled))
            {
                pooled.OnSpawnedFromPool();
            }

            return instance;
        }

        public T Get<T>() where T : Component
        {
            GameObject instance = Get();
            return instance != null ? instance.GetComponent<T>() : null;
        }

        public void Release(GameObject instance)
        {
            if (instance == null)
            {
                return;
            }

            if (instance.TryGetComponent<IPooledObject>(out IPooledObject pooled))
            {
                pooled.OnReturnedToPool();
            }

            instance.SetActive(false);
            instance.transform.SetParent(poolRoot, false);
            _available.Enqueue(instance);
        }

        private void InitializeIfNeeded()
        {
            if (_initialized || prefab == null)
            {
                return;
            }

            for (int i = 0; i < prewarmCount; i++)
            {
                Release(CreateInstance());
            }

            _initialized = true;
        }

        private GameObject CreateInstance()
        {
            GameObject instance = Instantiate(prefab, poolRoot);
            instance.SetActive(false);
            return instance;
        }

        private void ClearPool()
        {
            while (_available.Count > 0)
            {
                Destroy(_available.Dequeue());
            }
        }
    }
}
