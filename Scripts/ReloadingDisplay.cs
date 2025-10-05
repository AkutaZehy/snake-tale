using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadingDisplay : MonoBehaviour
{
    [SerializeField]
    private float fadeInTime = 0.2f;

    [SerializeField]
    private float waitTime = 0.5f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponentInParent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void StartReloadSequence()
    {
        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
            float timer = 0f;
            while (timer < fadeInTime)
            {
                canvasGroup.alpha = timer / fadeInTime;
                timer += Time.deltaTime;
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        yield return new WaitForSeconds(waitTime);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
