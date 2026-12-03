
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Character : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Animator")]
    [SerializeField] private Animator characterAnimator;
  

    [Header("Facing")]
    [SerializeField] private bool facingRight = true;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    public bool isMoving;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleInput();
        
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
            if (keyboard.wKey.isPressed ||
                keyboard.upArrowKey.isPressed)
                moveDirection.y += 1;

            if (keyboard.sKey.isPressed ||
                keyboard.downArrowKey.isPressed)
                moveDirection.y -= 1;

            if (keyboard.aKey.isPressed ||
                keyboard.leftArrowKey.isPressed)
                moveDirection.x -= 1;

            if (keyboard.dKey.isPressed ||
                keyboard.rightArrowKey.isPressed)
                moveDirection.x += 1;
        }

        moveDirection = moveDirection.normalized;

        isMoving = moveDirection.sqrMagnitude > 0.001f;
        
    }

    private void MoveCharacter()
    {
        rb.MovePosition(
            rb.position + moveDirection
            * moveSpeed * Time.fixedDeltaTime
        );
    }

  
    private void FlipCharacter()
    {
        if (moveDirection.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveDirection.x < 0 && facingRight)
        {
            Flip();
        }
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
        {
            characterAnimator.SetBool(
                "dichuyen", isMoving
            );
        }

    }
}
