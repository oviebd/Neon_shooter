namespace NeonSurvivor
{
    public interface IPooledObject
    {
        void OnSpawnedFromPool();
        void OnReturnedToPool();
    }
}
