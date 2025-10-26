using UnityEngine;
using System.Collections.Generic;

public class SpatialGridManager : MonoBehaviour
{
    public static SpatialGridManager Instance;

    public SpriteRenderer ground;
    public float cellSize = 10f;
    
    public SpatialGrid<IHULCollidable> collisionGrid { get; private set; }
    public SpatialGrid<Interactable> interactGrid { get; private set; }
    private readonly HashSet<IHULCollidable> boundryBuffer = new HashSet<IHULCollidable>();

    private void Awake()
    {
        Instance = this;
        Vector2 size = new Vector2(ground.bounds.size.x, ground.bounds.size.z);
        
        // collisionGrid = new SpatialGrid<IHULCollidable>(size, cellSize, ground.bounds.center.ToVector2());
        interactGrid = new SpatialGrid<Interactable>(size, cellSize, ground.bounds.center.ToVector2());
    }

    private void Start()
    {
        RegisterStaticColliders();
    }
    
    private void RegisterStaticColliders()
    {
        foreach (var col in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
        {
            if (((1 << col.gameObject.layer) & LayerMask.GetMask("Collide")) != 0)
            {
                var wrapper = new HULStaticWrapper(col);
                collisionGrid.AddObject(wrapper);
            }
            else if (((1 << col.gameObject.layer) & LayerMask.GetMask("Bounds")) != 0)
            {
                var wrapper = new HULStaticWrapper(col);
                boundryBuffer.Add(wrapper);
            }
            else if (col.TryGetComponent(out IHULCollidable obj) && obj is not HULDynamic)
            {
                collisionGrid.AddObject(obj);
            }
        }
    }
    
    public void GetBoundaryColliders(List<IHULCollidable> result)
    {
        result.AddRange(boundryBuffer);
    }
    
    void OnDrawGizmos()
    {
        if (interactGrid == null) return;

        var cellSize = this.cellSize; // interactGrid'in hücre boyutu
        var origin = ground != null ? ground.bounds.center.ToVector2() : Vector2.zero;
        int gridSizeX = interactGrid.grid.GetLength(0);
        int gridSizeY = interactGrid.grid.GetLength(1);

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 cellCenter = origin - new Vector2(gridSizeX * cellSize, gridSizeY * cellSize) * 0.5f
                                     + new Vector2((x + 0.5f) * cellSize, (y + 0.5f) * cellSize);

                if (interactGrid.grid[x, y].Count > 0)
                    Gizmos.color = Color.green;
                else
                    Gizmos.color = Color.gray;

                Gizmos.DrawWireCube(new Vector3(cellCenter.x, 0, cellCenter.y), new Vector3(cellSize, 0.1f, cellSize));

                // Hücredeki nesneleri işaretle
                Gizmos.color = Color.red;
                foreach (var obj in interactGrid.grid[x, y])
                {
                    var pos = obj.GetTransform().position;
                    Gizmos.DrawSphere(new Vector3(pos.x, 0.5f, pos.z), 0.3f);
                }
            }
        }
    }
}


public interface ISpatialItem
{
    public Transform GetTransform();
    public Vector2Int? currentCell { get; set; }
}

public class SpatialGrid<T> where T : ISpatialItem
{
    public List<T>[,] grid;
    public float cellSize;
    public int gridSizeX, gridSizeY;
    public Vector2 origin;

    public SpatialGrid(Vector2 worldSize, float cellSize, Vector2 origin)
    {
        this.cellSize = cellSize;
        this.origin = origin;
        gridSizeX = Mathf.CeilToInt(worldSize.x / cellSize);
        gridSizeY = Mathf.CeilToInt(worldSize.y / cellSize);

        grid = new List<T>[gridSizeX, gridSizeY];
        for (int x = 0; x < gridSizeX; x++)
            for (int y = 0; y < gridSizeY; y++)
                grid[x, y] = new List<T>();
    }

    public void AddObject(T obj)
    {
        Vector2Int? cell = GetCell(obj.GetTransform().position.ToVector2());
        if (cell.HasValue)
        {
            grid[cell.Value.x, cell.Value.y].Add(obj);
            obj.currentCell = cell.Value;
        }
    }

    public void RemoveObject(T obj)
    {
        Vector2Int? cell = GetCell(obj.GetTransform().position.ToVector2());
        if (cell.HasValue)
        {
            grid[cell.Value.x, cell.Value.y].Remove(obj);
            obj.currentCell = null;
        }
    }

    public void GetNearbyObjects(Vector2 position, List<T> result)
    {
        Vector2Int? centerCell = GetCell(position);
        if (!centerCell.HasValue)
        {
            result.Clear();
            return;
        }

        result.Clear();

        for (int x = centerCell.Value.x - 1; x <= centerCell.Value.x + 1; x++)
        {
            for (int y = centerCell.Value.y - 1; y <= centerCell.Value.y + 1; y++)
            {
                if (x >= 0 && x < gridSizeX && y >= 0 && y < gridSizeY)
                    result.AddRange(grid[x, y]);
            }
        }
    }

    private Vector2Int? GetCell(Vector2 position)
    {
        Vector2 localPos = position - origin + new Vector2(gridSizeX * cellSize, gridSizeY * cellSize) * 0.5f;
        int x = Mathf.FloorToInt(localPos.x / cellSize);
        int y = Mathf.FloorToInt(localPos.y / cellSize);
        if (x >= 0 && x < gridSizeX && y >= 0 && y < gridSizeY)
            return new Vector2Int(x, y);
        return null;
    }
    
    public void UpdateObjectCell(T obj)
    {
        Debug.Assert(obj.currentCell.HasValue, "Object's current cell must be set before updating its position in the grid.");
        
        Vector2Int? newCell = GetCell(obj.GetTransform().position.ToVector2());
        if (newCell.HasValue && newCell.Value != obj.currentCell)
        {
            grid[obj.currentCell.Value.x, obj.currentCell.Value.y].Remove(obj);
            grid[newCell.Value.x, newCell.Value.y].Add(obj);
            obj.currentCell = newCell.Value;
        }
    }
}