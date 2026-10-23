using Core;
using UnityEngine;

namespace UnityLayer
{
    public class BulletView : MonoBehaviour
    {
        private BulletModel _model;

        private void Update()
        {
            if (_model == null || !_model.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = _model.Position;
        }

        public void Init(BulletModel bullet)
        {
            _model = bullet;
        }
    }
}
