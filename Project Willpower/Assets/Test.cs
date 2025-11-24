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

    [Header("LEDGE CLIMB")]
    public Transform wallCheck;
    public Transform ledgeCheck;
    public float checkRadius = 0.1f;
    public float climbDuration = 0.25f;

    private bool isGrounded;
    private bool isClimbingLedge;
    private Vector2 climbStartPos;
    private Vector2 climbEndPos;

    private Rigidbody2D rb;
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
        if (isClimbingLedge) return;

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

        if (isClimbingLedge) return;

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

        DetectLedge();
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void DetectLedge()
    {
        bool touchingWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
        bool spaceAbove = !Physics2D.OverlapCircle(ledgeCheck.position, checkRadius, groundLayer);

        // Player must be in air or walking into wall
        if (touchingWall && spaceAbove && rb.linearVelocityY <= 0f)
        {
            StartLedgeClimb();
        }
    }

    void StartLedgeClimb()
    {
        isClimbingLedge = true;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;

        // Start point = player’s current pos
        climbStartPos = transform.position;

        // End point = ledgeCheck position
        // Move player slightly forward & up
        float direction = transform.localScale.x;
        climbEndPos = new Vector2(
            ledgeCheck.position.x + (0.2f * direction),
            ledgeCheck.position.y + 0.2f
        );

        // Begin coroutine
        StartCoroutine(DoLedgeClimb());
    }

    System.Collections.IEnumerator DoLedgeClimb()
    {
        float t = 0f;

        while (t < climbDuration)
        {
            t += Time.deltaTime;
            float p = t / climbDuration;

            transform.position = Vector2.Lerp(climbStartPos, climbEndPos, p);
            yield return null;
        }

        rb.gravityScale = 3f; // restore gravity (match your settings)
        isClimbingLedge = false;
    }

    // Gizmos
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
        }

        if (ledgeCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ledgeCheck.position, checkRadius);
        }
    }
}
