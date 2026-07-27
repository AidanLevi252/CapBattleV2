using UnityEngine;

public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("KillPlane hit: " + other.name);

        FighterStats stats =
            other.GetComponentInParent<FighterStats>();

        FighterRespawn respawn =
            other.GetComponentInParent<FighterRespawn>();

        if (stats == null)
        {
            Debug.LogError(
                "NO FIGHTER STATS FOUND ON: " + other.name
            );
            return;
        }

        if (respawn == null)
        {
            Debug.LogError(
                "NO FIGHTER RESPAWN FOUND ON: " + other.name
            );
            return;
        }

        stats.LoseStock();
        stats.ResetDamage();

        respawn.Respawn();
    }
}