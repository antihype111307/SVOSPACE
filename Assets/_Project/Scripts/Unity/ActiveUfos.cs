using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class ActiveUfos
    {
        private readonly UfoSpawner _ufoSpawner;
        private readonly GameAudio _gameAudio;

        public List<UfoModel> Models { get; } = new List<UfoModel>();

        public ActiveUfos(UfoSpawner ufoSpawner, GameAudio gameAudio)
        {
            _ufoSpawner = ufoSpawner;
            _gameAudio = gameAudio;
        }

        public void SpawnInitial()
        {
            AddSpawned(_ufoSpawner.SpawnUfo());
        }

        public void Update(float deltaTime, Vector2 playerPosition)
        {
            AddSpawned(_ufoSpawner.UpdateSpawning(deltaTime));

            for (int index = Models.Count - 1; index >= 0; index--)
            {
                Models[index].Update(deltaTime, playerPosition);

                if (!Models[index].IsAlive)
                {
                    Models.RemoveAt(index);
                }
            }
        }

        public void Clear()
        {
            Models.Clear();
            _ufoSpawner.ClearSpawnedObjects();
        }

        private void AddSpawned(UfoModel ufo)
        {
            if (ufo != null)
            {
                Models.Add(ufo);
                _gameAudio.PlayUfoSpawn();
            }
        }
    }
}
