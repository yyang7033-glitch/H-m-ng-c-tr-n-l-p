using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Cài đặt")]
    public Animator weaponAnimator;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Collider2D swordCollider;

    [Header("Chỉ số vũ khí")]
    public float attackRange = 6f;  // Phạm vi tấn công
    public float attackSpeed = 1f;  // Tốc độ chạy animation đánh
    public int damage = 10;         // Sát thương

    // Chủ nhân (Character hoặc Enemy) sẽ tự truyền 2 thông số này xuống
    [HideInInspector] public string targetTag = "Enemy";
    private bool isAttacking = false;

    private List<GameObject> hitTargets = new List<GameObject>();

    void Start()
    {
        if (weaponAnimator == null)
            weaponAnimator = GetComponent<Animator>();

        if (swordCollider == null)
            swordCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (weaponAnimator != null)
        {
            weaponAnimator.SetBool("tancong", isAttacking);
            weaponAnimator.SetFloat("tocdodanh", attackSpeed);
        }
    }

    // Character và Enemy gọi hàm này để bật/tắt tấn công
    public void SetAttacking(bool attacking)
    {
        isAttacking = attacking;
    }

    // Animation Event ở frame bắt đầu vung kiếm
    public void StartSwing()
    {
        hitTargets.Clear();
    }

    // Animation Event để bắn đạn
    public void Shoot()
    {
        if (bulletPrefab == null) return;

        GameObject target = FindNearestTarget();
        if (target == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        BullletStaff bullet = bulletObj.GetComponent<BullletStaff>();
        if (bullet != null)
        {
            bullet.Setup(target.transform.position, damage, targetTag);
        }
    }

    GameObject FindNearestTarget()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag(targetTag);
        GameObject nearestTarget = null;
        float minDistance = attackRange;

        foreach (GameObject target in targets)
        {
            float distance = Vector2.Distance(transform.position, target.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTarget = target;
            }
        }

        return nearestTarget;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;

        if (collision.CompareTag(targetTag) && !hitTargets.Contains(collision.gameObject))
        {
            hitTargets.Add(collision.gameObject);

            // Tự gọi hàm TakeDamage(damage) trên bất kỳ script nào gắn ở mục tiêu
            collision.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}