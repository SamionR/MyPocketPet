using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TileType
{
    Red,
    Blue,
    Green,
    Yellow,
    Purple,
    Orange
}

public class Tile
{
    public TileType type;
    public int x;
    public int y;
    public GameObject gameObject;
}

public class Match3Grid : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 8;
    public int height = 8;
    public float cellSize = 1.1f;
    public float swapDuration = 0.2f;
    public float fallDuration = 0.15f;
    public float destroyDuration = 0.2f;
    public float timeLimit = 180f;

    [Header("Tile Prefabs")]
    public GameObject tilePrefab;

    [Header("Sprites")]
    public Sprite[] tileSprites;

    [Header("Audio")]
    public AudioClip matchSound;
    public AudioClip swapSound;

    public event System.Action<int> OnScoreChanged;

    private Tile[,] grid;
    private Tile selectedTile;
    private bool isProcessing;
    private int score;
    private int movesLeft = 20;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        InitializeGrid();
        StartCoroutine(WaitAndCheck());
    }

    private void Update()
    {
        if (isProcessing) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            HandleClick(worldPos);
        }
    }

    private void InitializeGrid()
    {
        grid = new Tile[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                SpawnTile(x, y, GetRandomTypeAvoidingMatch(x, y));
            }
        }
    }

    private TileType GetRandomTypeAvoidingMatch(int x, int y)
    {
        List<TileType> forbidden = new List<TileType>();

        // Проверяем горизонтальные тройки слева
        if (x >= 2)
        {
            Tile t1 = grid[x - 1, y];
            Tile t2 = grid[x - 2, y];
            if (t1 != null && t2 != null && t1.type == t2.type)
                forbidden.Add(t1.type);
        }

        // Проверяем вертикальные тройки снизу
        if (y >= 2)
        {
            Tile t1 = grid[x, y - 1];
            Tile t2 = grid[x, y - 2];
            if (t1 != null && t2 != null && t1.type == t2.type)
                forbidden.Add(t1.type);
        }

        TileType result;
        do
        {
            result = (TileType)Random.Range(0, 6);
        } while (forbidden.Contains(result));

        return result;
    }

    private Tile SpawnTile(int x, int y, TileType type, bool animateFall = false, float delay = 0f)
    {
        Vector3 pos = new Vector3(x * cellSize, y * cellSize, 0f);
        GameObject go = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
        go.name = $"Tile_{x}_{y}";

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr != null && tileSprites != null && (int)type < tileSprites.Length)
            sr.sprite = tileSprites[(int)type];

        Tile tile = new Tile
        {
            type = type,
            x = x,
            y = y,
            gameObject = go
        };

        grid[x, y] = tile;

        if (animateFall)
        {
            go.transform.localScale = Vector3.zero;
            StartCoroutine(AnimateAppear(go, delay));
        }

        return tile;
    }

    private IEnumerator AnimateAppear(GameObject go, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        float t = 0f;
        while (t < 0.2f)
        {
            t += Time.deltaTime;
            go.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t / 0.2f);
            yield return null;
        }
        go.transform.localScale = Vector3.one;
    }

    private void HandleClick(Vector2 worldPos)
    {
        Tile clicked = GetTileAtPosition(worldPos);
        if (clicked == null) return;

        if (selectedTile == null)
        {
            selectedTile = clicked;
            HighlightTile(clicked, true);
            return;
        }

        // Если кликнули на тот же тайл — снимаем выделение
        if (clicked == selectedTile)
        {
            HighlightTile(clicked, false);
            selectedTile = null;
            return;
        }

        // Проверка соседства
        if (IsAdjacent(selectedTile, clicked))
        {
            HighlightTile(selectedTile, false);
            StartCoroutine(TrySwap(selectedTile, clicked));
            selectedTile = null;
        }
        else
        {
            // Выбираем новый
            HighlightTile(selectedTile, false);
            selectedTile = clicked;
            HighlightTile(clicked, true);
        }
    }

    private bool IsAdjacent(Tile a, Tile b)
    {
        return (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y)) == 1;
    }

    private IEnumerator TrySwap(Tile a, Tile b)
    {
        isProcessing = true;

        yield return StartCoroutine(AnimateSwap(a, b));

        // Временно меняем в массиве
        SwapInGrid(a, b);

        // Проверяем матчи
        var matches = FindAllMatches();
        if (matches.Count > 0)
        {
            if (swapSound != null) AudioSource.PlayClipAtPoint(swapSound, Vector3.zero);
            movesLeft--;
            yield return StartCoroutine(ProcessMatches(matches));
        }
        else
        {
            // Откатываем
            yield return StartCoroutine(AnimateSwap(b, a));
            SwapInGrid(b, a);
        }

        isProcessing = false;
    }

    private IEnumerator AnimateSwap(Tile a, Tile b)
    {
        Vector3 posA = a.gameObject.transform.position;
        Vector3 posB = b.gameObject.transform.position;

        float elapsed = 0f;
        while (elapsed < swapDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / swapDuration;
            a.gameObject.transform.position = Vector3.Lerp(posA, posB, t);
            b.gameObject.transform.position = Vector3.Lerp(posB, posA, t);
            yield return null;
        }

        a.gameObject.transform.position = posB;
        b.gameObject.transform.position = posA;
    }

    private void SwapInGrid(Tile a, Tile b)
    {
        int tempX = a.x, tempY = a.y;
        a.x = b.x; a.y = b.y;
        b.x = tempX; b.y = tempY;

        grid[a.x, a.y] = a;
        grid[b.x, b.y] = b;
    }

    private List<HashSet<Tile>> FindAllMatches()
    {
        var allMatches = new List<HashSet<Tile>>();
        bool[,] visited = new bool[width, height];

        // Горизонтальные матчи
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                Tile t = grid[x, y];
                if (t == null) continue;
                var match = new HashSet<Tile>();
                match.Add(t);
                int xx = x;
                while (xx + 1 < width && grid[xx + 1, y] != null && grid[xx + 1, y].type == t.type)
                {
                    match.Add(grid[xx + 1, y]);
                    xx++;
                }
                if (match.Count >= 3)
                {
                    allMatches.Add(match);
                    x = xx; // пропускаем
                }
            }
        }

        // Вертикальные матчи
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height - 2; y++)
            {
                Tile t = grid[x, y];
                if (t == null) continue;
                var match = new HashSet<Tile>();
                match.Add(t);
                int yy = y;
                while (yy + 1 < height && grid[x, yy + 1] != null && grid[x, yy + 1].type == t.type)
                {
                    match.Add(grid[x, yy + 1]);
                    yy++;
                }
                if (match.Count >= 3)
                {
                    allMatches.Add(match);
                    y = yy;
                }
            }
        }

        // Объединяем пересекающиеся
        var merged = new List<HashSet<Tile>>();
        foreach (var m in allMatches)
        {
            bool mergedWith = false;
            foreach (var existing in merged)
            {
                if (existing.Overlaps(m))
                {
                    existing.UnionWith(m);
                    mergedWith = true;
                    break;
                }
            }
            if (!mergedWith)
                merged.Add(new HashSet<Tile>(m));
        }

        return merged;
    }

    private IEnumerator ProcessMatches(List<HashSet<Tile>> matches)
    {
        foreach (var match in matches)
        {
            // Начисляем очки
            if (match.Count == 3) score += 10;
            else if (match.Count == 4) score += 25;
            else score += 50;

            // Вызываем событие
            OnScoreChanged?.Invoke(score);

            // Анимация уничтожения
            foreach (var tile in match)
            {
                if (tile.gameObject != null)
                    StartCoroutine(AnimateDestroy(tile.gameObject));
            }

            // Очищаем сетку
            foreach (var tile in match)
            {
                grid[tile.x, tile.y] = null;
                if (tile.gameObject != null)
                    Destroy(tile.gameObject, destroyDuration);
            }
        }

        yield return new WaitForSeconds(destroyDuration + 0.05f);

        // Падение и заполнение
        yield return StartCoroutine(CollapseAndFill());

        // Рекурсивно проверяем новые матчи (каскад)
        var newMatches = FindAllMatches();
        if (newMatches.Count > 0)
        {
            if (matchSound != null) AudioSource.PlayClipAtPoint(matchSound, Vector3.zero);
            yield return StartCoroutine(ProcessMatches(newMatches));
        }
    }

    private IEnumerator AnimateDestroy(GameObject go)
    {
        if (go == null) yield break;
        float t = 0f;
        Vector3 scale = go.transform.localScale;
        while (t < destroyDuration)
        {
            t += Time.deltaTime;
            go.transform.localScale = Vector3.Lerp(scale, Vector3.zero, t / destroyDuration);
            yield return null;
        }
        go.transform.localScale = Vector3.zero;
    }

    private IEnumerator CollapseAndFill()
    {
        // Падение вниз
        for (int x = 0; x < width; x++)
        {
            int emptyCount = 0;
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null)
                {
                    emptyCount++;
                }
                else if (emptyCount > 0)
                {
                    // Сдвигаем вниз
                    int newY = y - emptyCount;
                    grid[x, newY] = grid[x, y];
                    grid[x, y] = null;
                    grid[x, newY].x = x;
                    grid[x, newY].y = newY;

                    Vector3 targetPos = new Vector3(x * cellSize, newY * cellSize, 0f);
                    StartCoroutine(AnimateFall(grid[x, newY].gameObject, targetPos));
                }
            }
        }

        yield return new WaitForSeconds(fallDuration + 0.05f);

        // Заполняем пустые сверху
        for (int x = 0; x < width; x++)
        {
            int emptyCount = 0;
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null) emptyCount++;
            }

            int spawnIndex = 0;
            for (int y = height - 1; y >= 0; y--)
            {
                if (grid[x, y] == null)
                {
                    TileType type = (TileType)Random.Range(0, 6);
                    SpawnTile(x, y, type, true, 0.3f + spawnIndex * 0.05f);
                    spawnIndex++;
                }
            }
        }

        yield return null;
    }

    private IEnumerator AnimateFall(GameObject go, Vector3 targetPos)
    {
        Vector3 startPos = go.transform.position;
        float elapsed = 0f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fallDuration;
            go.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        go.transform.position = targetPos;
    }

    private Tile GetTileAtPosition(Vector2 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int y = Mathf.RoundToInt(worldPos.y / cellSize);

        if (x < 0 || x >= width || y < 0 || y >= height) return null;
        return grid[x, y];
    }

    private void HighlightTile(Tile tile, bool highlight)
    {
        if (tile?.gameObject == null) return;
        Vector3 pos = tile.gameObject.transform.position;
        tile.gameObject.transform.position = new Vector3(pos.x, pos.y, highlight ? -0.5f : 0f);
    }

    private IEnumerator WaitAndCheck()
    {
        var matches = FindAllMatches();
        if (matches.Count > 0)
        {
            yield return StartCoroutine(ProcessMatches(matches));
        }
    }

    private void CheckGameOver()
    {
        if (movesLeft <= 0)
        {
            Debug.Log($"Game Over! Final Score: {score}");
        }
    }

    public void Disable()
    {
        enabled = false;
    }

    public int GetScore() => score;
    public int GetMovesLeft() => movesLeft;
}