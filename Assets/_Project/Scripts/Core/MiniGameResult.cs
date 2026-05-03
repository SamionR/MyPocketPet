using System.Collections.Generic;

/// <summary>
/// Represents the result of a mini-game session.
/// Contains information about earnings, completion status, and need changes.
/// </summary>
public struct MiniGameResult
{
    /// <summary>
    /// The number of coins earned from completing the mini-game.
    /// </summary>
    public int coinsEarned;

    /// <summary>
    /// Indicates whether the mini-game was successfully completed.
    /// </summary>
    public bool success;

    /// <summary>
    /// A dictionary mapping need types (e.g., "Hunger", "Happiness") to their change values.
    /// Positive values indicate an increase in the need, negative values indicate a decrease.
    /// </summary>
    public Dictionary<string, int> needChanges;
}