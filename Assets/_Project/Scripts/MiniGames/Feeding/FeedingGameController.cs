using UnityEngine;
using UnityEngine.UI;

public class FeedingGameController : MonoBehaviour
{
    [SerializeField] private Match3Grid match3Grid;
    [SerializeField] private Text timerText;
    [SerializeField] private Text scoreText;

    private float timeRemaining;
    private bool isGameActive;
    private int score;

    private void Start()
    {
        if (match3Grid == null)
            match3Grid = GetComponent<Match3Grid>();

        if (match3Grid != null)
            match3Grid.OnScoreChanged += UpdateScore;

        timeRemaining = match3Grid?.config != null ? match3Grid.config.timeLimit : 180f;
        isGameActive = true;
        UpdateTimerDisplay();
        UpdateScoreDisplay();
        Debug.Log("Feeding scene loaded");
    }

    private void Update()
    {
        if (!isGameActive) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(timeRemaining);
            timerText.text = $"Time: {seconds}";
        }
    }

    private void UpdateScore(int newScore)
    {
        score = newScore;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    private void EndGame()
    {
        isGameActive = false;
        match3Grid?.Disable();
        int coins = 50;
        Debug.Log($"Game Over! Score: {score}, Coins: {coins}");
    }
}