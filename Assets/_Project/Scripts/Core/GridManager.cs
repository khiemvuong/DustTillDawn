using UnityEngine;

/// <summary>
/// Grid Manager cho hệ thống lưới chiến đấu
/// Quản lý vị trí units, placement validation
/// </summary>
public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 9;
    [SerializeField] private int gridHeight = 5;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2 gridOrigin = Vector2.zero;

    [Header("Visualization")]
    [SerializeField] private bool showGrid = true;
    [SerializeField] private Color gridColor = Color.green;

    private GameObject[,] grid;
    private static GridManager _instance;

    public static GridManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GridManager>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        InitializeGrid();
    }

    private void InitializeGrid()
    {
        grid = new GameObject[gridWidth, gridHeight];
    }

    public Vector2 GetWorldPosition(int x, int y)
    {
        return new Vector2(
            gridOrigin.x + x * cellSize,
            gridOrigin.y + y * cellSize
        );
    }

    public Vector2Int GetGridPosition(Vector2 worldPosition)
    {
        int x = Mathf.FloorToInt((worldPosition.x - gridOrigin.x) / cellSize);
        int y = Mathf.FloorToInt((worldPosition.y - gridOrigin.y) / cellSize);
        return new Vector2Int(x, y);
    }

    public bool IsValidPosition(int x, int y)
    {
        return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
    }

    public bool IsCellEmpty(int x, int y)
    {
        if (!IsValidPosition(x, y)) return false;
        return grid[x, y] == null;
    }

    public bool PlaceObject(GameObject obj, int x, int y)
    {
        if (!IsCellEmpty(x, y))
        {
            Debug.LogWarning($"Cell ({x}, {y}) is already occupied!");
            return false;
        }

        grid[x, y] = obj;
        obj.transform.position = GetWorldPosition(x, y);
        return true;
    }

    public void RemoveObject(int x, int y)
    {
        if (IsValidPosition(x, y))
        {
            grid[x, y] = null;
        }
    }

    void OnDrawGizmos()
    {
        if (!showGrid) return;

        Gizmos.color = gridColor;

        // Vẽ grid lines
        for (int x = 0; x <= gridWidth; x++)
        {
            Vector2 start = GetWorldPosition(x, 0);
            Vector2 end = GetWorldPosition(x, gridHeight);
            Gizmos.DrawLine(start, end);
        }

        for (int y = 0; y <= gridHeight; y++)
        {
            Vector2 start = GetWorldPosition(0, y);
            Vector2 end = GetWorldPosition(gridWidth, y);
            Gizmos.DrawLine(start, end);
        }
    }
}
