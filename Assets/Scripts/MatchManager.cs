using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class MatchManager : MonoBehaviour
{
    [Header("Fighters")]
    [SerializeField] private FighterStats playerStats;
    [SerializeField] private FighterStats trainerStats;


    [Header("Winner UI")]
    [SerializeField] private GameObject winnerPanel;
    [SerializeField] private TMP_Text winnerText;


    private bool matchOver = false;

    private PlayerControls1 controls;


    private void Awake()
    {
        controls = new PlayerControls1();
    }


    private void OnEnable()
    {
        controls.Enable();

        controls.Player.Restart.performed += RestartMatch;
    }


    private void OnDisable()
    {
        controls.Player.Restart.performed -= RestartMatch;

        controls.Disable();
    }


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

        winnerText.text = winner;

        winnerPanel.SetActive(true);

        Time.timeScale = 0f;
    }


    private void RestartMatch(InputAction.CallbackContext context)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}