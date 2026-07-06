using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int lives = 3;

    public void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            Debug.Log("Player Eliminated");
            
        }
    }
}
