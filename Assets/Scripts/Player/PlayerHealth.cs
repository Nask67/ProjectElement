using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerHealth : MonoBehaviour
{
    [Header("Sound")]

    [SerializeField] private AudioClip hurtSound;
    [SerializeField, Range(0f,1f)] private float hurtSoundVolume;


    public float health;
    public float bonusHealth;
    public float armor = 0;

    

    public static event Action OnPlayerDied;
    [SerializeField] private PlayerHealthbar healthbar;

    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float immunityTime = 1;

    private bool isImmune;

    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //private void OnEnable()
    //{
    //    ArmorPiece.OnArmorPieceEquiped += AddArmor;
    //    ArmorPiece.OnArmorPieceUnequiped += RemoveArmor;
    //}
    //private void OnDisable()
    //{
    //    ArmorPiece.OnArmorPieceEquiped -= AddArmor;
    //    ArmorPiece.OnArmorPieceUnequiped -= RemoveArmor;
    //}

    void Start()
    {
        health = maxHealth;
        if(healthbar != null)
            {
                healthbar.UpdateHealthBar(health,maxHealth);
            }
        //Debug.Log(health);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.IsGameActive && !GameManager.IsGamePaused)
        {
            if (health <= 0)
            {

                //Debug.Log("Player Died");
                gameObject.SetActive(false);
                OnPlayerDied?.Invoke();
            }
            UpdateImmunity();
        }
    }
    public void AddHealth(float amount)
    {
        health += amount;
    }

    public void RemoveHealth(float amount)
    {
        if(health - amount > 0)
        {
            health -= amount;
        }
    }

    //public void TakeDamage(float damage)
    //{
    //    if(!isImmune)
    //    {
    //        health -= damage;
    //        isImmune = true;
    //        //Debug.Log(health);
    //    }
    //}

    public void TakeElementDamage(float damage, ElementType element)
    {
        if (!isImmune)
        {
            float finalDamage = 0f;

            switch (element)
            {
                case ElementType.Fire:
                    finalDamage = damage * PlayerStats.Instance.fireVulnerabilityPercentage;
                    break;

                case ElementType.Ice:
                    finalDamage = damage * PlayerStats.Instance.iceVulnerabilityPercentage;
                    break;

                case ElementType.Nature:
                    finalDamage = damage * PlayerStats.Instance.natureVulnerabilityPercentage;
                    break;

                case ElementType.Rock:
                    finalDamage = damage * PlayerStats.Instance.rockVulnerabilityPercentage;
                    break;
            }

            health -= finalDamage;
            health = Mathf.Clamp(health, 0f, maxHealth);

            isImmune = true;

            if(hurtSound != null)
            {
                SoundFxManager.instance.PlaySoundEffect(hurtSound, transform, hurtSoundVolume, Random.Range(0.8f, 1.2f));
            }

            if (healthbar != null)
            {
                healthbar.UpdateHealthBar(health, maxHealth);
            }
            else
            {
                Debug.Log("Healthbar didn't update");
            }
        }
    }
    public void AddArmor(float amount)
    {
        armor += amount;
    }

    public void RemoveArmor(float amount)
    {
        if(armor - amount >= 0)
        {
            armor -= amount;
        }     
    }

    public void UpdateImmunity()
    {
        if (!isImmune) return;

        timer += Time.deltaTime;

        if (timer >= immunityTime)
        {
            timer = 0;
            isImmune = false;
        }
    }

}
