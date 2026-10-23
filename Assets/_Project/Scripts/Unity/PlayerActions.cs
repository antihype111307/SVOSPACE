using Core;

namespace UnityLayer
{
    public class PlayerActions
    {
        private const float ROTATE_LEFT_DIRECTION = 1f;
        private const float ROTATE_RIGHT_DIRECTION = -1f;

        private readonly InputController _inputController;
        private readonly ActiveBullets _bullets;
        private readonly LaserWeapon _laserWeapon;
        private readonly GameAudio _gameAudio;

        public PlayerActions(
            InputController inputController,
            ActiveBullets bullets,
            LaserWeapon laserWeapon,
            GameAudio gameAudio)
        {
            _inputController = inputController;
            _bullets = bullets;
            _laserWeapon = laserWeapon;
            _gameAudio = gameAudio;
        }

        public void Apply(PlayerModel player, float deltaTime)
        {
            if (_inputController.IsRotateLeftPressed)
            {
                player.Rotate(ROTATE_LEFT_DIRECTION, deltaTime);
            }

            if (_inputController.IsRotateRightPressed)
            {
                player.Rotate(ROTATE_RIGHT_DIRECTION, deltaTime);
            }

            if (_inputController.IsThrustPressed)
            {
                player.Thrust(deltaTime);
            }

            if (_inputController.IsShootPressed)
            {
                _bullets.Spawn(player.Shoot());
                _gameAudio.PlayBulletShot();
            }

            if (_inputController.IsLaserPressed && player.UseLaser())
            {
                _laserWeapon.Fire(player);
            }
        }
    }
}
