#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NeonSurvivor.Editor
{
    [CustomEditor(typeof(ArenaBootstrap))]
    public class ArenaBootstrapEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Missing Prefabs & Configs"))
            {
                NeonSurvivorAssetSetup.CreateMissingAssets();
            }

            if (GUILayout.Button("Link All References"))
            {
                LinkTargets(force: true);
            }

            if (GUILayout.Button("Setup Arena Scene UI"))
            {
                ArenaSceneUiSetup.SetupArenaSceneUi();
            }
        }

        [MenuItem("Neon Survivor/Link Arena Bootstrap References")]
        private static void LinkFromMenu()
        {
            LinkTargets(force: true);
        }

        private static void LinkTargets(bool force)
        {
            ArenaBootstrap[] bootstraps = Object.FindObjectsByType<ArenaBootstrap>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            if (bootstraps.Length == 0)
            {
                Debug.LogWarning("No ArenaBootstrap component found in the open scenes.");
                return;
            }

            int linkedCount = 0;
            foreach (ArenaBootstrap bootstrap in bootstraps)
            {
                if (bootstrap.LinkReferences(force))
                {
                    linkedCount++;
                    EditorUtility.SetDirty(bootstrap);

                    if (bootstrap.gameObject.scene.IsValid())
                    {
                        EditorSceneManager.MarkSceneDirty(bootstrap.gameObject.scene);
                    }
                }
            }

            Debug.Log($"Linked Arena Bootstrap references on {linkedCount} object(s). Save the scene to keep changes.");
        }
    }
}
#endif
