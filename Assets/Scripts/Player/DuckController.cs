using UnityEngine;

public class DuckController : MonoBehaviour
{
    // Movement
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        moveInput.Normalize();

        UpdateSpriteDirection();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void UpdateSpriteDirection()
    {
        if (moveInput.x > 0f)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x < 0f)
        {
            spriteRenderer.flipX = false;
        }
    }
}