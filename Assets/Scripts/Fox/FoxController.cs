using System.Collections.Generic;
using UnityEngine;

public class FoxController : MonoBehaviour
{
    // Movement
    public float moveSpeed = 2f;
    public float entryDistance = 0.1f;
    public float pathUpdateInterval = 0.25f;

    // Lifetime
    public float minSwimmingLifetime = 5f;
    public float maxSwimmingLifetime = 8f;

    // References
    public GridPathfinding gridPathfinding;
    public Transform duck;
    public Transform waterEntryPoint;
    public Collider2D physicalCollider;
    public GameObject drowningEffectPrefab;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    private static readonly int IsSwimmingParam = Animator.StringToHash("IsSwimming");

    private List<Vector3> currentPath = new List<Vector3>();
    private int currentPathIndex;
    private float pathUpdateTimer;
    private float swimmingLifetime;
    private bool isSwimming;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicalCollider.enabled = false;
    }

    private void Update()
    {
        if (!isSwimming)
        {
            return;
        }
        UpdateSwimmingLifetime();
        UpdatePath();
    }

    private void FixedUpdate()
    {
        if (!isSwimming)
        {
            MoveToWater();
            return;
        }
        FollowPath();
    }

    private void MoveToWater()
    {
        UpdateSpriteDirection(waterEntryPoint.position);
        MoveTowards(waterEntryPoint.position);

        float distanceToEntry = Vector3.Distance(
            rb.position,
            waterEntryPoint.position
        );
        if (distanceToEntry <= entryDistance)
        {
            rb.linearVelocity = Vector2.zero;
            EnterWater();
        }
    }

    private void MoveTowards(Vector3 targetPosition)
    {
        Vector2 direction = (Vector2)targetPosition - rb.position;
        if (direction.sqrMagnitude < 0.0001f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    private void EnterWater()
    {
        isSwimming = true;
        animator.SetBool(IsSwimmingParam, true);
        physicalCollider.enabled = true;
        swimmingLifetime = Random.Range(
            minSwimmingLifetime,
            maxSwimmingLifetime
        );
        CalculatePath();
    }

    private void UpdateSwimmingLifetime()
    {
        swimmingLifetime -= Time.deltaTime;
        if (swimmingLifetime <= 0f)
        {
            Drown();
        }
    }

    private void Drown()
    {
        if (drowningEffectPrefab != null)
        {
            Instantiate(drowningEffectPrefab, transform.position, Quaternion.identity);
        }
        GameManager.Instance.RegisterFoxDrowned();
        Destroy(gameObject);
    }

    private void UpdatePath()
    {
        pathUpdateTimer -= Time.deltaTime;
        if (pathUpdateTimer > 0f)
        {
            return;
        }
        CalculatePath();
        pathUpdateTimer = pathUpdateInterval;
    }

    private void CalculatePath()
    {
        currentPath = gridPathfinding.FindPath(
            transform.position,
            duck.position
        );
        currentPathIndex = 0;
    }

    private void FollowPath()
    {
        if (currentPath.Count == 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        bool isFinalWaypoint = currentPathIndex >= currentPath.Count - 1;
        Vector3 targetPosition = isFinalWaypoint ? duck.position : currentPath[currentPathIndex];

        UpdateSpriteDirection(targetPosition);
        MoveTowards(targetPosition);

        float distanceToTarget = Vector3.Distance(
            rb.position,
            targetPosition
        );
        if (distanceToTarget > 0.05f)
        {
            return;
        }
        if (!isFinalWaypoint)
        {
            currentPathIndex++;
        }
    }

    private void UpdateSpriteDirection(Vector3 targetPosition)
    {
        float directionX = targetPosition.x - transform.position.x;
        if (directionX > 0f)
        {
            spriteRenderer.flipX = true;
        }
        else if (directionX < 0f)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isSwimming || !other.CompareTag("Player"))
        {
            return;
        }
        GameManager.Instance.GameOver();
    }
}