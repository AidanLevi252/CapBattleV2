using UnityEngine;

public class TrainerRespawn : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform spawnPoint;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Respawn()
    {
        Debug.Log("TRAINER RESPAWN: " + gameObject.name);

        if (spawnPoint == null)
        {
            Debug.LogError("Trainer spawn point missing!");
            return;
        }

        transform.position = spawnPoint.position;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.Sleep();
        rb.WakeUp();
    }
}