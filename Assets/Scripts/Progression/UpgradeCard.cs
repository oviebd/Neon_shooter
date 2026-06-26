using UnityEngine;

namespace NeonSurvivor
{
    [CreateAssetMenu(fileName = "UpgradeCard", menuName = "Neon Survivor/Upgrade Card")]
    public class UpgradeCard : ScriptableObject
    {
        [SerializeField] private string displayName = "Upgrade";
        [SerializeField] [TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private UpgradeEffectType effectType;
        [SerializeField] private float value;

        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public UpgradeEffectType EffectType => effectType;
        public float Value => value;

        public bool IsAvailable(PlayerStats stats)
        {
            if (stats == null)
            {
                return true;
            }

            return effectType switch
            {
                UpgradeEffectType.UnlockShotgun => stats.ShotgunLevel < Weapon.MaxLevel,
                UpgradeEffectType.UnlockOrbitBlades => stats.OrbitBladesLevel < Weapon.MaxLevel,
                UpgradeEffectType.UnlockHomingMissiles => !stats.HasHomingMissiles,
                UpgradeEffectType.UnlockChainLightning => !stats.HasChainLightning,
                _ => true
            };
        }
    }
}
