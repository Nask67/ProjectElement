using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerCombat playerCombat;
    private PlayerHealth playerHealth;
    public TextMeshProUGUI elementText;

    public CinemachineInputAxisController CineMachineFreeLookCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCombat = GetComponent<PlayerCombat>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        elementText.SetText($"Health: {playerHealth.health}");

        LockCinemachineCameraMovement();
    }

    void LockCinemachineCameraMovement()
    {
        if (!GameManager.IsGameActive || GameManager.IsGamePaused || GameManager.isInventoryOpened || UIManager.isWaitingForModifierSelection)
        {
            if (CineMachineFreeLookCamera != null && CineMachineFreeLookCamera.enabled)
                CineMachineFreeLookCamera.enabled = false;
        }
        else
        {
            if (CineMachineFreeLookCamera != null && !CineMachineFreeLookCamera.enabled)
                CineMachineFreeLookCamera.enabled = true;
        }
    }
}


