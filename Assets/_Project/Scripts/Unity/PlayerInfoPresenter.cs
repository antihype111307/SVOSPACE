using Core;
using TMPro;

namespace UnityLayer
{
    public class PlayerInfoPresenter
    {
        private const string COORDINATE_FORMAT = "F2";
        private const string SPEED_FORMAT = "F2";
        private const string COOLDOWN_FORMAT = "F1";

        private readonly TextMeshProUGUI _text;

        public PlayerInfoPresenter(TextMeshProUGUI text)
        {
            _text = text;
        }

        public void Show(PlayerModel player)
        {
            if (_text == null)
            {
                return;
            }

            _text.text =
                $"X: {player.Position.x.ToString(COORDINATE_FORMAT)}\n" +
                $"Y: {player.Position.y.ToString(COORDINATE_FORMAT)}\n" +
                $"Speed: {player.Velocity.magnitude.ToString(SPEED_FORMAT)}\n" +
                $"Score: {player.Score}\n" +
                $"Laser Charges: {player.LaserCharges}\n" +
                $"Laser Cooldown: {player.LaserCooldown.ToString(COOLDOWN_FORMAT)}";
        }
    }
}
