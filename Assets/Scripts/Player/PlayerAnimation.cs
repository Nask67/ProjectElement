using System.Collections;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator playerAnim;
    

    private bool hasWeapon;

    private Rigidbody playerRb;
    private PlayerMovement playerMov;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerMov = GetComponent<PlayerMovement>();
    }
    private void OnEnable()
    {
        Inventory.OnWeaponEquiped += UpdateWeaponAvailability;
    }
    private void OnDisable()
    {
        Inventory.OnWeaponEquiped -= UpdateWeaponAvailability;

    }

    // Update is called once per frame
    void Update()
    {
        playerAnim.SetFloat("Speed", playerRb.linearVelocity.magnitude);     

        if(hasWeapon)
        {
            playerAnim.SetBool("HasWeapon", true);
        }
        else
        {
            playerAnim.SetBool("HasWeapon", false);
        }

        if (playerMov.isGrounded)
        {
            playerAnim.SetBool("IsGrounded", true);
        }
        else
        {
            playerAnim.SetBool("IsGrounded", false);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(SetHasJumpedWithDelay());
        }


        playerAnim.SetFloat("VerticalSpeed", playerRb.linearVelocity.y);
    }

    private void FixedUpdate()
    {
        

    }

    void UpdateWeaponAvailability(bool availability)
    {
        hasWeapon = availability;
    }



    //Used a coroutine so a delay can be applied before returning hasJumped to false. Otherwise it would not register sometimes
    IEnumerator SetHasJumpedWithDelay()
    {
        playerAnim.SetBool("HasJumped", true);

        yield return new WaitForSeconds(0.2f);

        playerAnim.SetBool("HasJumped", false);
    }
}
