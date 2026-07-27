using UnityEngine;
using TMPro;

public class MatchHUD : MonoBehaviour
{
    [Header("Fighters")]
    [SerializeField] private FighterStats playerStats;
    [SerializeField] private FighterStats trainerStats;

    [Header("Player UI")]
    [SerializeField] private TMP_Text playerDamageText;
    [SerializeField] private TMP_Text playerStocksText;

    [Header("Trainer UI")]
    [SerializeField] private TMP_Text trainerDamageText;
    [SerializeField] private TMP_Text trainerStocksText;


    private void Update()
    {
        if (playerStats != null)
        {
            playerDamageText.text =
                Mathf.RoundToInt(playerStats.DamagePercent) + "%";

            playerStocksText.text =
                "Stocks: " + playerStats.CurrentStocks;
        }


        if (trainerStats != null)
        {
            trainerDamageText.text =
                Mathf.RoundToInt(trainerStats.DamagePercent) + "%";

            trainerStocksText.text =
                "Stocks: " + trainerStats.CurrentStocks;
        }
    }
}