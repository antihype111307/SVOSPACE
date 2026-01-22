using UnityEngine;

namespace Core
{
    public class PlayerModel
    {
        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public float Radius => 0.5f;
        public float Angle { get; private set; }

        public Vector2 Forward =>
            new Vector2(Mathf.Cos(Angle * Mathf.Deg2Rad),
                        Mathf.Sin(Angle * Mathf.Deg2Rad));

        private float rotationSpeed = 180f;
        private float acceleration = 8f;
        private float maxSpeed = 12f;
        private float friction = 1.5f; 

        private float worldWidth;
        private float worldHeight;

        public int Score { get; private set; } = 0;

        public int LaserCharges { get; private set; } = 3;
        public float LaserCooldown { get; private set; } = 0f;
        private float maxLaserCooldown = 5f;
        private int maxLaserCharges = 3;

        public PlayerModel(Vector2 startPosition, float worldWidth, float worldHeight)
        {
            Position = startPosition;
            Velocity = Vector2.zero;
            this.worldWidth = worldWidth;
            this.worldHeight = worldHeight;
        }

        public void Rotate(float direction, float dt)
        {
            Angle += direction * rotationSpeed * dt;

            if (Angle < 0f) Angle += 360f;
            if (Angle >= 360f) Angle -= 360f;
        }

        public void Thrust(float deltaTime)
        {
            Vector2 forward = Forward;
            Velocity += forward * acceleration * deltaTime;

            // Ограничение максимальной скорости
            if (Velocity.magnitude > maxSpeed)
                Velocity = Velocity.normalized * maxSpeed;
        }

        public void Update(float deltaTime)
        {
            // перемещаем
            Position += Velocity * deltaTime;

            // применяем трение (скорость уменьшается постепенно)
            Velocity -= Velocity * friction * deltaTime;

            WrapPosition();

            // Лазерное восстановление
            if (LaserCharges < maxLaserCharges)
            {
                LaserCooldown += deltaTime;
                if (LaserCooldown >= maxLaserCooldown)
                {
                    LaserCharges++;
                    LaserCooldown = 0f;
                }
            }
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

        public BulletModel Shoot()
        {
            Vector2 spawnPos = Position + Forward * 0.5f;
            return new BulletModel(spawnPos, Forward, 18f);
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public bool UseLaser()
        {
            if (LaserCharges > 0)
            {
                LaserCharges--;
                return true;
            }
            return false;
        }
    }
}
