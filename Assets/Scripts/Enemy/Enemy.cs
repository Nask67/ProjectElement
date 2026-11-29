using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int scoreValue = 10;

    [SerializeField] private EnemyPool ownerPool;

    public EnemyPool OwnerPool => ownerPool;
    public int ScoreValue => scoreValue;

    public RoomSpawner homeSpawner { get; private set; }

    public void SetPool(EnemyPool pool)
    {
        ownerPool = pool;
    }

    public void ReturnToPool()
    {
        ownerPool.ReturnEnemy(this);
    }

    public void SetHomeSpawner(RoomSpawner spawner)
    {
        homeSpawner = spawner;
    }
}
