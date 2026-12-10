using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class Character : MonoBehaviour
{
    [Header("Health")]
    public float health = 100;
    public float MaxHP = 100f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Animator & Weapon")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private Weapon weapon;

    [Header("Facing")]
    [SerializeField] private bool facingRight = true;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    public bool isMoving;
    public Slider healthBar;
    public GameObject UiEnd;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        health = MaxHP;
        healthBar.value = health / MaxHP;
        if (weapon == null)
            weapon = GetComponentInChildren<Weapon>();

        // Character tự quyết định vũ khí của mình sẽ đánh "Enemy"
        if (weapon != null)
            weapon.targetTag = "Enemy";
    }

    private void Update()
    {
        HandleInput();
        HandleAttack();
        FlipCharacter();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        MoveCharacter();
    }

    private void HandleInput()
    {
        Keyboard keyboard = Keyboard.current;
        moveDirection = Vector2.zero;

        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                moveDirection.y += 1;

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                moveDirection.y -= 1;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                moveDirection.x -= 1;

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                moveDirection.x += 1;
        }

        moveDirection = moveDirection.normalized;
        isMoving = moveDirection.sqrMagnitude > 0.001f;
    }

    private void HandleAttack()
    {
        if (weapon == null) return;

        bool pressSpace = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
 

        // Chỉ cho đánh khi đang đứng yên
        bool canAttack = !isMoving && (pressSpace);
        weapon.SetAttacking(canAttack);
    }

    private void MoveCharacter()
    {
        rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    private void FlipCharacter()
    {
        if (moveDirection.x > 0 && !facingRight)
            Flip();
        else if (moveDirection.x < 0 && facingRight)
            Flip();
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void UpdateAnimation()
    {
        if (characterAnimator != null)
            characterAnimator.SetBool("dichuyen", isMoving);
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
       
        healthBar.value = health / MaxHP;
        if (health <= 0)
        {
            UiEnd.SetActive(true);
            Destroy(gameObject);
        }
    }

    public void TakeHealth(int amount)
    {
        health += amount;
        if (health > MaxHP)
            health = MaxHP;

        healthBar.value = health / MaxHP;
    }
}
