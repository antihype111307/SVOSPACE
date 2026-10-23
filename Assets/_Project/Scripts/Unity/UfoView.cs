using Core;
using UnityEngine;

namespace UnityLayer
{
    public class UfoView : MonoBehaviour
    {
        private UfoModel _model;

        private void Update()
        {
            if (_model == null || !_model.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = _model.Position;
        }

        public void Init(UfoModel ufo)
        {
            _model = ufo;
        }
    }
}
