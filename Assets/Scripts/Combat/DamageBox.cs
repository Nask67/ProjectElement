using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageBox : MonoBehaviour
{
    [SerializeField] private float damage = 1;
    [SerializeField] private float weakHitMultiplier = 2f;
    [SerializeField] private float neutralHitMultiplier = 0.5f;
    [SerializeField] private float damageRate = 1f; // seconds between hits
    [SerializeField] private ElementType element;

    //Keep all the running coroutines for all different enemies in the DamageBox so we can stop them with their colider OnTriggerExit
    private readonly Dictionary<Collider, Coroutine> activeDamageRoutines = new Dictionary<Collider, Coroutine>();

    private void OnTriggerEnter(Collider other)
    {
        //If the coroutine exist, return
        if (activeDamageRoutines.ContainsKey(other))
            return;

        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        EnemyElement enemyElement = other.GetComponent<EnemyElement>();

        if (enemyHealth == null || enemyElement == null)
            return;

        activeDamageRoutines[other] = StartCoroutine(DealDamage(other, enemyHealth, enemyElement));
    }

    private void OnTriggerExit(Collider other)
    {
        if (activeDamageRoutines.TryGetValue(other, out Coroutine routine))
        {
            StopCoroutine(routine);
            activeDamageRoutines.Remove(other);
        }
    }

    private void OnDisable()
    {
        // Stops everything if the box is disabled/destroyed while enemies are inside
        StopAllCoroutines();
        activeDamageRoutines.Clear();
    }


    private IEnumerator DealDamage(Collider other, EnemyHealth enemyHealth, EnemyElement enemyElement)
    {
        ElementResult elementResult = ElementUtility.GetElementResult(element, enemyElement.Element);

        while (other != null && enemyHealth != null && other.gameObject.activeInHierarchy && enemyHealth.GetCurrentHealth() > 0 )
        {
            float finalDamage = damage * PlayerStats.Instance.damageMultiplier;

            if (elementResult == ElementResult.Weak)
                enemyHealth.TakeDamage(finalDamage * weakHitMultiplier);
            else if (elementResult == ElementResult.Neutral)
                enemyHealth.TakeDamage(finalDamage * neutralHitMultiplier);

            

            yield return new WaitForSeconds(damageRate);
        }

        // Enemy was destroyed while inside the box (OnTriggerExit won't fire in that case)
        activeDamageRoutines.Remove(other);
    }
}