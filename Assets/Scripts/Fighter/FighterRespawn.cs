using UnityEngine;

public class FighterRespawn : MonoBehaviour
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
        if (spawnPoint == null)
        {
            Debug.LogError(
                "SpawnPoint not assigned on FighterRespawn!"
            );
            return;
        }

        transform.position = spawnPoint.position;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.Sleep();
        rb.WakeUp();
    }
}