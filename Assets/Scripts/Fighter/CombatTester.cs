using UnityEngine;
using UnityEngine.InputSystem;

public class CombatTester : MonoBehaviour
{
    public FighterCombatReceiver target;


    private void Update()
    {
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            target.TakeHit(
                10f,
                8f,
                Vector3.right
            );
        }
    }
}