using System.Collections;
using UnityEngine;

public class ParticleShotgun : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip shootSound;

    [SerializeField] private GameObject damageParticle;
    [SerializeField] private Transform particleSpawnpoint;
    [SerializeField] private float shootDelay = 1f;
    [SerializeField] private float preShootDelay = 0.1f;



    private float timer;
    private bool canShoot = true;
    private GameObject player;

    void Awake()
    {
        player = GameObject.Find("Player");
    }

    void Update()
    {
        if (GameManager.IsGameActive && !GameManager.IsGamePaused && !GameManager.isInventoryOpened)
        {
            if(canShoot && Input.GetKeyDown(KeyCode.Mouse0))
            {
                StartCoroutine(ShootParticleWithDelay(preShootDelay));
                Pushback();

                if(shootSound != null)
                    SoundFxManager.instance.PlaySoundEffect(shootSound, transform, 0.4f);
            }
            UpdateShootDelay();
        }
    }


    void ShootParticle()
    {
        Instantiate(damageParticle,particleSpawnpoint.position,particleSpawnpoint.rotation);    
        canShoot = false;
    }

    IEnumerator ShootParticleWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        ShootParticle();
    }

    private void UpdateShootDelay()
    {
        if (canShoot) return;

        timer += Time.deltaTime;

        if (timer >= shootDelay)
        {
            timer = 0;
            canShoot = true;
        }
    }

    private void Pushback()
    {
        player.GetComponent<Rigidbody>().AddForce(-player.transform.forward * 5,ForceMode.Impulse);
    }
}