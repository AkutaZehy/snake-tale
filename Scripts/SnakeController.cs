using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class SnakeController : MonoBehaviour
{
    [SerializeField]
    private GameObject snakeBodyPrefab;

    [SerializeField]
    private Tilemap wallTilemap;

    [SerializeField]
    private GameObject invalidMoveFXPrefab;

    [SerializeField]
    private float keyRepeatDelay = 0.3f;

    [SerializeField]
    private float keyRepeatRate = 0.1f;

    [SerializeField]
    private int initialLength = 1;

    private Vector2Int gridPosition;
    private Vector2Int moveDirection;
    private List<Vector2Int> snakeBodyPositions;
    private List<GameObject> snakeBodyVisuals;
    private bool isAlive = true;

    private float keyRepeatTimer;
    private bool isWaitingForFirstRepeat;

    private void Awake()
    {
        if (GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
            rb.isKinematic = true;
            rb.gravityScale = 0;
        }
        if (GetComponent<Collider2D>() == null)
        {
            gameObject.AddComponent<BoxCollider2D>();
        }

        gridPosition = Vector2Int.RoundToInt(transform.position);
        moveDirection = Vector2Int.right;

        snakeBodyPositions = new List<Vector2Int>();
        snakeBodyVisuals = new List<GameObject>();

        for (int i = 0; i < initialLength; i++)
        {
            snakeBodyPositions.Add(gridPosition);
        }

        for (int i = 0; i < initialLength - 1; i++)
        {
            GameObject newBodyPart = Instantiate(snakeBodyPrefab);
            snakeBodyVisuals.Add(newBodyPart);
        }

        UpdateSnakeVisuals();
        Debug.Log($"Snake initialized at position: {gridPosition} with length: {initialLength}");
    }

    private void Update()
    {
        if (isAlive)
        {
            HandleInput();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Exit"))
        {
            Debug.Log("LEVEL COMPLETE! Touched the Exit Portal.");
            AudioManager.Instance.PlaySound(AudioManager.Instance.levelCompleteSound);
            isAlive = false;
            GameManager.Instance.LevelComplete();
        }
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            ProcessInput(Vector2Int.up);
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            ProcessInput(Vector2Int.down);
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            ProcessInput(Vector2Int.left);
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            ProcessInput(Vector2Int.right);
        else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            ProcessHold(Vector2Int.up);
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            ProcessHold(Vector2Int.down);
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            ProcessHold(Vector2Int.left);
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            ProcessHold(Vector2Int.right);

        if (
            Input.GetKeyUp(KeyCode.UpArrow)
            || Input.GetKeyUp(KeyCode.W)
            || Input.GetKeyUp(KeyCode.DownArrow)
            || Input.GetKeyUp(KeyCode.S)
            || Input.GetKeyUp(KeyCode.LeftArrow)
            || Input.GetKeyUp(KeyCode.A)
            || Input.GetKeyUp(KeyCode.RightArrow)
            || Input.GetKeyUp(KeyCode.D)
        )
        {
            keyRepeatTimer = 0;
            isWaitingForFirstRepeat = false;
        }
    }

    private void ProcessInput(Vector2Int inputDirection)
    {
        Vector2Int selfBodyDirection = Vector2Int.zero;
        if (snakeBodyPositions.Count > 1)
        {
            selfBodyDirection = snakeBodyPositions[0] - snakeBodyPositions[1];
        }
        if (inputDirection == -selfBodyDirection && selfBodyDirection != Vector2Int.zero)
        {
            moveDirection = selfBodyDirection;
            AudioManager.Instance.PlaySound(AudioManager.Instance.invalidMoveSound);
            Debug.Log("Invalid move: Cannot reverse direction.");
            if (invalidMoveFXPrefab != null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null)
                {
                    Camera mainCamera = Camera.main;

                    Vector2 screenPoint = mainCamera.WorldToScreenPoint(transform.position);

                    GameObject fxInstance = Instantiate(invalidMoveFXPrefab, canvas.transform);

                    fxInstance.GetComponent<RectTransform>().position = screenPoint;
                }
            }
            return;
        }
        moveDirection = inputDirection;
        ExecuteMove();
        isWaitingForFirstRepeat = true;
        keyRepeatTimer = keyRepeatDelay;
    }

    private void ProcessHold(Vector2Int holdDirection)
    {
        if (holdDirection == moveDirection)
        {
            keyRepeatTimer -= Time.deltaTime;
            if (keyRepeatTimer <= 0)
            {
                ExecuteMove();
                keyRepeatTimer = isWaitingForFirstRepeat ? keyRepeatRate : keyRepeatRate;
                isWaitingForFirstRepeat = false;
            }
        }
    }

    private void ExecuteMove()
    {
        if (!isAlive)
            return;

        Vector2Int positionBeforeMove = gridPosition;
        Vector2Int nextGridPosition = gridPosition + moveDirection;

        if (wallTilemap.HasTile((Vector3Int)nextGridPosition))
        {
            if (CameraShake.Instance != null)
                CameraShake.Instance.TriggerShake(0.15f, 0.05f);
            AudioManager.Instance.PlaySound(AudioManager.Instance.bumpWallSound);
            return;
        }
        if (
            Physics2D.OverlapCircle((Vector2)nextGridPosition, 0.4f, LayerMask.GetMask("Obstacles"))
        )
        {
            if (CameraShake.Instance != null)
                CameraShake.Instance.TriggerShake(0.15f, 0.05f);
            AudioManager.Instance.PlaySound(AudioManager.Instance.bumpWallSound);
            return;
        }

        TimidRabbit[] allRabbits = FindObjectsOfType<TimidRabbit>();
        List<Vector2Int> currentSnakeBody = GetBodyPositions();

        foreach (var rabbit in allRabbits)
        {
            rabbit.PlanNextMove(nextGridPosition, positionBeforeMove, this.moveDirection);
        }
        foreach (var rabbit in allRabbits)
        {
            rabbit.ExecuteMove(allRabbits.ToList(), currentSnakeBody);
        }

        List<Vector2Int> nextBodyPositions = new List<Vector2Int>(snakeBodyPositions);
        nextBodyPositions.Insert(0, nextGridPosition);
        if (nextBodyPositions.Count > 1)
        {
            nextBodyPositions.RemoveAt(nextBodyPositions.Count - 1);
        }
        for (int i = 1; i < nextBodyPositions.Count; i++)
        {
            if (nextGridPosition == nextBodyPositions[i])
            {
                GameOver("collided with self on turn");
                return;
            }
        }

        gridPosition = nextGridPosition;

        GameObject itemAtPos = GetItemAtPosition(gridPosition);
        bool ateGrowthFood = itemAtPos != null && itemAtPos.CompareTag("Food");
        bool atePoisonFood = itemAtPos != null && itemAtPos.CompareTag("Poison");

        snakeBodyPositions.Insert(0, gridPosition);

        if (ateGrowthFood)
        {
            Destroy(itemAtPos);
            AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
        }
        else if (atePoisonFood)
        {
            if (snakeBodyPositions.Count > 1)
            {
                if (snakeBodyPositions.Count == 2)
                {
                    Destroy(itemAtPos);
                    snakeBodyPositions.Clear();
                    GameOver("ate poison with length 1");
                    foreach (var bodyPart in snakeBodyVisuals)
                    {
                        if (bodyPart != null)
                            Destroy(bodyPart);
                    }
                    snakeBodyVisuals.Clear();
                    transform.position = new Vector3(gridPosition.x, gridPosition.y, 0);
                    return;
                }
                snakeBodyPositions.RemoveAt(snakeBodyPositions.Count - 1);
                snakeBodyPositions.RemoveAt(snakeBodyPositions.Count - 1);
                AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
            }
            Destroy(itemAtPos);
        }
        else
        {
            snakeBodyPositions.RemoveAt(snakeBodyPositions.Count - 1);
        }

        while (snakeBodyVisuals.Count < snakeBodyPositions.Count - 1)
        {
            GameObject newBodyPart = Instantiate(snakeBodyPrefab);
            snakeBodyVisuals.Add(newBodyPart);
        }
        while (snakeBodyVisuals.Count > snakeBodyPositions.Count - 1)
        {
            if (snakeBodyVisuals.Count > 0)
            {
                Destroy(snakeBodyVisuals[snakeBodyVisuals.Count - 1]);
                snakeBodyVisuals.RemoveAt(snakeBodyVisuals.Count - 1);
            }
        }

        UpdateSnakeVisuals();

        foreach (var controller in FindObjectsOfType<GateController_Type1>())
        {
            controller.CheckConditions();
        }
        foreach (var controller in FindObjectsOfType<GateController_Type2>())
        {
            controller.CheckPlatesAndToggleDoor();
        }
    }

    public Vector2Int GetHeadPosition()
    {
        return gridPosition;
    }

    public List<Vector2Int> GetBodyPositions()
    {
        return new List<Vector2Int>(snakeBodyPositions);
    }

    public int GetCurrentLength()
    {
        return snakeBodyPositions.Count;
    }

    public GameObject GetItemAtPosition(Vector2Int pos)
    {
        foreach (GameObject food in GameObject.FindGameObjectsWithTag("Food"))
        {
            if (Vector2Int.RoundToInt(food.transform.position) == pos)
                return food;
        }
        foreach (GameObject poison in GameObject.FindGameObjectsWithTag("Poison"))
        {
            if (Vector2Int.RoundToInt(poison.transform.position) == pos)
                return poison;
        }
        return null;
    }

    public void ForceGrow()
    {
        if (snakeBodyPositions.Count > 0)
        {
            snakeBodyPositions.Add(snakeBodyPositions[snakeBodyPositions.Count - 1]);
        }
        GameObject newBodyPart = Instantiate(snakeBodyPrefab);
        snakeBodyVisuals.Add(newBodyPart);
        UpdateSnakeVisuals();
        Debug.Log("Snake was forced to grow! New length: " + GetCurrentLength());
    }

    private void UpdateSnakeVisuals()
    {
        transform.position = new Vector3(gridPosition.x, gridPosition.y, 0);

        float angle = Vector2.SignedAngle(Vector2.right, moveDirection);

        transform.rotation = Quaternion.Euler(0, 0, angle);

        while (snakeBodyVisuals.Count < snakeBodyPositions.Count - 1)
        {
            GameObject newBodyPart = Instantiate(snakeBodyPrefab);
            snakeBodyVisuals.Add(newBodyPart);
        }
        while (snakeBodyVisuals.Count > snakeBodyPositions.Count - 1)
        {
            if (snakeBodyVisuals.Count > 0)
            {
                Destroy(snakeBodyVisuals[snakeBodyVisuals.Count - 1]);
                snakeBodyVisuals.RemoveAt(snakeBodyVisuals.Count - 1);
            }
        }

        for (int i = 0; i < snakeBodyVisuals.Count; i++)
        {
            if (i < snakeBodyPositions.Count - 1)
            {
                Vector2Int bodyPos = snakeBodyPositions[i + 1];
                snakeBodyVisuals[i].transform.position = new Vector3(bodyPos.x, bodyPos.y, 0);
            }
        }
    }

    private void GameOver(string reason)
    {
        isAlive = false;
        Debug.Log("GAME OVER! Reason: " + reason);
        GameManager.Instance.ReloadCurrentLevel();
    }
}
