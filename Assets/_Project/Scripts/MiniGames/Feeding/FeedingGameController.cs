using UnityEngine;

/// <summary>
/// Controls the Feeding mini-game (Match-3 logic).
/// Handles initialization, timer countdown, and game-over logic.
/// On timeout, creates a <see cref="MiniGameResult"/> and ends the game.
/// </summary>
public class FeedingGameController : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private float _gameDurationSeconds = 60f;

    private float _timeRemaining;
    private bool _isGameActive;
    private Match3Grid _grid;

    /// <summary>
    /// Initializes the feeding scene: sets up the timer, caches the <see cref="Match3Grid"/> reference,
    /// and logs that the scene has loaded.
    /// </summary>
    private void Start()
    {
        Debug.Log("Feeding scene loaded");

        _grid = GetComponent<Match3Grid>();
        if (_grid == null)
            _grid = FindObjectOfType<Match3Grid>();

        _timeRemaining = _gameDurationSeconds;
        _isGameActive = true;
    }

    /// <summary>
    /// Updates the countdown timer each frame while the game is active.
    /// When time runs out, calls <see cref="EndGame"/>.
    /// </summary>
    private void Update()
    {
        if (!_isGameActive)
            return;

        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining <= 0f)
        {
            _timeRemaining = 0f;
            EndGame();
        }
    }

    /// <summary>
    /// Ends the feeding mini-game, creates a <see cref="MiniGameResult"/> based on the current score,
    /// and logs the result. Destroys this GameObject afterwards.
    /// </summary>
    private void EndGame()
    {
        _isGameActive = false;
        Debug.Log("Feeding game ended");

        var result = new MiniGameResult
        {
            coinsEarned = CalculateCoins(),
            success = true,
            needChanges = new System.Collections.Generic.Dictionary<string, int>
            {
                { "Hunger", 30 }
            }
        };

        Debug.Log($"MiniGameResult: coinsEarned={result.coinsEarned}, success={result.success}, Hunger={result.needChanges["Hunger"]}");

        Destroy(gameObject);
    }

    /// <summary>
    /// Placeholder coin calculation. Replace with actual scoring logic.
    /// </summary>
    private int CalculateCoins()
    {
        return 10;
    }
}
