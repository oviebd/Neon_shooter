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

        private readonly Dictionary<EnemyType, EnemyTypeConfig> _typeLookup = new();
        private readonly Dictionary<EnemyType, ObjectPool> _enemyPools = new();

        private ObjectPool _xpOrbPool;
        private ObjectPool _projectilePool;
        private float _spawnTimer;
        private float _eliteSpawnTimer = 90f;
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
            _isConfigured = true;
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

            Enemy enemy = pool.Get<Enemy>();
            if (enemy == null)
            {
                return false;
            }

            EnemyRuntimeStats stats = typeConfig.GetRuntimeStats(spawnConfig, elapsedSeconds);
            if (isElite)
            {
                stats.MaxHealth *= 2.5f;
                stats.ContactDamage *= 1.5f;
                stats.XpValue = Mathf.RoundToInt(stats.XpValue * 2f);
            }

            Vector3 spawnPosition = GetOffscreenSpawnPosition();

            enemy.transform.SetParent(null, true);
            enemy.transform.position = spawnPosition;
            enemy.Configure(
                type,
                stats,
                typeConfig.SpriteTint,
                pool,
                _xpOrbPool,
                player,
                _projectilePool,
                isElite);

            return true;
        }

        private void TickEliteSpawn(float elapsedSeconds)
        {
            _eliteSpawnTimer -= Time.deltaTime;
            if (_eliteSpawnTimer > 0f)
            {
                return;
            }

            _eliteSpawnTimer = 90f;
            TrySpawnEnemy(elapsedSeconds, isElite: true);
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
                if (entry.weight <= 0f || !_typeLookup.ContainsKey(entry.enemyType))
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
                if (entry.weight <= 0f || !_typeLookup.ContainsKey(entry.enemyType))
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
