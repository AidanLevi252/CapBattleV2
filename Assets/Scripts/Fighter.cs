using UnityEngine;

public class Fighter : MonoBehaviour
{
    public float damagePercent = 0f;

    public virtual void TakeDamage(float damage)
    {
        damagePercent += damage;

        Debug.Log(
            gameObject.name +
            " Damage: " +
            damagePercent
        );
    }
}