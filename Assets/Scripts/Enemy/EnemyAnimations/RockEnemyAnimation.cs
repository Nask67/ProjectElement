using System;
using UnityEngine;

public class RockEnemyAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private ChargeAbility ability;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ability = GetComponent<ChargeAbility>();


    }


    // Update is called once per frame
    void Update()
    {
        if(ability.chargeStarted)
        {
            MakeEnemyChargeAnim();
        }
    }

    void MakeEnemyChargeAnim()
    {
        animator.SetTrigger("Charge");
        Debug.Log("Trigger Activated");
    }
}
