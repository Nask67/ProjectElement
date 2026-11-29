using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Speed Variables")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float baseMoveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Rotation")]
    [SerializeField] private bool rotateOnPlayerYAxis;

    [Header("Distances")]
    //The minimum distance that the enemy need to be to the player before moving away from him
    [SerializeField] private float minDistanceTreshold = 2f;

    //The max distance that the enemy can be from the player before moving towards him
    [SerializeField] private float maxDistanceTreshold = 2f;

    [Header("Slow Down Effect when near the target")]
    [SerializeField] private bool slowDownNearTarget;
    [SerializeField] private float slowDownDistance = 2f;


    private Rigidbody rb;
    private Vector3 moveDir;

    private Transform player;
    private float distanceToPlayer;
    private Enemy enemy;

    private bool isFrozen;
    

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();
        enemy = GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        moveSpeed = baseMoveSpeed;
        isFrozen = false;
    }

    void LateUpdate()
    {
        if (GameManager.IsGameActive && !GameManager.IsGamePaused)
        {
            HandleMovement();
            HandleRotation();
            //ClampToSpawnerBounds();
        }
    }
    private void Update()
    {
        moveDir = (player.position - transform.position).normalized;
    }

    //void MoveTowardsPlayer()
    //{
    //    if (player == null)
    //        return;


    //    Vector3 velocity = moveDir * moveSpeed;
    //    velocity.y = rb.linearVelocity.y;

    //    rb.linearVelocity = velocity;
    //}
    void HandleRotation()
    {
        if (player == null)
            return;


        Vector3 direction = moveDir;

        if(!rotateOnPlayerYAxis)
        {
            direction.y = 0f;
        }
        

        if (direction.magnitude < 0.1f) return;

        Quaternion targetRot = Quaternion.LookRotation(direction);

        rb.rotation = Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
    }


    void HandleMovement()
    {
        if (player == null)
            return;


        if (isFrozen)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = 0f;
            vel.z = 0f;
            rb.linearVelocity = vel;
            return;
        }

        distanceToPlayer = Vector3.Distance(player.position, transform.position);

        Vector3 horizontalVelocity;


        //If the player is too far move towards him
        if (distanceToPlayer > maxDistanceTreshold)
        {
            //If the enemy has slow down when near a target enabled halve the move speed
            if(slowDownNearTarget)
            {
                //If the enemy is close enough to the player - slow down
                if(distanceToPlayer < slowDownDistance)
                {
                    horizontalVelocity = moveDir * (moveSpeed/2);
                }
                //If not move normaly
                else
                {
                    horizontalVelocity = moveDir * moveSpeed;
                }
            }
            else
                horizontalVelocity = moveDir * moveSpeed;
        }
        //If the player is too close make distance
        else if (distanceToPlayer < minDistanceTreshold)
        {
            horizontalVelocity = -moveDir * moveSpeed * 0.7f;
        }
        else
        {
            horizontalVelocity = Vector3.zero;
        }

        Vector3 velocity = horizontalVelocity;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    //ApplySlowDownEffect(PlayerStats.Instance.slowDownAmmount, PlayerStats.Instance.slowDownDuration)

    private Coroutine slowDownEffectRoutine;
    public void ApplySlowDownEffect(float slowDownAmount, float duration)
    {
        //If the enemy already has slowDown effect stop the current one and start a new one
        if (slowDownEffectRoutine != null)
            StopCoroutine(slowDownEffectRoutine);

        //Only if the gameobject is active start the coroutine
        if (gameObject.activeSelf)
            slowDownEffectRoutine = StartCoroutine(SlowDownEffectRoutine(slowDownAmount, duration));
        else //If its inactive stop it
        {
            if (slowDownEffectRoutine != null)
                StopCoroutine(slowDownEffectRoutine);
        }
    }

    private IEnumerator SlowDownEffectRoutine(float slowDownAmount, float duration)
    {
        if(moveSpeed != baseMoveSpeed * slowDownAmount)
            moveSpeed *= slowDownAmount;

        yield return new WaitForSeconds(duration);

        moveSpeed = baseMoveSpeed;

        slowDownEffectRoutine = null;
    }


    private void ClampToSpawnerBounds()
    {
        if (enemy == null || enemy.homeSpawner == null) return;

        Vector3 clamped  = enemy.homeSpawner.ClampToBounds(transform.position);


        if (clamped == transform.position) return;

        // Спираме velocity в посоката на излизане
        Vector3 vel = rb.linearVelocity;
        if (!Mathf.Approximately(clamped.x, transform.position.x)) vel.x = 0f;
        if (!Mathf.Approximately(clamped.z, transform.position.z)) vel.z = 0f;
        rb.linearVelocity = vel;

        transform.position = clamped;
    }

    public void FreezePosition(bool freeze)
    {
        isFrozen = freeze;

        // Stop immediately when freezing (keep Y so gravity still works)
        if (freeze)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = 0f;
            vel.z = 0f;
            rb.linearVelocity = vel;
        }
    }
    public void DoubleMoveSpeed()
    {
        moveSpeed *= 2f;
    }
    public void HalveMoveSpeed()
    {
        moveSpeed /= 2f;
    }

}
