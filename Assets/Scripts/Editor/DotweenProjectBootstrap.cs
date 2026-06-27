#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
#endif
using UnityEngine;

namespace NeonSurvivor.Editor
{
    public static class DotweenProjectBootstrap
    {
        private const string DotweenDefine = "DOTWEEN";
        private const string SettingsAssetPath = "Assets/Resources/DOTweenSettings.asset";

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void EnsureDotweenConfigured()
        {
            EnsureDefineSymbol();
            EnsureSettingsAsset();
        }

        private static void EnsureDefineSymbol()
        {
            BuildTargetGroup[] groups =
            {
                BuildTargetGroup.Standalone,
                BuildTargetGroup.Android,
                BuildTargetGroup.iOS,
                BuildTargetGroup.WebGL
            };

            foreach (BuildTargetGroup group in groups)
            {
                if (group == BuildTargetGroup.Unknown)
                {
                    continue;
                }

                NamedBuildTarget namedTarget = NamedBuildTarget.FromBuildTargetGroup(group);
                string defines = PlayerSettings.GetScriptingDefineSymbols(namedTarget);
                if (defines.Contains(DotweenDefine))
                {
                    continue;
                }

                defines = string.IsNullOrEmpty(defines) ? DotweenDefine : $"{defines};{DotweenDefine}";
                PlayerSettings.SetScriptingDefineSymbols(namedTarget, defines);
            }
        }

        private static void EnsureSettingsAsset()
        {
            if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsAssetPath) != null)
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }
        }
#endif
    }
}
