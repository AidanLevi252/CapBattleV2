using UnityEngine;

public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        FighterStats stats = other.GetComponentInParent<FighterStats>();
        FighterRespawn respawn = other.GetComponentInParent<FighterRespawn>();

        Debug.Log("KillPlane hit: " + other.name);

        if (stats == null)
        {
            Debug.LogError("No FighterStats found on: " + other.name);
            return;
        }

        if (respawn == null)
        {
            Debug.LogError("No FighterRespawn found on: " + other.name);
            return;
        }

        Debug.Log("Respawning fighter: " + respawn.gameObject.name);

        stats.LoseStock();
        stats.ResetDamage();

        respawn.Respawn();
    }
}