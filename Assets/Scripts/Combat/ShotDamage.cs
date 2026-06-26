namespace NeonSurvivor
{
    public readonly struct ShotDamage
    {
        public float Amount { get; }
        public bool IsCrit { get; }

        public ShotDamage(float amount, bool isCrit)
        {
            Amount = amount;
            IsCrit = isCrit;
        }
    }
}
