using UnityEngine;
using Core;

namespace UnityLayer
{
    public class UfoView : MonoBehaviour
    {
        private UfoModel model;

        public void Init(UfoModel ufo)
        {
            model = ufo;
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
