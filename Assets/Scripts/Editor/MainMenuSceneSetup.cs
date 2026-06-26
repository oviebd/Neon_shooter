#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor.Editor
{
    public static class MainMenuSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";

        [MenuItem("Neon Survivor/Create Main Menu Scene")]
        public static void CreateMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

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

            var settingsUiObject = new GameObject("SettingsUI");
            settingsUiObject.transform.SetParent(canvasObject.transform, false);
            settingsUiObject.AddComponent<SettingsUI>();

            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            EnsureScenesFolder();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath, insertAtIndex: 0);

            Debug.Log($"Main Menu scene created at {ScenePath} and added to Build Settings at index 0.");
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
