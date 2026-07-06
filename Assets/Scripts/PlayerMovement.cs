using UnityEngine;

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

    private float moveInput;

    public bool IsGrounded { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
     
        moveInput = Input.GetAxisRaw("Horizontal");

       
        IsGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundLayer
        );

       
        if (Input.GetButtonDown("Jump") && IsGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.x = moveInput * moveSpeed;

        
        velocity.z = 0f;

        rb.linearVelocity = velocity;
    }
}