using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{

    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private int poolSize = 20;
    private Queue<Enemy> pool = new();


    void Start()
    {
        CreateEnemyPool();
    }


    //Create the pool with the objects
    void CreateEnemyPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            //Instantiate the game objects and set the to inactive
            Enemy enemy = Instantiate(enemyPrefab, transform);
            enemy.gameObject.SetActive(false);
            //Add the game objects to the queue
            pool.Enqueue(enemy);
        }
    }



    //Get an enemy from the queue
    public Enemy GetEnemy()
    {
        //If the queue is empty then add an object so the pool doesn't run out
        if (pool.Count == 0)
        {
            Enemy enemy = Instantiate(enemyPrefab, transform);
            enemy.gameObject.SetActive(false);
            pool.Enqueue(enemy);
        }

        //Get an enemy from the queue and remove it
        Enemy pooledEnemy = pool.Dequeue();

        //Set the pool of the pulled enemy to this exact one
        pooledEnemy.SetPool(this);

        return pooledEnemy;
    }


    //Return an enemy to the queue
    public void ReturnEnemy(Enemy enemy)
    {
        //Set the game object to inactive and add it back to the queue
        enemy.gameObject.SetActive(false);

        pool.Enqueue(enemy);
    }
}
