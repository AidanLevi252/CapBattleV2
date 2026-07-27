using UnityEngine;

public class MatchManager : MonoBehaviour
{
    [Header("Fighters")]
    [SerializeField] private FighterStats playerStats;
    [SerializeField] private FighterStats trainerStats;

    private bool matchOver = false;


    private void Update()
    {
        if (matchOver)
            return;

        CheckMatchState();
    }


    private void CheckMatchState()
    {
        if (playerStats.CurrentStocks <= 0)
        {
            EndMatch("Trainer Wins!");
        }

        else if (trainerStats.CurrentStocks <= 0)
        {
            EndMatch("Player Wins!");
        }
    }


    private void EndMatch(string winner)
    {
        matchOver = true;

        Debug.Log(winner);

        Time.timeScale = 0f;
    }
}