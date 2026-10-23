using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityLayer
{
    public class PauseOverlay : MonoBehaviour
    {
        [SerializeField] private GameController _gameController;
        [SerializeField] private Image _overlayImage;
        [SerializeField] private TextMeshProUGUI _pauseText;

        private void Awake()
        {
            if (_gameController == null)
            {
                Debug.LogError("GameController is not assigned.", this);
                enabled = false;
                return;
            }

            if (_overlayImage == null)
            {
                Debug.LogError("Overlay Image is not assigned.", this);
                enabled = false;
                return;
            }

            if (_pauseText == null)
            {
                Debug.LogError("Pause text is not assigned.", this);
                enabled = false;
                return;
            }

            _gameController.OnPauseChanged += PauseChangedHandler;
            SetPauseVisibility(false);
        }

        private void OnDestroy()
        {
            if (_gameController != null)
            {
                _gameController.OnPauseChanged -= PauseChangedHandler;
            }
        }

        private void PauseChangedHandler(bool isPaused)
        {
            SetPauseVisibility(isPaused);
        }

        private void SetPauseVisibility(bool isVisible)
        {
            _overlayImage.enabled = isVisible;
            _pauseText.enabled = isVisible;
        }
    }
}
