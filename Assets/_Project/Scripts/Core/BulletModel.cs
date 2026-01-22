using UnityEngine;

namespace Core
{
    public class BulletModel
    {
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool IsAlive { get; private set; }

        private float lifetime;
        private float maxLifetime = 2f;
        public float Radius => 0.1f;


        public BulletModel(Vector2 position, Vector2 direction, float speed)
        {
            Position = position;
            Velocity = direction.normalized * speed;
            IsAlive = true;
            lifetime = 0f;
        }

        public void Update(float deltaTime)
        {
            if (!IsAlive)
                return;

            Position += Velocity * deltaTime;
            lifetime += deltaTime;

            if (lifetime >= maxLifetime)
                IsAlive = false;
        }
        
        public void Kill()
        {
            IsAlive = false;
        }

    }
}
