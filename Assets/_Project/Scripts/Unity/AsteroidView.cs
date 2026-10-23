using Core;
using UnityEngine;

namespace UnityLayer
{
    public class AsteroidView : MonoBehaviour
    {
        private const float LARGE_ASTEROID_SCALE = 1.2f;
        private const float MEDIUM_ASTEROID_SCALE = 0.8f;
        private const float SMALL_ASTEROID_SCALE = 0.5f;
        private const float DEFAULT_ASTEROID_SCALE = 1f;

        private AsteroidModel _model;

        private void Update()
        {
            if (_model == null || !_model.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = _model.Position;
        }

        public void Init(AsteroidModel asteroid)
        {
            _model = asteroid;

            float scale = _model.Size switch
            {
                AsteroidSize.Large => LARGE_ASTEROID_SCALE,
                AsteroidSize.Medium => MEDIUM_ASTEROID_SCALE,
                AsteroidSize.Small => SMALL_ASTEROID_SCALE,
                _ => DEFAULT_ASTEROID_SCALE
            };

            transform.localScale = Vector3.one * scale;
        }
    }
}
