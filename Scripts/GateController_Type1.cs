using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GateController_Type1 : MonoBehaviour
{
    [SerializeField]
    private int minLengthRequired = 5;

    [SerializeField]
    private List<PressurePlate_Type1> platesInPuzzle;

    [SerializeField]
    private GameObject doorToOpen;

    private SnakeController snakeController;
    private bool isOpened = false;
    private List<TimidRabbit> allRabbitsInScene;

    private List<bool> lastPlatePressedStates;

    private void Start()
    {
        snakeController = FindObjectOfType<SnakeController>();
        if (snakeController == null)
        {
            Debug.LogError("GateController could not find SnakeController!");
            return;
        }
        allRabbitsInScene = FindObjectsOfType<TimidRabbit>().ToList();

        lastPlatePressedStates = new List<bool>();
        for (int i = 0; i < platesInPuzzle.Count; i++)
        {
            lastPlatePressedStates.Add(false);
        }

        UpdatePlateTexts();
    }

    public void CheckConditions()
    {
        if (isOpened || snakeController == null)
            return;

        List<Vector2Int> rabbitPositions = allRabbitsInScene
            .Select(r => r.GetGridPosition())
            .ToList();
        List<Vector2Int> snakePositions = snakeController.GetBodyPositions();

        for (int i = 0; i < platesInPuzzle.Count; i++)
        {
            bool isCurrentlyPressed =
                platesInPuzzle[i].IsPressed(snakePositions)
                || IsAnyRabbitOnPlate(platesInPuzzle[i], rabbitPositions);

            if (isCurrentlyPressed && !lastPlatePressedStates[i])
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.plateDownSound);
            }
            else if (!isCurrentlyPressed && lastPlatePressedStates[i])
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.plateUpSound);
            }

            lastPlatePressedStates[i] = isCurrentlyPressed;
        }

        int rabbitWeight = 0;
        foreach (PressurePlate_Type1 plate in platesInPuzzle)
        {
            if (IsAnyRabbitOnPlate(plate, rabbitPositions))
            {
                rabbitWeight++;
            }
        }

        int currentSnakeLength = snakeController.GetCurrentLength();
        bool isLengthMet = (currentSnakeLength + rabbitWeight) >= minLengthRequired;

        bool allPlatesPressed = true;
        foreach (bool pressedState in lastPlatePressedStates)
        {
            if (!pressedState)
            {
                allPlatesPressed = false;
                break;
            }
        }

        if (isLengthMet && allPlatesPressed)
        {
            OpenDoorPermanently();
        }
        UpdatePlateTexts();
    }

    private bool IsAnyRabbitOnPlate(PressurePlate_Type1 plate, List<Vector2Int> rabbitPositions)
    {
        return rabbitPositions.Contains(plate.GetGridPosition());
    }

    private void UpdatePlateTexts()
    {
        List<Vector2Int> rabbitPositions = allRabbitsInScene
            .Select(r => r.GetGridPosition())
            .ToList();
        int rabbitWeightOnPlates = 0;
        foreach (PressurePlate_Type1 plate in platesInPuzzle)
        {
            if (IsAnyRabbitOnPlate(plate, rabbitPositions))
            {
                rabbitWeightOnPlates++;
            }
        }

        int remainingWeight = minLengthRequired - rabbitWeightOnPlates;
        foreach (var plate in platesInPuzzle)
        {
            if (plate.textMesh != null && !isOpened)
            {
                plate.textMesh.text = remainingWeight > 0 ? remainingWeight.ToString() : "S";
            }
        }
    }

    private void OpenDoorPermanently()
    {
        isOpened = true;
        if (doorToOpen != null)
        {
            doorToOpen.SetActive(false);
        }
        foreach (var plate in platesInPuzzle)
        {
            if (plate != null)
            {
                plate.OnPuzzleSolved();
            }
        }
    }
}
