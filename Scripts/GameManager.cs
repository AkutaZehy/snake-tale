using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void LevelComplete()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetInt(currentSceneName + "_Completed", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("LevelSelect");
    }

    public void ReloadCurrentLevel()
    {
        ReloadingDisplay reloader = FindObjectOfType<ReloadingDisplay>();
        if (reloader != null)
        {
            reloader.StartReloadSequence();
        }
        else
        {
            Debug.LogWarning("ReloadingDisplay not found in scene! Reloading directly.");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        AudioManager.Instance.PlaySound(AudioManager.Instance.gameOverSound);
    }
}
