using UnityEngine;

public class PlayerRespawn: MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform spawnPoint;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("No Rigidbody found on " + gameObject.name);
        }
    }

    public void Respawn()
    {
        Debug.Log("RESPAWN STARTED: " + gameObject.name);

        if (spawnPoint == null)
        {
            Debug.LogError(
                "No spawn point assigned for " + gameObject.name
            );
            return;
        }

        if (rb == null)
        {
            Debug.LogError(
                "No Rigidbody found for " + gameObject.name
            );
            return;
        }

        rb.position = spawnPoint.position;
        rb.rotation = spawnPoint.rotation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Debug.Log(
            "RESPAWN COMPLETE: " + gameObject.name +
            " moved to " + spawnPoint.position
        );
    }
}