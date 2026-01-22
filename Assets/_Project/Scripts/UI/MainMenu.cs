using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UnityLayer
{
    public class MainMenu : MonoBehaviour
    {
        [Header("UI Panel")]
        public GameObject menuPanel;          // Panel с кнопками меню

        [Header("UI Elements")]
        public TextMeshProUGUI scoreText;     // TMP Text дл€ Game Over и счета

        [Header("Game Controller")]
        public GameController gameController; // ссылка на GameController

        void Start()
        {
            if (UnityLayer.GameController.RestartRequested)
            {
                UnityLayer.GameController.RestartRequested = false;

                // автозапуск игры
                menuPanel.SetActive(false);
                gameController.StartGame();
            }
            else
            {
                // обычный вход Ч показываем меню
                menuPanel.SetActive(true);
                gameController.isGameRunning = false;
            }
        }

        public void OnPlayButton()
        {
            if (menuPanel != null)
                menuPanel.SetActive(false);

            if (gameController != null)
                gameController.StartGame();
        }

        public void OnRestartButton()
        {
            if (menuPanel != null)
                menuPanel.SetActive(false);

            if (gameController != null)
                gameController.RestartGame();
        }

        public void OnQuitButton()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public void ShowGameOver(int score)
        {
            if (menuPanel != null)
                menuPanel.SetActive(true);

            if (scoreText != null)
                scoreText.text = $"Game Over!\nScore: {score}";
        }
    }
}
