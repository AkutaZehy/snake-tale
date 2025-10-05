using TMPro;
using UnityEngine;

public class LevelInfoDisplay : MonoBehaviour
{
    private TextMeshProUGUI titleText;

    private void Awake()
    {
        titleText = GetComponent<TextMeshProUGUI>();
        LevelSelectButton.infoDisplay = this;
        HideTitle();
    }

    public void ShowTitle(string text)
    {
        titleText.text = text;
        gameObject.SetActive(true);
    }

    public void HideTitle()
    {
        titleText.text = "";
        gameObject.SetActive(false);
    }
}
