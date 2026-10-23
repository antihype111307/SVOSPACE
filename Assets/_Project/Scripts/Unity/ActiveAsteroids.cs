using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class ActiveAsteroids
    {
        private readonly AsteroidSpawner _asteroidSpawner;
        private readonly int _initialAsteroidCount;
        private readonly int _fragmentsPerAsteroid;
        private readonly float _fragmentSpeedMultiplier;

        public List<AsteroidModel> Models { get; } = new List<AsteroidModel>();

        public ActiveAsteroids(
            AsteroidSpawner asteroidSpawner,
            int initialAsteroidCount,
            int fragmentsPerAsteroid,
            float fragmentSpeedMultiplier)
        {
            _asteroidSpawner = asteroidSpawner;
            _initialAsteroidCount = initialAsteroidCount;
            _fragmentsPerAsteroid = fragmentsPerAsteroid;
            _fragmentSpeedMultiplier = fragmentSpeedMultiplier;
        }

        public void SpawnInitial()
        {
            for (int index = 0; index < _initialAsteroidCount; index++)
            {
                AddSpawned(_asteroidSpawner.SpawnRandomAsteroid());
            }
        }

        public void Update(float deltaTime)
        {
            AddSpawned(_asteroidSpawner.UpdateSpawning(deltaTime));

            for (int index = Models.Count - 1; index >= 0; index--)
            {
                Models[index].Update(deltaTime);

                if (!Models[index].IsAlive)
                {
                    Models.RemoveAt(index);
                }
            }
        }

        public void SpawnFragments(AsteroidModel parent)
        {
            if (!TryGetFragmentSize(parent.Size, out AsteroidSize fragmentSize))
            {
                return;
            }

            for (int index = 0; index < _fragmentsPerAsteroid; index++)
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                float speed = parent.Velocity.magnitude * _fragmentSpeedMultiplier;

                AddSpawned(
                    _asteroidSpawner.SpawnFragment(
                        parent.Position,
                        direction * speed,
                        fragmentSize));
            }
        }

        public void Clear()
        {
            Models.Clear();
            _asteroidSpawner.ClearSpawnedObjects();
        }

        private bool TryGetFragmentSize(
            AsteroidSize parentSize,
            out AsteroidSize fragmentSize)
        {
            switch (parentSize)
            {
                case AsteroidSize.Large:
                    fragmentSize = AsteroidSize.Medium;
                    return true;

                case AsteroidSize.Medium:
                    fragmentSize = AsteroidSize.Small;
                    return true;

                default:
                    fragmentSize = parentSize;
                    return false;
            }
        }

        private void AddSpawned(AsteroidModel asteroid)
        {
            if (asteroid != null)
            {
                Models.Add(asteroid);
            }
        }
    }
}
