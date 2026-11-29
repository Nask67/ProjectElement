using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;

public class EnemyHealth : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip hurtSound;
    [SerializeField, Range(0f,1f)] private float hurtSoundVolume;

    [SerializeField] private GameObject deathParticle;

    public static event Action OnEnemyKilled;


    //Called in RoomSpawner
    public static event Action<Enemy> OnEnemyKilledRef;

    [SerializeField] private float maxHealth = 3;

    [SerializeField] private float currentHealth;

    [SerializeField] private FloatingHealthBar healthbar;
    private Enemy enemy;


    void Awake()
    {
       enemy = GetComponent<Enemy>();

       healthbar = GetComponentInChildren<FloatingHealthBar>();
    }

    void OnEnable()
    {
        currentHealth = maxHealth;

        if(healthbar != null )
            healthbar.UpdateHealthBar(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if(healthbar != null )
        healthbar.UpdateHealthBar(currentHealth,maxHealth);

        if (hurtSound != null)
        {
            SoundFxManager.instance.PlaySoundEffect(hurtSound, transform, hurtSoundVolume, Random.Range(0.9f, 1.2f));
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        OnEnemyKilled?.Invoke();
        OnEnemyKilledRef?.Invoke(enemy);

        if(deathParticle != null)
        {
            Instantiate(deathParticle,transform.position,transform.rotation);
        }

        if (enemy.OwnerPool != null)
        {
            enemy.ReturnToPool();
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }


    private Coroutine fireEffectRoutine;
    public void ApplyFireEffect(float fireDamage, float interval, float duration)
    {
        //If the enemy already has fire effect stop the current one and start a new one
        if (fireEffectRoutine != null) 
            StopCoroutine(fireEffectRoutine);

        //Only if the gameobject is active start the coroutine
        if(gameObject.activeSelf)
            fireEffectRoutine = StartCoroutine(FireEffectRoutine(fireDamage, interval, duration));
        else //If its inactive stop it
        {
            if (fireEffectRoutine != null)
                StopCoroutine(fireEffectRoutine);
        }
    }

    private IEnumerator FireEffectRoutine(float fireDamage, float interval, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return new WaitForSeconds(interval);
            if (currentHealth <= 0) 
                yield break;

            TakeDamage(fireDamage);
            elapsed += interval;
        }
        fireEffectRoutine = null;
    }
}
