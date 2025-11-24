using UnityEngine;

public class Test : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float inputX;
    private bool isRunning;

    private PlayerInputActions playerInputActions;

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get inputs
        inputX = playerInputActions.Player.Move.ReadValue<Vector2>().x;
        isRunning = playerInputActions.Player.Run.triggered;

        // Jump
        if (playerInputActions.Player.Jump.triggered && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        CheckGround();

        // Set movement speed
        float speed = isRunning ? runSpeed : walkSpeed;

        // Move the character
        rb.linearVelocity = new Vector2(inputX * speed, rb.linearVelocity.y);

        // Flip sprite if needed
        if (inputX != 0)
            transform.localScale = new Vector3(Mathf.Sign(inputX), 1, 1);

        if (isGrounded && Mathf.Abs(inputX) == 0)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            //rb.bodyType = RigidbodyType2D.Kinematic;
            print("stationary and should be still as a statue");
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.None;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            //rb.bodyType = RigidbodyType2D.Dynamic;
            print("moving and should be fine");
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // Draw ground check gizmo in editor
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
