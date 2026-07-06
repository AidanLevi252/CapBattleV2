using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public TMP_Text livesText;

    public void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }
}