using UnityEngine;

[RequireComponent(typeof(FighterStats))]
[RequireComponent(typeof(KnockbackReceiver))]
public class FighterCombatReceiver : MonoBehaviour
{
    private FighterStats stats;
    private KnockbackReceiver knockback;

    private void Awake()
    {
        stats = GetComponent<FighterStats>();
        knockback = GetComponent<KnockbackReceiver>();
    }


    public void TakeHit(
        float damage,
        float knockbackForce,
        Vector3 attackDirection
    )
    {
        stats.AddDamage(damage);

        float calculatedKnockback =
            knockbackForce + (stats.DamagePercent * 0.05f);


        knockback.ApplyKnockback(
            attackDirection,
            calculatedKnockback
        );

        Debug.Log(
            gameObject.name +
            " took hit. Damage: " +
            stats.DamagePercent +
            "%"
        );
    }
}