using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ElementUtility
{
    private static readonly Dictionary<ElementType, ElementType[]> elementCounters = new ()
    {
        {ElementType.Fire , new ElementType[]{ElementType.Ice} },
        {ElementType.Ice , new ElementType[]{ElementType.Fire} },
        {ElementType.Rock , new ElementType[]{ElementType.Nature} },
        {ElementType.Nature , new ElementType[]{ElementType.Rock} }
    };

    public static ElementResult GetElementResult(ElementType attack, ElementType target)
    {
        if (IsCounterDict(attack,target))
        {
            return ElementResult.Weak;
        }

        if (attack == target)
        {
            return ElementResult.Resistant;
        }

        return ElementResult.Neutral;
    }


    public static bool IsCounterDict(ElementType attack, ElementType target)
    {
        return elementCounters[attack].Contains(target);
    }


    // public static bool IsCounter(ElementType attack, ElementType target)
    // {
    //     return
    //         (attack == ElementType.Fire && target == ElementType.Ice) ||
    //         (attack == ElementType.Ice && target == ElementType.Fire) ||
    //         (attack == ElementType.Rock && target == ElementType.Nature) ||
    //         (attack == ElementType.Nature && target == ElementType.Rock);
    // }
}





