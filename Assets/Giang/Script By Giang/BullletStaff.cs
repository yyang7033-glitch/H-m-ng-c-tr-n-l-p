using UnityEngine;

public class BullletStaff : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    private int damage;
    private Vector3 moveDirection;

    // Weapon sẽ gọi hàm này ngay khi tạo ra viên đạn
    public void Setup(Vector3 targetPosition, int bulletDamage)
    {
        damage = bulletDamage;

        // Tính hướng bay từ vị trí đạn đến kẻ địch (chỉ tính trục X, Y)
        moveDirection = targetPosition - transform.position;
        moveDirection.z = 0;
        moveDirection = moveDirection.normalized;

        // Xoay đầu mũi tên hướng về kẻ địch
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
        // Kiểm tra xem có chạm vào đối tượng gắn Tag "Enemy" không
        if (other.CompareTag("Enemy"))
        {
            // Lấy script Enemy và gọi hàm trừ máu
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            // Xóa viên đạn sau khi trúng địch
            Destroy(gameObject);
        }
    }
}