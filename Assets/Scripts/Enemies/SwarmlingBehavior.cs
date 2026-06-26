using UnityEngine;

namespace NeonSurvivor
{
    public class SwarmlingBehavior : EnemyBehavior
    {
        private float _moveSpeed;

        public override void Initialize(Enemy host, Transform player, EnemyRuntimeStats stats)
        {
            base.Initialize(host, player, stats);
            _moveSpeed = stats.MoveSpeed;
        }

        public override void TickMovement()
        {
            if (Player == null || Body == null)
            {
                return;
            }

            Body.linearVelocity = DirectionToPlayer() * _moveSpeed;
        }
    }
}
