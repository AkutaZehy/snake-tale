using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PressurePlate_Type2 : MonoBehaviour
{
    public TextMeshPro textMesh;
    private Vector2Int gridPosition;

    private void Awake()
    {
        textMesh = GetComponentInChildren<TextMeshPro>();
        gridPosition = Vector2Int.RoundToInt(transform.position);
    }

    public bool IsPressed(List<Vector2Int> snakePositions)
    {
        foreach (var pos in snakePositions)
        {
            if (pos == gridPosition)
                return true;
        }
        return false;
    }

    public Vector2Int GetGridPosition()
    {
        return gridPosition;
    }
}
