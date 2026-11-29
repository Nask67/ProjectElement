using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int scorePerKill = 100;

    public TextMeshProUGUI scoreText;

    private int score = 0;

    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilledRef += AddScore;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilledRef -= AddScore;
    }

    private void AddScore(Enemy enemy)
    {
        score += enemy.ScoreValue;

        //Debug.Log($"Score: {score}");
        scoreText.SetText("Score: "+ score);
    }
}
