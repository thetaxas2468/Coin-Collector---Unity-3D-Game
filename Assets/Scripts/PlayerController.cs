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
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;

    private Vector2 moveInput;
    private bool isRunning;

    private float jumpBufferTime = 0.1f;
    private float jumpBufferCounter;
    private bool isJumping;

    private Animator anim;
    public Transform cameraTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        currentSpeed = walkSpeed;
    }

    void Update()
    {
        UpdateAnimator();


    }

    void FixedUpdate()
    {
        jumpBufferCounter -= Time.fixedDeltaTime;
        HandleRun();
        CheckGround();
        HandleMovement();
        HandleJump();
    }

    // INPUT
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
        if (context.performed)
            jumpBufferCounter = jumpBufferTime;
    }

    // MOVEMENT
    void HandleMovement()
    {
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);

        // camera forward/right without vertical tilt
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * input.z + camRight * input.x;

        Vector3 horizontal = moveDir * currentSpeed;

        rb.linearVelocity = new Vector3(
            horizontal.x,
            rb.linearVelocity.y,
            horizontal.z
        );
        if (moveDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1f * Time.deltaTime);
        }
    }

    void HandleRun()
    {
        currentSpeed = isRunning ? runSpeed : walkSpeed;
    }

    // JUMP
    void HandleJump()
    {
        if (jumpBufferCounter > 0f && isGrounded)
        {
            anim.SetTrigger("Jump");
            isJumping = true;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            jumpBufferCounter = 0f;
        }
    }

    // GROUND
    void CheckGround()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics.CheckSphere(
            transform.position,
            groundCheckDistance,
            groundLayer
        );
        if (!wasGrounded && isGrounded)
        {
            isJumping = false;
        }
    }

    // ANIMATION
    void UpdateAnimator()
    {
        if (anim == null) return;

        anim.SetFloat("Speed", moveInput.magnitude * currentSpeed);
        anim.SetBool("IsRunning", isRunning);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsJumping", isJumping);
    }
}