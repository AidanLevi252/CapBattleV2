using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat")]
    [SerializeField] private float lightDamage = 8f;
    [SerializeField] private float lightKnockback = 6f;
    [SerializeField] private float lightRange = 2f;

    [Header("Slam")]
    [SerializeField] private float slamDamage = 20f;
    [SerializeField] private float slamKnockback = 14f;
    [SerializeField] private float slamRange = 3f;
    [SerializeField] private float slamCooldown = 5f;

    private float lastSlamTime = -100f;

    private PlayerControls1 controls;


    private void Awake()
    {
        controls = new PlayerControls1();
    }


    private void OnEnable()
    {
        controls.Enable();

        controls.Player.LightAttack.performed += OnLightAttack;
        controls.Player.Slam.performed += OnSlam;
    }


    private void OnDisable()
    {
        controls.Player.LightAttack.performed -= OnLightAttack;
        controls.Player.Slam.performed -= OnSlam;

        controls.Disable();
    }


    private void OnLightAttack(InputAction.CallbackContext context)
    {
        LightAttack();
    }


    private void OnSlam(InputAction.CallbackContext context)
    {
        SlamAttack();
    }


    public void LightAttack()
    {
        Attack(
            lightDamage,
            lightKnockback,
            lightRange
        );
    }


    public void SlamAttack()
    {
        if (Time.time < lastSlamTime + slamCooldown)
        {
            return;
        }

        lastSlamTime = Time.time;

        Attack(
            slamDamage,
            slamKnockback,
            slamRange
        );
    }


    private void Attack(
        float damage,
        float knockback,
        float range
    )
    {
        Vector3 center =
            transform.position +
            transform.forward * (range * 0.5f);


        Collider[] hits =
            Physics.OverlapSphere(center, range);


        HashSet<FighterCombatReceiver> hitTargets =
            new HashSet<FighterCombatReceiver>();


        foreach (Collider hit in hits)
        {
            FighterCombatReceiver receiver =
                hit.GetComponentInParent<FighterCombatReceiver>();


            if (receiver == null)
                continue;


            if (receiver.gameObject == gameObject)
                continue;


            if (!hitTargets.Add(receiver))
                continue;


            Vector3 direction =
                (receiver.transform.position -
                transform.position).normalized;


            receiver.TakeHit(
                damage,
                knockback,
                direction
            );


            Debug.Log("Hit: " + receiver.name);
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector3 lightCenter =
            transform.position +
            transform.forward * (lightRange * 0.5f);

        Gizmos.DrawWireSphere(
            lightCenter,
            lightRange
        );


        Gizmos.color = Color.blue;

        Vector3 slamCenter =
            transform.position +
            transform.forward * (slamRange * 0.5f);

        Gizmos.DrawWireSphere(
            slamCenter,
            slamRange
        );
    }
}