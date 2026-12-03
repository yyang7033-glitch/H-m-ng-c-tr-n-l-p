using UnityEngine;

public class BullletStaff : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;

    private float damage;
    private Vector2 moveDirection;

    // Hàm này được Weapon gọi ngay khi sinh ra viên đạn
    public void Setup(Vector2 targetPosition, float bulletDamage)
    {
        damage = bulletDamage;

        // Tính hướng bay từ vị trí đạn tới kẻ địch
        moveDirection = (targetPosition - (Vector2)transform.position).normalized;

        // Xoay đầu viên đạn theo hướng bay
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Tự hủy đạn sau một khoảng thời gian để tránh lag game
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            // Gọi hàm trừ máu trên script của kẻ địch (nếu bạn đã tạo)
            // collision.GetComponent<Enemy>()?.TakeDamage(damage);
            Debug.Log("Trúng kẻ địch! Gây sát thương: " + damage);

            Destroy(gameObject);
        }
    }
}