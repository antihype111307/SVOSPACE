using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class UfoSpawner : MonoBehaviour
    {
        [SerializeField] private UfoView _ufoPrefab;
        [SerializeField] private float _spawnInterval = 10f;
        [SerializeField] private float _spawnOffset = 1f;

        private readonly List<UfoView> _spawnedUfos = new List<UfoView>();

        private WorldBounds _worldBounds;
        private float _spawnTimer;

        public void Initialize(WorldBounds worldBounds)
        {
            _worldBounds = worldBounds;
            _spawnTimer = 0f;
        }

        public UfoModel UpdateSpawning(float deltaTime)
        {
            _spawnTimer += deltaTime;

            if (_spawnTimer < _spawnInterval)
            {
                return null;
            }

            _spawnTimer = 0f;

            return SpawnUfo();
        }

        public UfoModel SpawnUfo()
        {
            if (_ufoPrefab == null)
            {
                Debug.LogError("UFO prefab is not assigned.", this);
                return null;
            }

            UfoModel ufo = new UfoModel(
                _worldBounds.GetRandomPositionOutside(_spawnOffset),
                _worldBounds);

            UfoView ufoView = Instantiate(_ufoPrefab);

            ufoView.Init(ufo);
            _spawnedUfos.Add(ufoView);

            return ufo;
        }

        public void ClearSpawnedObjects()
        {
            foreach (UfoView spawnedUfo in _spawnedUfos)
            {
                if (spawnedUfo != null)
                {
                    Destroy(spawnedUfo.gameObject);
                }
            }

            _spawnedUfos.Clear();
        }
    }
}
