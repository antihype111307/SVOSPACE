using UnityEngine;

namespace Core
{
    public class BulletModel
    {
        private const float BULLET_RADIUS = 0.1f;
        private const float MAXIMUM_LIFETIME = 2f;

        private float _lifetime;

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public float Radius { get; }
        public bool IsAlive { get; private set; }

        public BulletModel(Vector2 position, Vector2 direction, float speed)
        {
            Position = position;
            Velocity = direction.normalized * speed;
            Radius = BULLET_RADIUS;
            IsAlive = true;
        }

        public void Update(float deltaTime)
        {
            if (!IsAlive)
            {
                return;
            }

            Position += Velocity * deltaTime;
            _lifetime += deltaTime;

            if (_lifetime >= MAXIMUM_LIFETIME)
            {
                Kill();
            }
        }

        public void Kill()
        {
            IsAlive = false;
        }
    }
}
