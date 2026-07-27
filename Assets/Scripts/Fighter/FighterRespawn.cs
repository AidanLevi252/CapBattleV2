using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FighterRespawn : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;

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
        Debug.Log("Respawn called on: " + gameObject.name);

        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint not assigned on " + gameObject.name);
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        rb.Sleep();
        rb.WakeUp();

        Debug.Log(gameObject.name + " respawned at " + spawnPoint.position);
    }
}