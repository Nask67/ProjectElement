using System.Linq;
using UnityEngine;

public class EnemyAbilityController : MonoBehaviour
{
    [SerializeField] private Transform player;

    private EnemyAbility ability;

    private void Awake()
    {
        ability = GetComponent<EnemyAbility>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null) 
                player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (GameManager.IsGameActive && !GameManager.IsGamePaused)
        {
            if (player == null || ability == null) return;

            ability?.Use(player);
        }
    }
}
