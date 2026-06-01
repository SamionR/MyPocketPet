using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Match3Manager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 8;
    [SerializeField] private int gridHeight = 8;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2 gridOrigin = Vector2.zero;

    [Header("Chip Prefabs")]
    [SerializeField] private GameObject[] chipPrefabs; // 5-6 different colored chips

    [Header("References")]
    [SerializeField] private Transform chipsParent;
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;

    private GameObject[,] grid;
    private int score = 0;
    private bool isProcessing = false;

    private void Start()
    {
        grid = new GameObject[gridWidth, gridHeight];
        SpawnInitialGrid();
    }

    private void SpawnInitialGrid()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                SpawnChip(x, y, GetRandomChipIndex());
            }
        }
        // Remove any initial matches right away
        RemoveInitialMatches();
    }

    private void RemoveInitialMatches()
    {
        bool hadMatch;
        do
        {
            hadMatch = false;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null)
                    {
                        int idx = GetChipIndex(grid[x, y]);
                        var matches = GetMatchesForCell(x, y, idx);
                        if (matches.Count > 1) // has matches
                        {
                            int newIdx;
                            do
                            {
                                newIdx = Random.Range(0, chipPrefabs.Length);
                            } while (newIdx == idx);
                            Destroy(grid[x, y]);
                            SpawnChip(x, y, newIdx);
                            hadMatch = true;
                        }
                    }
                }
            }
        } while (hadMatch);
    }

    private void SpawnChip(int x, int y, int chipIndex)
    {
        if (chipIndex < 0 || chipIndex >= chipPrefabs.Length) return;

        Vector3 pos = new Vector3(gridOrigin.x + x * cellSize, gridOrigin.y + y * cellSize, 0);
        GameObject chip = Instantiate(chipPrefabs[chipIndex], pos, Quaternion.identity, chipsParent);
        chip.name = $"Chip_{x}_{y}";
        grid[x, y] = chip;

        var clickable = chip.GetComponent<ChipClickHandler>();
        if (clickable != null)
        {
            clickable.Init(x, y, this);
        }
    }

    public void OnChipClicked(int x, int y)
    {
        if (isProcessing) return;
        StartCoroutine(ProcessClick(x, y));
    }

    private IEnumerator ProcessClick(int x, int y)
    {
        isProcessing = true;

        // Remove clicked chip and any connected same-color chips
        int chipIdx = GetChipIndex(grid[x, y]);
        if (chipIdx < 0)
        {
            isProcessing = false;
            yield break;
        }

        var connected = GetConnectedCells(x, y, chipIdx);
        if (connected.Count < 2) // less than 3 in a row, do nothing
        {
            isProcessing = false;
            yield break;
        }

        // Remove connected chips
        foreach (var cell in connected)
        {
            if (grid[cell.x, cell.y] != null)
            {
                Destroy(grid[cell.x, cell.y]);
                grid[cell.x, cell.y] = null;
            }
        }

        // Add score
        int points = connected.Count * 10;
        score += points;
        UpdateScoreUI();

        yield return new WaitForSeconds(0.2f);

        // Gravity: drop chips down
        yield return StartCoroutine(ApplyGravity());

        // Fill empty spaces
        yield return StartCoroutine(FillEmptySpaces());

        // Check for new matches and chain
        yield return StartCoroutine(ChainReaction());

        isProcessing = false;
    }

    private IEnumerator ChainReaction()
    {
        bool hadMatch;
        do
        {
            hadMatch = false;
            var allMatches = GetAllMatches();
            if (allMatches.Count > 0)
            {
                hadMatch = true;
                foreach (var cell in allMatches)
                {
                    if (grid[cell.x, cell.y] != null)
                    {
                        Destroy(grid[cell.x, cell.y]);
                        grid[cell.x, cell.y] = null;
                    }
                }

                int points = allMatches.Count * 10;
                score += points;
                UpdateScoreUI();

                yield return new WaitForSeconds(0.2f);
                yield return StartCoroutine(ApplyGravity());
                yield return StartCoroutine(FillEmptySpaces());
            }
        } while (hadMatch);
    }

    private IEnumerator ApplyGravity()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            int emptyY = -1;
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] == null && emptyY < 0)
                {
                    emptyY = y;
                }
                else if (grid[x, y] != null && emptyY >= 0)
                {
                    // Move chip down
                    grid[x, emptyY] = grid[x, y];
                    grid[x, y] = null;
                    Vector3 newPos = new Vector3(
                        gridOrigin.x + x * cellSize,
                        gridOrigin.y + emptyY * cellSize,
                        0
                    );
                    grid[x, emptyY].transform.position = newPos;
                    grid[x, emptyY].name = $"Chip_{x}_{emptyY}";

                    var clickable = grid[x, emptyY].GetComponent<ChipClickHandler>();
                    if (clickable != null) clickable.Init(x, emptyY, this);

                    emptyY++;
                }
            }
        }
        yield return null;
    }

    private IEnumerator FillEmptySpaces()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] == null)
                {
                    int idx = Random.Range(0, chipPrefabs.Length);
                    SpawnChip(x, y, idx);
                }
            }
        }
        yield return null;
    }

    private List<Vector2Int> GetConnectedCells(int startX, int startY, int chipIdx)
    {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(new Vector2Int(startX, startY));

        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();
            if (visited.Contains(cell)) continue;
            visited.Add(cell);

            // Check neighbors
            Vector2Int[] dirs = {
                new Vector2Int(1, 0), new Vector2Int(-1, 0),
                new Vector2Int(0, 1), new Vector2Int(0, -1)
            };

            foreach (var dir in dirs)
            {
                int nx = cell.x + dir.x;
                int ny = cell.y + dir.y;
                if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                {
                    if (grid[nx, ny] != null && GetChipIndex(grid[nx, ny]) == chipIdx)
                    {
                        if (!visited.Contains(new Vector2Int(nx, ny)))
                        {
                            queue.Enqueue(new Vector2Int(nx, ny));
                        }
                    }
                }
            }
        }

        return new List<Vector2Int>(visited);
    }

    private List<Vector2Int> GetMatchesForCell(int x, int y, int chipIdx)
    {
        List<Vector2Int> matches = new List<Vector2Int>();

        // Horizontal
        List<Vector2Int> horiz = new List<Vector2Int>();
        for (int hx = x - 1; hx >= 0 && grid[hx, y] != null && GetChipIndex(grid[hx, y]) == chipIdx; hx--)
            horiz.Add(new Vector2Int(hx, y));
        for (int hx = x + 1; hx < gridWidth && grid[hx, y] != null && GetChipIndex(grid[hx, y]) == chipIdx; hx++)
            horiz.Add(new Vector2Int(hx, y));
        if (horiz.Count > 0) matches.AddRange(horiz);

        // Vertical
        List<Vector2Int> vert = new List<Vector2Int>();
        for (int vy = y - 1; vy >= 0 && grid[x, vy] != null && GetChipIndex(grid[x, vy]) == chipIdx; vy--)
            vert.Add(new Vector2Int(x, vy));
        for (int vy = y + 1; vy < gridHeight && grid[x, vy] != null && GetChipIndex(grid[x, vy]) == chipIdx; vy++)
            vert.Add(new Vector2Int(x, vy));
        if (vert.Count > 0) matches.AddRange(vert);

        return matches;
    }

    private List<Vector2Int> GetAllMatches()
    {
        HashSet<Vector2Int> allMatches = new HashSet<Vector2Int>();

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] == null) continue;
                int idx = GetChipIndex(grid[x, y]);

                // Check horizontal (3+ in a row)
                int horizCount = 1;
                for (int hx = x + 1; hx < gridWidth && grid[hx, y] != null && GetChipIndex(grid[hx, y]) == idx; hx++)
                    horizCount++;
                if (horizCount >= 3)
                {
                    for (int hx = x; hx < x + horizCount; hx++)
                        allMatches.Add(new Vector2Int(hx, y));
                }

                // Check vertical (3+ in a row)
                int vertCount = 1;
                for (int vy = y + 1; vy < gridHeight && grid[x, vy] != null && GetChipIndex(grid[x, vy]) == idx; vy++)
                    vertCount++;
                if (vertCount >= 3)
                {
                    for (int vy = y; vy < y + vertCount; vy++)
                        allMatches.Add(new Vector2Int(x, vy));
                }
            }
        }

        return new List<Vector2Int>(allMatches);
    }

    private int GetChipIndex(GameObject chip)
    {
        if (chip == null) return -1;
        for (int i = 0; i < chipPrefabs.Length; i++)
        {
            if (chip.CompareTag(chipPrefabs[i].tag))
                return i;
        }
        return -1;
    }

    private int GetRandomChipIndex()
    {
        return Random.Range(0, chipPrefabs.Length);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Очки: {score}";
        }
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}