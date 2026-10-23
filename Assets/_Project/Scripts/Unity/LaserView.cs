using System.Collections;
using UnityEngine;

namespace UnityLayer
{
    [RequireComponent(typeof(LineRenderer))]
    public class LaserView : MonoBehaviour
    {
        private const int START_POINT_INDEX = 0;
        private const int END_POINT_INDEX = 1;

        [SerializeField] private LineRenderer _line;
        [SerializeField] private LineRenderer _glowLine;
        [SerializeField] private float _lifetime = 0.1f;
        [SerializeField] private float _coreWidth = 0.08f;
        [SerializeField] private float _glowWidth = 0.3f;

        private Coroutine _hideRoutine;
        private WaitForSeconds _hideDelay;

        private void Awake()
        {
            if (_line == null)
            {
                Debug.LogError("Core LineRenderer is not assigned.", this);
                enabled = false;
                return;
            }

            if (_glowLine == null)
            {
                Debug.LogError("Glow LineRenderer is not assigned.", this);
                enabled = false;
                return;
            }

            _hideDelay = new WaitForSeconds(_lifetime);

            _line.widthMultiplier = _coreWidth;
            _glowLine.widthMultiplier = _glowWidth;

            _line.enabled = false;
            _glowLine.enabled = false;
        }

        public void Fire(Vector2 start, Vector2 direction, float length)
        {
            if (_line == null || _glowLine == null)
            {
                return;
            }

            Vector2 end = start + direction.normalized * length;

            SetLinePositions(_line, start, end);
            SetLinePositions(_glowLine, start, end);

            _glowLine.enabled = true;
            _line.enabled = true;

            if (_hideRoutine != null)
            {
                StopCoroutine(_hideRoutine);
            }

            _hideRoutine = StartCoroutine(HideAfterDelay());
        }

        private void SetLinePositions(
            LineRenderer line,
            Vector2 start,
            Vector2 end)
        {
            line.SetPosition(START_POINT_INDEX, start);
            line.SetPosition(END_POINT_INDEX, end);
        }

        private IEnumerator HideAfterDelay()
        {
            yield return _hideDelay;

            _line.enabled = false;
            _glowLine.enabled = false;

            _hideRoutine = null;
        }
    }
}
