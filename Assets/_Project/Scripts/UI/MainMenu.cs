using UnityEngine;
using UnityEngine.UI;

namespace UnityLayer
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private RectTransform _menuPanel;
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private GameController _gameController;
        [SerializeField] private GameOverMenu _gameOverMenu;

        private readonly ApplicationQuitter _applicationQuitter = new ApplicationQuitter();

        private void Awake()
        {
            if (_playButton != null)
            {
                _playButton.onClick.AddListener(PlayButtonClickedHandler);
            }

            if (_quitButton != null)
            {
                _quitButton.onClick.AddListener(QuitButtonClickedHandler);
            }

            if (_gameController != null)
            {
                _gameController.OnGameOver += GameOverHandler;
            }
        }

        private void Start()
        {
            if (_menuPanel != null)
            {
                _menuPanel.gameObject.SetActive(true);
            }

            if (_gameOverMenu != null)
            {
                _gameOverMenu.Hide();
            }
        }

        private void OnDestroy()
        {
            if (_playButton != null)
            {
                _playButton.onClick.RemoveListener(PlayButtonClickedHandler);
            }

            if (_quitButton != null)
            {
                _quitButton.onClick.RemoveListener(QuitButtonClickedHandler);
            }

            if (_gameController != null)
            {
                _gameController.OnGameOver -= GameOverHandler;
            }
        }

        private void PlayButtonClickedHandler()
        {
            if (_menuPanel != null)
            {
                _menuPanel.gameObject.SetActive(false);
            }

            if (_gameOverMenu != null)
            {
                _gameOverMenu.Hide();
            }

            if (_gameController != null)
            {
                _gameController.StartGame();
            }
        }

        private void QuitButtonClickedHandler()
        {
            _applicationQuitter.Quit();
        }

        private void GameOverHandler(int score)
        {
            if (_gameOverMenu != null)
            {
                _gameOverMenu.Show(score);
            }
        }
    }
}
