using UnityEngine;

namespace NeonSurvivor
{
    [CreateAssetMenu(
        fileName = "EnemyTypeConfig",
        menuName = "Neon Survivor/Enemy Type Config")]
    public class EnemyTypeConfig : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private EnemyType enemyType = EnemyType.Chaser;
        [SerializeField] private GameObject prefab;
        [SerializeField] private Color spriteTint = Color.white;

        [Header("Combat")]
        [SerializeField] private float baseHealth = 30f;
        [SerializeField] private float baseContactDamage = 10f;
        [SerializeField] private int xpDrop = 1;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private float scaleMultiplier = 1f;

        [Header("Swarmling Cluster")]
        [SerializeField] private bool spawnsInCluster;
        [SerializeField] private int clusterMinCount = 4;
        [SerializeField] private int clusterMaxCount = 6;
        [SerializeField] private float clusterSpreadRadius = 0.35f;

        [Header("Shooter")]
        [SerializeField] private float stopRange = 5.5f;
        [SerializeField] private float shootInterval = 2f;
        [SerializeField] private float projectileSpeed = 4f;
        [SerializeField] private float projectileDamage = 8f;

        public EnemyType Type => enemyType;
        public GameObject Prefab => prefab;
        public Color SpriteTint => spriteTint;
        public bool SpawnsInCluster => spawnsInCluster;
        public int ClusterMinCount => clusterMinCount;
        public int ClusterMaxCount => clusterMaxCount;
        public float ClusterSpreadRadius => clusterSpreadRadius;

        public EnemyRuntimeStats GetRuntimeStats(SpawnConfig spawnConfig, float elapsedSeconds)
        {
            float healthMultiplier = spawnConfig.GetHealthMultiplier(elapsedSeconds);
            float damageMultiplier = spawnConfig.GetDamageMultiplier(elapsedSeconds);

            return new EnemyRuntimeStats
            {
                MaxHealth = baseHealth * healthMultiplier,
                ContactDamage = baseContactDamage * damageMultiplier,
                MoveSpeed = moveSpeed,
                StopRange = stopRange,
                ShootInterval = shootInterval,
                ProjectileSpeed = projectileSpeed,
                ProjectileDamage = projectileDamage * damageMultiplier,
                XpValue = xpDrop,
                ScaleMultiplier = scaleMultiplier
            };
        }
    }
}
