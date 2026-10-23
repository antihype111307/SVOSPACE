using System;
using Core;
using TMPro;
using UnityEngine;

namespace UnityLayer
{
    public class GameController : MonoBehaviour
    {
        private const float ORTHOGRAPHIC_SIZE_TO_HEIGHT = 2f;

        public event Action<int> OnGameOver;
        public event Action<bool> OnPauseChanged;

        [SerializeField] private PlayerView _playerView;
        [SerializeField] private InputController _inputController;
        [SerializeField] private AsteroidSpawner _asteroidSpawner;
        [SerializeField] private UfoSpawner _ufoSpawner;
        [SerializeField] private BulletSpawner _bulletSpawner;
        [SerializeField] private CollisionController _collisionController;
        [SerializeField] private LaserView _laserView;
        [SerializeField] private TextMeshProUGUI _playerInfoText;
        [SerializeField] private float _laserLength = 20f;
        [SerializeField] private int _largeAsteroidPoints = 20;
        [SerializeField] private int _mediumAsteroidPoints = 50;
        [SerializeField] private int _smallAsteroidPoints = 100;
        [SerializeField] private int _initialAsteroidCount = 3;
        [SerializeField] private int _fragmentsPerAsteroid = 2;
        [SerializeField] private float _fragmentSpeedMultiplier = 1.1f;
        [SerializeField] private GameAudio _gameAudio;

        private WorldBounds _worldBounds;
        private GameRound _gameRound;
        private bool _isRunning;
        private bool _isPaused;

        private void Awake()
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
            {
                Debug.LogError("Main Camera not found.", this);
                enabled = false;
                return;
            }

            if (_gameAudio == null)
            {
                Debug.LogError("GameAudio is not assigned.", this);
                enabled = false;
                return;
            }

            float worldHeight = mainCamera.orthographicSize * ORTHOGRAPHIC_SIZE_TO_HEIGHT;
            float worldWidth = worldHeight * mainCamera.aspect;

            _worldBounds = new WorldBounds(worldWidth, worldHeight);
            _asteroidSpawner.Initialize(_worldBounds);
            _ufoSpawner.Initialize(_worldBounds);
            _playerView.gameObject.SetActive(false);

            _gameRound = CreateGameRound();
        }

        private void Update()
        {
            _inputController.CaptureInput();

            if (!_isRunning)
            {
                return;
            }

            if (_inputController.IsPausePressed)
            {
                _isPaused = !_isPaused;
                OnPauseChanged?.Invoke(_isPaused);
            }

            if (_isPaused)
            {
                return;
            }

            _gameRound.Update(Time.deltaTime);

            if (_gameRound.IsPlayerDestroyed)
            {
                _isRunning = false;
                _gameAudio.PlayShipExplosion();
                OnGameOver?.Invoke(_gameRound.Score);
            }
        }

        public void StartGame()
        {
            _isPaused = false;
            OnPauseChanged?.Invoke(false);

            _gameRound.Begin(new PlayerModel(Vector2.zero, _worldBounds));
            _isRunning = true;
        }

        public void RestartGame()
        {
            StartGame();
        }

        private GameRound CreateGameRound()
        {
            ScoreCalculator scoreCalculator = new ScoreCalculator(
                _largeAsteroidPoints,
                _mediumAsteroidPoints,
                _smallAsteroidPoints);

            ActiveBullets bullets = new ActiveBullets(_bulletSpawner);
            ActiveAsteroids asteroids = new ActiveAsteroids(
                _asteroidSpawner,
                _initialAsteroidCount,
                _fragmentsPerAsteroid,
                _fragmentSpeedMultiplier);
            ActiveUfos ufos = new ActiveUfos(_ufoSpawner, _gameAudio);

            LaserWeapon laserWeapon = new LaserWeapon(
                _laserView,
                _collisionController,
                asteroids,
                ufos,
                scoreCalculator,
                _gameAudio,
                _laserLength);

            PlayerActions playerActions = new PlayerActions(
                _inputController,
                bullets,
                laserWeapon,
                _gameAudio);

            return new GameRound(
                _playerView,
                playerActions,
                bullets,
                asteroids,
                ufos,
                _collisionController,
                scoreCalculator,
                new PlayerInfoPresenter(_playerInfoText),
                _gameAudio);
        }
    }
}
