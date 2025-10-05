using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class LevelIntro : MonoBehaviour
{
    [SerializeField]
    private string levelTitle = "Level Title";

    [TextArea(3, 5)]
    [SerializeField]
    private string levelDescription = "Level description goes here.";

    [SerializeField]
    private float fadeInTime = 0.5f;

    [SerializeField]
    private float displayTime = 3.0f;

    [SerializeField]
    private float fadeOutTime = 1.0f;

    [SerializeField]
    private TextMeshProUGUI titleTextComponent;

    [SerializeField]
    private TextMeshProUGUI descriptionTextComponent;
    private CanvasGroup canvasGroup;

    private Coroutine currentFadeCoroutine = null;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (titleTextComponent != null)
            titleTextComponent.text = levelTitle;
        if (descriptionTextComponent != null)
            descriptionTextComponent.text = levelDescription;

        string sceneName = SceneManager.GetActiveScene().name;
        if (PlayerPrefs.GetInt(sceneName + "_IntroPlayed", 0) == 0)
        {
            PlayIntro();
            PlayerPrefs.SetInt(sceneName + "_IntroPlayed", 1);
        }
        else
        {
            canvasGroup.alpha = 0;
        }
    }

    public void PlayIntro()
    {
        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }
        currentFadeCoroutine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        float timer = 0f;
        while (timer < fadeInTime)
        {
            canvasGroup.alpha = timer / fadeInTime;
            timer += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(displayTime);

        timer = 0f;
        while (timer < fadeOutTime)
        {
            canvasGroup.alpha = 1f - (timer / fadeOutTime);
            timer += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0f;

        currentFadeCoroutine = null;
    }
}
