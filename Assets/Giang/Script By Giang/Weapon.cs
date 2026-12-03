using System.Collections.Generic; // Thêm dòng này để dùng List
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [Header("Cài đặt")]
    public Animator weaponAnimator;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Collider2D swordCollider; // Collider của lưỡi kiếm (tích chọn Is Trigger)

    [Header("Chỉ số vũ khí")]
    public float attackRange = 6f;  // Phạm vi tấn công
    public float attackSpeed = 1f;  // Tốc độ chạy animation đánh
    public int damage = 10;         // Sát thương (int để khớp với Enemy)

    private bool isAttacking;
    private Character character;

    // Danh sách ghi nhớ những kẻ địch đã trúng đòn trong 1 lần vung kiếm
    private List<Enemy> hitEnemies = new List<Enemy>();

    void Start()
    {
        character = GetComponentInParent<Character>();

        if (weaponAnimator == null)
        {
            weaponAnimator = GetComponent<Animator>();
        }

        if (swordCollider == null)
        {
            swordCollider = GetComponent<Collider2D>();
        }

       
    }

    void Update()
    {
        CheckAttackInput();
        UpdateAnimation();
    }

    // Kiểm tra người chơi có bấm nút đánh không
    void CheckAttackInput()
    {
        bool pressSpace = false;
        bool pressMouse = false;

        if (Keyboard.current != null)
        {
            pressSpace = Keyboard.current.spaceKey.isPressed;
        }

        if (Mouse.current != null)
        {
            pressMouse = Mouse.current.leftButton.isPressed;
        }

        // Chỉ được đánh khi nhân vật đang đứng yên
        if (character.isMoving == false && (pressSpace || pressMouse))
        {
            isAttacking = true;
        }
        else
        {
            isAttacking = false;
        }
    }

    // Cập nhật animation và tốc độ đánh
    void UpdateAnimation()
    {
        if (weaponAnimator != null)
        {
            weaponAnimator.SetBool("tancong", isAttacking);
            weaponAnimator.SetFloat("tocdodanh", attackSpeed);
        }
    }

    // Gắn vào Animation Event ở frame BẮT ĐẦU vung kiếm
    public void StartSwing()
    {
        hitEnemies.Clear(); // Xóa danh sách cũ để bắt đầu nhát chém mới

     
    }

 

    // Hàm này gắn vào Animation Event để tự động bắn
    public void Shoot()
    {
        if (bulletPrefab == null) return;

        // Tìm kẻ địch gần nhất trong tầm đánh
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        // Lấy vị trí bắn đạn
        Vector3 spawnPos = transform.position;
        if (firePoint != null)
        {
            spawnPos = firePoint.position;
        }

        // Tạo viên đạn và truyền vị trí địch + sát thương cho nó
        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        BullletStaff bullet = bulletObj.GetComponent<BullletStaff>();

        if (bullet != null)
        {
            bullet.Setup(target.transform.position, damage);
        }
    }

    // Tìm tất cả đối tượng có Tag "Enemy" và chọn con gần nhất trong tầm đánh
    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearestEnemy = null;
        float minDistance = attackRange; // Chỉ tìm những con nằm trong phạm vi attackRange

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;

        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();

            // Chỉ trừ máu nếu con Enemy này CHƯA có trong danh sách đã bị chém
            if (enemy != null && !hitEnemies.Contains(enemy))
            {
                hitEnemies.Add(enemy);    // Đánh dấu là đã trúng đòn
                enemy.TakeDamage(damage); // Trừ máu
            }
        }
    }

    // Vẽ vòng tròn đỏ trong cửa sổ Scene để dễ nhìn phạm vi tấn công
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}