using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    [Header("Multipliers")]
    public float speedMultiplier = 1f;
    public float damageMultiplier = 1f;
    public float healthBonus = 0f;

    [Header("Damage Resistance")]
    public float fireVulnerabilityPercentage = 1.0f;
    public float iceVulnerabilityPercentage = 1.0f;
    public float natureVulnerabilityPercentage = 1.0f;
    public float rockVulnerabilityPercentage = 1.0f;

    [Header("Fire Effect")]
    public bool hasOnFireEffect = false;
    public float fireDamage = 5f;
    public float fireDamageInterval = 1f;
    public float fireDamageDuration = 3f;

    [Header("SlowDown Effect")]
    public bool hasSlowDownEffect = false;
    public float slowDownAmount = 0.5f;
    public float slowDownDuration = 3f;

    void Awake()
    {
        if (Instance)
        {
            DestroyImmediate(gameObject);
            return;
        }

        Instance = this;
    }


    public void ApplyEffect(PlayerEffectData effect)
    {
        foreach (PlayerEffectData.StatModifier modifier in effect.modifiers)
        {
            ApplyModifier(modifier);
        }
    }

    public void RemoveEffect(PlayerEffectData effect)
    {
        foreach (PlayerEffectData.StatModifier modifier in effect.modifiers)
        {
            RemoveModifier(modifier);
        }
    }

    //This method uses the StatModifier field of the scriptable object we pass in and applies the value based on the StatType
    private void ApplyModifier(PlayerEffectData.StatModifier modifier)
    {
        switch (modifier.statToModify)
        {
            case StatType.Speed:
                speedMultiplier += modifier.modifierValue;
                break;

            case StatType.Damage:
                damageMultiplier += modifier.modifierValue;
                break;

            case StatType.Health:
                healthBonus += modifier.modifierValue;
                if (TryGetComponent(out PlayerHealth playerHealth))
                {
                    playerHealth.AddHealth(modifier.modifierValue);
                    playerHealth.bonusHealth += modifier.modifierValue;
                }
                    
                break;

            //Vulnerability
            case StatType.FireResistance:
                fireVulnerabilityPercentage -= modifier.modifierValue;
                break;
            case StatType.IceResistance:
                iceVulnerabilityPercentage -= modifier.modifierValue;
                break;
            case StatType.NatureResistance:
                natureVulnerabilityPercentage -= modifier.modifierValue;
                break;
            case StatType.RockResistance:
                rockVulnerabilityPercentage -= modifier.modifierValue;
                break;


            case StatType.OnFireEffect:
                hasOnFireEffect = true;
                if (modifier.modifierValue > 0f)
                    fireDamage = modifier.modifierValue;
                break;

            case StatType.SlowDownEffect:
                hasSlowDownEffect = true;
                if (modifier.modifierValue > 0f)
                    slowDownAmount = modifier.modifierValue;
                break;
        }
    }

    private void RemoveModifier(PlayerEffectData.StatModifier modifier)
    {
        switch (modifier.statToModify)
        {
            case StatType.Speed:
                speedMultiplier -= modifier.modifierValue;
                break;

            case StatType.Damage:
                damageMultiplier -= modifier.modifierValue;
                break;

            case StatType.Health:
                healthBonus -= modifier.modifierValue;
                if (TryGetComponent(out PlayerHealth playerHealth))
                {
                    playerHealth.RemoveHealth(modifier.modifierValue);
                    playerHealth.bonusHealth -= modifier.modifierValue;
                }
                            
                break;

            //Vulnerability
            case StatType.FireResistance:
                fireVulnerabilityPercentage += modifier.modifierValue;
                break;
            case StatType.IceResistance:
                iceVulnerabilityPercentage += modifier.modifierValue;
                break;
            case StatType.NatureResistance:
                natureVulnerabilityPercentage += modifier.modifierValue;
                break;
            case StatType.RockResistance:
                rockVulnerabilityPercentage += modifier.modifierValue;
                break;

            case StatType.OnFireEffect:
                hasOnFireEffect = false;
                if (modifier.modifierValue > 0f)
                    fireDamage = 0;
                break;

            case StatType.SlowDownEffect:
                hasSlowDownEffect = false;
                if (modifier.modifierValue > 0f)
                    slowDownAmount = 0;
                break;
        }
    }
}
