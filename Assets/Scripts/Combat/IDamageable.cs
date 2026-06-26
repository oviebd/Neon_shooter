namespace NeonSurvivor
{
    public interface IDamageable
    {
        void TakeDamage(float damage, bool isCrit = false);
    }
}
