using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    //public static ProjectilePool SharedInstance;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private int poolSize = 20;
    private Queue<Projectile> pool = new();

    void Awake()
    {
        //SharedInstance = this;
    }

    void Start()
    {
        CreateProjectilePool();
    }


    //Create the pool with the objects
    void CreateProjectilePool()
    {
        for(int i = 0; i < poolSize; i++)
        {
            //Instantiate the game objects and set the to inactive
            Projectile projectile = Instantiate(projectilePrefab,transform);   
            projectile.gameObject.SetActive(false);
            //Add the game objects to the queue
            pool.Enqueue(projectile);
        }
    }



    //Get a projectile from the queue
    public Projectile GetProjectile()
    {
        //If the queue is empty then add an object so the pool doesn't run out
        if(pool.Count == 0)
        {
            Projectile projectile = Instantiate(projectilePrefab,transform);
            projectile.gameObject.SetActive(false);
            pool.Enqueue(projectile);
        }

        //Get a projectile from the queue and remove it
        Projectile pooledProjectile = pool.Dequeue();

        //Set the pool of the pulled projectile to this exact one
        pooledProjectile.SetPool(this);

        //Set the parent to null so the projectile doesnt get removed if the projectile pool gameobject gets set inactive
        pooledProjectile.transform.parent = null;

        return pooledProjectile;
    }


    //Return a projectile to the queue
    public void ReturnProjectile(Projectile projectile)
    {
        //Set the game object to inactive and add it back to the queue
        projectile.gameObject.SetActive(false);

        //Set the parent back to the projectile pool gameobject
        projectile.transform.parent = transform;

        pool.Enqueue(projectile);
    }
}
