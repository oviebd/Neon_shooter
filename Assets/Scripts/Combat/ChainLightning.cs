using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class ChainLightning : Weapon
    {
        [Header("Chain Lightning")]
        [SerializeField] private ObjectPool arcPool;
        [SerializeField] private float targetingRange = 16f;
        [SerializeField] private float chainRadius = 3.5f;
        [SerializeField] private int additionalChainTargets = 2;
        [SerializeField] private string enemyTag = "Enemy";

        private static readonly List<Transform> SharedCandidates = new();
        private static readonly List<Transform> SharedHitTargets = new();
        private static readonly Vector3[] SharedArcPoints = new Vector3[4];

        public void Configure(ObjectPool pool, Transform firePointTransform)
        {
            arcPool = pool;
            firePoint = firePointTransform;
        }

        protected override void Awake()
        {
            fireRate = 1.1f;
            damage = 14f;
            level = 1;
            base.Awake();
        }

        protected override bool TryFire()
        {
            Vector2 origin = FirePoint.position;
            Transform firstTarget = FindNearestEnemy(origin);
            if (firstTarget == null)
            {
                return false;
            }

            SharedHitTargets.Clear();
            SharedHitTargets.Add(firstTarget);
            DamageTarget(firstTarget);

            Transform chainOrigin = firstTarget;
            for (int i = 0; i < additionalChainTargets; i++)
            {
                Transform nextTarget = FindNextChainTarget(chainOrigin.position);
                if (nextTarget == null)
                {
                    break;
                }

                SharedHitTargets.Add(nextTarget);
                DamageTarget(nextTarget);
                chainOrigin = nextTarget;
            }

            ShowArc(origin, SharedHitTargets);
            return true;
        }

        private void DamageTarget(Transform target)
        {
            if (target == null || !target.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                return;
            }

            ShotDamage shotDamage = GetShotDamage();
            damageable.TakeDamage(shotDamage.Amount, shotDamage.IsCrit);
        }

        private Transform FindNextChainTarget(Vector3 searchOrigin)
        {
            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.CollectWithinRadius(
                    searchOrigin,
                    chainRadius,
                    SharedCandidates,
                    SharedHitTargets);

                return PickNearest(searchOrigin, SharedCandidates);
            }

            SharedCandidates.Clear();
            GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
            float sqrRadius = chainRadius * chainRadius;

            foreach (GameObject enemy in enemies)
            {
                if (!enemy.activeInHierarchy || SharedHitTargets.Contains(enemy.transform))
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.transform.position - (Vector2)searchOrigin).sqrMagnitude;
                if (sqrDistance <= sqrRadius)
                {
                    SharedCandidates.Add(enemy.transform);
                }
            }

            return PickNearest(searchOrigin, SharedCandidates);
        }

        private static Transform PickNearest(Vector3 searchOrigin, List<Transform> candidates)
        {
            Transform nearest = null;
            float nearestSqrDistance = float.MaxValue;

            foreach (Transform candidate in candidates)
            {
                if (candidate == null)
                {
                    continue;
                }

                float sqrDistance = ((Vector2)candidate.position - (Vector2)searchOrigin).sqrMagnitude;
                if (sqrDistance >= nearestSqrDistance)
                {
                    continue;
                }

                nearestSqrDistance = sqrDistance;
                nearest = candidate;
            }

            return nearest;
        }

        private void ShowArc(Vector2 origin, List<Transform> targets)
        {
            if (arcPool == null || targets.Count == 0)
            {
                return;
            }

            int pointCount = 1 + targets.Count;
            SharedArcPoints[0] = origin;
            for (int i = 0; i < targets.Count; i++)
            {
                SharedArcPoints[i + 1] = targets[i] != null ? targets[i].position : origin;
            }

            var points = new Vector3[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                points[i] = SharedArcPoints[i];
            }

            ChainLightningArc arc = arcPool.Get<ChainLightningArc>();
            if (arc == null)
            {
                return;
            }

            arc.transform.SetParent(null, true);
            arc.Show(points, arcPool);
        }

        private Transform FindNearestEnemy(Vector3 searchOrigin)
        {
            if (EnemyManager.Instance != null)
            {
                Transform registeredTarget = EnemyManager.Instance.GetNearest(searchOrigin, targetingRange);
                if (registeredTarget != null)
                {
                    return registeredTarget;
                }
            }

            return FindNearestByTag(searchOrigin);
        }

        private Transform FindNearestByTag(Vector3 searchOrigin)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
            Transform nearest = null;
            float nearestSqrDistance = targetingRange * targetingRange;

            foreach (GameObject enemy in enemies)
            {
                if (!enemy.activeInHierarchy)
                {
                    continue;
                }

                float sqrDistance = ((Vector2)enemy.transform.position - (Vector2)searchOrigin).sqrMagnitude;
                if (sqrDistance > nearestSqrDistance)
                {
                    continue;
                }

                nearestSqrDistance = sqrDistance;
                nearest = enemy.transform;
            }

            return nearest;
        }
    }
}
