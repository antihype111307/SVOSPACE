using UnityEngine;
using System.Collections.Generic;
using Core;

namespace UnityLayer
{
    public class GameController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerView playerView;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private GameObject asteroidPrefab;
        [SerializeField] private LaserView laserView;
        [SerializeField] private GameObject ufoPrefab;
        [SerializeField] private TMPro.TextMeshProUGUI playerInfoText;
        [SerializeField] private MainMenu mainMenu;
        [SerializeField] private GameOverMenu gameOverMenu;


        [HideInInspector] public bool isGameRunning = false;
        public static bool RestartRequested = false;


        private PlayerModel player;
        private List<BulletModel> bullets = new List<BulletModel>();
        private List<AsteroidModel> asteroids = new List<AsteroidModel>();
        private List<UfoModel> ufos = new List<UfoModel>();

        private float worldWidth;
        private float worldHeight;
        private float asteroidSpawnTimer;
        private float asteroidSpawnInterval = 3f;
        private float ufoSpawnTimer;
        private float ufoSpawnInterval = 10f;

        void Awake()
        {
            playerView.gameObject.SetActive(false); // в Awake() или Start()

            if (Camera.main == null) Debug.LogError("Main Camera not found!");
            worldHeight = Camera.main.orthographicSize * 2f;
            worldWidth = worldHeight * Camera.main.aspect;

            player = new PlayerModel(Vector2.zero, worldWidth, worldHeight);
            playerView.Init(player);
        }

        void Update()
        {
            if (!isGameRunning) return;

            float dt = Time.deltaTime;
            HandleInput(dt);

            player.Update(dt);
            UpdatePlayerUI();
            UpdateBullets(dt);
            UpdateAsteroids(dt);
            CheckBulletAsteroidCollisions();
            CheckPlayerAsteroidCollisions();
            UpdateUfos(dt);
            CheckBulletUfoCollisions();
            CheckPlayerUfoCollisions();
        }

        public void StartGame()
        {
            isGameRunning = true;
            playerView.gameObject.SetActive(true);

            bullets.Clear();
            asteroids.Clear();
            ufos.Clear();
            asteroidSpawnTimer = 0f;
            ufoSpawnTimer = 0f;

            player = new PlayerModel(Vector2.zero, worldWidth, worldHeight);
            playerView.Init(player);

            // создаЄм стартовые объекты
            for (int i = 0; i < 3; i++)
                SpawnAsteroid();

            SpawnUfo();
        }
        public void RestartGame()
        {
            // —брасываем игрока
            player = new PlayerModel(Vector2.zero, worldWidth, worldHeight);
            playerView.Init(player);
            playerView.gameObject.SetActive(true);

            // ќчищаем списки объектов
            bullets.Clear();
            asteroids.Clear();
            ufos.Clear();

            asteroidSpawnTimer = 0f;
            ufoSpawnTimer = 0f;

            isGameRunning = true;
        }

        private void HandleInput(float dt)
        {
            if (Input.GetKey(KeyCode.A)) player.Rotate(1f, dt);
            if (Input.GetKey(KeyCode.D)) player.Rotate(-1f, dt);
            if (Input.GetKey(KeyCode.W)) player.Thrust(dt);

            if (Input.GetMouseButtonDown(0)) Shoot();
            if (Input.GetMouseButtonDown(1))
            {
                if (player.UseLaser()) ShootLaser();
            }
        }

        private void Shoot()
        {
            BulletModel bullet = player.Shoot();
            bullets.Add(bullet);

            GameObject go = Instantiate(bulletPrefab);
            go.GetComponent<BulletView>().Init(bullet);
        }

        private void ShootLaser()
        {
            Vector2 start = player.Position;
            Vector2 dir = player.Forward;
            float laserLength = 20f;

            laserView.Fire(start, dir, laserLength);

            List<AsteroidModel> hitAsteroids = new List<AsteroidModel>();
            foreach (var asteroid in asteroids)
            {
                Vector2 toAsteroid = asteroid.Position - start;
                float proj = Vector2.Dot(toAsteroid, dir);
                if (proj < 0 || proj > laserLength) continue;
                float dist = Vector2.Distance(start + dir * proj, asteroid.Position);
                if (dist <= asteroid.Radius) hitAsteroids.Add(asteroid);
            }

            foreach (var asteroid in hitAsteroids)
            {
                asteroid.Destroy();
                HandleAsteroidHit(asteroid, true);
            }

            CheckLaserHitsUfos(start, dir, laserLength);
        }

        private void UpdateBullets(float dt)
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Update(dt);
                if (!bullets[i].IsAlive) bullets.RemoveAt(i);
            }
        }

        private void CheckBulletAsteroidCollisions()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                BulletModel bullet = bullets[i];
                for (int j = asteroids.Count - 1; j >= 0; j--)
                {
                    AsteroidModel asteroid = asteroids[j];
                    float dist = Vector2.Distance(bullet.Position, asteroid.Position);
                    if (dist < bullet.Radius + asteroid.Radius)
                    {
                        bullet.Kill();
                        asteroid.Destroy();
                        HandleAsteroidHit(asteroid);
                        bullets.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        private void UpdateAsteroids(float dt)
        {
            asteroidSpawnTimer += dt;
            if (asteroidSpawnTimer >= asteroidSpawnInterval)
            {
                asteroidSpawnTimer = 0f;
                SpawnAsteroid();
            }

            for (int i = asteroids.Count - 1; i >= 0; i--)
            {
                asteroids[i].Update(dt);
                if (!asteroids[i].IsAlive) asteroids.RemoveAt(i);
            }
        }

        private void HandleAsteroidHit(AsteroidModel asteroid, bool isLaser = false)
        {
            int points = asteroid.Size switch
            {
                AsteroidSize.Large => 20,
                AsteroidSize.Medium => 50,
                AsteroidSize.Small => 100,
                _ => 0
            };
            player.AddScore(points);

            if (!isLaser)
            {
                if (asteroid.Size == AsteroidSize.Large) SpawnFragments(asteroid, AsteroidSize.Medium, 2);
                else if (asteroid.Size == AsteroidSize.Medium) SpawnFragments(asteroid, AsteroidSize.Small, 2);
            }
        }

        private void SpawnAsteroid()
        {
            Vector2 spawnPos = GetSpawnPositionOutsideScreen();
            Vector2 direction = Random.insideUnitCircle.normalized;
            float speed = Random.Range(0.5f, 1.5f);

            AsteroidModel asteroid = new AsteroidModel(spawnPos, direction * speed, AsteroidSize.Large, worldWidth, worldHeight);
            asteroids.Add(asteroid);

            GameObject go = Instantiate(asteroidPrefab);
            go.GetComponent<AsteroidView>().Init(asteroid);
        }

        private void SpawnFragments(AsteroidModel parent, AsteroidSize newSize, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 dir = Random.insideUnitCircle.normalized;
                float speed = parent.Velocity.magnitude * 1.1f;

                AsteroidModel fragment = new AsteroidModel(parent.Position, dir * speed, newSize, worldWidth, worldHeight);
                asteroids.Add(fragment);

                GameObject go = Instantiate(asteroidPrefab);
                go.GetComponent<AsteroidView>().Init(fragment);
            }
        }

        private Vector2 GetSpawnPositionOutsideScreen()
        {
            float x, y;
            if (Random.value > 0.5f)
            {
                x = Random.value > 0.5f ? -worldWidth / 2f - 1f : worldWidth / 2f + 1f;
                y = Random.Range(-worldHeight / 2f, worldHeight / 2f);
            }
            else
            {
                x = Random.Range(-worldWidth / 2f, worldWidth / 2f);
                y = Random.value > 0.5f ? -worldHeight / 2f - 1f : worldHeight / 2f + 1f;
            }
            return new Vector2(x, y);
        }

        private void CheckPlayerAsteroidCollisions()
        {
            foreach (var asteroid in asteroids)
            {
                if (Vector2.Distance(player.Position, asteroid.Position) < player.Radius + asteroid.Radius)
                {
                    OnPlayerHit();
                    break;
                }
            }
        }

        private void OnPlayerHit()
        {
            if (!isGameRunning)
                return;

            isGameRunning = false;

            Time.timeScale = 0f;

            if (gameOverMenu != null)
                gameOverMenu.Show(player.Score);
        }


        private void UpdatePlayerUI()
        {
            if (playerInfoText == null) return;

            playerInfoText.text = $"X: {player.Position.x:F2}\nY: {player.Position.y:F2}\nSpeed: {player.Velocity.magnitude:F2}\nScore: {player.Score}\nLaser Charges: {player.LaserCharges}\nLaser Cooldown: {player.LaserCooldown:F1}";
        }

        // ===== UFO =====
        private void UpdateUfos(float dt)
        {
            ufoSpawnTimer += dt;
            if (ufoSpawnTimer >= ufoSpawnInterval)
            {
                ufoSpawnTimer = 0f;
                SpawnUfo();
            }

            for (int i = ufos.Count - 1; i >= 0; i--)
            {
                ufos[i].Update(dt, player.Position);
                if (!ufos[i].IsAlive) ufos.RemoveAt(i);
            }
        }

        private void SpawnUfo()
        {
            Vector2 spawnPos = GetSpawnPositionOutsideScreen();
            UfoModel ufo = new UfoModel(spawnPos, worldWidth, worldHeight);
            ufos.Add(ufo);

            GameObject go = Instantiate(ufoPrefab);
            go.GetComponent<UfoView>().Init(ufo);
        }

        private void CheckBulletUfoCollisions()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                BulletModel bullet = bullets[i];
                for (int j = ufos.Count - 1; j >= 0; j--)
                {
                    UfoModel ufo = ufos[j];
                    if (Vector2.Distance(bullet.Position, ufo.Position) < bullet.Radius + ufo.Radius)
                    {
                        bullet.Kill();
                        ufo.TakeDamage(1);
                        if (!ufo.IsAlive) ufos.RemoveAt(j);
                        bullets.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        private void CheckPlayerUfoCollisions()
        {
            foreach (var ufo in ufos)
            {
                if (Vector2.Distance(player.Position, ufo.Position) < player.Radius + ufo.Radius)
                {
                    OnPlayerHit();
                    break;
                }
            }
        }

        private void CheckLaserHitsUfos(Vector2 start, Vector2 dir, float laserLength)
        {
            List<UfoModel> hitUfos = new List<UfoModel>();

            foreach (var ufo in ufos)
            {
                Vector2 toUfo = ufo.Position - start;
                float proj = Vector2.Dot(toUfo, dir.normalized);

                Vector2 closestPoint;
                if (proj < 0) closestPoint = start;
                else if (proj > laserLength) closestPoint = start + dir.normalized * laserLength;
                else closestPoint = start + dir.normalized * proj;

                if (Vector2.Distance(closestPoint, ufo.Position) <= ufo.Radius)
                    hitUfos.Add(ufo);
            }

            foreach (var ufo in hitUfos)
            {
                ufo.Kill();
                ufos.Remove(ufo);
            }
        }



    }
}
