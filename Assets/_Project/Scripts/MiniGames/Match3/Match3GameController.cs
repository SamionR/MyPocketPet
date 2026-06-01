using UnityEngine;
using UnityEngine.UI;

public class Match3GameController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Match3Grid match3Grid;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text movesText;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private void Start()
    {
        match3Grid.OnScoreChanged += UpdateScore;

        if (backButton != null)
            backButton.onClick.AddListener(GoBack);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoBack);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateScore(0);
        UpdateMoves();
    }

    private void Update()
    {
        UpdateMoves();

        if (match3Grid.GetMovesLeft() <= 0 && !gameOverPanel.activeSelf)
        {
            GameOver();
        }
    }

    private void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private void UpdateMoves()
    {
        if (movesText != null)
            movesText.text = "Moves: " + match3Grid.GetMovesLeft();
    }

    private void GameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + match3Grid.GetScore();
        }
        match3Grid.Disable();
    }

    private void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void GoBack()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        if (match3Grid != null)
            match3Grid.OnScoreChanged -= UpdateScore;
    }
}
