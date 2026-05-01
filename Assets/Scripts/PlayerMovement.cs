using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento horizontal (X y Z)")]
    public float moveSpeed = 6f;

    [Header("Salto (Y)")]
    public float jumpForce = 7f;
    public LayerMask groundMask = ~0;
    public float groundCheckDistance = 0.15f;

    Rigidbody rb;
    Collider col;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        CheckGrounded();
        HandleJump();
    }

    void FixedUpdate()
    {
        HandleMove();
    }

    void HandleMove()
    {
        Vector2 input = ReadMoveInput();
        Vector3 horizontal = new Vector3(input.x, 0f, input.y) * moveSpeed;
        Vector3 velocity = rb.linearVelocity;
        velocity.x = horizontal.x;
        velocity.z = horizontal.z;
        rb.linearVelocity = velocity;
    }

    void HandleJump()
    {
        if (!isGrounded) return;
        var kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame)
        {
            Vector3 v = rb.linearVelocity;
            v.y = jumpForce;
            rb.linearVelocity = v;
        }
    }

    void CheckGrounded()
    {
        Vector3 origin = col.bounds.center;
        float distance = col.bounds.extents.y + groundCheckDistance;
        isGrounded = Physics.Raycast(origin, Vector3.down, distance, groundMask, QueryTriggerInteraction.Ignore);
    }

    Vector2 ReadMoveInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return Vector2.zero;
        float x = 0f, y = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
        Vector2 v = new Vector2(x, y);
        return v.sqrMagnitude > 1f ? v.normalized : v;
    }
}
