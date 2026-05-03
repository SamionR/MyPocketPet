using UnityEngine;

/// <summary>
/// Represents a single tile on the Match-3 grid with its type and grid position.
/// </summary>
[System.Serializable]
public class Tile
{
    /// <summary>
    /// The tile color/type (Red, Green, Blue, Yellow, Purple, Orange).
    /// </summary>
    public TileType type;

    /// <summary>
    /// The X coordinate of the tile in the grid.
    /// </summary>
    public int x;

    /// <summary>
    /// The Y coordinate of the tile in the grid.
    /// </summary>
    public int y;

    /// <summary>
    /// Reference to the GameObject representing this tile in the scene.
    /// </summary>
    public GameObject gameObject;
}