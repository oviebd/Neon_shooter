#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor.Editor
{
    public static class ArenaSceneUiSetup
    {
        [MenuItem("Neon Survivor/Setup Arena Scene UI")]
        public static void SetupArenaSceneUi()
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("No Canvas found in the open scene. Add a Canvas first.");
                return;
            }

            EnsurePlayerStats();
            GameHud hud = EnsureGameHud(canvas);
            AbilityHud abilityHud = EnsureAbilityHud(canvas);
            WeaponLoadoutUI weaponLoadoutUi = EnsureWeaponLoadoutUi(canvas);
            LevelUpUI levelUpUi = EnsureLevelUpUi(canvas);
            EnsureGameOverUi(canvas);
            EnsureScreenFlash(canvas);
            LinkUpgradeCards(levelUpUi);

            if (abilityHud != null)
            {
                EditorUtility.SetDirty(abilityHud);
            }

            if (weaponLoadoutUi != null)
            {
                EditorUtility.SetDirty(weaponLoadoutUi);
            }

            if (hud != null)
            {
                EditorUtility.SetDirty(hud);
            }

            if (levelUpUi != null)
            {
                EditorUtility.SetDirty(levelUpUi);
            }

            EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
            Debug.Log(
                "Arena scene UI setup complete. You should now see GameHud and LevelUpUI under Canvas, " +
                "and PlayerStats in the Hierarchy. Save the scene.");
        }

        private static void EnsurePlayerStats()
        {
            PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>();
            if (stats != null)
            {
                return;
            }

            var statsObject = new GameObject("PlayerStats");
            statsObject.AddComponent<PlayerStats>();
            Undo.RegisterCreatedObjectUndo(statsObject, "Create PlayerStats");
        }

        private static GameHud EnsureGameHud(Canvas canvas)
        {
            GameHud existing = canvas.GetComponentInChildren<GameHud>(true);
            if (existing != null)
            {
                return existing;
            }

            var hudObject = new GameObject("GameHud");
            Undo.RegisterCreatedObjectUndo(hudObject, "Create GameHud");
            hudObject.transform.SetParent(canvas.transform, false);

            RectTransform hudRect = hudObject.AddComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(1f, 1f);
            hudRect.pivot = new Vector2(0.5f, 1f);
            hudRect.anchoredPosition = new Vector2(0f, -24f);
            hudRect.sizeDelta = new Vector2(-48f, 72f);

            var backgroundObject = new GameObject("Background");
            backgroundObject.transform.SetParent(hudObject.transform, false);
            RectTransform backgroundRect = backgroundObject.AddComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;
            Image background = backgroundObject.AddComponent<Image>();
            background.color = new Color(0.05f, 0.08f, 0.14f, 0.75f);

            var levelObject = new GameObject("LevelText");
            levelObject.transform.SetParent(hudObject.transform, false);
            RectTransform levelRect = levelObject.AddComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0f, 0.5f);
            levelRect.anchorMax = new Vector2(0.35f, 1f);
            levelRect.offsetMin = new Vector2(16f, 8f);
            levelRect.offsetMax = new Vector2(-8f, -8f);
            Text levelText = levelObject.AddComponent<Text>();
            levelText.font = ThemeConfig.Instance != null ? ThemeConfig.Instance.BodyFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            levelText.fontSize = 28;
            levelText.alignment = TextAnchor.MiddleLeft;
            levelText.color = Color.white;
            levelText.text = "Level 1";

            var xpObject = new GameObject("XpText");
            xpObject.transform.SetParent(hudObject.transform, false);
            RectTransform xpRect = xpObject.AddComponent<RectTransform>();
            xpRect.anchorMin = new Vector2(0.35f, 0.5f);
            xpRect.anchorMax = new Vector2(1f, 1f);
            xpRect.offsetMin = new Vector2(8f, 8f);
            xpRect.offsetMax = new Vector2(-16f, -8f);
            Text xpText = xpObject.AddComponent<Text>();
            xpText.font = ThemeConfig.Instance != null ? ThemeConfig.Instance.BodyFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            xpText.fontSize = 24;
            xpText.alignment = TextAnchor.MiddleRight;
            xpText.color = new Color(0.75f, 0.9f, 1f, 1f);
            xpText.text = "XP 0/10";

            var barBackgroundObject = new GameObject("XpBarBackground");
            barBackgroundObject.transform.SetParent(hudObject.transform, false);
            RectTransform barBackgroundRect = barBackgroundObject.AddComponent<RectTransform>();
            barBackgroundRect.anchorMin = new Vector2(0f, 0f);
            barBackgroundRect.anchorMax = new Vector2(1f, 0.45f);
            barBackgroundRect.offsetMin = new Vector2(16f, 10f);
            barBackgroundRect.offsetMax = new Vector2(-16f, -4f);
            Image barBackground = barBackgroundObject.AddComponent<Image>();
            barBackground.color = new Color(0.1f, 0.12f, 0.18f, 0.95f);

            var barFillObject = new GameObject("XpBarFill");
            barFillObject.transform.SetParent(barBackgroundObject.transform, false);
            RectTransform barFillRect = barFillObject.AddComponent<RectTransform>();
            barFillRect.anchorMin = Vector2.zero;
            barFillRect.anchorMax = Vector2.one;
            barFillRect.offsetMin = Vector2.zero;
            barFillRect.offsetMax = Vector2.zero;
            Image barFill = barFillObject.AddComponent<Image>();
            barFill.color = new Color(0.2f, 0.95f, 0.65f, 1f);
            barFill.type = Image.Type.Filled;
            barFill.fillMethod = Image.FillMethod.Horizontal;
            barFill.fillAmount = 0f;

            GameHud hud = hudObject.AddComponent<GameHud>();
            hud.Bind(levelText, xpText, barFill);
            return hud;
        }

        private static AbilityHud EnsureAbilityHud(Canvas canvas)
        {
            AbilityHud existing = canvas.GetComponentInChildren<AbilityHud>(true);
            if (existing != null)
            {
                existing.Build(canvas);
                return existing;
            }

            var hudObject = new GameObject("AbilityHud");
            Undo.RegisterCreatedObjectUndo(hudObject, "Create AbilityHud");
            hudObject.transform.SetParent(canvas.transform, false);
            RectTransform hudRect = hudObject.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            AbilityHud abilityHud = hudObject.AddComponent<AbilityHud>();
            abilityHud.Build(canvas);
            return abilityHud;
        }

        private static WeaponLoadoutUI EnsureWeaponLoadoutUi(Canvas canvas)
        {
            WeaponLoadoutUI existing = canvas.GetComponentInChildren<WeaponLoadoutUI>(true);
            if (existing != null)
            {
                existing.Build(canvas);
                return existing;
            }

            var hudObject = new GameObject("WeaponLoadoutUI");
            Undo.RegisterCreatedObjectUndo(hudObject, "Create WeaponLoadoutUI");
            hudObject.transform.SetParent(canvas.transform, false);
            RectTransform hudRect = hudObject.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            WeaponLoadoutUI loadoutUi = hudObject.AddComponent<WeaponLoadoutUI>();
            loadoutUi.Build(canvas);
            return loadoutUi;
        }

        private static LevelUpUI EnsureLevelUpUi(Canvas canvas)
        {
            LevelUpUI existing = canvas.GetComponentInChildren<LevelUpUI>(true);
            if (existing != null)
            {
                SerializedObject serializedUi = new SerializedObject(existing);
                serializedUi.FindProperty("targetCanvas").objectReferenceValue = canvas;
                serializedUi.ApplyModifiedPropertiesWithoutUndo();
                existing.EnsureUiBuilt();
                existing.gameObject.SetActive(true);
                Transform panel = existing.transform.Find("LevelUpPanel");
                if (panel != null)
                {
                    panel.gameObject.SetActive(false);
                }

                return existing;
            }

            var uiObject = new GameObject("LevelUpUI");
            Undo.RegisterCreatedObjectUndo(uiObject, "Create LevelUpUI");
            uiObject.transform.SetParent(canvas.transform, false);
            RectTransform uiRect = uiObject.AddComponent<RectTransform>();
            uiRect.anchorMin = Vector2.zero;
            uiRect.anchorMax = Vector2.one;
            uiRect.offsetMin = Vector2.zero;
            uiRect.offsetMax = Vector2.zero;

            LevelUpUI levelUpUi = uiObject.AddComponent<LevelUpUI>();
            SerializedObject serialized = new SerializedObject(levelUpUi);
            serialized.FindProperty("targetCanvas").objectReferenceValue = canvas;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            levelUpUi.EnsureUiBuilt();

            Transform createdPanel = uiObject.transform.Find("LevelUpPanel");
            if (createdPanel != null)
            {
                createdPanel.gameObject.SetActive(false);
            }

            return levelUpUi;
        }

        private static void EnsureGameOverUi(Canvas canvas)
        {
            if (canvas.GetComponentInChildren<GameOverUI>(true) != null)
            {
                return;
            }

            var uiObject = new GameObject("GameOverUI");
            Undo.RegisterCreatedObjectUndo(uiObject, "Create GameOverUI");
            uiObject.transform.SetParent(canvas.transform, false);
            RectTransform uiRect = uiObject.AddComponent<RectTransform>();
            uiRect.anchorMin = Vector2.zero;
            uiRect.anchorMax = Vector2.one;
            uiRect.offsetMin = Vector2.zero;
            uiRect.offsetMax = Vector2.zero;
            uiObject.AddComponent<GameOverUI>();
        }

        private static void EnsureScreenFlash(Canvas canvas)
        {
            if (Object.FindFirstObjectByType<ScreenFlash>() != null)
            {
                return;
            }

            var flashObject = new GameObject("ScreenFlash");
            Undo.RegisterCreatedObjectUndo(flashObject, "Create ScreenFlash");
            flashObject.transform.SetParent(canvas.transform, false);
            flashObject.AddComponent<ScreenFlash>();
        }

        private static void LinkUpgradeCards(LevelUpUI levelUpUi)
        {
            if (levelUpUi == null)
            {
                return;
            }

            ArenaBootstrap bootstrap = Object.FindFirstObjectByType<ArenaBootstrap>();
            if (bootstrap == null)
            {
                Debug.LogWarning("No ArenaBootstrap found. Upgrade cards were not linked to LevelUpUI.");
                return;
            }

            SerializedObject serializedBootstrap = new SerializedObject(bootstrap);
            SerializedProperty cardsProperty = serializedBootstrap.FindProperty("upgradeCards");
            if (cardsProperty == null || !cardsProperty.isArray || cardsProperty.arraySize == 0)
            {
                bootstrap.LinkReferences(force: true);
                serializedBootstrap.Update();
                cardsProperty = serializedBootstrap.FindProperty("upgradeCards");
            }

            var cards = new UpgradeCard[cardsProperty.arraySize];
            for (int i = 0; i < cardsProperty.arraySize; i++)
            {
                cards[i] = cardsProperty.GetArrayElementAtIndex(i).objectReferenceValue as UpgradeCard;
            }

            levelUpUi.Configure(cards, Object.FindFirstObjectByType<Canvas>());
            EditorUtility.SetDirty(levelUpUi);
        }
    }
}
#endif
