using UnityEngine;

namespace Core
{
    public class PlayerModel
    {
        private const float PLAYER_RADIUS = 0.5f;
        private const float ROTATION_SPEED = 180f;
        private const float ACCELERATION = 8f;
        private const float MAXIMUM_SPEED = 12f;
        private const float FRICTION = 1.5f;
        private const float MAXIMUM_LASER_COOLDOWN = 5f;
        private const int MAXIMUM_LASER_CHARGES = 3;
        private const float BULLET_SPAWN_DISTANCE = 0.5f;
        private const float BULLET_SPEED = 18f;
        private const float FULL_ROTATION_DEGREES = 360f;

        private readonly WorldBounds _worldBounds;

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public float Radius { get; }
        public float Angle { get; private set; }

        public Vector2 Forward =>
            new Vector2(
                Mathf.Cos(Angle * Mathf.Deg2Rad),
                Mathf.Sin(Angle * Mathf.Deg2Rad));

        public int Score { get; private set; }
        public int LaserCharges { get; private set; }
        public float LaserCooldown { get; private set; }

        public PlayerModel(Vector2 startPosition, WorldBounds worldBounds)
        {
            Position = startPosition;
            Velocity = Vector2.zero;
            Radius = PLAYER_RADIUS;
            LaserCharges = MAXIMUM_LASER_CHARGES;

            _worldBounds = worldBounds;
        }

        public void Rotate(float direction, float deltaTime)
        {
            Angle += direction * ROTATION_SPEED * deltaTime;

            if (Angle < 0f)
            {
                Angle += FULL_ROTATION_DEGREES;
            }

            if (Angle >= FULL_ROTATION_DEGREES)
            {
                Angle -= FULL_ROTATION_DEGREES;
            }
        }

        public void Thrust(float deltaTime)
        {
            Velocity += Forward * ACCELERATION * deltaTime;

            if (Velocity.sqrMagnitude > MAXIMUM_SPEED * MAXIMUM_SPEED)
            {
                Velocity = Velocity.normalized * MAXIMUM_SPEED;
            }
        }

        public void Update(float deltaTime)
        {
            Position += Velocity * deltaTime;
            Velocity -= Velocity * FRICTION * deltaTime;

            Position = _worldBounds.Wrap(Position);
            RechargeLaser(deltaTime);
        }

        public BulletModel Shoot()
        {
            Vector2 forward = Forward;
            Vector2 spawnPosition = Position + forward * BULLET_SPAWN_DISTANCE;

            return new BulletModel(spawnPosition, forward, BULLET_SPEED);
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public bool UseLaser()
        {
            if (LaserCharges <= 0)
            {
                return false;
            }

            LaserCharges--;
            return true;
        }

        private void RechargeLaser(float deltaTime)
        {
            if (LaserCharges >= MAXIMUM_LASER_CHARGES)
            {
                return;
            }

            LaserCooldown += deltaTime;

            if (LaserCooldown >= MAXIMUM_LASER_COOLDOWN)
            {
                LaserCharges++;
                LaserCooldown = 0f;
            }
        }
    }
}
