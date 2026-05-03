using UnityEngine;

/// <summary>
/// Configuration data for the Match-3 game mode.
/// </summary>
[CreateAssetMenu(menuName = "Match3/Config", fileName = "Match3Config")]
public class Match3Config : ScriptableObject
{
    /// <summary>
    /// Points awarded for matching 3 tiles in a row.
    /// </summary>
    public int score3 = 100;

    /// <summary>
    /// Points awarded for matching 4 tiles in a row.
    /// </summary>
    public int score4 = 200;

    /// <summary>
    /// Points awarded for matching 5 tiles in a row.
    /// </summary>
    public int score5 = 500;

    /// <summary>
    /// Bonus coins awarded for completing the level.
    /// </summary>
    public int bonusCoins = 50;

    /// <summary>
    /// Game time limit in seconds.
    /// </summary>
    public float timeLimit = 180f;
}