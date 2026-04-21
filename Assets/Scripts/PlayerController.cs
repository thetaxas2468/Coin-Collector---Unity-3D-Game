using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    private float currentSpeed;

    [Header("Jump")]
    public float jumpForce = 10f;
    public float groundCheckDistance = 0.25f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;

    private Vector2 moveInput;
    private bool isRunning;

    private bool jumpPressed;
    private bool isJumping;

    public float turnSpeed = 3f;

    private Animator anim;
    public Transform cameraTransform;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.constraints =
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        currentSpeed = walkSpeed;
    }

    void Update()
    {
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        HandleRun();
        CheckGround();
        HandleMovement();
        HandleJump();
    }

    // INPUT SYSTEM

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        isRunning = context.ReadValueAsButton();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        // only true while button is pressed this frame
        jumpPressed = context.performed;
    }

    void HandleMovement()
    {
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);

        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 moveDir = camForward * input.z + camRight * input.x;

        if (moveDir.magnitude > 1f)
            moveDir.Normalize();

        Vector3 velocity = rb.linearVelocity;

        velocity.x = moveDir.x * currentSpeed;
        velocity.z = moveDir.z * currentSpeed;

        rb.linearVelocity = velocity;

        // rotate toward movement
        if (moveDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                turnSpeed * Time.fixedDeltaTime
            ));
        }
    }

    void HandleRun()
    {
        currentSpeed = isRunning ? runSpeed : walkSpeed;
    }

    void HandleJump()
    {
        // ONLY jump if grounded AND button pressed
        if (jumpPressed && isGrounded)
        {
            isJumping = true;

            // reset vertical velocity
            Vector3 vel = rb.linearVelocity;
            vel.y = 0f;
            rb.linearVelocity = vel;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // reset input after processing (important)
        jumpPressed = false;
    }

    void CheckGround()
    {
        Vector3 origin = transform.position + Vector3.down * 0.9f;

        isGrounded = Physics.CheckSphere(
            origin,
            groundCheckDistance,
            groundLayer
        );

        if (isGrounded)
            isJumping = false;
    }

    void UpdateAnimator()
    {
        if (!anim) return;

        anim.SetFloat("Speed", moveInput.magnitude * currentSpeed);
        anim.SetBool("IsRunning", isRunning);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsJumping", isJumping);
    }
}