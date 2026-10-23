using System.Collections.Generic;
using Core;
using UnityEngine;

namespace UnityLayer
{
    public class LaserWeapon
    {
        private readonly LaserView _laserView;
        private readonly CollisionController _collisionController;
        private readonly ActiveAsteroids _asteroids;
        private readonly ActiveUfos _ufos;
        private readonly ScoreCalculator _scoreCalculator;
        private readonly GameAudio _gameAudio;
        private readonly float _laserLength;

        public LaserWeapon(
            LaserView laserView,
            CollisionController collisionController,
            ActiveAsteroids asteroids,
            ActiveUfos ufos,
            ScoreCalculator scoreCalculator,
            GameAudio gameAudio,
            float laserLength)
        {
            _laserView = laserView;
            _collisionController = collisionController;
            _asteroids = asteroids;
            _ufos = ufos;
            _scoreCalculator = scoreCalculator;
            _gameAudio = gameAudio;
            _laserLength = laserLength;
        }

        public void Fire(PlayerModel player)
        {
            Vector2 startPosition = player.Position;
            Vector2 direction = player.Forward;

            _gameAudio.PlayLaserShot();
            _laserView.Fire(startPosition, direction, _laserLength);

            DestroyHitAsteroids(player, startPosition, direction);
            DestroyHitUfos(startPosition, direction);
        }

        private void DestroyHitAsteroids(
            PlayerModel player,
            Vector2 startPosition,
            Vector2 direction)
        {
            List<AsteroidModel> hitAsteroids =
                _collisionController.GetAsteroidsHitByLaser(
                    startPosition,
                    direction,
                    _laserLength,
                    _asteroids.Models);

            foreach (AsteroidModel asteroid in hitAsteroids)
            {
                asteroid.Destroy();
                player.AddScore(_scoreCalculator.GetAsteroidPoints(asteroid.Size));
                _gameAudio.PlayAsteroidBreak();
            }
        }

        private void DestroyHitUfos(Vector2 startPosition, Vector2 direction)
        {
            List<UfoModel> hitUfos =
                _collisionController.GetUfosHitByLaser(
                    startPosition,
                    direction,
                    _laserLength,
                    _ufos.Models);

            foreach (UfoModel ufo in hitUfos)
            {
                ufo.Kill();
                _ufos.Models.Remove(ufo);
            }
        }
    }
}
