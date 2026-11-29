using System;
using UnityEngine;

[Serializable]
public class InstructionMessage
{
    [TextArea(2, 5)] public string text;
    public float duration = 4f;
}