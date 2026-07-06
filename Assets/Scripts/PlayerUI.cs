using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TMP_Text livesText;

    void Update()
    {
        livesText.text = "Lives: " + playerHealth.lives;
    }
}