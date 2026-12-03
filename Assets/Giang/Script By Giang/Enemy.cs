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
    public float detectRange = 6f;    // Phạm vi phát hiện Player
    public float stopDistance = 1f;   // Khoảng cách dừng lại khi áp sát
    public LayerMask playerLayer;     // Chọn Layer "Player" trong Inspector
    public bool facingRight = true;

    [Header("Animation")]
    public Animator animator;
    public float dieDelay = 1f;

    private bool isDead = false;

    void Start()
    {
        hpNow = health;
        if (healthBar != null)
        {
            healthBar.value = 1f;
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        if (isDead == true) return;

        // Quét vòng tròn trong phạm vi detectRange xem có đối tượng thuộc Layer "Player" không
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
            }
            else
            {
                SetMoveAnimation(false);
            }
        }
        else
        {
            // Player ra khỏi phạm vi thì đứng yên
            SetMoveAnimation(false);
        }
    }

    void MoveToPlayer(Transform player)
    {
        Vector2 newPos = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
    }

    void FlipToPlayer(Transform player)
    {
        if (player.position.x > transform.position.x && facingRight == false)
        {
            Flip();
        }
        else if (player.position.x < transform.position.x && facingRight == true)
        {
            Flip();
        }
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
        {
            animator.SetBool("isMoving", moving);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead == true) return;

        hpNow -= damage;
        Debug.Log(damage + " damage taken, current HP: " + hpNow + "/" + health);
        if (healthBar != null)
        {
            healthBar.value = hpNow / health;
        }

        if (hpNow <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        SetMoveAnimation(false);
        gameObject.tag = "Untagged";

        if (animator != null)
        {
            animator.SetTrigger("die");
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }

        Destroy(gameObject, dieDelay);
    }

    // Vẽ vòng tròn trong Scene: Vàng = tầm phát hiện, Đỏ = tầm dừng lại
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}