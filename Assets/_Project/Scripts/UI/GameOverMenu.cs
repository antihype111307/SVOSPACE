using UnityEngine;
using TMPro;

public class GameOverMenu : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI scoreText;

    public void Show(int score)
    {
        panel.SetActive(true);
        scoreText.text = $"Score: {score}";
    }

    public void Restart()
    {
        Time.timeScale = 1f;

        UnityLayer.GameController.RestartRequested = true;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public void Quit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
