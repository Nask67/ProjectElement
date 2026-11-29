using UnityEngine;

public class NatureEnemyAnimations : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float enterRange;
    [SerializeField] private float exitRange;


    private EnemyMovement enemyMovement;
    private Rigidbody rb;
    private bool playerIsMoving;

    private Transform target;
    private GameObject playerObj;
    private Rigidbody playerRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();  
        enemyMovement = GetComponent<EnemyMovement>();

        playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) 
            target = playerObj.transform;


        playerRb = playerObj.GetComponent<Rigidbody>();
    }

        private void OnDisable()
    {
        animator.SetBool("IsAttacking",false);
    }

    void Update()
{
    if (target == null) return;

    // Hysteresis: different thresholds for starting and stopping
    float playerVel = playerRb.linearVelocity.magnitude;

    if (playerVel > 0.3f) 
        playerIsMoving = true;
        
    else if (playerVel <= 0.1f) 
        playerIsMoving = false;

    float dist = Vector3.Distance(transform.position, target.position);


    if (dist >= exitRange)
    {
        enemyMovement.FreezePosition(false);
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsStanding", false);
    }
    if (dist <= enterRange)
    {
        enemyMovement.FreezePosition(!playerIsMoving);
        animator.SetBool("IsAttacking", true);
        animator.SetBool("IsStanding",!playerIsMoving);
    }


    // Between enter and exit range: keep the current state
    //Debug.Log("Distance between Player and Nature enemy: " + dist);
}
}