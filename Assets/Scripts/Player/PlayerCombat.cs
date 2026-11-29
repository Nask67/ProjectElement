using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private ProjectilePool[] projectilePools;

    public Transform projSpawnPoint;
    public ElementType currentElement;

    public float preshootDelay;

    public float shootDelay;
    public bool canShoot;
    private float timer;

    private PlayerMovement playerMovement;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (GameManager.IsGameActive && !GameManager.IsGamePaused && !GameManager.isInventoryOpened)
        //{
        //    if (Input.GetKeyDown(KeyCode.Mouse0) && canShoot)
        //    {
        //        canShoot = false;
        //        StartCoroutine(ShootWithDelay(preshootDelay));
        //    }
        //    ElementChanger();
        //    UpdateShootDelay();
        //}

    }

    void Shoot()
    {
        ShootProjectile();
    }

    void ElementChanger()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            currentElement = ElementType.Fire;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            currentElement = ElementType.Ice;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            currentElement = ElementType.Nature;
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            currentElement = ElementType.Rock;
        }
    }


    //Get the projectile form the projectile pool, initialize it, then activate it
    void ShootProjectile()
    {

        Projectile projectile = projectilePools[(int)currentElement].GetProjectile();


        //Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        //Debug.DrawRay(ray.origin, ray.direction*30);

        //projectile.Initialize(projSpawnPoint.position, ray.direction);

        //Ray ray = Camera.main.ScreenPointToRay( new Vector3(Screen.width / 2, Screen.height / 2));

        //Vector3 target;

        //if (Physics.Raycast(ray, out RaycastHit hit))
        //{
        //    if(!hit.collider.gameObject.CompareTag("Player"))
        //    {
        //        target = hit.point;
        //    }
        //    else
        //    {
        //        target = ray.GetPoint(1000f);
        //    }
        //}
        //else
        //{
        //    target = ray.GetPoint(1000f);
        //}

        Vector3 target = Camera.main.transform.forward + new Vector3(0,0.03f,0);

        //Vector3 direction = (target - projSpawnPoint.position).normalized;

        projectile.Initialize(projSpawnPoint.position, target);

        projectile.gameObject.SetActive(true);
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
        playerMovement.FaceCameraDirection();

        yield return new WaitForSeconds(delay);

        Shoot();
    }
}
