using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Nhận phím di chuyển cả ngang (A/D) và dọc (W/S)
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Chuẩn hóa vector để đi chéo không bị nhanh hơn đi thẳng
        moveInput = moveInput.normalized;

        // Lật mặt trái/phải khi bấm A hoặc D
        if (moveInput.x > 0)
            spriteRenderer.flipX = false;
        else if (moveInput.x < 0)
            spriteRenderer.flipX = true;

        // Kích hoạt animation Run khi có bấm phím di chuyển (ngang hoặc dọc)
        anim.SetFloat("Speed", moveInput.sqrMagnitude);
    }

    void FixedUpdate()
    {
        // Di chuyển nhân vật mượt theo vật lý
        rb.linearVelocity = moveInput * moveSpeed;
    }
}