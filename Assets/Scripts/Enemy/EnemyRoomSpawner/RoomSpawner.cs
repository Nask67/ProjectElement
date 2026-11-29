using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

public class RoomSpawner : MonoBehaviour
{
    [Header("Spawning")]
    [SerializeField] private float ySpawnPos;
    [SerializeField] private float spawnRate;
    [SerializeField] private int waves;
    [SerializeField] private SpawnerState state = SpawnerState.Idle;
    [SerializeField] private bool spawnTowardCentre;
    [SerializeField, Range(0f,1f)] private float spawnRadiusMultiplier;

    [Header("Spawn Particle")]
    [SerializeField] private GameObject spawnEffect;

    [Header("Pools")]
    [SerializeField] private EnemyPool[] enemyPools;

    [Header("DifficultyCurve")]
    [SerializeField] private int baseEnemyCount = 4;    
    [SerializeField] private int enemyCountGrowth = 2;  
    [SerializeField] private float spawnDelayDecreasePerWave = 0.1f; 
    [SerializeField] private float minSpawnDelay = 0.4f;

    [Header("Boss Waves")]
    [SerializeField] private int bossWaveInterval = 5;     
    [SerializeField] private EnemyPool[] bossEnemyPools;    
    [SerializeField] private int bossEnemyCount = 1;

    [Header("Intermission")]
    [SerializeField] private float intermissionDuration = 5f;

    [Header("Warning")]
    [SerializeField] private float warningDuration = 5f;

    //Room Events
    public static event Action OnRoomStarted;
    public static event Action OnRoomCompleted;
    public static event Action OnRoomReset;

    //Wave Events
    public static event Action<int> OnWaveStarted;          
    public static event Action<int> OnBossWaveStarted;
    public static event Action<bool> OnWaveEnded;

    //Intermision Events
    public static event Action OnIntermissionStarted;
    public static event Action OnIntermissionEnded;
    public static event Action<float> OnIntermissionTick;

    //UI Helper Events
    public static event Action<int> OnEnemiesRemainingChanged;

    //Warning Events
    public static event Action OnWarningCancelled;
    public static event Action<float> OnWarningTick;

    //Private Variables
    private int currentWave = 1;
    private int enemiesAlive;
    private int enemiesToSpawn;
    private bool spawningFinished;
    private bool IsBossWave => currentWave % bossWaveInterval == 0;

    private readonly List<Enemy> activeEnemies = new List<Enemy>();


    //Private Components
    private BoxCollider spawnArea;
    

    //Private Coroutines
    private Coroutine spawnRoutine;
    private Coroutine intermissionRoutine;
    private Coroutine warningRoutine;



    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilledRef += OnEnemyKilled;
    }
    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilledRef -= OnEnemyKilled;
    }

    void Awake()
    {
        spawnArea = GetComponent<BoxCollider>();
    }


    private void OnTriggerEnter(Collider other)
    {
        //If the other objects is not the player or the spawner is completed return
        if (!other.CompareTag("Player")) 
            return;

        if(state == SpawnerState.Completed) 
            return;


        //If the player has entered the room for a second time after leaving stop the warning routine
        if (state == SpawnerState.Warning)
        {
            //If there is an active warning routine stop it and reactivate the room
            if (warningRoutine != null)
            {
                StopCoroutine(warningRoutine);
            }
            state = SpawnerState.Active;
            OnWarningCancelled?.Invoke();
            return;
        }


        //If the room is idle and the room spawner manager can activate it start the first wave and set the spawner to active
        if (state == SpawnerState.Idle && RoomSpawnerManager.Instance.TryActivate(this))
        {
            currentWave = 1;
            StartWave();
            state = SpawnerState.Active;
            OnRoomStarted?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //If the other objects is not the player or the spawner is not Active return
        if (!other.CompareTag("Player")) 
            return;

        if (state != SpawnerState.Active) 
            return;


        //When the player leaves the room while active set the state to Warning and start the warning routine
        state = SpawnerState.Warning;
        warningRoutine = StartCoroutine(WarningRoutine()); 
    }


    

    //Reseting the room stops all coroutines and deactivates all active enemies
    private void ResetRoom()
    {
        StopAllCoroutines();

        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy != null && enemy.gameObject.activeSelf)
                enemy.ReturnToPool();
        }
        activeEnemies.Clear();

        //Reset room properties
        currentWave = 1;
        enemiesAlive = 0;
        state = SpawnerState.Idle;

        //Deactivate the current spawner
        RoomSpawnerManager.Instance.Deactivate(this);
        OnRoomReset?.Invoke();
    }


    //Checks if the next wave is boss and starts a coroutine to spawn the enemies according to the result
    void StartWave()
    {
        bool isBoss = IsBossWave;

        enemiesToSpawn = isBoss
            ? bossEnemyCount
            : baseEnemyCount + (currentWave - 1) * enemyCountGrowth;

        enemiesAlive = enemiesToSpawn;
        spawningFinished = false;

        int remainingWaves = waves - (currentWave - 1);

        OnWaveStarted?.Invoke(remainingWaves);
        OnEnemiesRemainingChanged?.Invoke(enemiesAlive);

        if (isBoss) OnBossWaveStarted?.Invoke(currentWave);

        spawnRoutine = StartCoroutine(SpawnRoutine(isBoss));
    }


    //Marks the spawner as complete, deactivates it and stops all the coroutines
    void CompleteRoom()
    {
        state = SpawnerState.Completed;
        OnRoomCompleted?.Invoke();
        RoomSpawnerManager.Instance.Deactivate(this);
        StopAllCoroutines();
    }

    //Spawns enemies one by one with a set spawn delay
    IEnumerator SpawnRoutine(bool isBoss)
    {
        float spawnDelay = Mathf.Max(minSpawnDelay, spawnRate - (currentWave - 1) * spawnDelayDecreasePerWave);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            yield return new WaitForSeconds(spawnDelay);

            if (!GameManager.IsGameActive) yield break;



            if (isBoss && bossEnemyPools != null && bossEnemyPools.Length > 0)
            {
                EnemyPool pool = bossEnemyPools[Random.Range(0, bossEnemyPools.Length)];
                SpawnFromPool(pool);
            }
            else
            {
                SpawnSingleEnemy();
            }
        }

        spawningFinished = true;
    }

    IEnumerator Intermission()
    {
        //Check if the current wave is the same as the ammout of waves to complete
        if (!(currentWave == waves))
        {
            //If it's not start the intermission

            bool isNextBoss = (currentWave + 1) % bossWaveInterval == 0;

            OnIntermissionStarted?.Invoke();
            OnWaveEnded?.Invoke(isNextBoss);


            float remaining = intermissionDuration;

            while (remaining > 0f)
            {
                OnIntermissionTick?.Invoke(remaining);
                yield return new WaitForSeconds(0.1f);
                remaining -= 0.1f;
            }


            OnIntermissionEnded?.Invoke();
            currentWave++;
            StartWave();
        }
        else
        {
            CompleteRoom();
        }
    }
    //Starts a warning countdown to return to the room. If the player doesn't return in time, reset the room 
    private IEnumerator WarningRoutine()
    {
        float remaining = warningDuration;
        while (remaining > 0f)
        {
            OnWarningTick?.Invoke(remaining);
            yield return new WaitForSeconds(0.1f);
            remaining -= 0.1f;
        }

        ResetRoom();
    }

    void OnEnemyKilled(Enemy enemy)
    {
        //If the game is not active or the active enemies dont containg the killed enemy return
        if (!GameManager.IsGameActive) 
            return; 

        if (!activeEnemies.Contains(enemy)) 
            return; 

        //Remove the enemy from out active enemies
        activeEnemies.Remove(enemy);

        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);
        OnEnemiesRemainingChanged?.Invoke(enemiesAlive);

        //If the spawn routine is done spawning and there are no more alive enemies, clear the spawn routine and start an intemission
        if (spawningFinished && enemiesAlive <= 0)
        {
            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
            intermissionRoutine = StartCoroutine(Intermission());
        }
    }

    //Gets a single enemy form the enemy pools
    public void SpawnSingleEnemy()
    {
        if(enemyPools != null)
        {
            EnemyPool pool = enemyPools[Random.Range(0, enemyPools.Length)];

            SpawnFromPool(pool);
        }
    }


    //Spawns an enemy form the pool and sets its parameters
    public void SpawnFromPool(EnemyPool enemyPool)
    {
        Enemy enemy = enemyPool.GetEnemy();

        Bounds bounds = spawnArea.bounds;

        Vector3 spawnPos;
        

        spawnPos = new Vector3(
        Random.Range(bounds.min.x, bounds.max.x),
        ySpawnPos,
        Random.Range(bounds.min.z, bounds.max.z)
        );

        if (spawnTowardCentre)
        {
            Vector3 centre = bounds.center;

            spawnPos = Vector3.Lerp(
                centre,
                spawnPos,
                spawnRadiusMultiplier
            );

            spawnPos.y = ySpawnPos;
        }

        if (spawnEffect != null)
        {
            Instantiate(spawnEffect,spawnPos,spawnEffect.transform.rotation);
        }

        activeEnemies.Add(enemy);
        enemy.SetHomeSpawner(this);

        enemy.transform.position = spawnPos;
        enemy.transform.rotation = Quaternion.identity;

        enemy.gameObject.SetActive(true);
    }

    public Vector3 ClampToBounds(Vector3 position)
    {
        Bounds bounds = spawnArea.bounds;

        return new Vector3(
            Mathf.Clamp(position.x, bounds.min.x, bounds.max.x),
            position.y,
            Mathf.Clamp(position.z, bounds.min.z, bounds.max.z));
    }

    private void OnDrawGizmos()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col == null) return;

        // Existing room gizmo
        Gizmos.color = state switch
        {
            SpawnerState.Active => new Color(0f, 1f, 0f, 0.3f),
            SpawnerState.Warning => new Color(1f, 0.5f, 0f, 0.3f),
            SpawnerState.Completed => new Color(0.5f, 0.5f, 0.5f, 0.3f),
            _ => new Color(1f, 1f, 0f, 0.3f)
        };

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(col.center, col.size);

        Gizmos.color = Gizmos.color * new Color(1, 1, 1, 5f);
        Gizmos.DrawWireCube(col.center, col.size);

        // Additional spawn area gizmo
        if (spawnTowardCentre)
        {
            Gizmos.color = Color.green;

            Bounds bounds = col.bounds;

            Vector3 centre = new Vector3(
                bounds.center.x,
                ySpawnPos,  
                bounds.center.z
            );

            float radiusX = bounds.extents.x * spawnRadiusMultiplier;
            float radiusZ = bounds.extents.z * spawnRadiusMultiplier;

            Gizmos.matrix = Matrix4x4.TRS(
                centre,
                Quaternion.identity,
                new Vector3(radiusX, 0.01f, radiusZ)
            );

            Gizmos.DrawWireSphere(Vector3.zero, 1f);
        }

        // Reset matrix
        Gizmos.matrix = Matrix4x4.identity;
    }
}
