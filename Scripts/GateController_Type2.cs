using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GateController_Type2 : MonoBehaviour
{
    [SerializeField]
    private List<PressurePlate_Type2> platesInPuzzle;

    [SerializeField]
    private GameObject solidDoorPart;

    [SerializeField]
    private GameObject ghostDoorPart;

    [SerializeField]
    private bool startsOpen = false;

    private SnakeController snakeController;
    private bool isDoorOpen;
    private int lastPressedPlatesCount = 0;
    private List<TimidRabbit> allRabbitsInScene;

    private void Start()
    {
        snakeController = FindObjectOfType<SnakeController>();
        if (snakeController == null)
        {
            Debug.LogError("GateController could not find SnakeController!");
            return;
        }
        allRabbitsInScene = FindObjectsOfType<TimidRabbit>().ToList();

        isDoorOpen = startsOpen;
        UpdateDoorVisuals();

        lastPressedPlatesCount = CountPressedPlates();
        UpdatePlateText(lastPressedPlatesCount);
    }

    public void CheckPlatesAndToggleDoor()
    {
        if (snakeController == null)
            return;

        int currentPressedPlatesCount = CountPressedPlates();

        if (currentPressedPlatesCount > lastPressedPlatesCount)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.plateDownSound);
        }
        else if (currentPressedPlatesCount < lastPressedPlatesCount)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.plateUpSound);
        }

        if (currentPressedPlatesCount != lastPressedPlatesCount)
        {
            isDoorOpen = !isDoorOpen;
            UpdateDoorVisuals();
        }

        UpdatePlateText(currentPressedPlatesCount);
        lastPressedPlatesCount = currentPressedPlatesCount;
    }

    private int CountPressedPlates()
    {
        List<Vector2Int> snakePositions = snakeController.GetBodyPositions();
        List<Vector2Int> rabbitPositions = allRabbitsInScene
            .Select(r => r.GetGridPosition())
            .ToList();
        int pressedCount = 0;
        foreach (var plate in platesInPuzzle)
        {
            if (
                plate.IsPressed(snakePositions) || rabbitPositions.Contains(plate.GetGridPosition())
            )
            {
                pressedCount++;
            }
        }
        return pressedCount;
    }

    private void UpdateDoorVisuals()
    {
        if (solidDoorPart != null)
            solidDoorPart.SetActive(!isDoorOpen);
        if (ghostDoorPart != null)
            ghostDoorPart.SetActive(isDoorOpen);
    }

    private void UpdatePlateText(int count)
    {
        foreach (var plate in platesInPuzzle)
        {
            if (plate.textMesh != null)
            {
                bool isToggled = (count % 2 != 0);
                bool finalState = isToggled ^ startsOpen;
                plate.textMesh.text = finalState ? "Y" : "N";
            }
        }
    }
}
