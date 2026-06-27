using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class MinimapGrid : MonoBehaviour
    {
        [SerializeField] private float coverageRadius = 30f;
        [SerializeField] private float cellSize = 3f;
        [SerializeField] private float highQualityUpdateInterval = 0.1f;
        [SerializeField] private float lowQualityUpdateInterval = 0.15f;
        [SerializeField] private Transform player;

        private readonly Dictionary<Vector2Int, int> _cellIndices = new();
        private readonly List<CellAccumulator> _cellAccumulators = new();
        private readonly List<MinimapCluster> _clusters = new();
        private readonly List<Transform> _nearbyEnemies = new();

        private Coroutine _updateRoutine;
        private float _coverageRadiusSqr;

        public event Action<IReadOnlyList<MinimapCluster>> OnClustersUpdated;

        public float CoverageRadius => coverageRadius;
        public IReadOnlyList<MinimapCluster> Clusters => _clusters;

        private struct CellAccumulator
        {
            public Vector2 PositionSum;
            public int Count;
            public float MaxThreatScore;
            public bool HasElite;
        }

        private void OnEnable()
        {
            ResolvePlayer();
            _coverageRadiusSqr = coverageRadius * coverageRadius;
            SubscribeVfxQuality();
            StartUpdateRoutine();
        }

        private void OnDisable()
        {
            UnsubscribeVfxQuality();
            StopUpdateRoutine();
        }

        private void SubscribeVfxQuality()
        {
            if (VfxManager.Instance != null)
            {
                VfxManager.Instance.OnQualityChanged -= HandleVfxQualityChanged;
                VfxManager.Instance.OnQualityChanged += HandleVfxQualityChanged;
            }
        }

        private void UnsubscribeVfxQuality()
        {
            if (VfxManager.Instance != null)
            {
                VfxManager.Instance.OnQualityChanged -= HandleVfxQualityChanged;
            }
        }

        private void HandleVfxQualityChanged(VfxQualityLevel _)
        {
            RestartUpdateRoutine();
        }

        private void StartUpdateRoutine()
        {
            StopUpdateRoutine();
            _updateRoutine = StartCoroutine(UpdateRoutine());
        }

        private void StopUpdateRoutine()
        {
            if (_updateRoutine != null)
            {
                StopCoroutine(_updateRoutine);
                _updateRoutine = null;
            }
        }

        private void RestartUpdateRoutine()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            StartUpdateRoutine();
        }

        private IEnumerator UpdateRoutine()
        {
            while (true)
            {
                RebuildClusters();
                OnClustersUpdated?.Invoke(_clusters);
                yield return new WaitForSeconds(GetUpdateInterval());
            }
        }

        private float GetUpdateInterval()
        {
            if (VfxManager.Instance != null && VfxManager.Instance.Quality == VfxQualityLevel.Low)
            {
                return lowQualityUpdateInterval;
            }

            return highQualityUpdateInterval;
        }

        private void RebuildClusters()
        {
            _cellIndices.Clear();
            _cellAccumulators.Clear();
            _clusters.Clear();

            if (player == null)
            {
                ResolvePlayer();
            }

            if (player == null || EnemyManager.Instance == null)
            {
                return;
            }

            Vector2 playerPosition = player.position;
            EnemyManager.Instance.CollectWithinRadius(playerPosition, coverageRadius, _nearbyEnemies);

            for (int i = 0; i < _nearbyEnemies.Count; i++)
            {
                Transform enemyTransform = _nearbyEnemies[i];
                if (enemyTransform == null || !enemyTransform.TryGetComponent(out Enemy enemy))
                {
                    continue;
                }

                Vector2 localPosition = (Vector2)enemyTransform.position - playerPosition;
                if (localPosition.sqrMagnitude > _coverageRadiusSqr)
                {
                    continue;
                }

                var cellKey = new Vector2Int(
                    Mathf.FloorToInt(localPosition.x / cellSize),
                    Mathf.FloorToInt(localPosition.y / cellSize));

                float threatScore = enemy.CurrentDamage * enemy.CurrentMaxHP;

                if (!_cellIndices.TryGetValue(cellKey, out int cellIndex))
                {
                    cellIndex = _cellAccumulators.Count;
                    _cellIndices[cellKey] = cellIndex;
                    _cellAccumulators.Add(default);
                }

                CellAccumulator cell = _cellAccumulators[cellIndex];
                cell.PositionSum += (Vector2)enemyTransform.position;
                cell.Count++;
                cell.MaxThreatScore = Mathf.Max(cell.MaxThreatScore, threatScore);
                cell.HasElite |= enemy.IsElite;
                _cellAccumulators[cellIndex] = cell;
            }

            for (int i = 0; i < _cellAccumulators.Count; i++)
            {
                CellAccumulator cell = _cellAccumulators[i];
                if (cell.Count <= 0)
                {
                    continue;
                }

                Vector2 avgPosition = cell.PositionSum / cell.Count;
                int densityTier = GetDensityTier(cell.Count);
                _clusters.Add(new MinimapCluster(avgPosition, densityTier, cell.MaxThreatScore, cell.HasElite));
            }
        }

        private static int GetDensityTier(int enemyCount)
        {
            if (enemyCount <= 1)
            {
                return 1;
            }

            if (enemyCount <= 4)
            {
                return 2;
            }

            return 3;
        }

        private void ResolvePlayer()
        {
            if (player != null)
            {
                return;
            }

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }
}
