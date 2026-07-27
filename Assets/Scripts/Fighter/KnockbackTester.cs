using UnityEngine;
using UnityEngine.InputSystem;

public class KnockbackTester : MonoBehaviour
{
    public KnockbackReceiver target;

    private void Update()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            target.ApplyKnockback(
                Vector3.right,
                10f
            );
        }
    }
}