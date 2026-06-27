#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace NeonSurvivor.Editor
{
    public static class ThemeAndUpgradeSetup
    {
        private const string ThemeConfigPath = "Assets/Resources/Theme/ThemeConfig.asset";
        private const string HeaderFontPath = "Assets/Fonts/Orbitron-Bold.ttf";
        private const string BodyFontPath = "Assets/Fonts/Exo2-Regular.ttf";
        private const string UpgradesFolder = "Assets/Config/Upgrades";
        private const string IconsFolder = "Assets/Art/UI/Icons";

        [MenuItem("Neon Survivor/Setup Theme and Upgrade Icons")]
        public static void SetupThemeAndUpgradeIcons()
        {
            EnsureFolder("Assets/Resources");
            EnsureFolder("Assets/Resources/Theme");

            ThemeConfig theme = AssetDatabase.LoadAssetAtPath<ThemeConfig>(ThemeConfigPath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<ThemeConfig>();
                AssetDatabase.CreateAsset(theme, ThemeConfigPath);
            }

            SerializedObject serializedTheme = new SerializedObject(theme);
            serializedTheme.FindProperty("headerFont").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Font>(HeaderFontPath);
            serializedTheme.FindProperty("bodyFont").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Font>(BodyFontPath);
            serializedTheme.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(theme);

            AssignUpgradeIcons();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Theme config and upgrade card icons updated.");
        }

        private static void AssignUpgradeIcons()
        {
            AssignIcon("MoveSpeed.asset", "icon_swift_stride.png");
            AssignIcon("FireRate.asset", "icon_rapid_pulse.png");
            AssignIcon("Damage.asset", "icon_overcharge.png");
            AssignIcon("MaxHealth.asset", "icon_reinforced_core.png");
            AssignIcon("PickupRadius.asset", "icon_magnet_field.png");
            AssignIcon("CritChance.asset", "icon_lucky_shot.png");
            AssignIcon("IronSkin.asset", "icon_iron_skin.png");
            AssignIcon("UnlockShotgun.asset", "icon_shotgun.png");
            AssignIcon("UnlockOrbitBlades.asset", "icon_orbit_blades.png");
            AssignIcon("UnlockHomingMissiles.asset", "icon_homing_missiles.png");
            AssignIcon("UnlockChainLightning.asset", "icon_chain_lightning.png");
        }

        private static void AssignIcon(string assetName, string iconFileName)
        {
            string cardPath = $"{UpgradesFolder}/{assetName}";
            UpgradeCard card = AssetDatabase.LoadAssetAtPath<UpgradeCard>(cardPath);
            if (card == null)
            {
                Debug.LogWarning($"Missing upgrade card at {cardPath}");
                return;
            }

            Sprite icon = LoadSprite($"{IconsFolder}/{iconFileName}");
            if (icon == null)
            {
                Debug.LogWarning($"Missing icon sprite at {IconsFolder}/{iconFileName}");
                return;
            }

            SerializedObject serializedCard = new SerializedObject(card);
            serializedCard.FindProperty("icon").objectReferenceValue = icon;
            serializedCard.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(card);
        }

        private static Sprite LoadSprite(string assetPath)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            foreach (Object asset in assets)
            {
                if (asset is Sprite sprite)
                {
                    return sprite;
                }
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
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
    }
}
#endif
