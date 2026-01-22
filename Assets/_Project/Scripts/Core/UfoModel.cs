using UnityEngine;

namespace Core
{
    public class UfoModel
    {
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool IsAlive { get; private set; }

        public float Radius => 0.6f;

        private float worldWidth;
        private float worldHeight;

        private float speed = 3f;

        private int hp; // здоровье для пуль
        private int maxHp = 3;

        public UfoModel(Vector2 startPos, float worldWidth, float worldHeight)
        {
            Position = startPos;
            Velocity = Vector2.zero;
            IsAlive = true;

            this.worldWidth = worldWidth;
            this.worldHeight = worldHeight;

            hp = maxHp;
        }

        // Простое преследование игрока
        public void Update(float dt, Vector2 playerPos)
        {
            if (!IsAlive) return;

            Vector2 direction = (playerPos - Position).normalized;
            Velocity = direction * speed;

            Position += Velocity * dt;
            WrapPosition();
        }

        private void WrapPosition()
        {
            Vector2 pos = Position;

            if (pos.x > worldWidth / 2f) pos.x = -worldWidth / 2f;
            else if (pos.x < -worldWidth / 2f) pos.x = worldWidth / 2f;

            if (pos.y > worldHeight / 2f) pos.y = -worldHeight / 2f;
            else if (pos.y < -worldHeight / 2f) pos.y = worldHeight / 2f;

            Position = pos;
        }

        public void TakeDamage(int damage)
        {
            hp -= damage;
            if (hp <= 0)
                Destroy();
        }

        public void Destroy()
        {
            IsAlive = false;
        }

        // Метод для мгновенной смерти (например, лазером)
        public void Kill()
        {
            Destroy();
        }
    }
}
