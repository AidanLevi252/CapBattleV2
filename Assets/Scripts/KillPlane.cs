using UnityEngine;

public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
                health.LoseLife();

            if (respawn != null)
                respawn.Respawn();
        }
    }
}