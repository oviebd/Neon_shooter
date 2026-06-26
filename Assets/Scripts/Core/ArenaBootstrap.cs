using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NeonSurvivor
{
    public class ArenaBootstrap : MonoBehaviour
    {
        private const string TestEnemyPrefabPath = "Assets/Prefabs/TestEnemy.prefab";
        private const string BulletPrefabPath = "Assets/Prefabs/Bullet.prefab";

        [SerializeField] private GameObject testEnemyPrefab;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Vector2[] enemyOffsets =
        {
            new Vector2(4f, 0f),
            new Vector2(-3.5f, 2.5f),
            new Vector2(1f, 5f)
        };

        private void Awake()
        {
            ResolvePrefabs();
            EnsureEnemyManager();
            Transform player = FindPlayer();
            SpawnTestEnemies(player);
            EnsurePlayerCombat(player);
        }

        private void ResolvePrefabs()
        {
#if UNITY_EDITOR
            if (testEnemyPrefab == null)
            {
                testEnemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TestEnemyPrefabPath);
            }

            if (bulletPrefab == null)
            {
                bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BulletPrefabPath);
            }
#endif
        }

        private static void EnsureEnemyManager()
        {
            if (EnemyManager.Instance != null)
            {
                return;
            }

            var managerObject = new GameObject("EnemyManager");
            managerObject.AddComponent<EnemyManager>();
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

        private void SpawnTestEnemies(Transform player)
        {
            if (testEnemyPrefab == null)
            {
                Debug.LogError(
                    $"{nameof(ArenaBootstrap)} could not load TestEnemy prefab. " +
                    $"Assign it on EnemyManager or place it at {TestEnemyPrefabPath}.");
                return;
            }

            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Destroy(enemy);
            }

            Vector3 origin = player != null ? player.position : Vector3.zero;

            foreach (Vector2 offset in enemyOffsets)
            {
                Vector3 spawnPosition = origin + (Vector3)offset;
                Instantiate(testEnemyPrefab, spawnPosition, Quaternion.identity);
            }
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
            Transform firePoint = player.Find("FirePoint");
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

            if (bulletPrefab != null)
            {
                bulletPool.Configure(bulletPrefab, 32, bulletPool.transform);
            }
            else
            {
                Debug.LogError(
                    $"{nameof(ArenaBootstrap)} could not load Bullet prefab. " +
                    $"Assign it on EnemyManager or place it at {BulletPrefabPath}.");
            }

            if (pulseGun == null)
            {
                var weaponObject = new GameObject("PulseGun");
                weaponObject.transform.SetParent(player, false);
                pulseGun = weaponObject.AddComponent<PulseGun>();
            }

            pulseGun.Configure(bulletPool, firePoint, muzzleFlash);
        }
    }
}
