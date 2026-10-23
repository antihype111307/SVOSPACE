using System.Collections.Generic;
using Core;

namespace UnityLayer
{
    public class ActiveBullets
    {
        private readonly BulletSpawner _bulletSpawner;

        public List<BulletModel> Models { get; } = new List<BulletModel>();

        public ActiveBullets(BulletSpawner bulletSpawner)
        {
            _bulletSpawner = bulletSpawner;
        }

        public void Spawn(BulletModel bullet)
        {
            BulletModel spawnedBullet = _bulletSpawner.SpawnBullet(bullet);

            if (spawnedBullet != null)
            {
                Models.Add(spawnedBullet);
            }
        }

        public void Update(float deltaTime)
        {
            for (int index = Models.Count - 1; index >= 0; index--)
            {
                Models[index].Update(deltaTime);

                if (!Models[index].IsAlive)
                {
                    Models.RemoveAt(index);
                }
            }
        }

        public void Clear()
        {
            foreach (BulletModel bullet in Models)
            {
                bullet.Kill();
            }

            Models.Clear();
            _bulletSpawner.ClearSpawnedObjects();
        }
    }
}
