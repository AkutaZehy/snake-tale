using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TimidRabbit : MonoBehaviour
{
    [SerializeField]
    private Tilemap wallTilemap;

    private SnakeController snakeController;
    private Vector2Int gridPosition;
    private bool isAlive = true;
    private Vector2Int plannedMove = Vector2Int.zero;

    private void Start()
    {
        snakeController = FindObjectOfType<SnakeController>();
        if (wallTilemap == null)
        {
            wallTilemap = FindObjectOfType<Tilemap>();
        }
        gridPosition = Vector2Int.RoundToInt(transform.position);
    }

    public void PlanNextMove(
        Vector2Int snakeHeadPos,
        Vector2Int snakeOldHeadPos,
        Vector2Int snakeMoveDirection
    )
    {
        if (!isAlive)
            return;

        plannedMove = Vector2Int.zero;

        Vector2Int relativePosToSnake = gridPosition - snakeOldHeadPos;
        if (relativePosToSnake.sqrMagnitude <= 9)
        {
            bool isMovingTowards = false;
            if (
                relativePosToSnake.x == 0
                && snakeMoveDirection.y == Mathf.Sign(relativePosToSnake.y)
            )
            {
                isMovingTowards = true;
            }
            else if (
                relativePosToSnake.y == 0
                && snakeMoveDirection.x == Mathf.Sign(relativePosToSnake.x)
            )
            {
                isMovingTowards = true;
            }

            if (isMovingTowards)
            {
                plannedMove = snakeMoveDirection;
            }
        }
    }

    public void ExecuteMove(List<TimidRabbit> allRabbits, List<Vector2Int> snakeBody)
    {
        if (!isAlive)
            return;

        if (plannedMove == Vector2Int.zero)
            return;

        Vector2Int finalMoveDirection = plannedMove;
        Vector2Int nextPosition = gridPosition + finalMoveDirection;

        if (IsPositionBlocked(nextPosition, snakeBody, allRabbits, true))
        {
            finalMoveDirection = new Vector2Int(plannedMove.y, -plannedMove.x);
            nextPosition = gridPosition + finalMoveDirection;

            if (IsPositionBlocked(nextPosition, snakeBody, allRabbits, true))
            {
                finalMoveDirection = new Vector2Int(-plannedMove.y, plannedMove.x);
                nextPosition = gridPosition + finalMoveDirection;
            }
        }

        if (IsPositionBlocked(nextPosition, snakeBody, allRabbits, false))
        {
            bool trappedBySnakeHead = IsTrappedBySnakeHead(snakeBody);
            if (trappedBySnakeHead)
            {
                BeEaten();
            }
            return;
        }

        gridPosition = nextPosition;
        transform.position = (Vector2)gridPosition;
        EatFoodAtPosition(gridPosition);
    }

    private bool IsPositionBlocked(
        Vector2Int pos,
        List<Vector2Int> snakeBody,
        List<TimidRabbit> allRabbits,
        bool ignoreStaticRabbits
    )
    {
        if (wallTilemap.HasTile((Vector3Int)pos))
            return true;
        if (snakeBody.Contains(pos))
            return true;
        foreach (var otherRabbit in allRabbits)
        {
            if (otherRabbit == this || !otherRabbit.IsAlive())
                continue;
            if (ignoreStaticRabbits && otherRabbit.GetPlannedMove() == Vector2Int.zero)
                continue;
            if (pos == otherRabbit.GetGridPosition())
                return true;
        }
        return false;
    }

    private bool IsTrappedBySnakeHead(List<Vector2Int> snakeBody)
    {
        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
        };
        int blockedSides = 0;
        bool bySnakeHead = false;

        foreach (var dir in directions)
        {
            Vector2Int adjacentPos = gridPosition + dir;
            if (wallTilemap.HasTile((Vector3Int)adjacentPos) || snakeBody.Contains(adjacentPos))
            {
                blockedSides++;
                if (adjacentPos == snakeBody[0])
                {
                    bySnakeHead = true;
                }
            }
        }
        return blockedSides == 4 && bySnakeHead;
    }

    private void EatFoodAtPosition(Vector2Int position)
    {
        if (snakeController == null)
            return;
        GameObject item = snakeController.GetItemAtPosition(position);
        if (item != null && (item.CompareTag("Food") || item.CompareTag("Poison")))
        {
            Destroy(item);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
            }
        }
    }

    private void BeEaten()
    {
        Debug.Log("Rabbit is trapped by the snake and eaten!");
        isAlive = false;
        AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
        snakeController.ForceGrow();
        Destroy(gameObject);
    }

    public Vector2Int GetGridPosition()
    {
        return gridPosition;
    }

    public bool IsAlive()
    {
        return isAlive;
    }

    public Vector2Int GetPlannedMove()
    {
        return plannedMove;
    }
}
