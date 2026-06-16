using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(UnityEngine.CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.2f;
    public float groundCheckDistance = 0.2f;

    private UnityEngine.CharacterController controller;
    private Vector3 velocity;

    private void Start()
    {
        controller = GetComponent<UnityEngine.CharacterController>();
    }

    private void Update()
    {
        Vector2 input = GetMovementInput();
        float currentSpeed = GetCurrentSpeed();

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        controller.Move(move * currentSpeed * Time.deltaTime);

        bool isGrounded = controller.isGrounded || IsGroundedByRaycast();

        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private Vector2 GetMovementInput()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current == null)
        {
            return input;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            input.y += 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            input.y -= 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            input.x += 1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            input.x -= 1f;
        }

        return input.normalized;
    }

    private float GetCurrentSpeed()
    {
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed)
        {
            return sprintSpeed;
        }

        return moveSpeed;
    }

    private bool IsGroundedByRaycast()
    {
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        float rayLength = (controller.height * 0.5f) + groundCheckDistance;
        return Physics.Raycast(rayStart, Vector3.down, rayLength);
    }
}
