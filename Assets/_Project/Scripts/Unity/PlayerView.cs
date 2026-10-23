using Core;
using UnityEngine;

namespace UnityLayer
{
    public class PlayerView : MonoBehaviour
    {
        private const float SPRITE_ROTATION_OFFSET = -90f;

        private PlayerModel _model;

        private void Update()
        {
            if (_model == null)
            {
                return;
            }

            transform.position = _model.Position;
            transform.rotation = Quaternion.Euler(
                0f,
                0f,
                _model.Angle + SPRITE_ROTATION_OFFSET);
        }

        public void Init(PlayerModel playerModel)
        {
            _model = playerModel;
        }
    }
}
