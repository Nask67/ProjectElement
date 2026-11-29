using UnityEngine;
using UnityEngine.VFX;

public class DamageBoxWeapon : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private float soundInterval = 0.15f; // seconds between sounds

    private float soundTimer;

    [SerializeField] private VisualEffect vfx;
    [SerializeField] private DamageBox damageBox;

    private bool isAttacking;

    private void Awake()
    {
        vfx.Stop();
    }

    void Update()
    {
        bool canAttack =
            GameManager.IsGameActive &&
            !GameManager.IsGamePaused &&
            !GameManager.isInventoryOpened;

        bool attackInput = canAttack && Input.GetKey(KeyCode.Mouse0);

        if (attackInput && shootSound != null)
        {
            soundTimer -= Time.deltaTime;

            if (soundTimer <= 0f)
            {
                SoundFxManager.instance.PlaySoundEffect(shootSound, transform, 0.5f, Random.Range(0.8f, 1.2f));
                soundTimer = soundInterval;
            }
        }
        else
        {
            soundTimer = 0f; // next press plays the sound immediately
        }

        if (attackInput && !isAttacking)
        {
            vfx.Play();
            damageBox.gameObject.SetActive(true);
            isAttacking = true;
        }
        else if (!attackInput && isAttacking)
        {
            vfx.Stop();
            damageBox.gameObject.SetActive(false);
            isAttacking = false;
        }
    }
}