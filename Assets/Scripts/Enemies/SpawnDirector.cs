using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class SpawnDirector : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private SpawnConfig spawnConfig;
        [SerializeField] private EnemyTypeConfig[] enemyTypeConfigs;

        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private Camera spawnCamera;

        [Header("Pools")]
        [SerializeField] private GameObject xpOrbPrefab;
        [SerializeField] private int xpOrbPrewarmCount = 64;
        [SerializeField] private GameObject enemyProjectilePrefab;
        [SerializeField] private int enemyProjectilePrewarmCount = 32;
        [SerializeField] private int enemyPrewarmCount = 24;
        [SerializeField] private Transform poolRoot;

        [Header("Elite")]
        [SerializeField] private float eliteSpawnInterval = 90f;

        private readonly Dictionary<EnemyType, EnemyTypeConfig> _typeLookup = new();
        private readonly Dictionary<EnemyType, ObjectPool> _enemyPools = new();

        private ObjectPool _xpOrbPool;
        private ObjectPool _projectilePool;
        private float _spawnTimer;
        private float _eliteSpawnTimer;
        private float _swarmEventTimer;
        private bool _isConfigured;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Update()
        {
            if (!_isConfigured || spawnConfig == null || player == null || !GameManager.IsGameplayActive)
            {
                return;
            }

            float elapsed = GetElapsedTime();
            TickEliteSpawn(elapsed);
            TickSwarmEvent(elapsed);
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f)
            {
                return;
            }

            if (EnemyManager.Instance != null &&
                EnemyManager.Instance.ActiveCount >= spawnConfig.MaxConcurrentEnemies)
            {
                _spawnTimer = 0.25f;
                return;
            }

            if (TrySpawnEnemy(elapsed))
            {
                ResetSpawnTimer(elapsed);
            }
            else
            {
                _spawnTimer = 0.5f;
            }
        }

        public void Configure(
            SpawnConfig config,
            EnemyTypeConfig[] typeConfigs,
            Transform playerTransform,
            GameObject xpOrbPrefabOverride = null,
            GameObject projectilePrefabOverride = null,
            Camera cameraOverride = null)
        {
            spawnConfig = config;
            enemyTypeConfigs = typeConfigs;
            player = playerTransform;

            if (xpOrbPrefabOverride != null)
            {
                xpOrbPrefab = xpOrbPrefabOverride;
            }

            if (projectilePrefabOverride != null)
            {
                enemyProjectilePrefab = projectilePrefabOverride;
            }

            if (cameraOverride != null)
            {
                spawnCamera = cameraOverride;
            }

            BuildTypeLookup();
            CreatePools();
            ResetSpawnTimer();
            _eliteSpawnTimer = eliteSpawnInterval;
            _swarmEventTimer = spawnConfig != null ? spawnConfig.SwarmEventInterval : 45f;
            _isConfigured = true;
        }

        public void TrySpawnSplitlings(Vector3 position, EnemyRuntimeStats parentStats)
        {
            if (!_typeLookup.TryGetValue(EnemyType.Splitling, out EnemyTypeConfig splitlingConfig))
            {
                return;
            }

            if (!_enemyPools.TryGetValue(EnemyType.Splitling, out ObjectPool pool))
            {
                return;
            }

            float elapsed = GetElapsedTime();
            EnemyRuntimeStats splitStats = parentStats;
            splitStats.MaxHealth *= 0.5f;
            splitStats.ScaleMultiplier *= 0.5f;
            splitStats.XpValue = Mathf.Max(1, Mathf.RoundToInt(splitStats.XpValue * 0.5f));

            for (int i = 0; i < 2; i++)
            {
                if (EnemyManager.Instance != null &&
                    EnemyManager.Instance.ActiveCount >= spawnConfig.MaxConcurrentEnemies)
                {
                    break;
                }

                float angle = i * Mathf.PI + Random.Range(-0.4f, 0.4f);
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.25f;
                SpawnEnemyAt(
                    EnemyType.Splitling,
                    splitlingConfig,
                    pool,
                    position + (Vector3)offset,
                    splitStats,
                    elapsed,
                    isElite: false,
                    canSplit: false);
            }
        }

        private void ResolveReferences()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                {
                    player = playerObject.transform;
                }
            }

            if (spawnCamera == null)
            {
                spawnCamera = Camera.main;
            }

            if (poolRoot == null)
            {
                poolRoot = transform;
            }
        }

        private void BuildTypeLookup()
        {
            _typeLookup.Clear();

            if (enemyTypeConfigs == null)
            {
                return;
            }

            foreach (EnemyTypeConfig config in enemyTypeConfigs)
            {
                if (config == null)
                {
                    continue;
                }

                _typeLookup[config.Type] = config;
            }
        }

        private void CreatePools()
        {
            ClearEnemyPools();
            EnsureProjectilePool();
            EnsureXpOrbPool();

            if (enemyTypeConfigs == null)
            {
                return;
            }

            foreach (EnemyTypeConfig typeConfig in enemyTypeConfigs)
            {
                if (typeConfig == null || typeConfig.Prefab == null)
                {
                    if (typeConfig != null)
                    {
                        Debug.LogWarning(
                            $"{nameof(SpawnDirector)} skipped pool for {typeConfig.Type}: prefab is not assigned on {typeConfig.name}.");
                    }

                    continue;
                }

                if (_enemyPools.ContainsKey(typeConfig.Type))
                {
                    continue;
                }

                var poolObject = new GameObject($"{typeConfig.Type}Pool");
                poolObject.transform.SetParent(poolRoot, false);
                ObjectPool pool = poolObject.AddComponent<ObjectPool>();
                pool.Configure(typeConfig.Prefab, enemyPrewarmCount, poolObject.transform);
                _enemyPools[typeConfig.Type] = pool;
            }
        }

        private void EnsureXpOrbPool()
        {
            if (xpOrbPrefab == null)
            {
                return;
            }

            if (_xpOrbPool == null)
            {
                var poolObject = new GameObject("XpOrbPool");
                poolObject.transform.SetParent(poolRoot, false);
                _xpOrbPool = poolObject.AddComponent<ObjectPool>();
            }

            _xpOrbPool.Configure(xpOrbPrefab, xpOrbPrewarmCount, _xpOrbPool.transform);
        }

        private void EnsureProjectilePool()
        {
            if (enemyProjectilePrefab == null)
            {
                return;
            }

            if (_projectilePool == null)
            {
                var poolObject = new GameObject("EnemyProjectilePool");
                poolObject.transform.SetParent(poolRoot, false);
                _projectilePool = poolObject.AddComponent<ObjectPool>();
            }

            _projectilePool.Configure(
                enemyProjectilePrefab,
                enemyProjectilePrewarmCount,
                _projectilePool.transform);
        }

        private void ClearEnemyPools()
        {
            foreach (KeyValuePair<EnemyType, ObjectPool> entry in _enemyPools)
            {
                if (entry.Value != null)
                {
                    Destroy(entry.Value.gameObject);
                }
            }

            _enemyPools.Clear();
        }

        private bool TrySpawnEnemy(float elapsedSeconds, bool isElite = false)
        {
            EnemyType type = PickEnemyType(elapsedSeconds);
            if (!_typeLookup.TryGetValue(type, out EnemyTypeConfig typeConfig))
            {
                return false;
            }

            if (!_enemyPools.TryGetValue(type, out ObjectPool pool))
            {
                return false;
            }

            Vector3 spawnPosition = GetOffscreenSpawnPosition();
            int spawnCount = 1;

            if (!isElite && typeConfig.SpawnsInCluster)
            {
                spawnCount = Random.Range(typeConfig.ClusterMinCount, typeConfig.ClusterMaxCount + 1);
            }

            bool anySpawned = false;
            for (int i = 0; i < spawnCount; i++)
            {
                if (EnemyManager.Instance != null &&
                    EnemyManager.Instance.ActiveCount >= spawnConfig.MaxConcurrentEnemies)
                {
                    break;
                }

                Vector3 offset = Vector3.zero;
                if (spawnCount > 1)
                {
                    Vector2 spread = Random.insideUnitCircle * typeConfig.ClusterSpreadRadius;
                    offset = new Vector3(spread.x, spread.y, 0f);
                }

                EnemyRuntimeStats stats = typeConfig.GetRuntimeStats(spawnConfig, elapsedSeconds);
                if (isElite)
                {
                    stats.MaxHealth *= 2.5f;
                    stats.ContactDamage *= 1.5f;
                    stats.XpValue = Mathf.RoundToInt(stats.XpValue * 2f);
                }

                anySpawned |= SpawnEnemyAt(
                    type,
                    typeConfig,
                    pool,
                    spawnPosition + offset,
                    stats,
                    elapsedSeconds,
                    isElite,
                    canSplit: type == EnemyType.Splitter);
            }

            return anySpawned;
        }

        private bool SpawnEnemyAt(
            EnemyType type,
            EnemyTypeConfig typeConfig,
            ObjectPool pool,
            Vector3 position,
            EnemyRuntimeStats stats,
            float elapsedSeconds,
            bool isElite,
            bool canSplit)
        {
            Enemy enemy = pool.Get<Enemy>();
            if (enemy == null)
            {
                return false;
            }

            enemy.transform.SetParent(null, true);
            enemy.transform.position = position;
            enemy.Configure(
                type,
                stats,
                typeConfig.SpriteTint,
                pool,
                _xpOrbPool,
                player,
                _projectilePool,
                this,
                isElite,
                canSplit);

            return true;
        }

        private void TickEliteSpawn(float elapsedSeconds)
        {
            _eliteSpawnTimer -= Time.deltaTime;
            if (_eliteSpawnTimer > 0f)
            {
                return;
            }

            _eliteSpawnTimer = eliteSpawnInterval;
            TrySpawnEnemy(elapsedSeconds, isElite: true);
        }

        private void TickSwarmEvent(float elapsedSeconds)
        {
            if (spawnConfig == null)
            {
                return;
            }

            _swarmEventTimer -= Time.deltaTime;
            if (_swarmEventTimer > 0f)
            {
                return;
            }

            _swarmEventTimer = spawnConfig.SwarmEventInterval;
            SpawnSwarmBurst(elapsedSeconds);
        }

        private void SpawnSwarmBurst(float elapsedSeconds)
        {
            if (!_typeLookup.TryGetValue(EnemyType.Swarmling, out EnemyTypeConfig typeConfig))
            {
                return;
            }

            if (!_enemyPools.TryGetValue(EnemyType.Swarmling, out ObjectPool pool))
            {
                return;
            }

            int count = Random.Range(spawnConfig.SwarmMinCount, spawnConfig.SwarmMaxCount + 1);
            Vector3 spawnPosition = GetOffscreenSpawnPosition();
            float spreadRadius = spawnConfig.SwarmClusterSpreadRadius;

            for (int i = 0; i < count; i++)
            {
                if (EnemyManager.Instance != null &&
                    EnemyManager.Instance.ActiveCount >= spawnConfig.MaxConcurrentEnemies)
                {
                    break;
                }

                Vector2 spread = Random.insideUnitCircle * spreadRadius;
                Vector3 offset = new Vector3(spread.x, spread.y, 0f);
                EnemyRuntimeStats stats = typeConfig.GetRuntimeStats(spawnConfig, elapsedSeconds);

                SpawnEnemyAt(
                    EnemyType.Swarmling,
                    typeConfig,
                    pool,
                    spawnPosition + offset,
                    stats,
                    elapsedSeconds,
                    isElite: false,
                    canSplit: false);
            }
        }

        private EnemyType PickEnemyType(float elapsedSeconds)
        {
            WaveStage stage = spawnConfig.GetStageForTime(elapsedSeconds);
            if (stage == null || stage.enemyWeights == null || stage.enemyWeights.Count == 0)
            {
                return EnemyType.Chaser;
            }

            float totalWeight = 0f;
            foreach (EnemyWeight entry in stage.enemyWeights)
            {
                if (entry.weight <= 0f ||
                    !_typeLookup.ContainsKey(entry.enemyType) ||
                    !_enemyPools.ContainsKey(entry.enemyType))
                {
                    continue;
                }

                totalWeight += entry.weight;
            }

            if (totalWeight <= 0f)
            {
                return EnemyType.Chaser;
            }

            float roll = Random.Range(0f, totalWeight);
            float cumulative = 0f;

            foreach (EnemyWeight entry in stage.enemyWeights)
            {
                if (entry.weight <= 0f ||
                    !_typeLookup.ContainsKey(entry.enemyType) ||
                    !_enemyPools.ContainsKey(entry.enemyType))
                {
                    continue;
                }

                cumulative += entry.weight;
                if (roll <= cumulative)
                {
                    return entry.enemyType;
                }
            }

            return stage.enemyWeights[0].enemyType;
        }

        private Vector3 GetOffscreenSpawnPosition()
        {
            if (spawnCamera == null)
            {
                float fallbackAngle = Random.Range(0f, Mathf.PI * 2f);
                Vector2 fallbackOffset = new Vector2(Mathf.Cos(fallbackAngle), Mathf.Sin(fallbackAngle)) * 10f;
                return player.position + (Vector3)fallbackOffset;
            }

            float halfHeight = spawnCamera.orthographicSize;
            float halfWidth = halfHeight * spawnCamera.aspect;
            float diagonal = Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight);
            float spawnDistance = diagonal + spawnConfig.SpawnPadding;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spawnDistance;
            return player.position + (Vector3)offset;
        }

        private float GetElapsedTime()
        {
            return SurvivalTimer.Instance != null ? SurvivalTimer.Instance.ElapsedTime : Time.timeSinceLevelLoad;
        }

        private void ResetSpawnTimer()
        {
            ResetSpawnTimer(GetElapsedTime());
        }

        private void ResetSpawnTimer(float elapsedSeconds)
        {
            _spawnTimer = spawnConfig != null ? spawnConfig.GetSpawnInterval(elapsedSeconds) : 2f;
        }
    }
}
