using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Spawn Reference")]
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Difficulty Curve")]
    [SerializeField] private int baseEnemyCount = 4;       // брой enemies на wave 1
    [SerializeField] private int enemyCountGrowth = 2;      // +X enemies на всяка следваща вълна
    [SerializeField] private float spawnDelayDecreasePerWave = 0.1f; // вълните спавнят все по-бързо
    [SerializeField] private float minSpawnDelay = 0.4f;    // долна граница, за да не стане абсурдно бързо

    [Header("Boss Waves")]
    [SerializeField] private int bossWaveInterval = 5;      // на всеки N-та вълна - boss
    [SerializeField] private EnemyPool[] bossEnemyPools;    // ако празно, boss wave използва нормалните pools
    [SerializeField] private int bossEnemyCount = 1;

    [Header("Pause Between Waves")]
    [SerializeField] private float intermissionDuration = 5f;

    // ==== Static events за UI - subscribe-вай се от UIManager/HUD скрипт ====
    public static event Action<int> OnWaveStarted;          // подава номер на вълната
    public static event Action<int> OnBossWaveStarted;      // подава номер на вълната
    public static event Action<int> OnEnemiesRemainingChanged; // подава колко enemies остават
    public static event Action<float> OnIntermissionTick;   // подава остатъчни секунди до следващата вълна
    public static event Action OnIntermissionEnded;
    public static event Action OnIntermissionStarted;
    public static event Action<bool> OnWaveEnded;

    private int currentWave = 1;
    private int enemiesAlive;
    private int enemiesToSpawn;
    private bool spawningFinished;
    private bool isWaitingForEffectSelection = true;

    private Coroutine spawnRoutine;
    private Coroutine intermissionRoutine;

    private bool IsBossWave => currentWave % bossWaveInterval == 0;

    void Start()
    {
        StartWave();
    }

    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilled += OnEnemyKilled;
        ModifierUI.OnEffectSelected += OnEffectSelected;
    }
    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilled -= OnEnemyKilled;
        ModifierUI.OnEffectSelected -= OnEffectSelected;
    }


    void StartWave()
    {
        bool isBoss = IsBossWave;

        enemiesToSpawn = isBoss
            ? bossEnemyCount
            : baseEnemyCount + (currentWave - 1) * enemyCountGrowth;

        enemiesAlive = enemiesToSpawn;
        spawningFinished = false;

        OnWaveStarted?.Invoke(currentWave);
        OnEnemiesRemainingChanged?.Invoke(enemiesAlive);
        if (isBoss) OnBossWaveStarted?.Invoke(currentWave);

        spawnRoutine = StartCoroutine(SpawnRoutine(isBoss));
    }

    void OnEnemyKilled()
    {
        if (!GameManager.IsGameActive) return; // играта е приключила - игнорираме всичко

        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);
        OnEnemiesRemainingChanged?.Invoke(enemiesAlive);

        if (spawningFinished && enemiesAlive <= 0)
        {
            if (spawnRoutine != null) 
            { 
                StopCoroutine(spawnRoutine); 
                spawnRoutine = null; 
            }
            intermissionRoutine = StartCoroutine(IntermissionThenNextWave());
        }
    }
    IEnumerator IntermissionThenNextWave()
    {
        bool isNextBoss = (currentWave + 1) % bossWaveInterval == 0;

        OnIntermissionStarted?.Invoke();
        OnWaveEnded.Invoke(isNextBoss);


        float remaining = intermissionDuration;


        while (isWaitingForEffectSelection)
        {
            yield return null;
        }


        while (remaining > 0f)
        {
            OnIntermissionTick?.Invoke(remaining);
            yield return new WaitForSeconds(0.1f); // pause-ва се сам заради timeScale, точно като spawn-а
            remaining -= 0.1f;
        }
        

        OnIntermissionEnded?.Invoke();
        currentWave++;
        isWaitingForEffectSelection = true;
        StartWave();
    }

    IEnumerator SpawnRoutine(bool isBoss)
    {
        float spawnDelay = Mathf.Max(minSpawnDelay, enemySpawner.spawnRate - (currentWave - 1) * spawnDelayDecreasePerWave);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            yield return new WaitForSeconds(spawnDelay);

            if (!GameManager.IsGameActive) yield break;

            if (isBoss && bossEnemyPools != null && bossEnemyPools.Length > 0)
            {
                EnemyPool pool = bossEnemyPools[UnityEngine.Random.Range(0, bossEnemyPools.Length)];
                enemySpawner.SpawnFromPool(pool);
            }
            else
            {
                enemySpawner.SpawnSingleEnemy();
            }
        }

        spawningFinished = true;
    }

    private void OnEffectSelected(bool isSelected)
    {
        isWaitingForEffectSelection = !isSelected;
    }
}
