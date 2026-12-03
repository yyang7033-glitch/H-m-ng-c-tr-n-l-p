using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator weaponAnimator;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Weapon Stats")]
    [SerializeField] private float attackRange = 6f;  // Phạm vi tấn công
    [Min(0.1f)]
    [SerializeField] private float attackSpeed = 1f;  // 1 = tốc độ gốc, 2 = nhanh gấp đôi, 0.5 = chậm đi một nửa
    [SerializeField] private float damage = 10f;      // Sát thương

    private bool isAttacking;
    private Character ch;

    private void Start()
    {
        ch = GetComponentInParent<Character>();
        if (weaponAnimator == null)
            weaponAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        HandleAttack();
        UpdateAnimation();
    }

    private void HandleAttack()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        bool keyboardAttack = keyboard != null && keyboard.spaceKey.isPressed;
        bool mouseAttack = mouse != null && mouse.leftButton.isPressed;

        // Chỉ tấn công khi nhân vật đứng yên
        isAttacking = (ch == null || !ch.isMoving) && (keyboardAttack || mouseAttack);
    }

    private void UpdateAnimation()
    {
        if (weaponAnimator != null)
        {
            weaponAnimator.SetBool("tancong", isAttacking);
            weaponAnimator.SetFloat("tocdodanh", attackSpeed);
        }
    }

    // Hàm này được Animation Event gọi tự động khi animation chạy tới đúng frame
    public void Shoot()
    {
        if (bulletPrefab == null) return;

        Transform target = FindNearestEnemy();
        if (target == null) return; // Không có kẻ địch trong tầm đánh thì không bắn

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        BullletStaff bullet = bulletObj.GetComponent<BullletStaff>();
        if (bullet != null)
        {
            bullet.Setup(target.position, damage);
        }
    }

    private Transform FindNearestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = enemy.transform;
            }
        }

        return nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}