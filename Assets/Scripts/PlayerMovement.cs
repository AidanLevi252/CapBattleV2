using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.25f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private PlayerControls1 controls;

    private Vector2 moveInput;

    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        controls = new PlayerControls1();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        controls.Enable();

        controls.Player.Jump.performed += OnJump;
        controls.Player.Slam.performed += OnSlam;
    }

    private void OnDisable()
    {
        controls.Player.Jump.performed -= OnJump;
        controls.Player.Slam.performed -= OnSlam;

        controls.Disable();
    }

    private void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();

        IsGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundLayer
        );

        Debug.Log(IsGrounded);
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.x = moveInput.x * moveSpeed;
        velocity.z = 0f;

        rb.linearVelocity = velocity;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (!IsGrounded)
            return;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void OnSlam(InputAction.CallbackContext context)
    {
        if (IsGrounded)
            return;

        Debug.Log("SLAM");
    }

}