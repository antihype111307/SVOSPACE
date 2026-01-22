using UnityEngine;
using Core;

namespace UnityLayer
{
    public class BulletView : MonoBehaviour
    {
        private BulletModel model;

        public void Init(BulletModel bullet)
        {
            model = bullet;
        }

        void Update()
        {
            if (model == null || !model.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = model.Position;
        }
    }
}
