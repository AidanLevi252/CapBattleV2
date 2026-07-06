using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform spawnPoint;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Respawn()
    {
        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint not assigned on PlayerRespawn!");
            return;
        }

        // Move player back to spawn
        transform.position = spawnPoint.position;

      
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

      
        rb.Sleep();
        rb.WakeUp();
    }
}