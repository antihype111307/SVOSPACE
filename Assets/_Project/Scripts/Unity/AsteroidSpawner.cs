using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class AsteroidSpawner : MonoBehaviour
    {
        [SerializeField] private AsteroidView _asteroidPrefab;
        [SerializeField] private float _spawnInterval = 3f;
        [SerializeField] private float _minimumSpeed = 0.5f;
        [SerializeField] private float _maximumSpeed = 1.5f;
        [SerializeField] private float _spawnOffset = 1f;

        private readonly List<AsteroidView> _spawnedAsteroids = new List<AsteroidView>();

        private WorldBounds _worldBounds;
        private float _spawnTimer;

        public void Initialize(WorldBounds worldBounds)
        {
            _worldBounds = worldBounds;
            _spawnTimer = 0f;
        }

        public AsteroidModel UpdateSpawning(float deltaTime)
        {
            _spawnTimer += deltaTime;

            if (_spawnTimer < _spawnInterval)
            {
                return null;
            }

            _spawnTimer = 0f;

            return SpawnRandomAsteroid();
        }

        public AsteroidModel SpawnRandomAsteroid()
        {
            Vector2 position = _worldBounds.GetRandomPositionOutside(_spawnOffset);
            Vector2 direction = Random.insideUnitCircle.normalized;
            float speed = Random.Range(_minimumSpeed, _maximumSpeed);

            return CreateAsteroid(
                position,
                direction * speed,
                AsteroidSize.Large);
        }

        public AsteroidModel SpawnFragment(
            Vector2 position,
            Vector2 velocity,
            AsteroidSize size)
        {
            return CreateAsteroid(position, velocity, size);
        }

        public void ClearSpawnedObjects()
        {
            foreach (AsteroidView spawnedAsteroid in _spawnedAsteroids)
            {
                if (spawnedAsteroid != null)
                {
                    Destroy(spawnedAsteroid.gameObject);
                }
            }

            _spawnedAsteroids.Clear();
        }

        private AsteroidModel CreateAsteroid(
            Vector2 position,
            Vector2 velocity,
            AsteroidSize size)
        {
            if (_asteroidPrefab == null)
            {
                Debug.LogError("Asteroid prefab is not assigned.", this);
                return null;
            }

            AsteroidModel asteroid = new AsteroidModel(
                position,
                velocity,
                size,
                _worldBounds);

            AsteroidView asteroidView = Instantiate(_asteroidPrefab);

            asteroidView.Init(asteroid);
            _spawnedAsteroids.Add(asteroidView);

            return asteroid;
        }
    }
}
