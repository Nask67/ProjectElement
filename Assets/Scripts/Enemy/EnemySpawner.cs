using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private int maxXSpawn = 30;
    [SerializeField] private int ySpawnPos = 1;
    [SerializeField] private int maxZSpawn = 22;
    public float spawnRate = 3f;

    [SerializeField] private EnemyPool[] enemyPools;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(SpawnEnemies());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemies()
    {
        while(true)
        {
            yield return new WaitForSeconds(spawnRate);
            SpawnSingleEnemy();
        }
    }

    public void SpawnSingleEnemy()
    {
        EnemyPool pool = enemyPools[Random.Range(0, enemyPools.Length)];

        SpawnFromPool(pool);
    }


    public void SpawnFromPool(EnemyPool enemyPool)
    { 
        Enemy enemy = enemyPool.GetEnemy();

        Vector3 spawnPos = new Vector3(Random.Range(-maxXSpawn, maxXSpawn), ySpawnPos, Random.Range(-maxZSpawn, maxZSpawn));

        enemy.transform.position = spawnPos;
        enemy.transform.rotation = Quaternion.identity;

        enemy.gameObject.SetActive(true);
    }

}
