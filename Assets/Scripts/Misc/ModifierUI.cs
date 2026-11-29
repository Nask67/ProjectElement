using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModifierUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    public static event Action<bool> OnEffectSelected;

    private PlayerEffectData currentEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetData(PlayerEffectData effectData)
    {
        icon.sprite = effectData.icon;
        titleText.text = effectData.title;
        descriptionText.text = effectData.description;

        currentEffect = effectData;
    }

    public void SelectEffect()
    {
        if (currentEffect == null)
        {
            return;
        }

        OnEffectSelected?.Invoke(true);

        PlayerStats.Instance.ApplyEffect(currentEffect);
    }
}
