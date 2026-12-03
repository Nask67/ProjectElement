using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float damage = 1;
    [SerializeField] private int maxDistance = 20;
    [SerializeField] private int lifeTime = 3;

    [SerializeField] private GameObject onHitparticle;

    private Vector3 startPosition;
    private Vector3 launchDirection = Vector3.forward;

    private Rigidbody rb;
    private float timer;

    private bool returned;

    [SerializeField] private ElementType element;

    [SerializeField] private ProjectilePool ownerPool;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
    }

    // Get the Rigidbody when the script instance is being loaded so no Unknown Reference Exception
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }


    //Add the force forward on every enable of the object
    void OnEnable()
    {
        returned = false;        
        timer = 0f;
        Launch();
    }


    // Update is called once per frame
    void Update()
    {
        ReturnAfterTime();
        //Debug.Log(rb.linearVelocity);
    }

    //Temp
    void CheckDistance()
    {
        float distance = Vector3.Distance(startPosition, transform.position);

        if (distance > maxDistance)
        {
            Despawn();
        }
    }
    void ReturnAfterTime()
    {
        //Return to pool after the lifetime is up
        timer += Time.deltaTime;

        if (timer >= lifeTime)
        {
            timer = 0;

            Despawn();
        }

        CheckDistance();
    }


    void Despawn()
    {
        if (returned) return;
        returned = true;
        if (ownerPool != null) ownerPool.ReturnProjectile(this);
        else Destroy(gameObject);
    }




    //Very Important! Reset ALL properties of the projectile so it behaves as intended on enable
    public void Initialize(Vector3 spawnPosition, Vector3 forward)
    {
        launchDirection = forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;

        transform.SetPositionAndRotation(spawnPosition, Quaternion.LookRotation(forward));
        startPosition = spawnPosition;
        rb.linearVelocity = forward.normalized * speed;
        rb.angularVelocity = Vector3.zero;
    }

    private void Launch()
    {
        if (rb == null) return;

        rb.linearVelocity = launchDirection * speed;
        rb.angularVelocity = Vector3.zero;
    }

    public void SetPool(ProjectilePool pool)
    {
        ownerPool = pool;
    }


    void OnCollisionEnter(Collision collision)
    {
        // Several collisions can fire in the same physics step.
        if (returned) return;

        if (onHitparticle != null)
            Instantiate(onHitparticle, transform.position, transform.rotation);

        EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
        EnemyElement enemyElement = collision.gameObject.GetComponent<EnemyElement>();

        if (enemyHealth != null && enemyElement != null)
            ApplyHit(enemyHealth, enemyElement, collision.gameObject);

        // Any collision (ground, wall, prop, enemy) removes the projectile.
        Despawn();
    }

    private void ApplyHit(EnemyHealth enemyHealth, EnemyElement enemyElement, GameObject enemyObject)
    {
        ElementResult elementResult = ElementUtility.GetElementResult(element, enemyElement.Element);

        float finalDamage = damage * PlayerStats.Instance.damageMultiplier;

        if (elementResult == ElementResult.Weak)
            enemyHealth.TakeDamage(finalDamage * 2f);
        else if (elementResult == ElementResult.Neutral)
            enemyHealth.TakeDamage(finalDamage * 0.5f);
        else
            return; // Resisted: no damage and no status effects.

        if (PlayerStats.Instance.hasOnFireEffect && element == ElementType.Fire)
        {
            enemyHealth.ApplyFireEffect(
                PlayerStats.Instance.fireDamage,
                PlayerStats.Instance.fireDamageInterval,
                PlayerStats.Instance.fireDamageDuration);
        }

        if (PlayerStats.Instance.hasSlowDownEffect && element == ElementType.Ice)
        {
            EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();

            if (enemyMovement != null)
            {
                enemyMovement.ApplySlowDownEffect(
                    PlayerStats.Instance.slowDownAmount,
                    PlayerStats.Instance.slowDownDuration);
            }
        }
    }

    public ElementType GetElement()
    {
        return element;
    }
}




