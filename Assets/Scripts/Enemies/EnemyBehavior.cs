using UnityEngine;

namespace NeonSurvivor
{
    public abstract class EnemyBehavior : MonoBehaviour
    {
        protected Enemy Host { get; private set; }
        protected Transform Player { get; private set; }
        protected Rigidbody2D Body { get; private set; }

        public virtual void Initialize(Enemy host, Transform player, EnemyRuntimeStats stats)
        {
            Host = host;
            Player = player;
            Body = host.Body;
        }

        public abstract void TickMovement();

        protected Vector2 DirectionToPlayer()
        {
            if (Player == null)
            {
                return Vector2.zero;
            }

            return ((Vector2)Player.position - (Vector2)Host.transform.position).normalized;
        }
    }
}
