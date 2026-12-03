using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Nhận phím mũi tên hoặc W, A, S, D
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize(); // Giúp đi chéo không bị nhanh hơn đi thẳng

        // Lật mặt nhân vật (và vũ khí đi kèm) theo hướng trái/phải
        if (moveInput.x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else if (moveInput.x < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }

        // Gửi tốc độ sang Animator (nếu đã tạo animation)
        if (anim != null)
        {
            anim.SetFloat("Speed", moveInput.sqrMagnitude);
        }
    }

    void FixedUpdate()
    {
        // Di chuyển nhân vật (chuẩn Unity 6)
        rb.linearVelocity = moveInput * moveSpeed;
    }
}