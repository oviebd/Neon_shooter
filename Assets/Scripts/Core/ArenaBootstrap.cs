using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NeonSurvivor
{
    public class ArenaBootstrap : MonoBehaviour
    {
        private const string ChaserEnemyPrefabPath = "Assets/Prefabs/ChaserEnemy.prefab";
        private const string ShooterEnemyPrefabPath = "Assets/Prefabs/ShooterEnemy.prefab";
        private const string BulletPrefabPath = "Assets/Prefabs/Bullet.prefab";
        private const string XpOrbPrefabPath = "Assets/Prefabs/XpOrb.prefab";
        private const string EnemyProjectilePrefabPath = "Assets/Prefabs/EnemyProjectile.prefab";
        private const string SpawnConfigPath = "Assets/Config/DefaultSpawnConfig.asset";
        private const string ChaserConfigPath = "Assets/Config/ChaserEnemyConfig.asset";
        private const string ShooterConfigPath = "Assets/Config/ShooterEnemyConfig.asset";

        [SerializeField] private GameObject chaserEnemyPrefab;
        [SerializeField] private GameObject shooterEnemyPrefab;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private GameObject xpOrbPrefab;
        [SerializeField] private GameObject enemyProjectilePrefab;
        [SerializeField] private SpawnConfig spawnConfig;
        [SerializeField] private EnemyTypeConfig chaserConfig;
        [SerializeField] private EnemyTypeConfig shooterConfig;

        private void Awake()
        {
#if UNITY_EDITOR
            LinkReferences(force: false);
#endif
            EnsureEnemyManager();
            EnsureSurvivalTimer();
            Transform player = FindPlayer();
            EnsurePlayerHealth(player);
            ClearLegacyEnemies();
            EnsurePlayerCombat(player);
            EnsureSpawnDirector(player);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                return;
            }

            if (LinkReferences(force: false))
            {
                EditorUtility.SetDirty(this);
            }
        }

        public bool LinkReferences(bool force)
        {
            bool changed = false;
            changed |= AssignReference(force, ref chaserEnemyPrefab, ChaserEnemyPrefabPath);
            changed |= AssignReference(force, ref shooterEnemyPrefab, ShooterEnemyPrefabPath);
            changed |= AssignReference(force, ref bulletPrefab, BulletPrefabPath);
            changed |= AssignReference(force, ref xpOrbPrefab, XpOrbPrefabPath);
            changed |= AssignReference(force, ref enemyProjectilePrefab, EnemyProjectilePrefabPath);
            changed |= AssignReference(force, ref spawnConfig, SpawnConfigPath);
            changed |= AssignReference(force, ref chaserConfig, ChaserConfigPath);
            changed |= AssignReference(force, ref shooterConfig, ShooterConfigPath);
            return changed;
        }

        private static bool AssignReference<T>(bool force, ref T field, string assetPath) where T : Object
        {
            T loaded = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (loaded == null)
            {
                return false;
            }

            if (!force && field != null)
            {
                return false;
            }

            if (field == loaded)
            {
                return false;
            }

            field = loaded;
            return true;
        }
#endif

        private static void EnsureEnemyManager()
        {
            if (EnemyManager.Instance != null)
            {
                return;
            }

            // ArenaBootstrap shares this GameObject with EnemyManager; its Awake runs later.
            if (FindFirstObjectByType<EnemyManager>() != null)
            {
                return;
            }

            var managerObject = new GameObject("EnemyManager");
            managerObject.AddComponent<EnemyManager>();
        }

        private static void EnsureSurvivalTimer()
        {
            if (SurvivalTimer.Instance != null)
            {
                return;
            }

            if (FindFirstObjectByType<SurvivalTimer>() != null)
            {
                return;
            }

            var timerObject = new GameObject("SurvivalTimer");
            timerObject.AddComponent<SurvivalTimer>();
        }

        private static Transform FindPlayer()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                return playerObject.transform;
            }

            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            return movement != null ? movement.transform : null;
        }

        private static void EnsurePlayerHealth(Transform player)
        {
            if (player == null)
            {
                return;
            }

            if (player.GetComponent<PlayerHealth>() == null)
            {
                player.gameObject.AddComponent<PlayerHealth>();
            }
        }

        private static void ClearLegacyEnemies()
        {
            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Destroy(enemy);
            }
        }

        private void EnsureSpawnDirector(Transform player)
        {
            SpawnDirector director = GetComponent<SpawnDirector>();
            if (director == null)
            {
                director = gameObject.AddComponent<SpawnDirector>();
            }

            if (player == null)
            {
                Debug.LogError($"{nameof(ArenaBootstrap)} could not configure {nameof(SpawnDirector)} without a Player.");
                return;
            }

            EnemyTypeConfig[] typeConfigs = BuildTypeConfigs();
            if (spawnConfig == null || typeConfigs.Length == 0)
            {
                Debug.LogError(
                    $"{nameof(ArenaBootstrap)} is missing Spawn Config or Enemy Type Configs. " +
                    "Run Neon Survivor → Create Missing Prefabs & Configs.");
            }

            director.Configure(
                spawnConfig,
                typeConfigs,
                player,
                xpOrbPrefab,
                enemyProjectilePrefab,
                Camera.main);
        }

        private EnemyTypeConfig[] BuildTypeConfigs()
        {
            var configs = new System.Collections.Generic.List<EnemyTypeConfig>();

            if (chaserConfig != null)
            {
                configs.Add(chaserConfig);
            }

            if (shooterConfig != null)
            {
                configs.Add(shooterConfig);
            }

            return configs.ToArray();
        }

        private void EnsurePlayerCombat(Transform player)
        {
            if (player == null)
            {
                Debug.LogError($"{nameof(ArenaBootstrap)} could not find the Player.");
                return;
            }

            PulseGun pulseGun = player.GetComponentInChildren<PulseGun>(true);
            ObjectPool bulletPool = player.GetComponentInChildren<ObjectPool>(true);
            Transform firePoint = FindDeepChild(player, "FirePoint");
            MuzzleFlash muzzleFlash = player.GetComponentInChildren<MuzzleFlash>(true);

            if (firePoint == null)
            {
                var firePointObject = new GameObject("FirePoint");
                firePoint = firePointObject.transform;
                firePoint.SetParent(player, false);
                firePoint.localPosition = new Vector3(0f, 0.25f, 0f);
            }

            if (muzzleFlash == null)
            {
                var muzzleObject = new GameObject("MuzzleFlash");
                muzzleObject.transform.SetParent(player, false);
                muzzleObject.transform.localPosition = firePoint.localPosition;
                muzzleFlash = muzzleObject.AddComponent<MuzzleFlash>();
            }

            if (bulletPool == null)
            {
                var poolObject = new GameObject("BulletPool");
                poolObject.transform.SetParent(player, false);
                bulletPool = poolObject.AddComponent<ObjectPool>();
            }

            GameObject resolvedBulletPrefab = bulletPrefab != null
                ? bulletPrefab
                : bulletPool.Prefab;

            if (resolvedBulletPrefab != null)
            {
                bulletPool.Configure(resolvedBulletPrefab, 32, bulletPool.transform);
            }
            else
            {
                Debug.LogError(
                    $"{nameof(ArenaBootstrap)} could not load Bullet prefab at {BulletPrefabPath}. " +
                    "Assign Assets/Prefabs/Bullet.prefab on the ArenaBootstrap component.");
            }

            if (pulseGun == null)
            {
                var weaponObject = new GameObject("PulseGun");
                weaponObject.transform.SetParent(player, false);
                pulseGun = weaponObject.AddComponent<PulseGun>();
            }

            pulseGun.Configure(bulletPool, firePoint, muzzleFlash);
        }

        private static Transform FindDeepChild(Transform parent, string childName)
        {
            if (parent.name == childName)
            {
                return parent;
            }

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform found = FindDeepChild(parent.GetChild(i), childName);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
