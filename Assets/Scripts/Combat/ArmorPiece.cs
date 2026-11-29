using System;
using UnityEngine;

public class ArmorPiece : MonoBehaviour
{
    //[SerializeField] private float armor;
    //[SerializeField] private ElementType element;
    [SerializeField] private PlayerEffectData effect;

    //public static event Action<float> OnArmorPieceEquiped;
    //public static event Action<float> OnArmorPieceUnequiped;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //OnArmorPieceEquiped?.Invoke(armor);

        if (effect != null)
        {
            PlayerStats.Instance.ApplyEffect(effect);
        }
    }

    private void OnDestroy()
    {
        //OnArmorPieceUnequiped?.Invoke(armor);

        if (effect != null)
        {
            PlayerStats.Instance.RemoveEffect(effect);
        }
    }
}
