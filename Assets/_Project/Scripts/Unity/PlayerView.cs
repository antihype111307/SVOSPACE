using UnityEngine;
using Core;

namespace UnityLayer
{
    public class PlayerView : MonoBehaviour
    {
        private PlayerModel model;

        public void Init(PlayerModel playerModel)
        {
            model = playerModel;
        }

        void Update()
        {
            if (model == null) return;

            transform.position = model.Position;
            transform.rotation = Quaternion.Euler(0f, 0f, model.Angle - 90);
        }
    }
}
