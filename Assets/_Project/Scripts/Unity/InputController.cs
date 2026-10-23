using UnityEngine;
using UnityEngine.InputSystem;

namespace UnityLayer
{
    public class InputController : MonoBehaviour
    {
        [SerializeField] private Key _rotateLeftKey = Key.A;
        [SerializeField] private Key _rotateRightKey = Key.D;
        [SerializeField] private Key _thrustKey = Key.W;
        [SerializeField] private Key _pauseKey = Key.P;

        public bool IsRotateLeftPressed { get; private set; }
        public bool IsRotateRightPressed { get; private set; }
        public bool IsThrustPressed { get; private set; }
        public bool IsShootPressed { get; private set; }
        public bool IsLaserPressed { get; private set; }
        public bool IsPausePressed { get; private set; }

        public void CaptureInput()
        {
            CaptureKeyboardInput(Keyboard.current);
            CaptureMouseInput(Mouse.current);
        }

        private void CaptureKeyboardInput(Keyboard keyboard)
        {
            if (keyboard == null)
            {
                IsRotateLeftPressed = false;
                IsRotateRightPressed = false;
                IsThrustPressed = false;
                IsPausePressed = false;
                return;
            }

            IsRotateLeftPressed = keyboard[_rotateLeftKey].isPressed;
            IsRotateRightPressed = keyboard[_rotateRightKey].isPressed;
            IsThrustPressed = keyboard[_thrustKey].isPressed;
            IsPausePressed = keyboard[_pauseKey].wasPressedThisFrame;
        }

        private void CaptureMouseInput(Mouse mouse)
        {
            if (mouse == null)
            {
                IsShootPressed = false;
                IsLaserPressed = false;
                return;
            }

            IsShootPressed = mouse.leftButton.wasPressedThisFrame;
            IsLaserPressed = mouse.rightButton.wasPressedThisFrame;
        }
    }
}
