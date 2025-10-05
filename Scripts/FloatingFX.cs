using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class FloatingFX : MonoBehaviour
{
    [SerializeField]
    private float floatSpeed = 1.0f;

    [SerializeField]
    private float fadeOutTime = 0.5f;

    [SerializeField]
    private float lifetime = 1.0f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {
        StartCoroutine(FadeOutAndDestroy());
    }

    void Update()
    {
        rectTransform.anchoredPosition += Vector2.up * floatSpeed * Time.deltaTime;
    }

    private IEnumerator FadeOutAndDestroy()
    {
        yield return new WaitForSeconds(lifetime - fadeOutTime);

        float timer = 0f;
        while (timer < fadeOutTime)
        {
            canvasGroup.alpha = 1f - (timer / fadeOutTime);
            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
