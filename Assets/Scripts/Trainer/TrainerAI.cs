using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(TrainerCombat))]
public class TrainerAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;


    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;


    [Header("Combat")]
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float slamChance = 0.2f;


    private Rigidbody rb;
    private TrainerCombat combat;

    private float lastAttackTime;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        combat = GetComponent<TrainerCombat>();
    }


    private void FixedUpdate()
    {
        if (player == null)
            return;


        float distance =
            Vector3.Distance(
                transform.position,
                player.position
            );


        if (distance > attackRange)
        {
            MoveTowardPlayer();
        }
        else
        {
            StopMoving();
            TryAttack();
        }


        FacePlayer();
    }


    private void MoveTowardPlayer()
    {
        Vector3 direction =
            (player.position -
            transform.position).normalized;


        Vector3 velocity =
            rb.linearVelocity;


        velocity.x =
            direction.x * moveSpeed;

        velocity.z =
            direction.z * moveSpeed;


        rb.linearVelocity = velocity;
    }


    private void StopMoving()
    {
        Vector3 velocity =
            rb.linearVelocity;


        velocity.x = 0;
        velocity.z = 0;


        rb.linearVelocity = velocity;
    }


    private void FacePlayer()
    {
        Vector3 direction =
            player.position -
            transform.position;


        direction.y = 0;


        if (direction == Vector3.zero)
            return;


        Quaternion targetRotation =
            Quaternion.LookRotation(direction);


        rb.MoveRotation(
            Quaternion.Lerp(
                rb.rotation,
                targetRotation,
                rotationSpeed *
                Time.fixedDeltaTime
            )
        );
    }


    private void TryAttack()
    {
        if (Time.time <
            lastAttackTime +
            attackCooldown)
            return;


        lastAttackTime = Time.time;


        if (Random.value < slamChance)
        {
            combat.SlamAttack();
        }
        else
        {
            combat.LightAttack();
        }
    }
}