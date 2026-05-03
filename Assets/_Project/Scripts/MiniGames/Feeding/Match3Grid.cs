using UnityEngine;
using System.Collections.Generic;

/// <summary>Управляет полем 6x6 для мини-игры "3 в ряд"</summary>
public class Match3Grid : MonoBehaviour
{
    [SerializeField] private Match3Config config;
    [SerializeField] private int gridWidth = 6;
    [SerializeField] private int gridHeight = 6;

    private Tile[,] grid;
    private bool isSwapping = false;
    private Tile selectedTile = null;
    private int score;
    private bool inputEnabled = true;

    /// <summary>Вызывается при изменении счёта</summary>
    public event System.Action<int> OnScoreChanged;

    void Start()
    {
        InitializeGrid();
        Debug.Log("Match3Grid initialized");
    }

    void Update()
    {
        if (!inputEnabled) return;
        HandleInput();
    }

    /// <summary>Отключает ввод (конец игры)</summary>
    public void Disable()
    {
        inputEnabled = false;
    }

    void InitializeGrid()
    {
        grid = new Tile[gridWidth, gridHeight];

        // Создаём тайлы без начальных совпадений
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                CreateTileAt(x, y);
            }
        }
    }

    void CreateTileAt(int x, int y)
    {
        // Выбираем тип, который не создаёт совпадений с соседями
        TileType type = GetRandomTypeWithoutMatch(x, y);

        // Создаём куб для визуализации
        GameObject tileGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tileGo.name = $"Tile ({x},{y})";
        tileGo.transform.position = new Vector3(x - gridWidth / 2f + 0.5f, y - gridHeight / 2f + 0.5f, 0f);
        tileGo.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);

        // Окрашиваем куб
        Renderer renderer = tileGo.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = GetColorForType(type);
        renderer.material = mat;

        // Сохраняем данные
        Tile tile = new Tile();
        tile.type = type;
        tile.x = x;
        tile.y = y;
        tile.gameObject = tileGo;

        grid[x, y] = tile;
    }

    Color GetColorForType(TileType type)
    {
        switch (type)
        {
            case TileType.Red: return Color.red;
            case TileType.Green: return Color.green;
            case TileType.Blue: return Color.blue;
            case TileType.Yellow: return Color.yellow;
            case TileType.Purple: return new Color(1f, 0f, 1f);
            case TileType.Orange: return new Color(1f, 0.5f, 0f);
            default: return Color.white;
        }
    }

    TileType GetRandomTypeWithoutMatch(int x, int y)
    {
        List<TileType> possible = new List<TileType>
        {
            TileType.Red, TileType.Green, TileType.Blue,
            TileType.Yellow, TileType.Purple, TileType.Orange
        };

        // Убираем типы, создающие совпадение с левым соседом (x-1, x-2)
        if (x >= 2)
        {
            TileType left1 = grid[x - 1, y].type;
            TileType left2 = grid[x - 2, y].type;
            if (left1 == left2)
                possible.Remove(left1);
        }

        // Убираем типы, создающие совпадение с нижним соседом (y-1, y-2)
        if (y >= 2)
        {
            TileType down1 = grid[x, y - 1].type;
            TileType down2 = grid[x, y - 2].type;
            if (down1 == down2)
                possible.Remove(down1);
        }

        return possible[Random.Range(0, possible.Count)];
    }

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Tile clicked = GetTileAtMousePosition();
            if (clicked != null)
            {
                if (selectedTile == null)
                {
                    selectedTile = clicked;
                    // Визуально выделяем выбранный тайл (можно пропустить)
                }
                else
                {
                    // Попытка свайпа между двумя выбранными тайлами
                    Tile secondTile = clicked;
                    if (IsAdjacent(selectedTile, secondTile))
                    {
                        StartCoroutine(SwapTiles(selectedTile, secondTile));
                    }
                    selectedTile = null;
                }
            }
        }
    }

    Tile GetTileAtMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            // Ищем объект тайла по имени или тегу (здесь проще — проверим все)
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y]?.gameObject == hit.collider.gameObject)
                        return grid[x, y];
                }
            }
        }
        return null;
    }

    bool IsAdjacent(Tile a, Tile b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
    }

    System.Collections.IEnumerator SwapTiles(Tile a, Tile b)
    {
        inputEnabled = false;

        // Меняем местами в данных
        SwapInGrid(a, b);

        // Анимируем перемещение кубов
        Vector3 aPos = a.gameObject.transform.position;
        Vector3 bPos = b.gameObject.transform.position;
        float duration = 0.2f;
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            a.gameObject.transform.position = Vector3.Lerp(aPos, bPos, timer / duration);
            b.gameObject.transform.position = Vector3.Lerp(bPos, aPos, timer / duration);
            yield return null;
        }
        a.gameObject.transform.position = bPos;
        b.gameObject.transform.position = aPos;

        // Проверяем совпадения
        List<Tile> matches = FindMatches();
        if (matches.Count > 0)
        {
            yield return StartCoroutine(RemoveMatchesAndCollapse(matches));
        }
        else
        {
            // Если нет совпадений — возвращаем обратно
            SwapInGrid(a, b);
            Vector3 tempPos = a.gameObject.transform.position;
            a.gameObject.transform.position = b.gameObject.transform.position;
            b.gameObject.transform.position = tempPos;
        }

        inputEnabled = true;
    }

    void SwapInGrid(Tile a, Tile b)
    {
        grid[a.x, a.y] = b;
        grid[b.x, b.y] = a;
        int tempX = a.x;
        int tempY = a.y;
        a.x = b.x;
        a.y = b.y;
        b.x = tempX;
        b.y = tempY;
    }

    List<Tile> FindMatches()
    {
        List<Tile> matches = new List<Tile>();

        // Горизонтальные совпадения
        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth - 2; x++)
            {
                if (grid[x, y] == null) continue;
                TileType type = grid[x, y].type;
                if (grid[x + 1, y]?.type == type && grid[x + 2, y]?.type == type)
                {
                    // Добавляем все три и продолжаем проверять дальше
                    int matchEnd = x + 2;
                    while (matchEnd + 1 < gridWidth && grid[matchEnd + 1, y]?.type == type)
                        matchEnd++;
                    for (int i = x; i <= matchEnd; i++)
                        if (!matches.Contains(grid[i, y]))
                            matches.Add(grid[i, y]);
                    x = matchEnd;
                }
            }
        }

        // Вертикальные совпадения
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight - 2; y++)
            {
                if (grid[x, y] == null) continue;
                TileType type = grid[x, y].type;
                if (grid[x, y + 1]?.type == type && grid[x, y + 2]?.type == type)
                {
                    int matchEnd = y + 2;
                    while (matchEnd + 1 < gridHeight && grid[x, matchEnd + 1]?.type == type)
                        matchEnd++;
                    for (int i = y; i <= matchEnd; i++)
                        if (!matches.Contains(grid[x, i]))
                            matches.Add(grid[x, i]);
                    y = matchEnd;
                }
            }
        }

        return matches;
    }

    System.Collections.IEnumerator RemoveMatchesAndCollapse(List<Tile> matches)
    {
        // Начисляем очки
        int matchCount = matches.Count;
        int points = 0;
        if (matchCount >= 5) points = config.score5;
        else if (matchCount >= 4) points = config.score4;
        else points = config.score3;
        score += points;
        OnScoreChanged?.Invoke(score);

        // Удаляем совпавшие тайлы
        foreach (Tile tile in matches)
        {
            grid[tile.x, tile.y] = null;
            Destroy(tile.gameObject);
            yield return null;
        }

        // Пауза для наглядности
        yield return new WaitForSeconds(0.1f);

        // Сдвигаем оставшиеся тайлы вниз и заполняем новые
        CollapseAndRefill();
    }

    void CollapseAndRefill()
    {
        // Сдвиг вниз
        for (int x = 0; x < gridWidth; x++)
        {
            int emptyY = 0;
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] != null)
                {
                    // Перемещаем тайл вниз на пустое место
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
            // Заполняем новые тайлы сверху
            for (int y = emptyY; y < gridHeight; y++)
            {
                CreateTileAt(x, y);
            }
        }
    }
}