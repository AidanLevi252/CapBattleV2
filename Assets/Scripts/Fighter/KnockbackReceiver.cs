using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class KnockbackReceiver : MonoBehaviour
{
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }


    public void ApplyKnockback(
        Vector3 direction,
        float force
    )
    {
        rb.AddForce(
            direction.normalized * force,
            ForceMode.Impulse
        );

        Debug.Log(
            gameObject.name +
            " received knockback"
        );
    }
}