using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArenaUIController : MonoBehaviour
{
    [Header("In-Game UI")]
    [SerializeField]
    private TextMeshProUGUI scoreText;

    [SerializeField]
    private TextMeshProUGUI timerText;

    [Header("Panels")]
    [SerializeField]
    private GameObject gameOverPanel;

    [SerializeField]
    private GameObject pauseMenuPanel;

    [Header("Game Over UI")]
    [SerializeField]
    private TextMeshProUGUI finalScoreText;

    [SerializeField]
    private GameObject newBestScoreText;

    private bool isPaused = false;

    private void Awake()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        if (newBestScoreText != null)
            newBestScoreText.SetActive(false);
    }

    public void UpdateTimer(float time)
    {
        if (timerText != null)
            timerText.text = "Time: " + Mathf.CeilToInt(time).ToString();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Length: " + score;
    }

    public void ShowGameOverPanel(int finalScore, bool isNewBest)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
            {
                finalScoreText.text = "Score: " + finalScore;
            }
            if (newBestScoreText != null && isNewBest)
            {
                newBestScoreText.SetActive(true);
            }
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f;
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(false);
        }
    }

    public void OnResumeButtonPressed()
    {
        TogglePause();
    }

    public void OnRetryButtonPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMenuButtonPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }
}
