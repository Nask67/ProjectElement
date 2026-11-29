using UnityEngine;

public class RoomSpawnerManager : MonoBehaviour
{
    public static RoomSpawnerManager Instance { get; private set; }

    public RoomSpawner ActiveSpawner { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public bool TryActivate(RoomSpawner spawner)
    {
        if (ActiveSpawner != null) return false; 
        ActiveSpawner = spawner;
        return true;
    }
    public void Deactivate(RoomSpawner spawner)
    {
        if (ActiveSpawner == spawner)
            ActiveSpawner = null;
    }
}
