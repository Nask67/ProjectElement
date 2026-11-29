using System.Collections;
using UnityEngine;

public class MeleeAbility : EnemyAbility
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float hitDelay = 0.2f;

    private bool isAttacking;






    private void OnDisable()
    {
        isAttacking = false;
    }



    protected override void Execute()
    {
        if (isAttacking) 
            return;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        Transform hitTarget = target;

        if (hitDelay > 0f)
            yield return new WaitForSeconds(hitDelay);

        //Check if the target is still in range
        if (hitTarget != null && Vector3.Distance(transform.position, hitTarget.position) <= range)
        {
            if (hitTarget.TryGetComponent(out PlayerHealth playerHealth))
            {
                playerHealth.TakeElementDamage(damage,abilityElement);
            }
        }

        isAttacking = false;
        
    }
}
