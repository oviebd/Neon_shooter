using UnityEngine;

namespace NeonSurvivor
{
    public class EnemyTracker : MonoBehaviour
    {
        private void OnEnable()
        {
            Register();
        }

        private void Start()
        {
            Register();
        }

        private void OnDisable()
        {
            EnemyManager.Instance?.Unregister(transform);
        }

        private void Register()
        {
            EnemyManager.Instance?.Register(transform);
        }
    }
}
