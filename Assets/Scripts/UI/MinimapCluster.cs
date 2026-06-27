using UnityEngine;

namespace NeonSurvivor
{
    public readonly struct MinimapCluster
    {
        public readonly Vector2 AvgPosition;
        public readonly int DensityTier;
        public readonly float MaxThreatScore;
        public readonly bool IsElite;

        public MinimapCluster(Vector2 avgPosition, int densityTier, float maxThreatScore, bool isElite)
        {
            AvgPosition = avgPosition;
            DensityTier = densityTier;
            MaxThreatScore = maxThreatScore;
            IsElite = isElite;
        }
    }
}
