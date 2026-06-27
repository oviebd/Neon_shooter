#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NeonSurvivor.Editor
{
    public static class MainMenuSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";
        private const string TemplateScenePath = "Assets/Scenes/SampleScene.unity";

        [MenuItem("Neon Survivor/Create Main Menu Scene")]
        public static void CreateMainMenuScene()
        {
            EnsureScenesFolder();
            EnsureSceneAssetExists();
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            ClearScene(scene);
            BuildSceneContents();

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                Debug.LogError($"Failed to save Main Menu scene to {ScenePath}.");
                return;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AddSceneToBuildSettings(ScenePath, insertAtIndex: 0);

            SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (sceneAsset != null)
            {
                EditorGUIUtility.PingObject(sceneAsset);
                Selection.activeObject = sceneAsset;
            }

            Debug.Log($"Main Menu scene ready at {ScenePath} (visible under Assets/Scenes).");
        }

        private static void EnsureSceneAssetExists()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                return;
            }

            if (File.Exists(ScenePath))
            {
                // File exists on disk but Unity never imported it — remove orphans first.
                AssetDatabase.DeleteAsset(ScenePath);
                AssetDatabase.Refresh();
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) == null)
            {
                Debug.LogError($"Template scene missing: {TemplateScenePath}");
                return;
            }

            if (!AssetDatabase.CopyAsset(TemplateScenePath, ScenePath))
            {
                Debug.LogError($"AssetDatabase.CopyAsset failed for {ScenePath}.");
                return;
            }

            AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.Refresh();
        }

        private static void ClearScene(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                Object.DestroyImmediate(roots[i]);
            }
        }

        private static void BuildSceneContents()
        {
            var cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.06f, 0.12f, 1f);
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();

            var gameManagerObject = new GameObject("GameManager");
            gameManagerObject.AddComponent<GameManager>();

            var highScoreObject = new GameObject("HighScoreManager");
            highScoreObject.AddComponent<HighScoreManager>();

            var canvasObject = new GameObject("Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            canvasObject.AddComponent<GraphicRaycaster>();
            canvasObject.AddComponent<MainMenuUI>();

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            if (canvasRect != null)
            {
                canvasRect.localScale = Vector3.one;
            }

            var settingsUiObject = new GameObject("SettingsUI");
            settingsUiObject.transform.SetParent(canvasObject.transform, false);
            settingsUiObject.AddComponent<SettingsUI>();

            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        private static void EnsureScenesFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }
        }

        private static void AddSceneToBuildSettings(string scenePath, int insertAtIndex)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes);

            for (int i = scenes.Count - 1; i >= 0; i--)
            {
                if (scenes[i].path == scenePath)
                {
                    scenes.RemoveAt(i);
                }
            }

            scenes.Insert(insertAtIndex, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif
