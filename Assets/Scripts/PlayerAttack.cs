
using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 0.8f;
    public int damage = 1;

    public Transform attackPoint;
    public LayerMask enemyLayer;
    public LayerMask crystalLayer;
    public TMP_Text chargeText;

    public AudioSource sfxSource;
    public AudioClip monsterHit;
    public AudioClip crystalHit;
    public AudioClip megaSlash;

    [Header("Mega Slash Effect")]
    public GameObject megaSlashEffect;
    public float effectDuration = 0.3f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float originalAttackPointX;

    private int hitCount = 0;
    private bool swordCharged = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (attackPoint != null)
            originalAttackPointX = Mathf.Abs(attackPoint.localPosition.x);

        if (megaSlashEffect != null)
            megaSlashEffect.SetActive(false);

        UpdateChargeText();
    }

    void Update()
    {
        // Move AttackPoint according to facing direction
        if (spriteRenderer != null && attackPoint != null)
        {
            Vector3 pos = attackPoint.localPosition;

            pos.x = originalAttackPointX *
                    (spriteRenderer.flipX ? -1f : 1f);

            attackPoint.localPosition = pos;
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            if (animator != null)
                animator.SetTrigger("Attack");

            if (attackPoint == null) return;

            Collider2D[] enemies = Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange,
                enemyLayer
            );

            Collider2D[] crystals = Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange,
                crystalLayer
            );

            EnemyHealth target = null;

            foreach (Collider2D enemy in enemies)
            {
                target = enemy.GetComponentInParent<EnemyHealth>();

                if (target != null)
                    break;
            }

            if (target != null)
            {
                int currentDamage = swordCharged ? 10 : damage;

                if (sfxSource != null)
                {
                    if (swordCharged && megaSlash != null)
                        sfxSource.PlayOneShot(megaSlash);
                    else if (monsterHit != null)
                        sfxSource.PlayOneShot(monsterHit);
                }

                if (swordCharged)
                    ShowMegaSlash();

                target.TakeDamage(currentDamage);

                if (swordCharged)
                {
                    swordCharged = false;
                    hitCount = 0;
                }
                else
                {
                    AddCharge();
                }
            }
            else if (crystals.Length > 0)
            {
                if (sfxSource != null && crystalHit != null)
                    sfxSource.PlayOneShot(crystalHit);

                AddCharge();
            }

            UpdateChargeText();
        }
    }

    void ShowMegaSlash()
    {
        if (megaSlashEffect == null) return;

        StopCoroutine(nameof(HideMegaSlash));
        megaSlashEffect.SetActive(true);
        StartCoroutine(HideMegaSlash());
    }

    IEnumerator HideMegaSlash()
    {
        yield return new WaitForSeconds(effectDuration);
        megaSlashEffect.SetActive(false);
    }

    void AddCharge()
    {
        if (swordCharged) return;

        hitCount++;

        if (hitCount >= 11)
            swordCharged = true;
    }

    void UpdateChargeText()
    {
        if (chargeText == null) return;

        chargeText.text = swordCharged
            ? "SWORD CHARGED"
            : "CHARGE: " + hitCount + " / 11";
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
