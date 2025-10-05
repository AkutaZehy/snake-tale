using System.Collections.Generic;
using UnityEngine;

public class ArenaRabbit : MonoBehaviour
{
    private Vector2Int gridPosition;
    private float moveTimer;
    private float moveInterval = 1.0f;
    private Vector2Int arenaBounds;

    public void Initialize(Vector2Int bounds)
    {
        arenaBounds = bounds;
        gridPosition = Vector2Int.RoundToInt(transform.position);
    }

    private void Update()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveInterval)
        {
            moveTimer = 0;
            MoveRandomly();
        }
    }

    private void MoveRandomly()
    {
        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
            Vector2Int.zero,
        };
        Vector2Int moveDirection = directions[Random.Range(0, directions.Length)];
        Vector2Int nextPosition = gridPosition + moveDirection;

        if (Mathf.Abs(nextPosition.x) > arenaBounds.x || Mathf.Abs(nextPosition.y) > arenaBounds.y)
        {
            return;
        }

        gridPosition = nextPosition;
        transform.position = (Vector2)gridPosition;
    }
}
