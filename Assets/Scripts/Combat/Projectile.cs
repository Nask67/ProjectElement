using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float damage = 1;
    [SerializeField] private int maxDistance = 20;
    [SerializeField] private int lifeTime = 3;

    [SerializeField] private GameObject onHitparticle;

    private Vector3 startPosition;
    private Rigidbody rb;
    private float timer;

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
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.AddForce(transform.forward * speed, ForceMode.Impulse);
        timer = 0;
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
            //Destroy(gameObject);////////////////////////////
            //ProjectilePool.SharedInstance.ReturnProjectile(this);////////////////////////////

            if (ownerPool != null)
                ownerPool.ReturnProjectile(this);
            else
                Destroy(gameObject);
        }
    }
    void ReturnAfterTime()
    {
        //Return to pool after the lifetime is up
        timer += Time.deltaTime;

        if (timer >= lifeTime)
        {
            timer = 0;

            if (ownerPool != null)
                ownerPool.ReturnProjectile(this);
            else
                Destroy(gameObject);
        }

        CheckDistance();
    }





    //Very Important! Reset ALL properties of the projectile so it behaves as intended on enable
    public void Initialize(Vector3 spawnPosition, Vector3 forward)
    {
        transform.position = spawnPosition;
        transform.forward = forward;

        //rb.linearVelocity = Vector3.zero;
        //rb.angularVelocity = Vector3.zero;

        startPosition = spawnPosition;
    }

    public void SetPool(ProjectilePool pool)
    {
        ownerPool = pool;
    }


    void OnCollisionEnter(Collision collision)
    {
        if(onHitparticle != null)
        {
            Instantiate(onHitparticle,transform.position,transform.rotation);
        }


        if (collision.gameObject.CompareTag("Ground") || rb.linearVelocity.magnitude <= 0.001f)
        {
            if (ownerPool != null)
                ownerPool.ReturnProjectile(this);
            else
                Destroy(gameObject);
            return;
        }


        //Get the enemy health and the enemy element
        EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
        EnemyElement enemyElement = collision.gameObject.GetComponent<EnemyElement>();


        if (enemyHealth == null || enemyElement == null)
            return;


        //Take out the element result from both the projectile and the enemy element
        ElementResult elementResult = ElementUtility.GetElementResult(element,enemyElement.Element);

        //Muiltipy the damage by the multiplier
        float finalDamage = damage * PlayerStats.Instance.damageMultiplier;


        //Apply the damage according to the result
        if (elementResult == ElementResult.Weak)
        {
            enemyHealth.TakeDamage(finalDamage * 2f);
        }
        else if(elementResult == ElementResult.Neutral)
        {
            enemyHealth.TakeDamage(finalDamage * 0.5f);
        }
        else
        {
            return;
        }

        EnemyMovement enemyMovement = collision.gameObject.GetComponent<EnemyMovement>();

        if (enemyMovement == null)
        {
            return;
        }

        if(PlayerStats.Instance.hasOnFireEffect && element == ElementType.Fire)
        {
            enemyHealth.ApplyFireEffect(PlayerStats.Instance.fireDamage, PlayerStats.Instance.fireDamageInterval, PlayerStats.Instance.fireDamageDuration);
        }

        if (PlayerStats.Instance.hasSlowDownEffect && element == ElementType.Ice)
        {
            enemyMovement.ApplySlowDownEffect(PlayerStats.Instance.slowDownAmount, PlayerStats.Instance.slowDownDuration);
        }

        if(ownerPool != null)
            ownerPool.ReturnProjectile(this);
        else
            Destroy(gameObject);
    }
    


    public ElementType GetElement()
    {
        return element;
    }
}



