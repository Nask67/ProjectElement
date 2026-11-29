
using UnityEngine;

public class ParticleDamage : MonoBehaviour
{
    [SerializeField] private int particleDamage = 10;
    [SerializeField] private float weakHitMultiplier = 2f;
    [SerializeField] private float neutralHitMultiplier = 0.5f;
    [SerializeField] private ElementType element;

    private void OnParticleCollision(GameObject other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        EnemyElement enemyElement = other.GetComponent<EnemyElement>();

        if (enemyHealth == null || enemyElement == null)
            return;


        ElementResult elementResult = ElementUtility.GetElementResult(element, enemyElement.Element);

        float finalDamage = particleDamage * PlayerStats.Instance.damageMultiplier;

        if (elementResult == ElementResult.Weak)
            enemyHealth.TakeDamage(finalDamage * weakHitMultiplier);
        else if (elementResult == ElementResult.Neutral)
            enemyHealth.TakeDamage(finalDamage * neutralHitMultiplier);

        
    }

    public ElementType GetElement()
    {
        return element;
    }
}
