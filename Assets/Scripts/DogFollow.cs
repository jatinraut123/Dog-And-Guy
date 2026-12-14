
using UnityEngine;

public class DogFollow : MonoBehaviour
{
    public Transform player;
    public float followDistance = 1.2f;
    public float moveSpeed = 3f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        bool shouldMove = distance > followDistance;

        if (shouldMove)
        {
            float direction = Mathf.Sign(player.position.x - transform.position.x);

            Vector3 targetPosition = new Vector3(
                player.position.x - direction * followDistance,
                transform.position.y,
                transform.position.z
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            if (spriteRenderer != null)
                spriteRenderer.flipX = direction < 0;
        }

        if (animator != null)
            animator.SetBool("IsWalking", shouldMove);
    }
}
