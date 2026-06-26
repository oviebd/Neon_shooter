using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    [CreateAssetMenu(
        fileName = "SpawnConfig",
        menuName = "Neon Survivor/Spawn Config")]
    public class SpawnConfig : ScriptableObject
    {
        [Header("Difficulty Scaling")]
        [SerializeField] private float healthScalePerMinute = 0.15f;
        [SerializeField] private float damageScalePerMinute = 0.1f;
        [SerializeField] private float scaleTimeDivisor = 60f;

        [Header("Spawn Placement")]
        [SerializeField] private float spawnPadding = 1.5f;
        [SerializeField] private int maxConcurrentEnemies = 80;

        [Header("Wave Stages")]
        [SerializeField] private List<WaveStage> stages = new()
        {
            new WaveStage
            {
                timeThreshold = 0f,
                spawnInterval = 2.5f,
                enemyWeights = new List<EnemyWeight>
                {
                    new() { enemyType = EnemyType.Chaser, weight = 1f }
                }
            },
            new WaveStage
            {
                timeThreshold = 60f,
                spawnInterval = 2f,
                enemyWeights = new List<EnemyWeight>
                {
                    new() { enemyType = EnemyType.Chaser, weight = 0.7f },
                    new() { enemyType = EnemyType.Shooter, weight = 0.3f }
                }
            },
            new WaveStage
            {
                timeThreshold = 120f,
                spawnInterval = 1.5f,
                spawnIntervalDecayPerSecond = 0.005f,
                minSpawnInterval = 0.5f,
                enemyWeights = new List<EnemyWeight>
                {
                    new() { enemyType = EnemyType.Chaser, weight = 0.5f },
                    new() { enemyType = EnemyType.Shooter, weight = 0.5f }
                }
            }
        };

        public float SpawnPadding => spawnPadding;
        public int MaxConcurrentEnemies => maxConcurrentEnemies;
        public IReadOnlyList<WaveStage> Stages => stages;

        public float GetHealthMultiplier(float elapsedSeconds)
        {
            return 1f + (elapsedSeconds / Mathf.Max(scaleTimeDivisor, 0.01f)) * healthScalePerMinute;
        }

        public float GetDamageMultiplier(float elapsedSeconds)
        {
            return 1f + (elapsedSeconds / Mathf.Max(scaleTimeDivisor, 0.01f)) * damageScalePerMinute;
        }

        public WaveStage GetStageForTime(float elapsedSeconds)
        {
            if (stages == null || stages.Count == 0)
            {
                return null;
            }

            WaveStage current = stages[0];
            for (int i = 0; i < stages.Count; i++)
            {
                if (elapsedSeconds >= stages[i].timeThreshold)
                {
                    current = stages[i];
                }
            }

            return current;
        }

        public float GetSpawnInterval(float elapsedSeconds)
        {
            WaveStage stage = GetStageForTime(elapsedSeconds);
            if (stage == null)
            {
                return 2f;
            }

            float interval = stage.spawnInterval;
            if (stage.spawnIntervalDecayPerSecond > 0f)
            {
                float stageElapsed = elapsedSeconds - stage.timeThreshold;
                interval -= stageElapsed * stage.spawnIntervalDecayPerSecond;
            }

            return Mathf.Max(stage.minSpawnInterval, interval);
        }
    }

    [Serializable]
    public class WaveStage
    {
        public float timeThreshold;
        public float spawnInterval = 2f;
        public float spawnIntervalDecayPerSecond;
        public float minSpawnInterval = 0.3f;
        public List<EnemyWeight> enemyWeights = new();
    }

    [Serializable]
    public class EnemyWeight
    {
        public EnemyType enemyType;
        public float weight = 1f;
    }
}
