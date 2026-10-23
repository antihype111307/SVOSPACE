using System.Collections.Generic;
using Core;

namespace UnityLayer
{
    public class GameRound
    {
        private readonly PlayerView _playerView;
        private readonly PlayerActions _playerActions;
        private readonly ActiveBullets _bullets;
        private readonly ActiveAsteroids _asteroids;
        private readonly ActiveUfos _ufos;
        private readonly CollisionController _collisionController;
        private readonly ScoreCalculator _scoreCalculator;
        private readonly PlayerInfoPresenter _playerInfoPresenter;
        private readonly GameAudio _gameAudio;

        private PlayerModel _player;

        public bool IsPlayerDestroyed { get; private set; }
        public int Score => _player.Score;

        public GameRound(
            PlayerView playerView,
            PlayerActions playerActions,
            ActiveBullets bullets,
            ActiveAsteroids asteroids,
            ActiveUfos ufos,
            CollisionController collisionController,
            ScoreCalculator scoreCalculator,
            PlayerInfoPresenter playerInfoPresenter,
            GameAudio gameAudio)
        {
            _playerView = playerView;
            _playerActions = playerActions;
            _bullets = bullets;
            _asteroids = asteroids;
            _ufos = ufos;
            _collisionController = collisionController;
            _scoreCalculator = scoreCalculator;
            _playerInfoPresenter = playerInfoPresenter;
            _gameAudio = gameAudio;
        }

        public void Begin(PlayerModel player)
        {
            _bullets.Clear();
            _asteroids.Clear();
            _ufos.Clear();

            _player = player;
            IsPlayerDestroyed = false;

            _playerView.Init(_player);
            _playerView.gameObject.SetActive(true);

            _asteroids.SpawnInitial();
            _ufos.SpawnInitial();
            _playerInfoPresenter.Show(_player);
        }

        public void Update(float deltaTime)
        {
            _playerActions.Apply(_player, deltaTime);
            _player.Update(deltaTime);
            _playerInfoPresenter.Show(_player);

            _bullets.Update(deltaTime);
            _asteroids.Update(deltaTime);
            ResolveBulletAsteroidHits();

            if (_collisionController.IsPlayerCollidingWithAsteroids(
                _player,
                _asteroids.Models))
            {
                IsPlayerDestroyed = true;
                return;
            }

            _ufos.Update(deltaTime, _player.Position);
            _collisionController.CheckBulletUfoCollisions(
                _bullets.Models,
                _ufos.Models);

            IsPlayerDestroyed =
                _collisionController.IsPlayerCollidingWithUfos(
                    _player,
                    _ufos.Models);
        }

        private void ResolveBulletAsteroidHits()
        {
            List<AsteroidModel> hitAsteroids =
                _collisionController.GetAsteroidsHitByBullets(
                    _bullets.Models,
                    _asteroids.Models);

            foreach (AsteroidModel asteroid in hitAsteroids)
            {
                _player.AddScore(
                    _scoreCalculator.GetAsteroidPoints(asteroid.Size));

                _gameAudio.PlayAsteroidBreak();
                _asteroids.SpawnFragments(asteroid);
            }
        }
    }
}
