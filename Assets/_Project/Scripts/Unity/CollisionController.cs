using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class CollisionController : MonoBehaviour
    {
        private const int BULLET_DAMAGE_TO_UFO = 1;

        public List<AsteroidModel> GetAsteroidsHitByBullets(
            List<BulletModel> bullets,
            List<AsteroidModel> asteroids)
        {
            List<AsteroidModel> hitAsteroids = new List<AsteroidModel>();

            for (int bulletIndex = bullets.Count - 1; bulletIndex >= 0; bulletIndex--)
            {
                BulletModel bullet = bullets[bulletIndex];

                for (int asteroidIndex = asteroids.Count - 1; asteroidIndex >= 0; asteroidIndex--)
                {
                    AsteroidModel asteroid = asteroids[asteroidIndex];

                    if (!asteroid.IsAlive)
                    {
                        continue;
                    }

                    float combinedRadius = bullet.Radius + asteroid.Radius;
                    float squaredDistance = (bullet.Position - asteroid.Position).sqrMagnitude;

                    if (squaredDistance < combinedRadius * combinedRadius)
                    {
                        bullet.Kill();
                        asteroid.Destroy();
                        bullets.RemoveAt(bulletIndex);
                        hitAsteroids.Add(asteroid);
                        break;
                    }
                }
            }

            return hitAsteroids;
        }

        public void CheckBulletUfoCollisions(
            List<BulletModel> bullets,
            List<UfoModel> ufos)
        {
            for (int bulletIndex = bullets.Count - 1; bulletIndex >= 0; bulletIndex--)
            {
                BulletModel bullet = bullets[bulletIndex];

                for (int ufoIndex = ufos.Count - 1; ufoIndex >= 0; ufoIndex--)
                {
                    UfoModel ufo = ufos[ufoIndex];

                    if (!ufo.IsAlive)
                    {
                        continue;
                    }

                    float combinedRadius = bullet.Radius + ufo.Radius;
                    float squaredDistance = (bullet.Position - ufo.Position).sqrMagnitude;

                    if (squaredDistance < combinedRadius * combinedRadius)
                    {
                        bullet.Kill();
                        ufo.TakeDamage(BULLET_DAMAGE_TO_UFO);
                        bullets.RemoveAt(bulletIndex);

                        if (!ufo.IsAlive)
                        {
                            ufos.RemoveAt(ufoIndex);
                        }

                        break;
                    }
                }
            }
        }

        public bool IsPlayerCollidingWithAsteroids(
            PlayerModel player,
            List<AsteroidModel> asteroids)
        {
            foreach (AsteroidModel asteroid in asteroids)
            {
                if (!asteroid.IsAlive)
                {
                    continue;
                }

                float combinedRadius = player.Radius + asteroid.Radius;
                float squaredDistance = (player.Position - asteroid.Position).sqrMagnitude;

                if (squaredDistance < combinedRadius * combinedRadius)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsPlayerCollidingWithUfos(
            PlayerModel player,
            List<UfoModel> ufos)
        {
            foreach (UfoModel ufo in ufos)
            {
                if (!ufo.IsAlive)
                {
                    continue;
                }

                float combinedRadius = player.Radius + ufo.Radius;
                float squaredDistance = (player.Position - ufo.Position).sqrMagnitude;

                if (squaredDistance < combinedRadius * combinedRadius)
                {
                    return true;
                }
            }

            return false;
        }

        public List<AsteroidModel> GetAsteroidsHitByLaser(
            Vector2 startPosition,
            Vector2 direction,
            float laserLength,
            List<AsteroidModel> asteroids)
        {
            List<AsteroidModel> hitAsteroids = new List<AsteroidModel>();
            Vector2 normalizedDirection = direction.normalized;

            foreach (AsteroidModel asteroid in asteroids)
            {
                if (!asteroid.IsAlive)
                {
                    continue;
                }

                Vector2 toAsteroid = asteroid.Position - startPosition;
                float projection = Vector2.Dot(toAsteroid, normalizedDirection);

                if (projection < 0f || projection > laserLength)
                {
                    continue;
                }

                Vector2 closestPoint = startPosition + normalizedDirection * projection;
                float squaredDistance = (closestPoint - asteroid.Position).sqrMagnitude;

                if (squaredDistance <= asteroid.Radius * asteroid.Radius)
                {
                    hitAsteroids.Add(asteroid);
                }
            }

            return hitAsteroids;
        }

        public List<UfoModel> GetUfosHitByLaser(
            Vector2 startPosition,
            Vector2 direction,
            float laserLength,
            List<UfoModel> ufos)
        {
            List<UfoModel> hitUfos = new List<UfoModel>();
            Vector2 normalizedDirection = direction.normalized;

            foreach (UfoModel ufo in ufos)
            {
                if (!ufo.IsAlive)
                {
                    continue;
                }

                Vector2 toUfo = ufo.Position - startPosition;
                float projection = Vector2.Dot(toUfo, normalizedDirection);

                if (projection < 0f || projection > laserLength)
                {
                    continue;
                }

                Vector2 closestPoint = startPosition + normalizedDirection * projection;
                float squaredDistance = (closestPoint - ufo.Position).sqrMagnitude;

                if (squaredDistance <= ufo.Radius * ufo.Radius)
                {
                    hitUfos.Add(ufo);
                }
            }

            return hitUfos;
        }
    }
}
