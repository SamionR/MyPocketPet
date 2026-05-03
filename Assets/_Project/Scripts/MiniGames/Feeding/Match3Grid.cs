using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Match3Grid : MonoBehaviour
{
    [SerializeField] public Match3Config config;
    [SerializeField] private int gridWidth = 6;
    [SerializeField] private int gridHeight = 6;

    private Tile[,] grid;
    private Tile selectedTile;
    private bool isProcessing;
    private int score;
    private bool inputEnabled = true;

    public event System.Action<int> OnScoreChanged;

    private void Start()
    {
        GenerateGrid();
        Debug.Log("Match3Grid initialized");
    }

    private void Update()
    {
        if (!inputEnabled || isProcessing) return;
        if (Input.GetMouseButtonDown(0))
        {
            Tile clicked = GetTileAtMouse();
            if (clicked == null) return;

            if (selectedTile == null)
            {
                selectedTile = clicked;
            }
            else if (selectedTile == clicked)
            {
                selectedTile = null;
            }
            else if (IsAdjacent(selectedTile, clicked))
            {
                StartCoroutine(SwapAndProcess(selectedTile, clicked));
                selectedTile = null;
            }
            else
            {
                selectedTile = clicked;
            }
        }
    }

    public void Disable() => inputEnabled = false;

    private void GenerateGrid()
    {
        grid = new Tile[gridWidth, gridHeight];
        for (int x = 0; x < gridWidth; x++)
            for (int y = 0; y < gridHeight; y++)
                CreateTileAt(x, y);
    }

    private void CreateTileAt(int x, int y)
    {
        TileType type = GetRandomTypeWithoutMatch(x, y);

        GameObject tileGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tileGo.name = $"Tile({x},{y})";
        tileGo.transform.position = new Vector3(x - gridWidth / 2f + 0.5f, y - gridHeight / 2f + 0.5f, 0f);
        tileGo.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = TileColor(type);
        tileGo.GetComponent<Renderer>().material = mat;

        grid[x, y] = new Tile { type = type, x = x, y = y, gameObject = tileGo };
    }

    private Color TileColor(TileType t) => t switch
    {
        TileType.Red => Color.red,
        TileType.Green => Color.green,
        TileType.Blue => Color.blue,
        TileType.Yellow => Color.yellow,
        TileType.Purple => new Color(1f, 0f, 1f),
        TileType.Orange => new Color(1f, 0.5f, 0f),
        _ => Color.white
    };

    private TileType GetRandomTypeWithoutMatch(int x, int y)
    {
        List<TileType> possible = new List<TileType>
        {
            TileType.Red, TileType.Green, TileType.Blue,
            TileType.Yellow, TileType.Purple, TileType.Orange
        };

        if (x >= 2)
        {
            TileType left1 = grid[x - 1, y].type;
            TileType left2 = grid[x - 2, y].type;
            if (left1 == left2) possible.Remove(left1);
        }
        if (y >= 2)
        {
            TileType down1 = grid[x, y - 1].type;
            TileType down2 = grid[x, y - 2].type;
            if (down1 == down2) possible.Remove(down1);
        }

        return possible[Random.Range(0, possible.Count)];
    }

    private Tile GetTileAtMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            for (int x = 0; x < gridWidth; x++)
                for (int y = 0; y < gridHeight; y++)
                    if (grid[x, y]?.gameObject == hit.collider.gameObject)
                        return grid[x, y];
        }
        return null;
    }

    private bool IsAdjacent(Tile a, Tile b) => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1;

    private IEnumerator SwapAndProcess(Tile a, Tile b)
    {
        isProcessing = true;
        SwapInGrid(a, b);
        yield return AnimateSwap(a, b);

        List<Tile> matches = FindMatches();
        if (matches.Count > 0)
            yield return RemoveAndCollapse(matches);
        else
        {
            SwapInGrid(a, b);
            yield return AnimateSwap(a, b);
        }
        isProcessing = false;
    }

    private void SwapInGrid(Tile a, Tile b)
    {
        grid[a.x, a.y] = b;
        grid[b.x, b.y] = a;
        (a.x, b.x) = (b.x, a.x);
        (a.y, b.y) = (b.y, a.y);
    }

    private IEnumerator AnimateSwap(Tile a, Tile b)
    {
        Vector3 pa = a.gameObject.transform.position;
        Vector3 pb = b.gameObject.transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 8f;
            a.gameObject.transform.position = Vector3.Lerp(pa, pb, t);
            b.gameObject.transform.position = Vector3.Lerp(pb, pa, t);
            yield return null;
        }
        a.gameObject.transform.position = pb;
        b.gameObject.transform.position = pa;
    }

    private List<Tile> FindMatches()
    {
        List<Tile> matches = new List<Tile>();
        for (int y = 0; y < gridHeight; y++)
        {
            int x = 0;
            while (x < gridWidth)
            {
                if (grid[x, y] == null) { x++; continue; }
                TileType t = grid[x, y].type;
                int end = x;
                while (end + 1 < gridWidth && grid[end + 1, y]?.type == t) end++;
                if (end - x + 1 >= 3)
                    for (int i = x; i <= end; i++)
                        if (!matches.Contains(grid[i, y])) matches.Add(grid[i, y]);
                x = end + 1;
            }
        }
        for (int x = 0; x < gridWidth; x++)
        {
            int y = 0;
            while (y < gridHeight)
            {
                if (grid[x, y] == null) { y++; continue; }
                TileType t = grid[x, y].type;
                int end = y;
                while (end + 1 < gridHeight && grid[x, end + 1]?.type == t) end++;
                if (end - y + 1 >= 3)
                    for (int i = y; i <= end; i++)
                        if (!matches.Contains(grid[x, i])) matches.Add(grid[x, i]);
                y = end + 1;
            }
        }
        return matches;
    }

    private IEnumerator RemoveAndCollapse(List<Tile> matches)
    {
        int combo = matches.Count;
        if (combo >= 5) score += config.score5;
        else if (combo >= 4) score += config.score4;
        else score += config.score3;

        OnScoreChanged?.Invoke(score);

        foreach (Tile tile in matches)
        {
            grid[tile.x, tile.y] = null;
            Destroy(tile.gameObject);
            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        for (int x = 0; x < gridWidth; x++)
        {
            int emptyY = 0;
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] != null)
                {
                    if (y != emptyY)
                    {
                        grid[x, emptyY] = grid[x, y];
                        grid[x, y] = null;
                        grid[x, emptyY].y = emptyY;
                        grid[x, emptyY].gameObject.transform.position =
                            new Vector3(x - gridWidth / 2f + 0.5f, emptyY - gridHeight / 2f + 0.5f, 0f);
                    }
                    emptyY++;
                }
            }
            for (int y = emptyY; y < gridHeight; y++)
                CreateTileAt(x, y);
        }
    }
}