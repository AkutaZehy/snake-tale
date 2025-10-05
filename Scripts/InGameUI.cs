using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameUI : MonoBehaviour
{
    public void OnRetryButtonPressed()
    {
        Debug.Log("Retry button pressed. Reloading current level...");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReloadCurrentLevel();
        }
        else
        {
            Debug.LogWarning("GameManager not found! Reloading scene directly.");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void OnMenuButtonPressed()
    {
        Debug.Log("Back to Menu button pressed. Loading LevelSelect scene...");
        SceneManager.LoadScene("LevelSelect");
    }

    public void OnHintButtonPressed()
    {
        LevelIntro introPanel = FindObjectOfType<LevelIntro>(true);
        if (introPanel != null)
        {
            introPanel.gameObject.SetActive(true);
            introPanel.PlayIntro();
        }
    }
}
