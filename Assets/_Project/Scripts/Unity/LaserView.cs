using UnityEngine;
using System.Collections;

namespace UnityLayer
{
    [RequireComponent(typeof(LineRenderer))]
    public class LaserView : MonoBehaviour
    {
        [SerializeField] private LineRenderer line;  // назначаем вручную через инспектор
        [SerializeField] private float lifetime = 0.1f;

        private Coroutine hideRoutine;

        private void Awake()
        {
            if (line == null)
            {
                line = GetComponent<LineRenderer>();
            }

            if (line == null)
            {
                Debug.LogError("LaserView: LineRenderer not assigned or found on GameObject.");
            }

            line.enabled = false; // скрываем линию на старте
        }

        public void Fire(Vector2 start, Vector2 direction, float length)
        {
            if (line == null) return;

            Vector3 startPos = new Vector3(start.x, start.y, 0f);
            Vector3 endPos = new Vector3(start.x + direction.normalized.x * length,
                                         start.y + direction.normalized.y * length,
                                         0f);

            line.SetPosition(0, startPos);
            line.SetPosition(1, endPos);

            line.enabled = true;

            // Если корутина уже работает, останавливаем её
            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
            }
            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(lifetime);
            if (line != null)
                line.enabled = false;
            hideRoutine = null;
        }
    }
}
