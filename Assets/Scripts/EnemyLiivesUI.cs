using UnityEngine;
using TMPro;

public class EnemyLivesUI : MonoBehaviour
{
    public FighterHealth enemy;
    public TextMeshProUGUI livesText;

    private void Update()
    {
        if (enemy == null)
            return;

        livesText.text = "Enemy Lives: " + enemy.lives;
    }
}