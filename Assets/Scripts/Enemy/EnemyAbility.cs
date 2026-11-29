using UnityEngine;

public abstract class EnemyAbility : MonoBehaviour
{
    [SerializeField] protected float cooldown = 1.5f;
    [SerializeField] protected float range = 1.5f;
    [SerializeField] protected ElementType abilityElement;


    protected float lastUsedTime = -999f;
    protected Transform target;

    public float Range => range;
    public bool IsReady => Time.time >= lastUsedTime + cooldown;

    public virtual bool CanUse(Transform potentialTarget)
    {
        if (potentialTarget == null || !IsReady) 
            return false;

        //Debug.Log(Vector3.Distance(transform.position, potentialTarget.position));

        return Vector3.Distance(transform.position, potentialTarget.position) <= range;
    }

    public void Use(Transform abilityTarget)
    {
        if (!CanUse(abilityTarget)) 
            return;

        target = abilityTarget;
        lastUsedTime = Time.time;
        Execute();
    }

    protected abstract void Execute();
}
