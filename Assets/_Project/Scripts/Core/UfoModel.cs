using UnityEngine;

namespace Core
{
    public class UfoModel
    {
        private const float UFO_SPEED = 3f;
        private const float UFO_RADIUS = 0.6f;
        private const int MAXIMUM_HEALTH = 3;

        private readonly WorldBounds _worldBounds;

        private int _health;

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public float Radius { get; }
        public bool IsAlive { get; private set; }

        public UfoModel(Vector2 startPosition, WorldBounds worldBounds)
        {
            Position = startPosition;
            Velocity = Vector2.zero;
            Radius = UFO_RADIUS;
            IsAlive = true;

            _worldBounds = worldBounds;
            _health = MAXIMUM_HEALTH;
        }

        public void Update(float deltaTime, Vector2 playerPosition)
        {
            if (!IsAlive)
            {
                return;
            }

            Vector2 direction = playerPosition - Position;

            if (direction.sqrMagnitude > 0f)
            {
                Velocity = direction.normalized * UFO_SPEED;
            }
            else
            {
                Velocity = Vector2.zero;
            }

            Position = _worldBounds.Wrap(Position + Velocity * deltaTime);
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive || damage <= 0)
            {
                return;
            }

            _health -= damage;

            if (_health <= 0)
            {
                Destroy();
            }
        }

        public void Destroy()
        {
            IsAlive = false;
            Velocity = Vector2.zero;
        }

        public void Kill()
        {
            Destroy();
        }
    }
}
