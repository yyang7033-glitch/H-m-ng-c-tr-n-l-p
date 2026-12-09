using UnityEngine;

public class BullletStaff : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    private int damage;
    private string targetTag = "Enemy";
    private Vector3 moveDirection;
    private bool hasHit = false;

    // Weapon sẽ gọi hàm này ngay khi tạo ra viên đạn
    // Để mặc định = "Enemy" nên dù truyền 2 hay 3 tham số đều chạy được
    public void Setup(Vector3 targetPosition, int bulletDamage, string targetTagToHit = "Enemy")
    {
        damage = bulletDamage;
        targetTag = targetTagToHit;

        // Tính hướng bay từ vị trí đạn đến mục tiêu (chỉ tính trục X, Y)
        moveDirection = targetPosition - transform.position;
        moveDirection.z = 0;
        moveDirection = moveDirection.normalized;

        // Xoay đầu mũi tên hướng về mục tiêu
        if (moveDirection != Vector3.zero)
        {
            transform.right = moveDirection;
        }

        // Tự xóa viên đạn sau vài giây
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Cho viên đạn bay thẳng theo hướng đã tính
        transform.position = transform.position + moveDirection * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit == true) return;

        // Kiểm tra xem có chạm đúng Tag mục tiêu ("Enemy" hoặc "Player") không
        if (other.CompareTag(targetTag))
        {
            hasHit = true;

            // Nếu mục tiêu là Enemy thì trừ máu Enemy
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            // Nếu mục tiêu là Character (Player) thì trừ máu Player
            Character player = other.GetComponent<Character>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            // Xóa viên đạn sau khi trúng mục tiêu
            Destroy(gameObject);
        }
    }
}