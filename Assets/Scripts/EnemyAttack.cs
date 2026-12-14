
using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 2.8f;
    public int damage = 1;
    public float attackCooldown = 1.5f;
    public float damageDelay = 0.4f;

    [Header("Target")]
    public Transform player;

    private Animator animator;
    private float nextAttackTime;
    private bool isAttacking;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (player == null)
            Debug.LogError(name + ": Player is not assigned!");

        if (animator == null)
            Debug.LogError(name + ": Animator is missing!");
    }

    void Update()
    {
        if (player == null || isAttacking)
            return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

        if (playerHealth == null || playerHealth.currentHealth <= 0)
            return;

        float distance = Mathf.Abs(
            player.position.x - transform.position.x
        );

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            StartCoroutine(AttackPlayer());
        }
    }

    IEnumerator AttackPlayer()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
            animator.SetTrigger("Attack");

        yield return new WaitForSeconds(damageDelay);

        if (player != null)
        {
            float distance = Mathf.Abs(
                player.position.x - transform.position.x
            );

            if (distance <= attackRange)
            {
                PlayerHealth playerHealth =
                    player.GetComponent<PlayerHealth>();

                if (playerHealth != null &&
                    playerHealth.currentHealth > 0)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log(name + " attacked Player!");
                }
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, attackCooldown - damageDelay)
        );

        isAttacking = false;
    }
}
