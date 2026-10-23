using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class BulletSpawner : MonoBehaviour
    {
        [SerializeField] private BulletView _bulletPrefab;

        private readonly List<BulletView> _spawnedBullets = new List<BulletView>();

        public BulletModel SpawnBullet(BulletModel bullet)
        {
            if (_bulletPrefab == null)
            {
                Debug.LogError("Bullet prefab is not assigned.", this);
                bullet.Kill();
                return null;
            }

            BulletView bulletView = Instantiate(_bulletPrefab);

            bulletView.Init(bullet);
            _spawnedBullets.Add(bulletView);

            return bullet;
        }

        public void ClearSpawnedObjects()
        {
            foreach (BulletView spawnedBullet in _spawnedBullets)
            {
                if (spawnedBullet != null)
                {
                    Destroy(spawnedBullet.gameObject);
                }
            }

            _spawnedBullets.Clear();
        }
    }
}
