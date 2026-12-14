
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float detectionRange = 5f;
    public float stoppingDistance = 2.2f;
    public float chaseSpeed = 1.8f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private EnemyHealth enemyHealth;

    private bool isChasing;
    private float direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        if (player == null || rb == null ||
            (enemyHealth != null && enemyHealth.currentHealth <= 0))
        {
            isChasing = false;

            if (animator != null)
                animator.SetBool("IsWalking", false);

            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        direction = Mathf.Sign(player.position.x - transform.position.x);

        isChasing = distance <= detectionRange &&
                    distance > stoppingDistance;

        if (isChasing && spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0;
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", isChasing);
        }
    }

    void FixedUpdate()
    {
        if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic)
            return;

        if (player == null || !isChasing)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        if (distance > stoppingDistance)
        {
            rb.linearVelocity = new Vector2(
                direction * chaseSpeed,
                rb.linearVelocity.y
            );
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }
}
