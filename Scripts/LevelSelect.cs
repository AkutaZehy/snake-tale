using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(EventTrigger))]
public class LevelSelectButton : MonoBehaviour
{
    [Header("Level Info")]
    [SerializeField]
    private string levelToLoad;

    [SerializeField]
    private string levelTitle;

    [Header("Unlock Requirements")]
    [SerializeField]
    private List<string> requiredLevelsToUnlock;

    [Header("Special Mode")]
    [SerializeField]
    private bool isArenaButton = false;

    private Button button;
    private bool isUnlocked;

    public static LevelInfoDisplay infoDisplay;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(LoadLevel);
        CheckForUnlock();
        SetupEventTriggers();
    }

    private void CheckForUnlock()
    {
        bool allRequirementsMet = true;
        if (requiredLevelsToUnlock.Count > 0)
        {
            foreach (string requiredLevel in requiredLevelsToUnlock)
            {
                if (PlayerPrefs.GetInt(requiredLevel + "_Completed", 0) != 1)
                {
                    allRequirementsMet = false;
                    break;
                }
            }
        }
        isUnlocked = allRequirementsMet;
        button.interactable = isUnlocked;
    }

    private void SetupEventTriggers()
    {
        EventTrigger trigger = GetComponent<EventTrigger>();
        EventTrigger.Entry pointerEnter = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter,
        };
        pointerEnter.callback.AddListener(
            (data) =>
            {
                OnPointerEnter();
            }
        );
        trigger.triggers.Add(pointerEnter);

        EventTrigger.Entry pointerExit = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit,
        };
        pointerExit.callback.AddListener(
            (data) =>
            {
                OnPointerExit();
            }
        );
        trigger.triggers.Add(pointerExit);
    }

    public void OnPointerEnter()
    {
        if (infoDisplay == null)
            return;

        if (isUnlocked)
        {
            if (isArenaButton && ArenaScoreDisplay.Instance != null)
            {
                string displayText =
                    levelTitle + "\n" + ArenaScoreDisplay.Instance.GetBestScoreText();
                infoDisplay.ShowTitle(displayText);
            }
            else
            {
                infoDisplay.ShowTitle(levelTitle);
            }
        }
        else
        {
            infoDisplay.ShowTitle("??? (Locked)");
        }
    }

    public void OnPointerExit()
    {
        if (infoDisplay == null)
            return;
        infoDisplay.HideTitle();
    }

    private void LoadLevel()
    {
        if (isUnlocked)
        {
            SceneManager.LoadScene(levelToLoad);
        }
    }
}
