using UnityEngine;

public class EnemyElement : MonoBehaviour
{
    [SerializeField] private ElementType element;

    public ElementType Element
    {
        get { return element; }
    }

}
