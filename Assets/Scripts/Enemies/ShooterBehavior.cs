using UnityEngine;

namespace NeonSurvivor
{
    public class ShooterBehavior : EnemyBehavior
    {
        [SerializeField] private Transform firePoint;

        private ObjectPool _projectilePool;
        private float _moveSpeed;
        private float _stopRange;
        private float _shootInterval;
        private float _projectileSpeed;
        private float _projectileDamage;
        private float _shootCooldown;

        public void SetProjectilePool(ObjectPool projectilePool)
        {
            _projectilePool = projectilePool;
        }

        public override void Initialize(Enemy host, Transform player, EnemyRuntimeStats stats)
        {
            base.Initialize(host, player, stats);
            _moveSpeed = stats.MoveSpeed;
            _stopRange = stats.StopRange;
            _shootInterval = stats.ShootInterval;
            _projectileSpeed = stats.ProjectileSpeed;
            _projectileDamage = stats.ProjectileDamage;
            _shootCooldown = _shootInterval * 0.5f;

            if (firePoint == null)
            {
                firePoint = Host.transform;
            }
        }

        private void Update()
        {
            if (!enabled || Player == null)
            {
                return;
            }

            _shootCooldown -= Time.deltaTime;
            if (_shootCooldown > 0f)
            {
                return;
            }

            float sqrDistance = ((Vector2)Player.position - (Vector2)Host.transform.position).sqrMagnitude;
            if (sqrDistance > _stopRange * _stopRange)
            {
                return;
            }

            if (TryFire())
            {
                _shootCooldown = _shootInterval;
            }
        }

        public override void TickMovement()
        {
            if (Player == null || Body == null)
            {
                return;
            }

            Vector2 toPlayer = (Vector2)Player.position - (Vector2)Host.transform.position;
            float sqrDistance = toPlayer.sqrMagnitude;
            float stopRangeSqr = _stopRange * _stopRange;

            if (sqrDistance <= stopRangeSqr)
            {
                Body.linearVelocity = Vector2.zero;
                return;
            }

            Body.linearVelocity = toPlayer.normalized * _moveSpeed;
        }

        private bool TryFire()
        {
            if (_projectilePool == null)
            {
                return false;
            }

            EnemyProjectile projectile = _projectilePool.Get<EnemyProjectile>();
            if (projectile == null)
            {
                return false;
            }

            Vector2 direction = DirectionToPlayer();
            projectile.transform.SetParent(null, true);
            projectile.transform.position = firePoint.position;
            projectile.Launch(direction, _projectileDamage, _projectileSpeed, _projectilePool);
            return true;
        }
    }
}
