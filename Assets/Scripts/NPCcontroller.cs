using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class NPCController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Transform target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.Log("Player not found");
            return;
        }

        target = player.transform;
        Debug.Log("Player found");
    }

    private void FixedUpdate()
    {
        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;

        direction.y = 0f;
        direction.z = 0f;

        if (direction.magnitude < 0.5f)
        {
            rb.linearVelocity = new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );

            return;
        }

        Vector3 velocity = rb.linearVelocity;

        velocity.x = direction.normalized.x * moveSpeed;
        velocity.z = 0f;

        rb.linearVelocity = velocity;
    }
}