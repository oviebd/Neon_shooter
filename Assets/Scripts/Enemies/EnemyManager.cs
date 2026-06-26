using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    [DefaultExecutionOrder(-300)]
    public class EnemyManager : MonoBehaviour
    {
        public static EnemyManager Instance { get; private set; }

        private readonly List<Transform> _activeEnemies = new();

        public int ActiveCount => _activeEnemies.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Register(Transform enemy)
        {
            if (enemy == null || _activeEnemies.Contains(enemy))
            {
                return;
            }

            _activeEnemies.Add(enemy);
        }

        public void Unregister(Transform enemy)
        {
            _activeEnemies.Remove(enemy);
        }

        public Transform GetNearest(Vector3 position, float maxRange = float.MaxValue)
        {
            Transform nearest = null;
            float nearestSqrDistance = maxRange * maxRange;

            for (int i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                Transform enemy = _activeEnemies[i];
                if (enemy == null)
                {
                    _activeEnemies.RemoveAt(i);
                    continue;
                }

                if (!enemy.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.position - (Vector2)position).sqrMagnitude;
                if (sqrDistance > nearestSqrDistance)
                {
                    continue;
                }

                nearestSqrDistance = sqrDistance;
                nearest = enemy;
            }

            return nearest;
        }

        public void CollectWithinRadius(
            Vector3 position,
            float radius,
            List<Transform> results,
            ICollection<Transform> excluded = null)
        {
            results.Clear();
            float sqrRadius = radius * radius;

            for (int i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                Transform enemy = _activeEnemies[i];
                if (enemy == null)
                {
                    _activeEnemies.RemoveAt(i);
                    continue;
                }

                if (!enemy.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (excluded != null && excluded.Contains(enemy))
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.position - (Vector2)position).sqrMagnitude;
                if (sqrDistance <= sqrRadius)
                {
                    results.Add(enemy);
                }
            }
        }
    }
}
