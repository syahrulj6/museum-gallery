using UnityEngine;
using UnityEngine.InputSystem;

public class MovementScript : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;

    [Header("Jump")]
    public float jumpForce = 5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    public bool isGrounded;

    private Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();

        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = false;
        }
    }

    void Update()
    {
        CheckGround();

        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            {
                Jump();
            }
        }

        if (Gamepad.current != null)
        {
            if (Gamepad.current.buttonSouth.wasPressedThisFrame && isGrounded)
            {
                Jump();
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 moveInput = GetMoveInput();

        Vector3 inputDirection =
            new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        Vector3 movement =
            transform.TransformDirection(inputDirection) *
            speed *
            Time.fixedDeltaTime;

        body.MovePosition(body.position + movement);
    }

    void CheckGround()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void Jump()
    {
        body.linearVelocity = new Vector3(
            body.linearVelocity.x,
            0f,
            body.linearVelocity.z
        );

        body.AddForce(
            Vector3.up * jumpForce,
            ForceMode.Impulse
        );
    }

    Vector2 GetMoveInput()
    {
        Vector2 moveInput = Vector2.zero;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                moveInput.x -= 1f;

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                moveInput.x += 1f;

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                moveInput.y -= 1f;

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                moveInput.y += 1f;
        }

        Gamepad gamepad = Gamepad.current;

        if (gamepad != null)
        {
            moveInput += gamepad.leftStick.ReadValue();
        }

        return Vector2.ClampMagnitude(moveInput, 1f);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}