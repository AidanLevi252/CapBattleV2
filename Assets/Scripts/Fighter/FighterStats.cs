using UnityEngine;

public class FighterStats : MonoBehaviour
{
    [Header("Stock Settings")]
    [SerializeField] private int startingStocks = 3;

    [Header("Damage Settings")]
    [SerializeField] private float damagePercent = 0f;

    private int currentStocks;

    public float DamagePercent => damagePercent;
    public int CurrentStocks => currentStocks;


    private void Awake()
    {
        currentStocks = startingStocks;
    }


    public void AddDamage(float amount)
    {
        damagePercent += amount;

        Debug.Log(
            gameObject.name +
            " Damage: " +
            damagePercent + "%"
        );
    }


    public void ResetDamage()
    {
        damagePercent = 0f;
    }


    public void LoseStock()
    {
        currentStocks--;

        Debug.Log(
            gameObject.name +
            " Stocks Remaining: " +
            currentStocks
        );
    }
}