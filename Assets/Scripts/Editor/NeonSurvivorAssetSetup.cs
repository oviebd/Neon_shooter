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
        private const string SwarmlingEnemyPath = PrefabsFolder + "/SwarmlingEnemy.prefab";
        private const string TankEnemyPath = PrefabsFolder + "/TankEnemy.prefab";
        private const string SplitterEnemyPath = PrefabsFolder + "/SplitterEnemy.prefab";
        private const string SplitlingEnemyPath = PrefabsFolder + "/SplitlingEnemy.prefab";
        private const string BulletPath = PrefabsFolder + "/Bullet.prefab";
        private const string HomingMissilePath = PrefabsFolder + "/HomingMissile.prefab";
        private const string ChainLightningArcPath = PrefabsFolder + "/ChainLightningArc.prefab";
        private const string XpOrbPath = PrefabsFolder + "/XpOrb.prefab";
        private const string EnemyProjectilePath = PrefabsFolder + "/EnemyProjectile.prefab";
        private const string SpawnConfigPath = ConfigFolder + "/DefaultSpawnConfig.asset";
        private const string ChaserConfigPath = ConfigFolder + "/ChaserEnemyConfig.asset";
        private const string ShooterConfigPath = ConfigFolder + "/ShooterEnemyConfig.asset";
        private const string SwarmlingConfigPath = ConfigFolder + "/SwarmlingEnemyConfig.asset";
        private const string TankConfigPath = ConfigFolder + "/TankEnemyConfig.asset";
        private const string SplitterConfigPath = ConfigFolder + "/SplitterEnemyConfig.asset";
        private const string SplitlingConfigPath = ConfigFolder + "/SplitlingEnemyConfig.asset";
        private const string UpgradesFolder = ConfigFolder + "/Upgrades";
        private const string IconsFolder = "Assets/Art/UI/Icons";
        private const string EnemyOutlineMaterialPath = "Assets/Materials/EnemyOutlineMaterial.mat";
        private const string ArenaFloorMaterialPath = "Assets/Materials/ArenaFloorMaterial.mat";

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
            GameObject homingMissilePrefab = GetOrCreatePrefab(
                HomingMissilePath,
                () => CreateHomingMissile(bulletSprite));
            GameObject chainLightningArcPrefab = GetOrCreatePrefab(
                ChainLightningArcPath,
                () => CreateChainLightningArc());
            GameObject chaserPrefab = GetOrCreatePrefab(ChaserEnemyPath, () => CreateChaserEnemy(enemySprite));
            GameObject shooterPrefab = GetOrCreatePrefab(ShooterEnemyPath, () => CreateShooterEnemy(enemySprite));
            GameObject swarmlingPrefab = GetOrCreatePrefab(SwarmlingEnemyPath, () => CreateSwarmlingEnemy(enemySprite));
            GameObject tankPrefab = GetOrCreatePrefab(TankEnemyPath, () => CreateTankEnemy(enemySprite));
            GameObject splitterPrefab = GetOrCreatePrefab(SplitterEnemyPath, () => CreateSplitterEnemy(enemySprite));
            GameObject splitlingPrefab = GetOrCreatePrefab(SplitlingEnemyPath, () => CreateSplitlingEnemy(enemySprite));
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
            EnemyTypeConfig swarmlingConfig = GetOrCreateSwarmlingConfig(swarmlingPrefab);
            EnemyTypeConfig tankConfig = GetOrCreateTankConfig(tankPrefab);
            EnemyTypeConfig splitterConfig = GetOrCreateSplitterConfig(splitterPrefab);
            EnemyTypeConfig splitlingConfig = GetOrCreateSplitlingConfig(splitlingPrefab);

            UpgradeCard[] upgradeCards = CreateUpgradeCards();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            LinkArenaBootstrap(
                chaserPrefab,
                shooterPrefab,
                swarmlingPrefab,
                tankPrefab,
                splitterPrefab,
                splitlingPrefab,
                bulletPrefab,
                homingMissilePrefab,
                chainLightningArcPrefab,
                xpOrbPrefab,
                projectilePrefab,
                spawnConfig,
                chaserConfig,
                shooterConfig,
                swarmlingConfig,
                tankConfig,
                splitterConfig,
                splitlingConfig,
                upgradeCards);

            ArenaSceneUiSetup.SetupArenaSceneUi();

            Debug.Log(
                "Neon Survivor setup complete. Created/verified prefabs in Assets/Prefabs, " +
                "configs in Assets/Config, and upgrade cards in Assets/Config/Upgrades. Save your scene.");
        }

        private static UpgradeCard[] CreateUpgradeCards()
        {
            return new[]
            {
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/MoveSpeed.asset",
                    "Swift Stride",
                    "Movement speed +10%",
                    UpgradeEffectType.MoveSpeed,
                    0.1f,
                    LoadUpgradeIcon("icon_swift_stride.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/FireRate.asset",
                    "Rapid Pulse",
                    "Fire rate +15%",
                    UpgradeEffectType.FireRate,
                    0.15f,
                    LoadUpgradeIcon("icon_rapid_pulse.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/Damage.asset",
                    "Overcharge",
                    "Damage +15%",
                    UpgradeEffectType.Damage,
                    0.15f,
                    LoadUpgradeIcon("icon_overcharge.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/MaxHealth.asset",
                    "Reinforced Core",
                    "Max HP +20",
                    UpgradeEffectType.MaxHealth,
                    20f,
                    LoadUpgradeIcon("icon_reinforced_core.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/PickupRadius.asset",
                    "Magnet Field",
                    "XP pickup radius +0.75",
                    UpgradeEffectType.PickupRadius,
                    0.75f,
                    LoadUpgradeIcon("icon_magnet_field.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/CritChance.asset",
                    "Lucky Shot",
                    "Crit chance +5%",
                    UpgradeEffectType.CritChance,
                    0.05f,
                    LoadUpgradeIcon("icon_lucky_shot.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/UnlockShotgun.asset",
                    "Shotgun Blast",
                    "Unlock or level up shotgun (more pellets + damage)",
                    UpgradeEffectType.UnlockShotgun,
                    0f,
                    LoadUpgradeIcon("icon_shotgun.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/UnlockOrbitBlades.asset",
                    "Orbit Blades",
                    "Unlock or level up orbit blades (more blades + damage)",
                    UpgradeEffectType.UnlockOrbitBlades,
                    0f,
                    LoadUpgradeIcon("icon_orbit_blades.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/UnlockHomingMissiles.asset",
                    "Homing Missiles",
                    "Unlock homing missiles with AoE explosions",
                    UpgradeEffectType.UnlockHomingMissiles,
                    0f,
                    LoadUpgradeIcon("icon_homing_missiles.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/UnlockChainLightning.asset",
                    "Chain Lightning",
                    "Unlock chain lightning that arcs between enemies",
                    UpgradeEffectType.UnlockChainLightning,
                    0f,
                    LoadUpgradeIcon("icon_chain_lightning.png")),
                GetOrCreateUpgradeCard(
                    UpgradesFolder + "/IronSkin.asset",
                    "Iron Skin",
                    "Flat damage reduction +5",
                    UpgradeEffectType.DamageReduction,
                    5f,
                    LoadUpgradeIcon("icon_iron_skin.png"))
            };
        }

        private static Sprite LoadUpgradeIcon(string fileName)
        {
            string path = $"{IconsFolder}/{fileName}";
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (Object asset in assets)
            {
                if (asset is Sprite sprite)
                {
                    return sprite;
                }
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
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

            if (File.Exists(path))
            {
                AssetDatabase.DeleteAsset(path);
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

        private static EnemyTypeConfig GetOrCreateSwarmlingConfig(GameObject prefab)
        {
            EnemyTypeConfig config = AssetDatabase.LoadAssetAtPath<EnemyTypeConfig>(SwarmlingConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EnemyTypeConfig>();
                AssetDatabase.CreateAsset(config, SwarmlingConfigPath);
            }

            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("enemyType").enumValueIndex = (int)EnemyType.Swarmling;
            serializedConfig.FindProperty("prefab").objectReferenceValue = prefab;
            serializedConfig.FindProperty("spriteTint").colorValue = new Color(0.85f, 1f, 0.35f);
            serializedConfig.FindProperty("baseHealth").floatValue = 12f;
            serializedConfig.FindProperty("baseContactDamage").floatValue = 5f;
            serializedConfig.FindProperty("xpDrop").intValue = 1;
            serializedConfig.FindProperty("moveSpeed").floatValue = 4.2f;
            serializedConfig.FindProperty("scaleMultiplier").floatValue = 1f;
            serializedConfig.FindProperty("spawnsInCluster").boolValue = true;
            serializedConfig.FindProperty("clusterMinCount").intValue = 4;
            serializedConfig.FindProperty("clusterMaxCount").intValue = 6;
            serializedConfig.FindProperty("clusterSpreadRadius").floatValue = 0.35f;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return config;
        }

        private static EnemyTypeConfig GetOrCreateTankConfig(GameObject prefab)
        {
            EnemyTypeConfig config = AssetDatabase.LoadAssetAtPath<EnemyTypeConfig>(TankConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EnemyTypeConfig>();
                AssetDatabase.CreateAsset(config, TankConfigPath);
            }

            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("enemyType").enumValueIndex = (int)EnemyType.Tank;
            serializedConfig.FindProperty("prefab").objectReferenceValue = prefab;
            serializedConfig.FindProperty("spriteTint").colorValue = new Color(0.35f, 0.25f, 0.45f);
            serializedConfig.FindProperty("baseHealth").floatValue = 120f;
            serializedConfig.FindProperty("baseContactDamage").floatValue = 18f;
            serializedConfig.FindProperty("xpDrop").intValue = 3;
            serializedConfig.FindProperty("moveSpeed").floatValue = 1.4f;
            serializedConfig.FindProperty("scaleMultiplier").floatValue = 1.3f;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return config;
        }

        private static EnemyTypeConfig GetOrCreateSplitterConfig(GameObject prefab)
        {
            EnemyTypeConfig config = AssetDatabase.LoadAssetAtPath<EnemyTypeConfig>(SplitterConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EnemyTypeConfig>();
                AssetDatabase.CreateAsset(config, SplitterConfigPath);
            }

            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("enemyType").enumValueIndex = (int)EnemyType.Splitter;
            serializedConfig.FindProperty("prefab").objectReferenceValue = prefab;
            serializedConfig.FindProperty("spriteTint").colorValue = new Color(0.65f, 0.95f, 0.55f);
            serializedConfig.FindProperty("baseHealth").floatValue = 25f;
            serializedConfig.FindProperty("baseContactDamage").floatValue = 8f;
            serializedConfig.FindProperty("xpDrop").intValue = 2;
            serializedConfig.FindProperty("moveSpeed").floatValue = 2.5f;
            serializedConfig.FindProperty("scaleMultiplier").floatValue = 1f;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return config;
        }

        private static EnemyTypeConfig GetOrCreateSplitlingConfig(GameObject prefab)
        {
            EnemyTypeConfig config = AssetDatabase.LoadAssetAtPath<EnemyTypeConfig>(SplitlingConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EnemyTypeConfig>();
                AssetDatabase.CreateAsset(config, SplitlingConfigPath);
            }

            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("enemyType").enumValueIndex = (int)EnemyType.Splitling;
            serializedConfig.FindProperty("prefab").objectReferenceValue = prefab;
            serializedConfig.FindProperty("spriteTint").colorValue = new Color(0.65f, 0.95f, 0.55f);
            serializedConfig.FindProperty("baseHealth").floatValue = 12.5f;
            serializedConfig.FindProperty("baseContactDamage").floatValue = 8f;
            serializedConfig.FindProperty("xpDrop").intValue = 1;
            serializedConfig.FindProperty("moveSpeed").floatValue = 2.5f;
            serializedConfig.FindProperty("scaleMultiplier").floatValue = 0.5f;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return config;
        }

        private static GameObject CreateChaserEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("ChaserEnemy", sprite, new Color(1f, 0.45f, 0.4f));
            ChaserBehavior chaser = enemyObject.AddComponent<ChaserBehavior>();
            WireEnemy(enemyObject, EnemyType.Chaser, chaser, null, null, null, null);
            return enemyObject;
        }

        private static GameObject CreateShooterEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("ShooterEnemy", sprite, new Color(0.55f, 0.65f, 1f));
            ShooterBehavior shooter = enemyObject.AddComponent<ShooterBehavior>();
            WireEnemy(enemyObject, EnemyType.Shooter, null, null, null, null, shooter);
            return enemyObject;
        }

        private static GameObject CreateSwarmlingEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("SwarmlingEnemy", sprite, new Color(0.85f, 1f, 0.35f));
            SwarmlingBehavior swarmling = enemyObject.AddComponent<SwarmlingBehavior>();
            WireEnemy(enemyObject, EnemyType.Swarmling, null, swarmling, null, null, null);
            return enemyObject;
        }

        private static GameObject CreateTankEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("TankEnemy", sprite, new Color(0.35f, 0.25f, 0.45f));
            TankBehavior tank = enemyObject.AddComponent<TankBehavior>();
            WireEnemy(enemyObject, EnemyType.Tank, null, null, tank, null, null);
            return enemyObject;
        }

        private static GameObject CreateSplitterEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("SplitterEnemy", sprite, new Color(0.65f, 0.95f, 0.55f));
            SplitterBehavior splitter = enemyObject.AddComponent<SplitterBehavior>();
            WireEnemy(enemyObject, EnemyType.Splitter, null, null, null, splitter, null);
            return enemyObject;
        }

        private static GameObject CreateSplitlingEnemy(Sprite sprite)
        {
            GameObject enemyObject = CreateEnemyBase("SplitlingEnemy", sprite, new Color(0.65f, 0.95f, 0.55f));
            ChaserBehavior chaser = enemyObject.AddComponent<ChaserBehavior>();
            WireEnemy(enemyObject, EnemyType.Splitling, chaser, null, null, null, null);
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
            EnemyVisualIdentity visualIdentity = enemyObject.AddComponent<EnemyVisualIdentity>();
            Material outlineMaterial = AssetDatabase.LoadAssetAtPath<Material>(EnemyOutlineMaterialPath);
            if (outlineMaterial != null)
            {
                SerializedObject serializedVisual = new SerializedObject(visualIdentity);
                serializedVisual.FindProperty("outlineMaterialTemplate").objectReferenceValue = outlineMaterial;
                serializedVisual.ApplyModifiedPropertiesWithoutUndo();
            }

            return enemyObject;
        }

        private static void WireEnemy(
            GameObject enemyObject,
            EnemyType type,
            ChaserBehavior chaser,
            SwarmlingBehavior swarmling,
            TankBehavior tank,
            SplitterBehavior splitter,
            ShooterBehavior shooter)
        {
            Enemy enemy = enemyObject.GetComponent<Enemy>();
            SpriteRenderer spriteRenderer = enemyObject.GetComponent<SpriteRenderer>();
            SerializedObject serializedEnemy = new SerializedObject(enemy);
            serializedEnemy.FindProperty("enemyType").enumValueIndex = (int)type;
            serializedEnemy.FindProperty("spriteRenderer").objectReferenceValue = spriteRenderer;
            serializedEnemy.FindProperty("chaserBehavior").objectReferenceValue = chaser;
            serializedEnemy.FindProperty("shooterBehavior").objectReferenceValue = shooter;
            serializedEnemy.FindProperty("swarmlingBehavior").objectReferenceValue = swarmling;
            serializedEnemy.FindProperty("tankBehavior").objectReferenceValue = tank;
            serializedEnemy.FindProperty("splitterBehavior").objectReferenceValue = splitter;
            serializedEnemy.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateBullet(Sprite sprite)
        {
            var bulletObject = new GameObject("Bullet");

            SpriteRenderer spriteRenderer = bulletObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = new Color(0.2f, 1f, 1f, 1f);
            spriteRenderer.sortingOrder = 5;

            ProjectileShapeVisual shapeVisual = bulletObject.AddComponent<ProjectileShapeVisual>();
            shapeVisual.Configure(ProceduralSpriteShape.Capsule, new Vector2(0.12f, 0.28f), 40);

            Rigidbody2D body = bulletObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;

            CircleCollider2D collider = bulletObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.12f;

            bulletObject.AddComponent<Bullet>();
            return bulletObject;
        }

        private static GameObject CreateHomingMissile(Sprite sprite)
        {
            var missileObject = new GameObject("HomingMissile");

            SpriteRenderer spriteRenderer = missileObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = new Color(1f, 0.55f, 0.15f, 1f);
            spriteRenderer.sortingOrder = 5;

            ProjectileShapeVisual shapeVisual = missileObject.AddComponent<ProjectileShapeVisual>();
            shapeVisual.Configure(ProceduralSpriteShape.Diamond, new Vector2(0.2f, 0.22f), 32);

            Rigidbody2D body = missileObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;

            CircleCollider2D collider = missileObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.14f;

            missileObject.AddComponent<HomingMissileProjectile>();
            return missileObject;
        }

        private static GameObject CreateChainLightningArc()
        {
            var arcObject = new GameObject("ChainLightningArc");
            arcObject.AddComponent<LineRenderer>();
            arcObject.AddComponent<ChainLightningArc>();
            return arcObject;
        }

        private static GameObject CreateEnemyProjectile(Sprite sprite)
        {
            var projectileObject = new GameObject("EnemyProjectile");

            SpriteRenderer spriteRenderer = projectileObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = new Color(1f, 0.15f, 0.2f, 1f);
            spriteRenderer.sortingOrder = 4;

            EnemyProjectileVisual projectileVisual = projectileObject.AddComponent<EnemyProjectileVisual>();
            projectileVisual.ApplyVisual();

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
            GameObject swarmlingPrefab,
            GameObject tankPrefab,
            GameObject splitterPrefab,
            GameObject splitlingPrefab,
            GameObject bulletPrefab,
            GameObject homingMissilePrefab,
            GameObject chainLightningArcPrefab,
            GameObject xpOrbPrefab,
            GameObject projectilePrefab,
            SpawnConfig spawnConfig,
            EnemyTypeConfig chaserConfig,
            EnemyTypeConfig shooterConfig,
            EnemyTypeConfig swarmlingConfig,
            EnemyTypeConfig tankConfig,
            EnemyTypeConfig splitterConfig,
            EnemyTypeConfig splitlingConfig,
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
                serializedBootstrap.FindProperty("swarmlingEnemyPrefab").objectReferenceValue = swarmlingPrefab;
                serializedBootstrap.FindProperty("tankEnemyPrefab").objectReferenceValue = tankPrefab;
                serializedBootstrap.FindProperty("splitterEnemyPrefab").objectReferenceValue = splitterPrefab;
                serializedBootstrap.FindProperty("splitlingEnemyPrefab").objectReferenceValue = splitlingPrefab;
                serializedBootstrap.FindProperty("bulletPrefab").objectReferenceValue = bulletPrefab;
                serializedBootstrap.FindProperty("homingMissilePrefab").objectReferenceValue = homingMissilePrefab;
                serializedBootstrap.FindProperty("chainLightningArcPrefab").objectReferenceValue =
                    chainLightningArcPrefab;
                serializedBootstrap.FindProperty("xpOrbPrefab").objectReferenceValue = xpOrbPrefab;
                serializedBootstrap.FindProperty("enemyProjectilePrefab").objectReferenceValue = projectilePrefab;
                serializedBootstrap.FindProperty("spawnConfig").objectReferenceValue = spawnConfig;
                serializedBootstrap.FindProperty("chaserConfig").objectReferenceValue = chaserConfig;
                serializedBootstrap.FindProperty("shooterConfig").objectReferenceValue = shooterConfig;
                serializedBootstrap.FindProperty("swarmlingConfig").objectReferenceValue = swarmlingConfig;
                serializedBootstrap.FindProperty("tankConfig").objectReferenceValue = tankConfig;
                serializedBootstrap.FindProperty("splitterConfig").objectReferenceValue = splitterConfig;
                serializedBootstrap.FindProperty("splitlingConfig").objectReferenceValue = splitlingConfig;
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
