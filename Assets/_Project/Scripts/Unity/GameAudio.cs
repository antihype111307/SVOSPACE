using UnityEngine;

namespace UnityLayer
{
    public class GameAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource _effectsSource;
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioClip _bulletShotClip;
        [SerializeField] private AudioClip _laserShotClip;
        [SerializeField] private AudioClip _asteroidBreakClip;
        [SerializeField] private AudioClip _ufoSpawnClip;
        [SerializeField] private AudioClip _shipExplosionClip;
        [SerializeField] private AudioClip _backgroundMusicClip;

        private void Awake()
        {
            if (_effectsSource == null)
            {
                Debug.LogError("Effects AudioSource is not assigned.", this);
                enabled = false;
                return;
            }

            if (_musicSource != null)
            {
                _musicSource.loop = true;
                _musicSource.playOnAwake = false;
            }
        }

        private void Start()
        {
            PlayBackgroundMusic();
        }

        public void PlayBulletShot()
        {
            PlayClip(_bulletShotClip);
        }

        public void PlayLaserShot()
        {
            PlayClip(_laserShotClip);
        }

        public void PlayAsteroidBreak()
        {
            PlayClip(_asteroidBreakClip);
        }

        public void PlayUfoSpawn()
        {
            PlayClip(_ufoSpawnClip);
        }

        public void PlayShipExplosion()
        {
            PlayClip(_shipExplosionClip);
        }

        public void PlayBackgroundMusic()
        {
            if (_musicSource == null || _backgroundMusicClip == null)
            {
                return;
            }

            _musicSource.clip = _backgroundMusicClip;
            _musicSource.loop = true;
            _musicSource.Play();
        }

        private void PlayClip(AudioClip clip)
        {
            if (clip == null || _effectsSource == null)
            {
                return;
            }

            _effectsSource.PlayOneShot(clip);
        }
    }
}
