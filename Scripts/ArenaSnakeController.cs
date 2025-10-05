using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArenaSnakeController : MonoBehaviour
{
    [Header("Object Prefabs")]
    [SerializeField]
    private GameObject snakeBodyPrefab;

    [SerializeField]
    private GameObject foodPrefab;

    [SerializeField]
    private GameObject poisonPrefab;

    [SerializeField]
    private GameObject rabbitPrefab;

    [Header("UI Controller")]
    [SerializeField]
    private ArenaUIController uiController;

    [Header("Game Settings")]
    [SerializeField]
    private float moveSpeed = 0.2f;

    [SerializeField]
    private float gameDuration = 60f;

    [SerializeField]
    private Vector2Int arenaBounds = new Vector2Int(10, 5);

    private Vector2Int gridPosition;
    private Vector2Int moveDirection;
    private List<Vector2Int> snakeBodyPositions = new List<Vector2Int>();
    private List<GameObject> snakeBodyVisuals = new List<GameObject>();
    private bool isAlive = true;
    private float moveTimer;
    private float gameTimer;
    private float spawnTimer;

    private void Awake()
    {
        gridPosition = Vector2Int.zero;
        moveDirection = Vector2Int.right;
        snakeBodyPositions.Add(gridPosition);
        gameTimer = gameDuration;
    }

    private void Start()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isAlive)
            {
                uiController.TogglePause();
            }
        }

        if (!isAlive || Time.timeScale == 0f)
            return;

        HandleInput();
        HandleTimers();
        HandleMovement();
        HandleSpawning();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            if (moveDirection.y != -1)
                moveDirection = Vector2Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            if (moveDirection.y != 1)
                moveDirection = Vector2Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (moveDirection.x != 1)
                moveDirection = Vector2Int.left;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (moveDirection.x != -1)
                moveDirection = Vector2Int.right;
        }
    }

    private void HandleTimers()
    {
        gameTimer -= Time.deltaTime;
        if (gameTimer <= 0)
        {
            gameTimer = 0;
            GameOver("Time's up!");
        }
        uiController.UpdateTimer(gameTimer);
        uiController.UpdateScore(snakeBodyPositions.Count);
    }

    private void HandleMovement()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveSpeed)
        {
            moveTimer -= moveSpeed;
            Vector2Int nextGridPosition = gridPosition + moveDirection;
            if (nextGridPosition.x > arenaBounds.x)
                nextGridPosition.x = -arenaBounds.x;
            if (nextGridPosition.x < -arenaBounds.x)
                nextGridPosition.x = arenaBounds.x;
            if (nextGridPosition.y > arenaBounds.y)
                nextGridPosition.y = -arenaBounds.y;
            if (nextGridPosition.y < -arenaBounds.y)
                nextGridPosition.y = arenaBounds.y;
            gridPosition = nextGridPosition;
            for (int i = 1; i < snakeBodyPositions.Count; i++)
            {
                if (gridPosition == snakeBodyPositions[i])
                {
                    AudioManager.Instance.PlaySound(AudioManager.Instance.bumpWallSound);
                    GameOver("Collided with self");
                    return;
                }
            }
            bool shouldGrow = false;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(gridPosition, 0.4f);
            foreach (var col in colliders)
            {
                if (col.CompareTag("Food") || col.CompareTag("Rabbit"))
                {
                    shouldGrow = true;
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
                    Destroy(col.gameObject);
                }
                else if (col.CompareTag("Poison"))
                {
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
                    if (snakeBodyPositions.Count > 1)
                    {
                        snakeBodyPositions.RemoveAt(snakeBodyPositions.Count - 1);
                    }
                    else
                    {
                        GameOver("Ate poison at length 1");
                    }
                    Destroy(col.gameObject);
                }
            }
            snakeBodyPositions.Insert(0, gridPosition);
            if (!shouldGrow)
            {
                snakeBodyPositions.RemoveAt(snakeBodyPositions.Count - 1);
            }
            UpdateVisuals();
        }
    }

    private void HandleSpawning()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= 2f)
        {
            spawnTimer = 0;
            SpawnItem(foodPrefab);
            if (gameDuration - gameTimer > 30)
            {
                if (Random.value < 0.2f)
                    SpawnItem(poisonPrefab);
                if (Random.value < 0.1f)
                    SpawnItem(rabbitPrefab);
            }
        }
    }

    private void SpawnItem(GameObject prefab)
    {
        if (prefab == null)
            return;
        Vector2Int spawnPos;
        do
        {
            spawnPos = new Vector2Int(
                Random.Range(-arenaBounds.x, arenaBounds.x),
                Random.Range(-arenaBounds.y, arenaBounds.y)
            );
        } while (snakeBodyPositions.Contains(spawnPos));
        GameObject spawnedItem = Instantiate(prefab, (Vector2)spawnPos, Quaternion.identity);
        if (spawnedItem.TryGetComponent<ArenaRabbit>(out ArenaRabbit rabbit))
        {
            rabbit.Initialize(arenaBounds);
        }
    }

    private void UpdateVisuals()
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
        if (isAlive)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.gameOverSound);
            }
        }
        isAlive = false;
        int finalLength = snakeBodyPositions.Count;
        Debug.Log("GAME OVER! Reason: " + reason + ". Score: " + finalLength);

        int bestScore = PlayerPrefs.GetInt("ArenaBestScore", 0);
        bool isNewBest = finalLength > bestScore;
        if (isNewBest)
        {
            PlayerPrefs.SetInt("ArenaBestScore", finalLength);
            PlayerPrefs.Save();
            Debug.Log("New Best Score: " + finalLength);
        }

        if (uiController != null)
        {
            uiController.ShowGameOverPanel(finalLength, isNewBest);
        }
    }
}
