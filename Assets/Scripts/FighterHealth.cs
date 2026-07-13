using UnityEngine;

public class FighterHealth : MonoBehaviour
{
    public int lives = 3;
    public float damagePercent = 0f;

    public void LoseLife()
    {
        lives--;

        Debug.Log(
            gameObject.name +
            " lives remaining: " +
            lives
        );
    }
}