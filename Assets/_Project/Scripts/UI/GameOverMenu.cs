using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityLayer
{
    public class GameOverMenu : MonoBehaviour
    {
        private const string SCORE_LABEL = "SCORE: ";

        [SerializeField] private RectTransform _panel;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private GameController _gameController;

        private readonly ApplicationQuitter _applicationQuitter = new ApplicationQuitter();

        private void Awake()
        {
            if (_restartButton != null)
            {
                _restartButton.onClick.AddListener(RestartButtonClickedHandler);
            }

            if (_quitButton != null)
            {
                _quitButton.onClick.AddListener(QuitButtonClickedHandler);
            }

            Hide();
        }

        private void OnDestroy()
        {
            if (_restartButton != null)
            {
                _restartButton.onClick.RemoveListener(RestartButtonClickedHandler);
            }

            if (_quitButton != null)
            {
                _quitButton.onClick.RemoveListener(QuitButtonClickedHandler);
            }
        }

        public void Show(int score)
        {
            if (_scoreText != null)
            {
                _scoreText.text = $"{SCORE_LABEL}{score}";
            }

            if (_panel != null)
            {
                _panel.gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            if (_panel != null)
            {
                _panel.gameObject.SetActive(false);
            }
        }

        private void RestartButtonClickedHandler()
        {
            Hide();

            if (_gameController != null)
            {
                _gameController.RestartGame();
            }
        }

        private void QuitButtonClickedHandler()
        {
            _applicationQuitter.Quit();
        }
    }
}
