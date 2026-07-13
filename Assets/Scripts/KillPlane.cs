using UnityEngine;

public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER HIT: " + other.name);

        FighterHealth health =
            other.GetComponentInParent<FighterHealth>();

        if (health == null)
        {
            Debug.LogError(
                "FighterHealth NOT FOUND: " + other.name
            );

            return;
        }

        FighterRespawn respawn =
            health.GetComponent<FighterRespawn>();

        if (respawn == null)
        {
            Debug.LogError(
                "FighterRespawn NOT FOUND: " + health.name
            );

            return;
        }

        health.LoseLife();
        respawn.Respawn();
    }
}