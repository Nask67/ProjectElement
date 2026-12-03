using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Full Screen UGUI")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameHUD;
    [SerializeField] private GameObject gameOverUI;

    [Header("Wave Information Text")]
    [SerializeField] private TextMeshProUGUI currentWaveText;
    [SerializeField] private TextMeshProUGUI isBossText;
    [SerializeField] private TextMeshProUGUI enemiesRemainingText;
    [SerializeField] private TextMeshProUGUI intermisionTimerText;
    [SerializeField] private TextMeshProUGUI warningTimerText;

    [Header("Modifier UI")]
    [SerializeField] ModifierUI[] modifierUIs;
    [SerializeField] PlayerEffectData[] playerEffectsData;

    [Header("Inventory UI")]
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private GameObject hotbarUI;

    public static bool isWaitingForModifierSelection;


    private void OnEnable()
    {
        GameManager.OnGameStarted += ShowHUD;
        GameManager.OnGamePaused += ShowPauseMenu;
        GameManager.OnGameUnpaused += ShowHUD;
        GameManager.OnGameEnded += ShowGameOver;

        RoomSpawner.OnRoomStarted += ShowBattleUI;
        RoomSpawner.OnRoomReset += HideBattleUI;
        RoomSpawner.OnRoomCompleted += HideBattleUI;
        RoomSpawner.OnRoomCompleted += DisplayRoomCompletedUI;

        RoomSpawner.OnWarningTick += DisplayWarningTextUI;
        RoomSpawner.OnWarningCancelled += HideWarningTextUI;

        RoomSpawner.OnWaveStarted += UpdateStartWaveUI;
        RoomSpawner.OnWaveEnded += DisplayEndWaveUI;
        RoomSpawner.OnBossWaveStarted += UpdateStartWaveUI;
        RoomSpawner.OnEnemiesRemainingChanged += UpdateEnemiesRemainingUI;
        RoomSpawner.OnIntermissionTick += UpdateIntermisionTimerUI;
        RoomSpawner.OnIntermissionEnded += UpdateIntermisionEndUI;

        RoomSpawner.OnRoomCompleted += UpdateModifierUIsData;
        ModifierUI.OnEffectSelected += UpdateUIOnEffectSelected;

        GameManager.OnInventoryToggled += ToggleInventory;
    }

    private void OnDisable()
    {
        GameManager.OnGameStarted -= ShowHUD;
        GameManager.OnGamePaused -= ShowPauseMenu;
        GameManager.OnGameUnpaused -= ShowHUD;
        GameManager.OnGameEnded -= ShowGameOver;

        RoomSpawner.OnRoomStarted -= ShowBattleUI;
        RoomSpawner.OnRoomReset -= HideBattleUI;
        RoomSpawner.OnRoomCompleted -= HideBattleUI;
        RoomSpawner.OnRoomCompleted -= DisplayRoomCompletedUI;

        RoomSpawner.OnWarningTick -= DisplayWarningTextUI;
        RoomSpawner.OnWarningCancelled -= HideWarningTextUI;

        RoomSpawner.OnWaveStarted -= UpdateStartWaveUI;
        RoomSpawner.OnWaveEnded -= DisplayEndWaveUI;
        RoomSpawner.OnBossWaveStarted -= UpdateStartWaveUI;
        RoomSpawner.OnEnemiesRemainingChanged -= UpdateEnemiesRemainingUI;
        RoomSpawner.OnIntermissionTick -= UpdateIntermisionTimerUI;
        RoomSpawner.OnIntermissionEnded -= UpdateIntermisionEndUI;

        RoomSpawner.OnRoomCompleted -= UpdateModifierUIsData;
        ModifierUI.OnEffectSelected -= UpdateUIOnEffectSelected;

        GameManager.OnInventoryToggled -= ToggleInventory;
    }

    public void ShowBattleUI()
    {
        currentWaveText.gameObject.SetActive(true);
        enemiesRemainingText.gameObject.SetActive(true);
    }
    public void HideBattleUI()
    {
        currentWaveText.gameObject.SetActive(false);
        enemiesRemainingText.gameObject.SetActive(false);
        warningTimerText.gameObject.SetActive(false);
        intermisionTimerText.gameObject.SetActive(false);
        isBossText.gameObject.SetActive(false);
    }

    public void ShowPauseMenu()
    {
        pauseMenu.SetActive(true);
        gameHUD.SetActive(false);
        gameOverUI.SetActive(false);
        inventoryUI.SetActive(false);
        hotbarUI.SetActive(false);

        HideModifierUI();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ShowHUD()
    {
        pauseMenu.SetActive(false);
        gameHUD.SetActive(true);
        gameOverUI.SetActive(false);

        hotbarUI.SetActive(true);

        if (isWaitingForModifierSelection)
        {
            ShowModifierUI();
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ShowGameOver()
    {
        pauseMenu.SetActive(false);
        gameHUD.SetActive(false);
        gameOverUI.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void UpdateStartWaveUI(int waves)
    {
        currentWaveText.SetText($"{waves}");


        isBossText.gameObject.SetActive(false);

    }
    public void DisplayEndWaveUI(bool isBoss)
    {
        if (isBoss)
            isBossText.gameObject.SetActive(true);

        intermisionTimerText.gameObject.SetActive(true);
    }

    public void DisplayRoomCompletedUI()
    {
        ShowModifierUI();
    }


    public void UpdateEnemiesRemainingUI(int remainingEnemies)
    {
        enemiesRemainingText.SetText($"{remainingEnemies}");
    }

    public void UpdateIntermisionTimerUI(float timeRemaining)
    {
        intermisionTimerText.SetText($"Next Wave Starting In: {Math.Round(timeRemaining, 1)}");
    }

    public void UpdateIntermisionEndUI()
    {
        intermisionTimerText.gameObject.SetActive(false);
    }

    public void UpdateModifierUIsData()
    {
        if (modifierUIs.Length != 0)
        {
            isWaitingForModifierSelection = true;

            foreach (ModifierUI modifierUI in modifierUIs)
            {
                modifierUI.SetData(playerEffectsData[UnityEngine.Random.Range(0, playerEffectsData.Length)]);
            }
        }
    }

    public void UpdateUIOnEffectSelected(bool isSelected)
    {
        if (modifierUIs.Length != 0)
        {
            if (!isSelected) return;

            isWaitingForModifierSelection = false;

            HideModifierUI();
        }
    }



    private void HideModifierUI()
    {
        if (modifierUIs.Length != 0)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            foreach (ModifierUI modifierUI in modifierUIs)
            {
                modifierUI.gameObject.SetActive(false);
            }
        }
    }

    private void ShowModifierUI()
    {
        if (modifierUIs.Length != 0)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.lockState = CursorLockMode.None;

            foreach (ModifierUI modifierUI in modifierUIs)
            {
                modifierUI.gameObject.SetActive(true);
            }
        }
    }

    private void DisplayWarningTextUI(float timeRemaining)
    {
        if (!warningTimerText.gameObject.activeSelf && warningTimerText != null)
        {
            warningTimerText.gameObject.SetActive(true);
        }
        warningTimerText.SetText($"Return to battle: {Math.Round(timeRemaining, 1)}");
    }
    private void HideWarningTextUI()
    {
        warningTimerText.gameObject.SetActive(false);
    }

    private void ToggleInventory()
    {
        if (inventoryUI != null)
        {
            if (GameManager.isInventoryOpened)
            {
                inventoryUI.gameObject.SetActive(true);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                inventoryUI.gameObject.SetActive(false);
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Confined;
            }
        }
    }
}
