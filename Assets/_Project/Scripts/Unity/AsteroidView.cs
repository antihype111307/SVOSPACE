using UnityEngine;
using Core;

namespace UnityLayer
{
    public class AsteroidView : MonoBehaviour
    {
        private AsteroidModel model;

        public void Init(AsteroidModel asteroid)
        {
            model = asteroid;

            float scale = asteroid.Size switch
            {
                AsteroidSize.Large => 1.2f,
                AsteroidSize.Medium => 0.8f,
                AsteroidSize.Small => 0.5f,
                _ => 1f
            };

            transform.localScale = Vector3.one * scale;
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
