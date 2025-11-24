using UnityEngine;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    //[SerializeField] private CharacterController2D characterController;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float speed;
    [SerializeField] private float jumpStrength;
    [SerializeField] private float drag;
    [SerializeField] private Collider2D groundCheck;
    [SerializeField] private LayerMask groundLayers;

    private PlayerInputActions playerInputActions;
    private Vector2 moveInput;
    private bool jumpInput;

    private bool isGrounded;

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
    }

    private void Update()
    {
        GetInput();
        Move();

        if (isGrounded && Mathf.Abs(moveInput.x) == 0)
        {
            body.bodyType = RigidbodyType2D.Kinematic;
        }
        else
        {
            body.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    private void FixedUpdate()
    {
        if (isGrounded && moveInput.x == 0)
        {
            body.linearVelocity *= drag;
        }
    }

    //private void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (((1 << collision.gameObject.layer) & groundLayers) != 0)
    //    {
    //        isGrounded = true;
    //    }
    //}

    private void GetInput()
    {
        moveInput = playerInputActions.Player.Move.ReadValue<Vector2>();
        jumpInput = playerInputActions.Player.Jump.triggered;
    }
    
    private void Move()
    {
        if (Mathf.Abs(moveInput.x) > 0)
        {
            body.linearVelocity = new Vector2(moveInput.x * speed, body.linearVelocityY);
        }
        if (jumpInput && isGrounded)
        {
            body.linearVelocity = new Vector2(body.linearVelocityX, 1 * jumpStrength);
        }
    }

    private void CheckGround()
    {

    }
}
