
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 6.5f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    [Header("Camera")]
    public Transform playerCamera;
    public float sensitivity = 0.12f;

    private CharacterController controller;
    private Vector2 movementInput;
    private Vector2 lookInput;
    private float verticalVelocity;
    private float pitch;
    private bool running;
    private bool jumpRequested;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        MovePlayer();
        RotateCamera();
    }

    public void SetMovement(Vector2 input)
    {
        movementInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void SetLook(Vector2 input)
    {
        lookInput = input;
    }

    public void SetRunning(bool value)
    {
        running = value;
    }

    public void Jump()
    {
        jumpRequested = true;
    }

    private void MovePlayer()
    {
        Vector3 direction =
            transform.right * movementInput.x +
            transform.forward * movementInput.y;

        float speed = running ? runSpeed : walkSpeed;

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
                verticalVelocity = -2f;

            if (jumpRequested)
                verticalVelocity =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        jumpRequested = false;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    private void RotateCamera()
    {
        if (playerCamera == null)
            return;

        transform.Rotate(
            Vector3.up * lookInput.x * sensitivity
        );

        pitch -= lookInput.y * sensitivity;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        playerCamera.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);

        lookInput = Vector2.zero;
    }
}
