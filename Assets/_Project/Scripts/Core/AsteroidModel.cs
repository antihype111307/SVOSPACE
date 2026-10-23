using UnityEngine;

namespace Core
{
    public class AsteroidModel
    {
        private const float LARGE_ASTEROID_RADIUS = 0.8f;
        private const float MEDIUM_ASTEROID_RADIUS = 0.5f;
        private const float SMALL_ASTEROID_RADIUS = 0.3f;

        private readonly WorldBounds _worldBounds;

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public AsteroidSize Size { get; }
        public float Radius { get; }
        public bool IsAlive { get; private set; }

        public AsteroidModel(
            Vector2 position,
            Vector2 velocity,
            AsteroidSize size,
            WorldBounds worldBounds)
        {
            Position = position;
            Velocity = velocity;
            Size = size;
            Radius = GetRadius(size);
            IsAlive = true;

            _worldBounds = worldBounds;
        }

        public void Update(float deltaTime)
        {
            if (!IsAlive)
            {
                return;
            }

            Position = _worldBounds.Wrap(Position + Velocity * deltaTime);
        }

        public void Destroy()
        {
            IsAlive = false;
        }

        private float GetRadius(AsteroidSize size)
        {
            return size switch
            {
                AsteroidSize.Large => LARGE_ASTEROID_RADIUS,
                AsteroidSize.Medium => MEDIUM_ASTEROID_RADIUS,
                AsteroidSize.Small => SMALL_ASTEROID_RADIUS,
                _ => MEDIUM_ASTEROID_RADIUS
            };
        }
    }
}
