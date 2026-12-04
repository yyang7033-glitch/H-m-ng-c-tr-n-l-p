using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Máu & UI")]
    public int health = 100;
    public float hpNow;
    public Slider healthBar;

    [Header("AI Di chuyển")]
    public float moveSpeed = 2.5f;
    public float detectRange = 6f;
    public float stopDistance = 1f;
    public LayerMask playerLayer;
    public bool facingRight = true;

    [Header("Animation & Weapon")]
    public Animator animator;
    public Weapon weapon;
    public float dieDelay = 1f;
    public GameObject ItemDrop;
    private bool isDead = false;

    void Start()
    {
        hpNow = health;
        if (healthBar != null)
            healthBar.value = 1f;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (weapon == null)
            weapon = GetComponentInChildren<Weapon>();

        // Enemy tự quyết định vũ khí của mình sẽ đánh "Player"
        if (weapon != null)
            weapon.targetTag = "Player";
    }

    void Update()
    {
        if (isDead == true) return;

        Collider2D playerCol = Physics2D.OverlapCircle(transform.position, detectRange, playerLayer);

        if (playerCol != null)
        {
            Transform player = playerCol.transform;
            FlipToPlayer(player);

            float distance = Vector2.Distance(transform.position, player.position);

            if (distance > stopDistance)
            {
                MoveToPlayer(player);
                SetMoveAnimation(true);
                SetWeaponAttack(false);
            }
            else
            {
                SetMoveAnimation(false);
                SetWeaponAttack(true); // Vào tầm dừng -> ra lệnh cho vũ khí đánh
            }
        }
        else
        {
            SetMoveAnimation(false);
            SetWeaponAttack(false);
        }
    }

    void SetWeaponAttack(bool attacking)
    {
        if (weapon != null)
            weapon.SetAttacking(attacking);
    }

    void MoveToPlayer(Transform player)
    {
        Vector2 newPos = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
    }

    void FlipToPlayer(Transform player)
    {
        if (player.position.x > transform.position.x && facingRight == false)
            Flip();
        else if (player.position.x < transform.position.x && facingRight == true)
            Flip();
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x = scale.x * -1;
        transform.localScale = scale;
    }

    void SetMoveAnimation(bool moving)
    {
        if (animator != null)
            animator.SetBool("isMoving", moving);
    }

    public void TakeDamage(int damage)
    {
        if (isDead == true) return;

        hpNow -= damage;
        if (healthBar != null)
            healthBar.value = hpNow / health;

        if (hpNow <= 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
        SetMoveAnimation(false);
        SetWeaponAttack(false); // Chết thì dừng tấn công ngay
        gameObject.tag = "Untagged";

        if (animator != null)
            animator.SetTrigger("die");

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        if (healthBar != null)
            healthBar.gameObject.SetActive(false);

        Instantiate(ItemDrop, transform.position, Quaternion.identity);

        Destroy(gameObject, dieDelay);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}