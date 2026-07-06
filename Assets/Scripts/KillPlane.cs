using UnityEngine;

public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER HIT: " + other.name);

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health == null)
        {
            Debug.LogError("PlayerHealth NOT FOUND in parent of: " + other.name);
            return;
        }

        Debug.Log("PlayerHealth FOUND via parent: " + health.name);

        PlayerRespawn respawn = health.GetComponent<PlayerRespawn>();

        if (respawn == null)
        {
            Debug.LogError("PlayerRespawn NOT FOUND on Player root");
            return;
        }

        health.LoseLife();
        respawn.Respawn();
    }
}