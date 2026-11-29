using System;
using UnityEngine;
using Random=UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip inventoryOpenSound;
    [SerializeField, Range(0f, 1f)] private float inventoryOpenSoundVolume;
    [SerializeField] private AudioClip menuOpenSound;
    [SerializeField, Range(0f, 1f)] private float menuOpenSoundVolume;


    public static bool IsGameActive { get; private set; } = true;
    public static bool IsGamePaused { get; private set; } = false;

    public static bool isInventoryOpened;

    // Static events - всеки скрипт може да се subscribe-не, без да знае
    // че GameManager съществува на конкретен GameObject.
    public static event Action OnGameStarted;
    public static event Action OnGamePaused;
    public static event Action OnGameUnpaused;
    public static event Action OnGameEnded;
    public static event Action OnInventoryToggled;

    

    private void Start()
    {
        StartGame();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 144;


#if UNITY_STANDALONE_WIN
        Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);

#elif UNITY_STANDALONE_OSX
                Screen.SetResolution(2048, 1280, true);
#endif
    }

    private void OnEnable()
    {
        PlayerHealth.OnPlayerDied += EndGame;
    }
    private void OnDisable()
    {
        PlayerHealth.OnPlayerDied -= EndGame;
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && GameManager.IsGameActive)
        {
            HandlePauseToggleRequested();
        }

        if (Input.GetKeyDown(KeyCode.Tab) && GameManager.IsGameActive && !IsGamePaused)
        {
            ToggleInventory();
        }
    }

    private void HandlePauseToggleRequested()
    {
        if (!IsGameActive) return;

        if (IsGamePaused) 
            UnpauseGame();

        else 
            PauseGame();
    }

    public void StartGame()
    {
        IsGamePaused = false;
        IsGameActive = true;
        Time.timeScale = 1f;
        OnGameStarted?.Invoke();
    }

    public void PauseGame()
    {
        IsGamePaused = true;
        Time.timeScale = 0f;
        isInventoryOpened = false;
        OnGamePaused?.Invoke();
        if(menuOpenSound != null)
        {
            SoundFxManager.instance.PlaySoundEffect(menuOpenSound,transform, menuOpenSoundVolume, Random.Range(0.9f,1.1f));
        }
    }

    public void UnpauseGame()
    {
        IsGamePaused = false;
        Time.timeScale = 1f;
        OnGameUnpaused?.Invoke();
        if(menuOpenSound != null)
        {
            SoundFxManager.instance.PlaySoundEffect(menuOpenSound,transform, menuOpenSoundVolume, Random.Range(0.9f,1.1f));
        }
    }

    public void EndGame()
    {
        IsGamePaused = false;
        IsGameActive = false;
        Time.timeScale = 0f;
        OnGameEnded?.Invoke();

    }
    public void ToggleInventory()
    {
        if (UIManager.isWaitingForModifierSelection || IsGamePaused)
            return;


        isInventoryOpened = !isInventoryOpened;
        OnInventoryToggled?.Invoke();

        if(inventoryOpenSound != null)
        {
            SoundFxManager.instance.PlaySoundEffect(inventoryOpenSound,transform, inventoryOpenSoundVolume, Random.Range(0.9f,1.1f));
        }

        //if(!isInventoryOpened)
        //{
        //    isInventoryOpened = true;
        //    OnInventoryToggled?.Invoke(isInventoryOpened);
        //    return true;
        //}
        //else
        //{
        //    isInventoryOpened = false;
        //    OnInventoryToggled?.Invoke(isInventoryOpened);
        //    return false;
        //}
    }
}
