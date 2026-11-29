using UnityEngine;

public class ElementObstacle : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentHealth;

    [SerializeField] private ElementType element;

    [SerializeField] private FloatingHealthBar healthbar;

    [SerializeField] private float damageOnHit;


    private void Start()
    {
        healthbar.UpdateHealthBar(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (healthbar != null)
            healthbar.UpdateHealthBar(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Projectile"))
        {
            ElementType projectileElement = collision.gameObject.GetComponent<Projectile>().GetElement();

            ElementResult elementResult = ElementUtility.GetElementResult(projectileElement, element);

            if (elementResult == ElementResult.Weak)
                TakeDamage(damageOnHit);
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Projectile"))
        {
            ElementType particleElement = other.gameObject.GetComponent<ParticleDamage>().GetElement();

            ElementResult elementResult = ElementUtility.GetElementResult(particleElement, element);

            if (elementResult == ElementResult.Weak)
                TakeDamage(damageOnHit);
        }
    }
}
