using UnityEngine;

namespace Core
{
    public class WorldBounds
    {
        private const float HALF_FACTOR = 0.5f;
        private const float COIN_FLIP_THRESHOLD = 0.5f;

        public float HalfWidth { get; }
        public float HalfHeight { get; }

        public WorldBounds(float width, float height)
        {
            HalfWidth = width * HALF_FACTOR;
            HalfHeight = height * HALF_FACTOR;
        }

        public Vector2 Wrap(Vector2 position)
        {
            if (position.x > HalfWidth)
            {
                position.x = -HalfWidth;
            }
            else if (position.x < -HalfWidth)
            {
                position.x = HalfWidth;
            }

            if (position.y > HalfHeight)
            {
                position.y = -HalfHeight;
            }
            else if (position.y < -HalfHeight)
            {
                position.y = HalfHeight;
            }

            return position;
        }

        public Vector2 GetRandomPositionOutside(float offset)
        {
            float x;
            float y;

            if (IsCoinHeads())
            {
                x = IsCoinHeads()
                    ? -HalfWidth - offset
                    : HalfWidth + offset;

                y = Random.Range(-HalfHeight, HalfHeight);
            }
            else
            {
                x = Random.Range(-HalfWidth, HalfWidth);

                y = IsCoinHeads()
                    ? -HalfHeight - offset
                    : HalfHeight + offset;
            }

            return new Vector2(x, y);
        }

        private bool IsCoinHeads()
        {
            return Random.value > COIN_FLIP_THRESHOLD;
        }
    }
}
