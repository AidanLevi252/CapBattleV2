using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int lives = 3;

    public PlayerUI ui;

    void Start()
    {
        if (ui != null)
            ui.UpdateLives(lives);
    }

    public void LoseLife()
    {
        lives--;

        Debug.Log("Lives now: " + lives);

        if (ui != null)
            ui.UpdateLives(lives);

        if (lives <= 0)
        {
            Debug.Log("Player Eliminated");
        }
    }

}