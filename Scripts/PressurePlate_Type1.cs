using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PressurePlate_Type1 : MonoBehaviour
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
        foreach (Vector2Int segmentPos in snakePositions)
        {
            if (segmentPos == this.gridPosition)
                return true;
        }
        return false;
    }

    public void OnPuzzleSolved()
    {
        if (textMesh != null)
        {
            textMesh.text = "S";
            textMesh.color = Color.green;
        }
    }

    public Vector2Int GetGridPosition()
    {
        return gridPosition;
    }
}
