using UnityEngine;

namespace Core
{
    public class AsteroidModel
    {
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public AsteroidSize Size { get; private set; }
        public bool IsAlive { get; private set; }

        private float worldWidth;
        private float worldHeight;

        public float Radius
        {
            get
            {
                return Size switch
                {
                    AsteroidSize.Large => 0.8f,
                    AsteroidSize.Medium => 0.5f,
                    AsteroidSize.Small => 0.3f,
                    _ => 0.5f
                };
            }
        }

        public AsteroidModel(
            Vector2 position,
            Vector2 velocity,
            AsteroidSize size,
            float worldWidth,
            float worldHeight)
        {
            Position = position;
            Velocity = velocity;
            Size = size;
            IsAlive = true;

            this.worldWidth = worldWidth;
            this.worldHeight = worldHeight;
        }

        public void Update(float dt)
        {
            if (!IsAlive)
                return;

            Position += Velocity * dt;
            Wrap();
        }

        private void Wrap()
        {
            Vector2 pos = Position;

            if (pos.x > worldWidth / 2f) pos.x = -worldWidth / 2f;
            else if (pos.x < -worldWidth / 2f) pos.x = worldWidth / 2f;

            if (pos.y > worldHeight / 2f) pos.y = -worldHeight / 2f;
            else if (pos.y < -worldHeight / 2f) pos.y = worldHeight / 2f;

            Position = pos;
        }

        public void Destroy()
        {
            IsAlive = false;
        }
    }
}
