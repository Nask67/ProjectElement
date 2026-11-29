using System.Collections;
using UnityEngine;

public class ProjectileWeapon : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip shootSound;

    [SerializeField] private ProjectilePool projectilePool;

    public Transform projSpawnPoint;

    public float preshootDelay;

    public float shootDelay;
    public bool canShoot;
    private float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnDisable()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.IsGameActive && !GameManager.IsGamePaused && !GameManager.isInventoryOpened)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && canShoot)
            {
                canShoot = false;
                StartCoroutine(ShootWithDelay(preshootDelay));
            }
            UpdateShootDelay();
        }
    }

    void ShootProjectile()
    {
        Projectile projectile = projectilePool.GetProjectile();

        Vector3 target = Camera.main.transform.forward + new Vector3(0, 0.03f, 0);

        projectile.Initialize(projSpawnPoint.position, target);

        projectile.gameObject.SetActive(true);

        if(shootSound != null)
        {
            SoundFxManager.instance.PlaySoundEffect(shootSound,projectile.transform,0.5f,Random.Range(0.9f,1.1f));
        }
    }

    public void UpdateShootDelay()
    {
        if (canShoot) return;

        timer += Time.deltaTime;

        if (timer >= shootDelay)
        {
            timer = 0;
            canShoot = true;
        }
    }

    IEnumerator ShootWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        ShootProjectile();
    }
}