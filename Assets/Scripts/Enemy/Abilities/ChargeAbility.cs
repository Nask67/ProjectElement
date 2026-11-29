using System;
using System.Collections;
using UnityEngine;



[RequireComponent(typeof(Rigidbody))]
public class ChargeAbility : EnemyAbility
{
    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float chargeDuration = 1f;

    [SerializeField] private float windUpDuration = 1f;
    [SerializeField] private float recoveryDuration = 1f;

    [SerializeField] private int damage = 15;

    [SerializeField] private Animator animator;

    private Rigidbody rb;
    private EnemyMovement enemyMovement;
    private Vector3 chargeDirection;

    private Coroutine closeAttackRoutine;
    private bool isCharging;

    private bool isBusy;     // windup + dash + recovery
    private bool isDashing;  // само самият dash

    public bool chargeStarted;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        enemyMovement = GetComponent<EnemyMovement>();
    }



    private void OnEnable()
    {
        isBusy = false;
        isDashing = false;
        if (enemyMovement != null) enemyMovement.enabled = true; // ако е деактивиран по средата на charge (pooling)
    }

    protected override void Execute()
    {
        if (isBusy) return;
        StartCoroutine(ChargeRoutine());
    }

    private IEnumerator ChargeRoutine()
    {
        isBusy = true;

        chargeDirection = (target.position - transform.position).normalized;
        chargeDirection.y = 0f;

        if (enemyMovement != null) enemyMovement.enabled = false;
        StopHorizontalMovement();

        if (animator != null)
        {
            animator.SetTrigger("Charge");
        }
        yield return new WaitForSeconds(windUpDuration);

        isDashing = true;
        yield return new WaitForSeconds(chargeDuration);
        isDashing = false;

        StopHorizontalMovement();
        yield return new WaitForSeconds(recoveryDuration);

        if (enemyMovement != null) enemyMovement.enabled = true;
        isBusy = false;
    }

    private void FixedUpdate()
    {
        if (!isDashing) return;

        Vector3 velocity = chargeDirection * chargeSpeed;

        transform.forward = chargeDirection;

        rb.AddForce(velocity, ForceMode.Impulse);

        //velocity.y = rb.linearVelocity.y;
        //rb.linearVelocity = velocity;
    }

    private void StopHorizontalMovement()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        rb.angularVelocity = Vector3.zero;
        transform.forward = chargeDirection;

    }

    private IEnumerator CloseAttackRoutine(PlayerHealth playerHealth)
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            playerHealth.TakeElementDamage(damage, abilityElement);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (!isDashing) return;

        if (collision.collider.TryGetComponent(out PlayerHealth playerHealth))
            playerHealth.TakeElementDamage(damage, abilityElement);
    }

    //When the enemy is stuck to the player and stays in its collision deal passive damage
    private void OnCollisionStay(Collision collision)
    {
        if (!collision.collider.TryGetComponent(out PlayerHealth playerHealth))
            return;

        if (closeAttackRoutine != null) 
            return;

        if(gameObject.activeSelf)
            closeAttackRoutine = StartCoroutine(CloseAttackRoutine(playerHealth));
    }
    //When exiting the collision stop the coroutine
    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("CollisionExited ");
        Debug.Log("Is closeAttackRoutine null"+ closeAttackRoutine == null);
        if (closeAttackRoutine != null)
        {
            StopCoroutine(closeAttackRoutine);
            closeAttackRoutine = null;
        }
            
    }

}
