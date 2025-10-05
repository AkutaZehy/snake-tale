using TMPro;
using UnityEngine;

public class ArenaScoreDisplay : MonoBehaviour
{
    public static ArenaScoreDisplay Instance { get; private set; }

    private int bestScore = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        bestScore = PlayerPrefs.GetInt("ArenaBestScore", 0);
    }

    public string GetBestScoreText()
    {
        if (bestScore > 0)
        {
            return "Best: " + bestScore;
        }
        else
        {
            return "No record yet";
        }
    }
}
