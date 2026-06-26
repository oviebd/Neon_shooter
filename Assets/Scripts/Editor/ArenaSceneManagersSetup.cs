#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NeonSurvivor.Editor
{
    public static class ArenaSceneManagersSetup
    {
        private const string KillBurstTexturePath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/spark_02.png";
        private const string EliteKillBurstTexturePath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/star_03.png";

        private const string GunfireClipPath =
            "Assets/Sounds/kenney_digital-audio/Audio/laser4.ogg";
        private const string EnemyHitClipPath =
            "Assets/Sounds/kenney_sci-fi-sounds/Audio/impactMetal_002.ogg";
        private const string EnemyDeathClipPath =
            "Assets/Sounds/kenney_sci-fi-sounds/Audio/explosionCrunch_000.ogg";
        private const string EliteDeathClipPath =
            "Assets/Sounds/kenney_sci-fi-sounds/Audio/lowFrequency_explosion_001.ogg";
        private const string LevelUpClipPath =
            "Assets/Sounds/kenney_digital-audio/Audio/powerUp3.ogg";
        private const string DashClipPath =
            "Assets/Sounds/kenney_digital-audio/Audio/phaseJump1.ogg";
        private const string LowHpWarningClipPath =
            "Assets/Sounds/kenney_sci-fi-sounds/Audio/computerNoise_001.ogg";
        private const string UiClickClipPath =
            "Assets/Sounds/kenney_interface-sounds/Audio/click_001.ogg";

        [MenuItem("Neon Survivor/Setup Arena Scene Managers")]
        public static void SetupArenaSceneManagers()
        {
            int created = 0;
            created += EnsureComponent<ArenaBootstrap>("ArenaBootstrap");
            created += EnsureComponent<GameManager>("GameManager");
            created += EnsureComponent<HighScoreManager>("HighScoreManager");
            created += EnsureComponent<AudioManager>("AudioManager");
            created += EnsureComponent<HapticsManager>("HapticsManager");
            created += EnsureComponent<VfxManager>("VfxManager");
            created += EnsureComponent<DamageNumberManager>("DamageNumberManager");
            created += EnsureComponent<HitStopManager>("HitStopManager");
            created += EnsureComponent<SurvivalTimer>("SurvivalTimer");
            created += EnsureCameraComponents();

            ArenaBootstrap bootstrap = Object.FindFirstObjectByType<ArenaBootstrap>();
            if (bootstrap != null)
            {
                bootstrap.LinkReferences(force: false);
                EditorUtility.SetDirty(bootstrap);
            }

            VfxManager vfxManager = Object.FindFirstObjectByType<VfxManager>();
            if (vfxManager != null)
            {
                Texture2D killTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(KillBurstTexturePath);
                Texture2D eliteTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(EliteKillBurstTexturePath);
                vfxManager.ConfigureTextures(killTexture, eliteTexture);
                EditorUtility.SetDirty(vfxManager);
            }

            if (LinkAudioClips())
            {
                created++;
            }

            EditorSceneManager.MarkSceneDirty(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene());

            Debug.Log(
                $"Arena scene managers setup complete. Created {created} object(s). " +
                "Default Kenney SFX clips were linked on AudioManager. Save the scene.");
        }

        [MenuItem("Neon Survivor/Assign Default SFX Clips")]
        public static void AssignDefaultSfxClips()
        {
            if (LinkAudioClips())
            {
                EditorSceneManager.MarkSceneDirty(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                Debug.Log("Default Kenney SFX clips assigned to AudioManager. Save the scene.");
                return;
            }

            Debug.LogWarning("No AudioManager found in the open scene.");
        }

        private static bool LinkAudioClips()
        {
            AudioManager audioManager = Object.FindFirstObjectByType<AudioManager>();
            if (audioManager == null)
            {
                return false;
            }

            SerializedObject serialized = new SerializedObject(audioManager);
            AssignClip(serialized, "gunfireClip", GunfireClipPath);
            AssignClip(serialized, "enemyHitClip", EnemyHitClipPath);
            AssignClip(serialized, "enemyDeathClip", EnemyDeathClipPath);
            AssignClip(serialized, "eliteDeathClip", EliteDeathClipPath);
            AssignClip(serialized, "levelUpClip", LevelUpClipPath);
            AssignClip(serialized, "dashClip", DashClipPath);
            AssignClip(serialized, "lowHpWarningClip", LowHpWarningClipPath);
            AssignClip(serialized, "uiClickClip", UiClickClipPath);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(audioManager);
            return true;
        }

        private static void AssignClip(SerializedObject serialized, string propertyName, string assetPath)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
            if (clip == null)
            {
                Debug.LogWarning($"Could not load SFX at {assetPath}");
                return;
            }

            serialized.FindProperty(propertyName).objectReferenceValue = clip;
        }

        private static int EnsureComponent<T>(string objectName) where T : Component
        {
            T existing = Object.FindFirstObjectByType<T>();
            if (existing != null)
            {
                return 0;
            }

            var managerObject = new GameObject(objectName);
            managerObject.AddComponent<T>();
            Undo.RegisterCreatedObjectUndo(managerObject, $"Create {objectName}");
            return 1;
        }

        private static int EnsureCameraComponents()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogWarning("No Main Camera found — ScreenShake and CameraPunchZoom were not added.");
                return 0;
            }

            int created = 0;

            if (mainCamera.GetComponent<ScreenShake>() == null)
            {
                Undo.AddComponent<ScreenShake>(mainCamera.gameObject);
                created++;
            }

            if (mainCamera.GetComponent<CameraPunchZoom>() == null)
            {
                Undo.AddComponent<CameraPunchZoom>(mainCamera.gameObject);
                created++;
            }

            return created;
        }
    }
}
#endif
