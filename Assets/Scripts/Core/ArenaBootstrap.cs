using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NeonSurvivor
{
    public class ArenaBootstrap : MonoBehaviour
    {
        private const string ChaserEnemyPrefabPath = "Assets/Prefabs/ChaserEnemy.prefab";
        private const string ShooterEnemyPrefabPath = "Assets/Prefabs/ShooterEnemy.prefab";
        private const string SwarmlingEnemyPrefabPath = "Assets/Prefabs/SwarmlingEnemy.prefab";
        private const string TankEnemyPrefabPath = "Assets/Prefabs/TankEnemy.prefab";
        private const string SplitterEnemyPrefabPath = "Assets/Prefabs/SplitterEnemy.prefab";
        private const string SplitlingEnemyPrefabPath = "Assets/Prefabs/SplitlingEnemy.prefab";
        private const string BulletPrefabPath = "Assets/Prefabs/Bullet.prefab";
        private const string HomingMissilePrefabPath = "Assets/Prefabs/HomingMissile.prefab";
        private const string ChainLightningArcPrefabPath = "Assets/Prefabs/ChainLightningArc.prefab";
        private const string XpOrbPrefabPath = "Assets/Prefabs/XpOrb.prefab";
        private const string EnemyProjectilePrefabPath = "Assets/Prefabs/EnemyProjectile.prefab";
        private const string SpawnConfigPath = "Assets/Config/DefaultSpawnConfig.asset";
        private const string ChaserConfigPath = "Assets/Config/ChaserEnemyConfig.asset";
        private const string ShooterConfigPath = "Assets/Config/ShooterEnemyConfig.asset";
        private const string SwarmlingConfigPath = "Assets/Config/SwarmlingEnemyConfig.asset";
        private const string TankConfigPath = "Assets/Config/TankEnemyConfig.asset";
        private const string SplitterConfigPath = "Assets/Config/SplitterEnemyConfig.asset";
        private const string SplitlingConfigPath = "Assets/Config/SplitlingEnemyConfig.asset";
        private const string UpgradeCardsFolderPath = "Assets/Config/Upgrades";
        private const string KillBurstTexturePath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/spark_02.png";
        private const string EliteKillBurstTexturePath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/star_03.png";

        [SerializeField] private GameObject chaserEnemyPrefab;
        [SerializeField] private GameObject shooterEnemyPrefab;
        [SerializeField] private GameObject swarmlingEnemyPrefab;
        [SerializeField] private GameObject tankEnemyPrefab;
        [SerializeField] private GameObject splitterEnemyPrefab;
        [SerializeField] private GameObject splitlingEnemyPrefab;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private GameObject homingMissilePrefab;
        [SerializeField] private GameObject chainLightningArcPrefab;
        [SerializeField] private GameObject xpOrbPrefab;
        [SerializeField] private GameObject enemyProjectilePrefab;
        [SerializeField] private SpawnConfig spawnConfig;
        [SerializeField] private EnemyTypeConfig chaserConfig;
        [SerializeField] private EnemyTypeConfig shooterConfig;
        [SerializeField] private EnemyTypeConfig swarmlingConfig;
        [SerializeField] private EnemyTypeConfig tankConfig;
        [SerializeField] private EnemyTypeConfig splitterConfig;
        [SerializeField] private EnemyTypeConfig splitlingConfig;
        [SerializeField] private UpgradeCard[] upgradeCards;

#if UNITY_EDITOR
        [Header("Debug (Editor Only)")]
        [SerializeField] private bool debugAlwaysOfferNewWeapons;
#endif

        private void Awake()
        {
#if UNITY_EDITOR
            LinkReferences(force: false);
#endif
            EnsureEnemyManager();
            EnsureSurvivalTimer();
            EnsureGameManager();
            EnsureHighScoreManager();
            EnsureHapticsManager();
            EnsureAudioManager();
            EnsureVfxManager();
            EnsureDamageNumberManager();
            EnsureHitStopManager();
            EnsureScreenShake();
            Transform player = FindPlayer();
            EnsurePlayerHealth(player);
            EnsurePlayerStats(player);
            EnsurePlayerAbilities(player);
            EnsureArenaUi();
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
            changed |= AssignReference(force, ref swarmlingEnemyPrefab, SwarmlingEnemyPrefabPath);
            changed |= AssignReference(force, ref tankEnemyPrefab, TankEnemyPrefabPath);
            changed |= AssignReference(force, ref splitterEnemyPrefab, SplitterEnemyPrefabPath);
            changed |= AssignReference(force, ref splitlingEnemyPrefab, SplitlingEnemyPrefabPath);
            changed |= AssignReference(force, ref bulletPrefab, BulletPrefabPath);
            changed |= AssignReference(force, ref homingMissilePrefab, HomingMissilePrefabPath);
            changed |= AssignReference(force, ref chainLightningArcPrefab, ChainLightningArcPrefabPath);
            changed |= AssignReference(force, ref xpOrbPrefab, XpOrbPrefabPath);
            changed |= AssignReference(force, ref enemyProjectilePrefab, EnemyProjectilePrefabPath);
            changed |= AssignReference(force, ref spawnConfig, SpawnConfigPath);
            changed |= AssignReference(force, ref chaserConfig, ChaserConfigPath);
            changed |= AssignReference(force, ref shooterConfig, ShooterConfigPath);
            changed |= AssignReference(force, ref swarmlingConfig, SwarmlingConfigPath);
            changed |= AssignReference(force, ref tankConfig, TankConfigPath);
            changed |= AssignReference(force, ref splitterConfig, SplitterConfigPath);
            changed |= AssignReference(force, ref splitlingConfig, SplitlingConfigPath);
            changed |= AssignUpgradeCards(force);
            return changed;
        }

        private bool AssignUpgradeCards(bool force)
        {
            UpgradeCard[] loaded = LoadUpgradeCards();
            if (loaded.Length == 0)
            {
                return false;
            }

            if (!force && upgradeCards != null && upgradeCards.Length > 0)
            {
                return false;
            }

            if (upgradeCards == loaded)
            {
                return false;
            }

            upgradeCards = loaded;
            return true;
        }

        private static UpgradeCard[] LoadUpgradeCards()
        {
            string[] guids = AssetDatabase.FindAssets("t:UpgradeCard", new[] { UpgradeCardsFolderPath });
            if (guids.Length == 0)
            {
                return System.Array.Empty<UpgradeCard>();
            }

            var cards = new UpgradeCard[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                cards[i] = AssetDatabase.LoadAssetAtPath<UpgradeCard>(path);
            }

            return cards;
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

        private static void EnsurePlayerStats(Transform player)
        {
            if (player == null)
            {
                return;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                stats = FindFirstObjectByType<PlayerStats>();
            }

            if (stats == null)
            {
                var statsObject = new GameObject("PlayerStats");
                stats = statsObject.AddComponent<PlayerStats>();
            }

            stats.Configure(
                player.GetComponent<PlayerMovement>(),
                player.GetComponent<PlayerHealth>());
        }

        private static void EnsurePlayerAbilities(Transform player)
        {
            if (player == null)
            {
                return;
            }

            if (player.GetComponent<DashAbility>() == null)
            {
                player.gameObject.AddComponent<DashAbility>();
            }

            ShieldBubbleAbility shield = player.GetComponent<ShieldBubbleAbility>();
            if (shield == null)
            {
                shield = player.gameObject.AddComponent<ShieldBubbleAbility>();
            }

#if UNITY_EDITOR
            Sprite shieldSprite = LoadKenneyCircleSprite();
            shield.Configure(shieldSprite);
#endif
        }

        private static Sprite LoadKenneyCircleSprite()
        {
#if UNITY_EDITOR
            const string path = "Assets/Art/kenney_particle-pack/PNG (Transparent)/circle_05.png";
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (UnityEngine.Object asset in assets)
            {
                if (asset is Sprite sprite)
                {
                    return sprite;
                }
            }
#endif
            return null;
        }

        private static void EnsureAbilityHud(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            AbilityHud existing = canvas.GetComponentInChildren<AbilityHud>(true);
            if (existing != null)
            {
                existing.Build(canvas);
                return;
            }

            var hudObject = new GameObject("AbilityHud");
            hudObject.transform.SetParent(canvas.transform, false);
            RectTransform hudRect = hudObject.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            AbilityHud abilityHud = hudObject.AddComponent<AbilityHud>();
            abilityHud.Build(canvas);
        }

        private static void EnsureWeaponLoadoutUi(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            WeaponLoadoutUI existing = canvas.GetComponentInChildren<WeaponLoadoutUI>(true);
            if (existing != null)
            {
                existing.Build(canvas);
                return;
            }

            var hudObject = new GameObject("WeaponLoadoutUI");
            hudObject.transform.SetParent(canvas.transform, false);
            RectTransform hudRect = hudObject.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            WeaponLoadoutUI loadoutUi = hudObject.AddComponent<WeaponLoadoutUI>();
            loadoutUi.Build(canvas);
        }

        private void EnsureArenaUi()
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            ClearLegacyThreatIndicatorUi(canvas);
            EnsureLevelUpUi(canvas);
            EnsureGameHud(canvas);
            EnsureAbilityHud(canvas);
            EnsureWeaponLoadoutUi(canvas);
            EnsureMinimap(canvas);
            EnsureGameOverUi(canvas);
            EnsureScreenFlash(canvas);
        }

        private static void EnsureGameManager()
        {
            if (GameManager.Instance != null || FindFirstObjectByType<GameManager>() != null)
            {
                return;
            }

            var managerObject = new GameObject("GameManager");
            managerObject.AddComponent<GameManager>();
        }

        private static void EnsureHighScoreManager()
        {
            if (HighScoreManager.Instance != null || FindFirstObjectByType<HighScoreManager>() != null)
            {
                return;
            }

            var managerObject = new GameObject("HighScoreManager");
            managerObject.AddComponent<HighScoreManager>();
        }

        private static void EnsureHapticsManager()
        {
            if (HapticsManager.Instance != null || FindFirstObjectByType<HapticsManager>() != null)
            {
                return;
            }

            var hapticsObject = new GameObject("HapticsManager");
            hapticsObject.AddComponent<HapticsManager>();
        }

        private static void EnsureAudioManager()
        {
            if (AudioManager.Instance != null || FindFirstObjectByType<AudioManager>() != null)
            {
                return;
            }

            var audioObject = new GameObject("AudioManager");
            audioObject.AddComponent<AudioManager>();
        }

        private static void EnsureDamageNumberManager()
        {
            if (DamageNumberManager.Instance != null || FindFirstObjectByType<DamageNumberManager>() != null)
            {
                return;
            }

            var damageNumberObject = new GameObject("DamageNumberManager");
            damageNumberObject.AddComponent<DamageNumberManager>();
        }

        private static void EnsureHitStopManager()
        {
            if (HitStopManager.Instance != null || FindFirstObjectByType<HitStopManager>() != null)
            {
                return;
            }

            var hitStopObject = new GameObject("HitStopManager");
            hitStopObject.AddComponent<HitStopManager>();
        }

        private void EnsureVfxManager()
        {
            if (VfxManager.Instance != null || FindFirstObjectByType<VfxManager>() != null)
            {
                return;
            }

            var vfxObject = new GameObject("VfxManager");
            VfxManager vfxManager = vfxObject.AddComponent<VfxManager>();

#if UNITY_EDITOR
            Texture2D killTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(KillBurstTexturePath);
            Texture2D eliteTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(EliteKillBurstTexturePath);
            vfxManager.ConfigureTextures(killTexture, eliteTexture);
#endif
        }

        private static void EnsureScreenShake()
        {
            if (ScreenShake.Instance != null)
            {
                return;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            if (mainCamera.GetComponent<ScreenShake>() == null)
            {
                mainCamera.gameObject.AddComponent<ScreenShake>();
            }

            if (mainCamera.GetComponent<CameraPunchZoom>() == null)
            {
                mainCamera.gameObject.AddComponent<CameraPunchZoom>();
            }
        }

        private static void EnsureScreenFlash(Canvas canvas)
        {
            if (ScreenFlash.Instance != null)
            {
                return;
            }

            if (canvas == null)
            {
                return;
            }

            var flashObject = new GameObject("ScreenFlash");
            flashObject.transform.SetParent(canvas.transform, false);
            flashObject.AddComponent<ScreenFlash>();
        }

        private static void EnsureGameHud(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            GameHud existing = canvas.GetComponentInChildren<GameHud>(true);
            if (existing != null)
            {
                if (existing.transform.Find("HpBarBackground") != null)
                {
                    return;
                }

                Object.Destroy(existing.gameObject);
            }

            var hudObject = new GameObject("GameHud");
            hudObject.transform.SetParent(canvas.transform, false);
            RectTransform hudRect = hudObject.AddComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(1f, 1f);
            hudRect.pivot = new Vector2(0.5f, 1f);
            hudRect.anchoredPosition = Vector2.zero;
            hudRect.sizeDelta = new Vector2(-32f, 200f);

            var hudBackgroundObject = new GameObject("HudBackground");
            hudBackgroundObject.transform.SetParent(hudObject.transform, false);
            RectTransform hudBackgroundRect = hudBackgroundObject.AddComponent<RectTransform>();
            hudBackgroundRect.anchorMin = Vector2.zero;
            hudBackgroundRect.anchorMax = Vector2.one;
            hudBackgroundRect.offsetMin = Vector2.zero;
            hudBackgroundRect.offsetMax = Vector2.zero;
            Image hudBackground = hudBackgroundObject.AddComponent<Image>();
            hudBackground.color = new Color(0.05f, 0.08f, 0.14f, 0.78f);
            hudBackground.raycastTarget = false;

            Image hpBackground = CreateBarBackground(hudObject.transform, "HpBarBackground", 0f, 48f);
            Image hpFill = CreateBarFill(hpBackground.transform, "HpBarFill", new Color(0.95f, 0.28f, 0.35f, 1f));

            Text hpText = CreateHudText(hudObject.transform, "HpText", TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(500f, 40f), 22);
            hpText.text = "100/100";

            Text timerText = CreateHudText(hudObject.transform, "TimerText", TextAnchor.MiddleLeft,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(24f, -88f), new Vector2(220f, 40f), 30);
            timerText.text = "00:00";

            Text killsText = CreateHudText(hudObject.transform, "KillsText", TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -88f), new Vector2(220f, 40f), 28);
            killsText.text = "Kills 0";

            Text levelText = CreateHudText(hudObject.transform, "LevelText", TextAnchor.MiddleRight,
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-24f, -88f), new Vector2(220f, 40f), 28);
            levelText.text = "Lv 1";

            Image xpBackground = CreateBarBackground(hudObject.transform, "XpBarBackground", -132f, 36f);
            Image xpFill = CreateBarFill(xpBackground.transform, "XpBarFill", new Color(0.2f, 0.95f, 0.65f, 1f));

            Text xpText = CreateHudText(hudObject.transform, "XpText", TextAnchor.MiddleRight,
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-24f, -132f), new Vector2(320f, 32f), 22);
            xpText.color = new Color(0.75f, 0.9f, 1f, 1f);
            xpText.text = "XP 0/10";

            GameHud hud = hudObject.AddComponent<GameHud>();
            hud.Bind(levelText, xpText, xpFill, hpFill, hpText, timerText, killsText);
        }

        private static void ClearLegacyThreatIndicatorUi(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            Transform legacyUi = canvas.transform.Find("ThreatIndicatorUI");
            if (legacyUi != null)
            {
                Destroy(legacyUi.gameObject);
            }
        }

        private static void EnsureMinimap(Canvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            if (canvas.GetComponentInChildren<MinimapUI>(true) != null)
            {
                return;
            }

            MinimapGrid grid = FindFirstObjectByType<MinimapGrid>();
            if (grid == null)
            {
                var gridObject = new GameObject("MinimapGrid");
                grid = gridObject.AddComponent<MinimapGrid>();
            }

            var uiObject = new GameObject("MinimapUI");
            uiObject.transform.SetParent(canvas.transform, false);
            MinimapUI minimapUi = uiObject.AddComponent<MinimapUI>();
            minimapUi.Build(canvas, grid);
        }

        private static void EnsureGameOverUi(Canvas canvas)
        {
            if (canvas == null || GameOverUI.Instance != null || canvas.GetComponentInChildren<GameOverUI>(true) != null)
            {
                return;
            }

            var uiObject = new GameObject("GameOverUI");
            uiObject.transform.SetParent(canvas.transform, false);
            RectTransform uiRect = uiObject.AddComponent<RectTransform>();
            uiRect.anchorMin = Vector2.zero;
            uiRect.anchorMax = Vector2.one;
            uiRect.offsetMin = Vector2.zero;
            uiRect.offsetMax = Vector2.zero;
            uiObject.AddComponent<GameOverUI>();
        }

        private static Image CreateBarBackground(Transform parent, string name, float y, float height)
        {
            var barObject = new GameObject(name);
            barObject.transform.SetParent(parent, false);
            RectTransform rect = barObject.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(-32f, height);
            Image image = barObject.AddComponent<Image>();
            image.color = new Color(0.08f, 0.1f, 0.16f, 0.92f);
            return image;
        }

        private static Image CreateBarFill(Transform parent, string name, Color color)
        {
            var fillObject = new GameObject(name);
            fillObject.transform.SetParent(parent, false);
            RectTransform rect = fillObject.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = fillObject.AddComponent<Image>();
            image.color = color;
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillAmount = 1f;
            return image;
        }

        private static Text CreateHudText(
            Transform parent,
            string name,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            int fontSize)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(anchorMin.x, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            Text text = textObject.AddComponent<Text>();
            text.font = ThemeConfig.Instance != null ? ThemeConfig.Instance.BodyFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            return text;
        }

        private void EnsureLevelUpUi(Canvas canvas = null)
        {
            if (canvas == null)
            {
                canvas = FindFirstObjectByType<Canvas>();
            }

            LevelUpUI levelUpUi = FindFirstObjectByType<LevelUpUI>();

            if (levelUpUi == null && canvas != null)
            {
                var uiObject = new GameObject("LevelUpUI");
                uiObject.transform.SetParent(canvas.transform, false);
                RectTransform uiRect = uiObject.AddComponent<RectTransform>();
                uiRect.anchorMin = Vector2.zero;
                uiRect.anchorMax = Vector2.one;
                uiRect.offsetMin = Vector2.zero;
                uiRect.offsetMax = Vector2.zero;
                levelUpUi = uiObject.AddComponent<LevelUpUI>();
            }
            else if (levelUpUi == null)
            {
                var uiObject = new GameObject("LevelUpUI");
                levelUpUi = uiObject.AddComponent<LevelUpUI>();
            }

            if (upgradeCards != null && upgradeCards.Length > 0)
            {
#if UNITY_EDITOR
                levelUpUi.Configure(upgradeCards, canvas, debugAlwaysOfferNewWeapons);
#else
                levelUpUi.Configure(upgradeCards, canvas);
#endif
            }
            else
            {
                Debug.LogWarning(
                    $"{nameof(ArenaBootstrap)} has no upgrade cards assigned. " +
                    "Run Neon Survivor → Create Missing Prefabs & Configs, then Setup Arena Scene UI.");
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

            if (swarmlingConfig != null)
            {
                configs.Add(swarmlingConfig);
            }

            if (tankConfig != null)
            {
                configs.Add(tankConfig);
            }

            if (splitterConfig != null)
            {
                configs.Add(splitterConfig);
            }

            if (splitlingConfig != null)
            {
                configs.Add(splitlingConfig);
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
            Shotgun shotgun = player.GetComponentInChildren<Shotgun>(true);
            OrbitBlades orbitBlades = player.GetComponentInChildren<OrbitBlades>(true);
            HomingMissile homingMissile = player.GetComponentInChildren<HomingMissile>(true);
            ChainLightning chainLightning = player.GetComponentInChildren<ChainLightning>(true);
            PlayerWeaponManager weaponManager = player.GetComponent<PlayerWeaponManager>();
            ObjectPool bulletPool = FindDeepChild(player, "BulletPool")?.GetComponent<ObjectPool>();
            ObjectPool missilePool = FindDeepChild(player, "MissilePool")?.GetComponent<ObjectPool>();
            ObjectPool arcPool = FindDeepChild(player, "ChainLightningArcPool")?.GetComponent<ObjectPool>();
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

            if (missilePool == null)
            {
                var poolObject = new GameObject("MissilePool");
                poolObject.transform.SetParent(player, false);
                missilePool = poolObject.AddComponent<ObjectPool>();
            }

            if (arcPool == null)
            {
                var poolObject = new GameObject("ChainLightningArcPool");
                poolObject.transform.SetParent(player, false);
                arcPool = poolObject.AddComponent<ObjectPool>();
            }

            GameObject resolvedBulletPrefab = bulletPrefab != null
                ? bulletPrefab
                : bulletPool.Prefab;

            if (resolvedBulletPrefab != null)
            {
                bulletPool.Configure(resolvedBulletPrefab, 64, bulletPool.transform);
            }
            else
            {
                Debug.LogError(
                    $"{nameof(ArenaBootstrap)} could not load Bullet prefab at {BulletPrefabPath}. " +
                    "Assign Assets/Prefabs/Bullet.prefab on the ArenaBootstrap component.");
            }

            GameObject resolvedMissilePrefab = homingMissilePrefab != null
                ? homingMissilePrefab
                : missilePool.Prefab;

            if (resolvedMissilePrefab != null)
            {
                missilePool.Configure(resolvedMissilePrefab, 16, missilePool.transform);
            }
            else
            {
                Debug.LogWarning(
                    $"{nameof(ArenaBootstrap)} could not load Homing Missile prefab at {HomingMissilePrefabPath}.");
            }

            GameObject resolvedArcPrefab = chainLightningArcPrefab != null
                ? chainLightningArcPrefab
                : arcPool.Prefab;

            if (resolvedArcPrefab != null)
            {
                arcPool.Configure(resolvedArcPrefab, 8, arcPool.transform);
            }
            else
            {
                Debug.LogWarning(
                    $"{nameof(ArenaBootstrap)} could not load Chain Lightning Arc prefab at {ChainLightningArcPrefabPath}.");
            }

            if (pulseGun == null)
            {
                var weaponObject = new GameObject("PulseGun");
                weaponObject.transform.SetParent(player, false);
                pulseGun = weaponObject.AddComponent<PulseGun>();
            }

            if (shotgun == null)
            {
                var shotgunObject = new GameObject("Shotgun");
                shotgunObject.transform.SetParent(player, false);
                shotgun = shotgunObject.AddComponent<Shotgun>();
            }

            if (orbitBlades == null)
            {
                var orbitObject = new GameObject("OrbitBlades");
                orbitObject.transform.SetParent(player, false);
                orbitBlades = orbitObject.AddComponent<OrbitBlades>();
            }

            if (homingMissile == null)
            {
                var missileObject = new GameObject("HomingMissile");
                missileObject.transform.SetParent(player, false);
                homingMissile = missileObject.AddComponent<HomingMissile>();
            }

            if (chainLightning == null)
            {
                var lightningObject = new GameObject("ChainLightning");
                lightningObject.transform.SetParent(player, false);
                chainLightning = lightningObject.AddComponent<ChainLightning>();
            }

            if (weaponManager == null)
            {
                weaponManager = player.gameObject.AddComponent<PlayerWeaponManager>();
            }

            pulseGun.Configure(bulletPool, firePoint, muzzleFlash);
            shotgun.Configure(bulletPool, firePoint, muzzleFlash);
            homingMissile.Configure(missilePool, firePoint);
            chainLightning.Configure(arcPool, firePoint);

            SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
            orbitBlades.Configure(playerSprite != null ? playerSprite.sprite : null);

            weaponManager.Configure(pulseGun, shotgun, orbitBlades, homingMissile, chainLightning);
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
