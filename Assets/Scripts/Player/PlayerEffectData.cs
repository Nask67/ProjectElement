using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerEffect", menuName = "Game/Player Effect")]
public class PlayerEffectData : ScriptableObject
{
    [Header("UI")]
    public Sprite icon;
    public string title;
    [TextArea] public string description;

    [Header("Effects")]
    public StatModifier[] modifiers;


    [Serializable]
    public struct StatModifier
    {
        public StatType statToModify;
        public float modifierValue;
    }
}
