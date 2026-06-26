#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NeonSurvivor.Editor
{
    public static class NeonSurvivorAssetSetup
    {
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string ConfigFolder = "Assets/Config";

        private const string ChaserEnemyPath = PrefabsFolder + "/ChaserEnemy.prefab";
        private const string ShooterEnemyPath = PrefabsFolder + "/ShooterEnemy.prefab";
        private const string BulletPath = PrefabsFolder + "/Bullet.prefab";
        private const string XpOrbPath = PrefabsFolder + "/XpOrb.prefab";
        private const string EnemyProjectilePath = PrefabsFolder + "/EnemyProjectile.prefab";
        private const string SpawnConfigPath = ConfigFolder + "/DefaultSpawnConfig.asset";
        private const string ChaserConfigPath = ConfigFolder + "/ChaserEnemyConfig.asset";
        private const string ShooterConfigPath = ConfigFolder + "/ShooterEnemyConfig.asset";
        private const string UpgradesFolder = ConfigFolder + "/Upgrades";

        [MenuItem("Neon Survivor/Create Missing Prefabs && Configs")]
        public static void CreateMissingAssets()
        {
            EnsureFolder(PrefabsFolder);
            EnsureFolder(ConfigFolder);
            EnsureFolder(UpgradesFolder);

            Sprite enemySprite = LoadSpriteFromPrefab("Assets/Prefabs/TestEnemy.prefab")
                ?? LoadSpriteFromPrefab(ChaserEnemyPath)
                ?? FindFirstSprite();
            Sprite bulletSprite = LoadSpriteFromPrefab(BulletPath) ?? enemySprite;
            Sprite orbSprite = LoadBuiltinCircleSprite() ?? bulletSprite;

            GameObject bulletPrefab = GetOrCreatePrefab(BulletPath, () => CreateBullet(bulletSprite));
            GameObject chaserPrefab = GetOrCreatePrefab(ChaserEnemyPath, () => CreateChaserEnemy(enemySprite));
            GameObject shooterPrefab = GetOrCreatePrefab(ShooterEnemyPath, () => CreateShooterEnemy(enemySprite));
            GameObject projectilePrefab = GetOrCreatePrefab(EnemyProjectilePath, () => CreateEnemyProjectile(bulletSprite));
            GameObject xpOrbPrefab = GetOrCreatePrefab(XpOrbPath, () => CreateXpOrb(orbSprite));

            SpawnConfig spawnConfig = GetOrCreateAsset(SpawnConfigPath, () => ScriptableObject.CreateInstance<SpawnConfig>());
            EnemyTypeConfig chaserConfig = GetOrCreateEnemyConfig(
                ChaserConfigPath,
                EnemyType.Chaser,
                chaserPrefab,
                new Color(1f, 0.45f, 0.4f),
                30f,
                10f,
                1,
                2.8f);
            EnemyTypeConfig shooterConfig = GetOrCreateEnemyConfig(
                ShooterConfigPath,
                EnemyType.Shooter,
                shooterPrefab,
                new Color(0.55f, 0.65f, 1f),
                22f,
                6f,
                2,
                2.2f);

            UpgradeCard[] upgradeCards = CreateUpgradeCards(orbSprite);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            LinkArenaBootstrap(
                chaserPrefab,
                shooterPrefab,
                bulletPrefab,
                xpOrbPrefab,
                projectilePrefab,
                spawnConfig,
                chaserConfig,
                shooterConfig,
                upgradeCards);

            ArenaSceneUiSetup.SetupArenaSceneUi();

            Debug.Log(
                "Neon Survivor setup complete. Created/verified prefabs in Assets/Prefabs, " +
                "configs in Assets/Config, and upgrade cards in Assets/Config/Upgrades. Save your scene.");
        }

        private static UpgradeCard[] CreateUpgradeCards(Sprite fallbackIcon)
        {
            return new[]
            {
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/MoveSpeed.asset",
                    "Swift Stride",
                    "Movement speed +10%",
                    UpgradeEffectType.MoveSpeed,
                    0.1f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/FireRate.asset",
                    "Rapid Pulse",
                    "Fire rate +15%",
                    UpgradeEffectType.FireRate,
                    0.15f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/Damage.asset",
                    "Overcharge",
                    "Damage +15%",
                    UpgradeEffectType.Damage,
                    0.15f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/MaxHealth.asset",
                    "Reinforced Core",
                    "Max HP +20",
                    UpgradeEffectType.MaxHealth,
                    20f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/PickupRadius.asset",
                    "Magnet Field",
                    "XP pickup radius +0.75",
                    UpgradeEffectType.PickupRadius,
                    0.75f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/CritChance.asset",
                    "Lucky Shot",
                    "Crit chance +5%",
                    UpgradeEffectType.CritChance,
                    0.05f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/UnlockShotgun.asset",
                    "Shotgun Blast",
                    "Unlock spread shotgun (5 pellets)",
                    UpgradeEffectType.UnlockShotgun,
                    0f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/UnlockOrbitBlades.asset",
                    "Orbit Blades",
                    "Unlock rotating blades around you",
                    UpgradeEffectType.UnlockOrbitBlades,
                    0f,
                    fallbackIcon),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/IronSkin.asset",
                    "Iron Skin",
                    "Flat damage reduction +5",
                    UpgradeEffectType.DamageReduction,
                    5f,
                    fallbackIcon)
            };
        }

        private static UpgradeCard GetOrCreateUpgradeCard(
            string path,
            string displayName,
            string description,
            UpgradeEffectType effectType,
            float value,
            Sprite icon)
        {
            UpgradeCard card = AssetDatabase.LoadAssetAtPath<UpgradeCard>(path);
            if (card == null)
            {
                card = ScriptableObject.CreateInstance<UpgradeCard>();
                AssetDatabase.CreateAsset(card, path);
            }

            SerializedObject serializedCard = new SerializedObject(card);
            serializedCard.FindProperty("displayName").stringValue = displayName;
            serializedCard.FindProperty("description").stringValue = description;
            serializedCard.FindProperty("effectType").enumValueIndex = (int)effectType;
            serializedCard.FindProperty("value").floatValue = value;
            serializedCard.FindProperty("icon").objectReferenceValue = icon;
            serializedCard.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(card);
            return card;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath)?.Replace('\\', '/');
            string folderName = Path.GetFileName(folderPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }

        private static GameObject GetOrCreatePrefab(string path, System.Func<GameObject> create)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject instance = create.Invoke();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static T GetOrCreateAsset<T>(string path, System.Func<T> create) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                return existing;
            }

            T asset = create.Invoke();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static EnemyTypeConfig GetOrCreateEnemyConfig(
            string path,
            EnemyType type,
            GameObject prefab,
            Color tint,
            float health,
            float contactDamage,
            int xpDrop,
            float moveSpeed)
        {
            EnemyTypeConfig config = AssetDatabase.LoadAssetAtPath<EnemyTypeConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EnemyTypeConfig>();
                AssetDatabase.CreateAsset(config, path);
            }

            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("enemyType").enumValueIndex = (int)type;
            serializedConfig.FindProperty("prefab").objectReferenceValue = prefab;
            serializedConfig.FindProperty("spriteTint").colorValue = tint;
            serializedConfig.FindProperty("baseHealth").floatValue = health;
            serializedConfig.FindProperty("baseContactDamage").floatValue = contactDamage;
            serializedConfig.FindProperty("xpDrop").intValue = xpDrop;
            serializedConfig.FindProperty("moveSpeed").floatValue = moveSpeed;

            if (type == EnemyType.Shooter)
            {
                serializedConfig.FindProperty("stopRange").floatValue = 6f;
                serializedConfig.FindProperty("shootInterval").floatValue = 2.2f;
                serializedConfig.FindProperty("projectileSpeed").floatValue = 3.5f;
                serializedConfig.FindProperty("projectileDamage").floatValue = 12f;
            }

            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return config;
        }

        private static GameObject CreateChaserEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("ChaserEnemy", sprite, new Color(1f, 0.45f, 0.4f));
            ChaserBehavior chaser = enemyObject.AddComponent<ChaserBehavior>();
            WireEnemy(enemyObject, EnemyType.Chaser, chaser, null);
            return enemyObject;
        }

        private static GameObject CreateShooterEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("ShooterEnemy", sprite, new Color(0.55f, 0.65f, 1f));
            ShooterBehavior shooter = enemyObject.AddComponent<ShooterBehavior>();
            WireEnemy(enemyObject, EnemyType.Shooter, null, shooter);
            return enemyObject;
        }

        private static GameObject CreateEnemyBase(string objectName, Sprite sprite, Color tint)
        {
            var enemyObject = new GameObject(objectName);
            enemyObject.tag = "Enemy";

            SpriteRenderer spriteRenderer = enemyObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = tint;
            spriteRenderer.sortingOrder = 2;

            Rigidbody2D body = enemyObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D collider = enemyObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.18f;

            enemyObject.AddComponent<Enemy>();
            return enemyObject;
        }

        private static void WireEnemy(
            GameObject enemyObject,
            EnemyType type,
            ChaserBehavior chaser,
            ShooterBehavior shooter)
        {
            Enemy enemy = enemyObject.GetComponent<Enemy>();
            SpriteRenderer spriteRenderer = enemyObject.GetComponent<SpriteRenderer>();
            SerializedObject serializedEnemy = new SerializedObject(enemy);
            serializedEnemy.FindProperty("enemyType").enumValueIndex = (int)type;
            serializedEnemy.FindProperty("spriteRenderer").objectReferenceValue = spriteRenderer;
            serializedEnemy.FindProperty("chaserBehavior").objectReferenceValue = chaser;
            serializedEnemy.FindProperty("shooterBehavior").objectReferenceValue = shooter;
            serializedEnemy.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateBullet(Sprite sprite)
        {
            var bulletObject = new GameObject("Bullet");
            bulletObject.transform.localScale = new Vector3(0.15f, 0.15f, 1f);

            SpriteRenderer spriteRenderer = bulletObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = new Color(0.2f, 1f, 1f, 1f);
            spriteRenderer.sortingOrder = 5;

            Rigidbody2D body = bulletObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;

            CircleCollider2D collider = bulletObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.12f;

            bulletObject.AddComponent<Bullet>();
            return bulletObject;
        }

        private static GameObject CreateEnemyProjectile(Sprite sprite)
        {
            var projectileObject = new GameObject("EnemyProjectile");
            projectileObject.transform.localScale = new Vector3(0.2f, 0.2f, 1f);

            SpriteRenderer spriteRenderer = projectileObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
            spriteRenderer.sortingOrder = 4;

            Rigidbody2D body = projectileObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;

            CircleCollider2D collider = projectileObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.12f;

            projectileObject.AddComponent<EnemyProjectile>();
            return projectileObject;
        }

        private static GameObject CreateXpOrb(Sprite sprite)
        {
            var orbObject = new GameObject("XpOrb");
            orbObject.transform.localScale = new Vector3(0.25f, 0.25f, 1f);

            SpriteRenderer spriteRenderer = orbObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = new Color(0.2f, 1f, 0.55f, 1f);
            spriteRenderer.sortingOrder = 1;

            CircleCollider2D collider = orbObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.2f;

            XpOrb xpOrb = orbObject.AddComponent<XpOrb>();
            SerializedObject serializedOrb = new SerializedObject(xpOrb);
            serializedOrb.FindProperty("spriteRenderer").objectReferenceValue = spriteRenderer;
            serializedOrb.ApplyModifiedPropertiesWithoutUndo();
            return orbObject;
        }

        private static Sprite LoadSpriteFromPrefab(string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            return prefab != null ? prefab.GetComponent<SpriteRenderer>()?.sprite : null;
        }

        private static Sprite FindFirstSprite()
        {
            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Art" });
            if (guids.Length == 0)
            {
                return null;
            }

            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Sprite LoadBuiltinCircleSprite()
        {
            return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        }

        private static void LinkArenaBootstrap(
            GameObject chaserPrefab,
            GameObject shooterPrefab,
            GameObject bulletPrefab,
            GameObject xpOrbPrefab,
            GameObject projectilePrefab,
            SpawnConfig spawnConfig,
            EnemyTypeConfig chaserConfig,
            EnemyTypeConfig shooterConfig,
            UpgradeCard[] upgradeCards)
        {
            ArenaBootstrap[] bootstraps = Object.FindObjectsByType<ArenaBootstrap>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (ArenaBootstrap bootstrap in bootstraps)
            {
                SerializedObject serializedBootstrap = new SerializedObject(bootstrap);
                serializedBootstrap.FindProperty("chaserEnemyPrefab").objectReferenceValue = chaserPrefab;
                serializedBootstrap.FindProperty("shooterEnemyPrefab").objectReferenceValue = shooterPrefab;
                serializedBootstrap.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab;
                serializedBootstrap.FindProperty("xpOrbPrefab").objectReferenceValue = xpOrbPrefab;
                serializedBootstrap.FindProperty("enemyProjectilePrefab").objectReferenceValue = projectilePrefab;
                serializedBootstrap.FindProperty("spawnConfig").objectReferenceValue = spawnConfig;
                serializedBootstrap.FindProperty("chaserConfig").objectReferenceValue = chaserConfig;
                serializedBootstrap.FindProperty("shooterConfig").objectReferenceValue = shooterConfig;
                serializedBootstrap.FindProperty("upgradeCards").arraySize = upgradeCards.Length;
                for (int i = 0; i < upgradeCards.Length; i++)
                {
                    serializedBootstrap.FindProperty("upgradeCards").GetArrayElementAtIndex(i).objectReferenceValue =
                        upgradeCards[i];
                }
                serializedBootstrap.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(bootstrap);

                if (bootstrap.gameObject.scene.IsValid())
                {
                    EditorSceneManager.MarkSceneDirty(bootstrap.gameObject.scene);
                }
            }
        }
    }
}
#endif
