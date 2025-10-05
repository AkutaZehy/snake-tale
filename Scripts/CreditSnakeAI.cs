using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CreditSnakeAI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField]
    private float moveSpeed = 0.5f;

    [SerializeField]
    private Vector2Int bounds = new Vector2Int(15, 8);

    [Header("Prefabs")]
    [SerializeField]
    private GameObject bodyPrefab;

    [SerializeField]
    private GameObject foodPrefab;

    private List<Vector2Int> bodyPositions = new List<Vector2Int>();
    private List<GameObject> bodyVisuals = new List<GameObject>();
    private Vector2Int headPosition;
    private float moveTimer;
    private Transform foodTarget;

    private Vector2Int moveDirection = Vector2Int.right;

    void Start()
    {
        headPosition = Vector2Int.zero;
        transform.position = Vector3.zero;
        bodyPositions.Add(headPosition);
        SpawnFood();
    }

    void Update()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveSpeed)
        {
            moveTimer = 0;
            FindClosestFood();
            MoveTowardsTarget();
        }
    }

    void FindClosestFood()
    {
        if (foodTarget == null)
        {
            GameObject[] foods = GameObject.FindGameObjectsWithTag("Food");
            if (foods.Length == 0)
            {
                SpawnFood();
                return;
            }
            foodTarget = foods
                .OrderBy(f => Vector2.Distance(transform.position, f.transform.position))
                .FirstOrDefault()
                .transform;
        }
    }

    void MoveTowardsTarget()
    {
        if (foodTarget == null)
            return;

        Vector2Int targetPos = Vector2Int.RoundToInt(foodTarget.position);
        Vector2Int calculatedMoveDirection = Vector2Int.zero;

        if (targetPos.x != headPosition.x)
        {
            calculatedMoveDirection.x = (int)Mathf.Sign(targetPos.x - headPosition.x);
        }
        else if (targetPos.y != headPosition.y)
        {
            calculatedMoveDirection.y = (int)Mathf.Sign(targetPos.y - headPosition.y);
        }

        if (calculatedMoveDirection != Vector2Int.zero)
        {
            this.moveDirection = calculatedMoveDirection;
        }

        Vector2Int nextPosition = headPosition + this.moveDirection;

        if (
            Mathf.Abs(nextPosition.x) > bounds.x
            || Mathf.Abs(nextPosition.y) > bounds.y
            || (bodyPositions.Count > 1 && bodyPositions.Contains(nextPosition))
        )
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.bumpWallSound);
            ResetSnake();
            return;
        }

        headPosition = nextPosition;
        bodyPositions.Insert(0, headPosition);

        if (headPosition == targetPos)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(AudioManager.Instance.eatSound);
            Destroy(foodTarget.gameObject);
            foodTarget = null;
            SpawnFood();
        }
        else
        {
            bodyPositions.RemoveAt(bodyPositions.Count - 1);
        }

        UpdateVisuals();
    }

    void SpawnFood()
    {
        if (foodPrefab == null)
            return;
        Vector2Int spawnPos;
        do
        {
            spawnPos = new Vector2Int(
                Random.Range(-bounds.x, bounds.x),
                Random.Range(-bounds.y, bounds.y)
            );
        } while (bodyPositions.Contains(spawnPos));
        Instantiate(foodPrefab, (Vector2)spawnPos, Quaternion.identity);
    }

    void ResetSnake()
    {
        foreach (var bodyPart in bodyVisuals)
        {
            Destroy(bodyPart);
        }
        bodyVisuals.Clear();
        bodyPositions.Clear();

        headPosition = Vector2Int.zero;
        transform.position = Vector3.zero;
        bodyPositions.Add(headPosition);
        moveDirection = Vector2Int.right;
    }

    void UpdateVisuals()
    {
        transform.position = (Vector2)headPosition;

        float angle = Vector2.SignedAngle(Vector2.right, (Vector2)moveDirection);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        while (bodyVisuals.Count < bodyPositions.Count - 1)
        {
            if (bodyPrefab != null)
                bodyVisuals.Add(Instantiate(bodyPrefab));
        }
        while (bodyVisuals.Count > bodyPositions.Count - 1)
        {
            if (bodyVisuals.Count > 0)
            {
                Destroy(bodyVisuals[bodyVisuals.Count - 1]);
                bodyVisuals.RemoveAt(bodyVisuals.Count - 1);
            }
        }

        for (int i = 0; i < bodyVisuals.Count; i++)
        {
            if (i < bodyPositions.Count - 1)
                bodyVisuals[i].transform.position = (Vector2)bodyPositions[i + 1];
        }
    }
}
